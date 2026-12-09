using System.Globalization;

using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Actions;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Variables;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.ParsingFormatting;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Strings;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.TimeAndDate;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Utility;

namespace FlightDataRecorder.Generators;
internal abstract class BaseHandler<T> : IHandler {
    public virtual string Name => typeof(T).GetNiceName();

    public Slot Build(Slot parent) {
        var handlerSlot = parent.AddSlot(Name);
        handlerSlot.Tag = Name;
        handlerSlot.AttachComponent<DynamicVariableSpace>(beforeAttach: (space) => {
            space.SpaceName.Value = "Handler";
            space.OnlyDirectBinding.Value = true;
        });

        var templates = handlerSlot.AddSlot("Templates");
        var template = BuildTemplate(templates);
        if (template != null) {
            template.Name = Name;
            template.Tag = Name;
            templates.AttachComponent<DynamicReferenceVariable<Slot>>(beforeAttach: (variable) => {
                variable.VariableName.Value = "Handler/Template";
                variable.Reference.Target = template;
            });
        }

        var protoFlux = handlerSlot.AddSlot("ProtoFlux");
        BuildReadValue(protoFlux);
        BuildWriteValue(protoFlux);

        var tests = handlerSlot.AddSlot("Tests");
        BuildTests(tests);

        return handlerSlot;
    }

    protected void BuildReadValue(Slot protoFlux) {
        BuildProtoFluxMethod(protoFlux, "ReadValue", (builder) => {
            var record = builder.DynamicObjectInput<Slot>("Record").Value;
            var key = builder.DynamicObjectInput<string>("Key").Value;
            return builder.Node<DynamicImpulseReceiverWithObject<Slot>>((receiver) => {
                builder.SetGlobalValue(receiver.Tag, "ReadValue");
                var elements = BuildReadValueCore(builder, record, key, receiver.Value);
                var action = elements.Action ?? builder.Node<DynamicImpulseTriggerWithObject<object>>((trigger) => {
                    trigger.Tag.Target = builder.ObjectInput("ReadValue.OnRead");
                    trigger.TargetHierarchy.Target = receiver.Value;
#pragma warning disable CS8601 // Possible null reference assignment. (NullHandler needs to be able to specify no input)
                    trigger.Value.Target = elements.Value;
#pragma warning restore CS8601 // Possible null reference assignment.
                    trigger.Next.Target = builder.If(
                        builder.Node<ValueEquals<int>>((equals) => {
                            equals.A.Target = trigger.TriggeredCount;
                        }),
                        onTrue: builder.OnError("ReadValue: No receiver found")
                    );
                });
                receiver.OnTriggered.Target = elements.Exists != null ? builder.If(
                    elements.Exists,
                    onTrue: action
                ) : action;
            }).Slot;
        });
    }

    private void BuildWriteValue(Slot protoFlux) {
        BuildProtoFluxMethod(protoFlux, "WriteValue", (builder) => {
            var record = builder.DynamicObjectInput<Slot>("Record").Value;
            var key = builder.DynamicObjectInput<string>("Key").Value;
            return builder.Node<DynamicImpulseReceiverWithObject<object>>((receiver) => {
                builder.SetGlobalValue(receiver.Tag, "WriteValue");
                var elements = BuildWriteValueCore(builder, record, key, receiver.Value);
                var action = InjectOrderOffsetAssignment(builder, elements.Action, record, key, elements.OrderOffset);
                action = InjectTypeCheck(builder, action, elements.IsValidType);
                receiver.OnTriggered.Target = action;
            }).Slot;
        });
    }

    protected abstract ReadValueElements BuildReadValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback);
    //TODO: build order offset and type check separately? (only up to 2 extra nodes in WriteValue as a side effect)
    protected abstract WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value);
    //protected abstract ISyncNodeOperation? BuildWriteString(NodeBuilder builder, INodeObjectOutput<string> value); TODO: add string parsing operation
    protected abstract Slot? BuildTemplate(Slot templates);

    protected static void BuildProtoFluxMethod(Slot protoFluxParent, string name, Func<NodeBuilder, Slot> builderMethod) {
        var slot = protoFluxParent.AddSlot(name);
        var nodeBuilder = new NodeBuilder(slot);
        var receiverSlot = builderMethod(nodeBuilder);
        nodeBuilder.FormatNodes();
        protoFluxParent.AttachComponent<DynamicReferenceVariable<Slot>>(beforeAttach: (variable) => {
            variable.VariableName.Value = $"Handler/{name}";
            variable.Reference.Target = receiverSlot;
        });
    }
    protected static ISyncNodeOperation InjectOrderOffsetAssignment(NodeBuilder builder, ISyncNodeOperation? action, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeValueOutput<long> orderOffset) {
        var isKeyOrderBy = builder.Node<ObjectEquals<string>>((equals) => {
            equals.A.Target = key;
            equals.B.Target = builder.ObjectInput("OrderOffset");
        });
        var setSlotOrderOffset = builder.Node<SetSlotOrderOffset>((setOrderOffset) => {
            setOrderOffset.Instance.Target = record;
            setOrderOffset.OrderOffset.Target = orderOffset;
        });
        action = builder.If(
            isKeyOrderBy,
            onTrue: (action != null) ? builder.Node<Sequence>((sequence) => {
                sequence.Calls.Clear(); //Does Seqeuence start with two empty outputs?
                sequence.Calls.Add().Target = action;
                sequence.Calls.Add().Target = setSlotOrderOffset;
            }) : setSlotOrderOffset,
            onFalse: action
        );
        return action;
    }

    protected static ISyncNodeOperation InjectTypeCheck(NodeBuilder builder, ISyncNodeOperation action, INodeValueOutput<bool> isValidType) {
        return builder.If(
            isValidType,
            onTrue: action,
            onFalse: builder.OnError("Handler.WriteValue: invalid type of value")
        );
    }

    protected void BuildTests(Slot parent) {
        BuildProtoFluxMethod(parent, "RunTests", (builder) => {
            var testCase = BuildTestCase(builder);
            var statusSlot = builder.ReferenceInput(parent);
            var statusPrefix = builder.Node<ConcatenateString>((concat) => {
                concat.A.Target = builder.ObjectInput("Tests - ");
                concat.B.Target = builder.Node<ToString_DateTime>((toString) => {
                    toString.V.Target = builder.Node<UtcNow>((now) => { });
                    toString.FormatProvider.Target = builder.ObjectCast<CultureInfo, IFormatProvider>(builder.Node<InvariantCulture>(iv => { }));
                });
            });
            var setStatusFailed = builder.Node<SetSlotActiveSelf>((setActive) => {
                setActive.Instance.Target = statusSlot;
                setActive.Active.Target = builder.ValueInput(false);
            });
            var setStatusPassed = builder.Node<SetSlotActiveSelf>((setActive) => {
                setActive.Instance.Target = statusSlot;
                setActive.Active.Target = builder.ValueInput(true);
            });
            ISyncNodeOperation SetStatus(bool valid, string message) {
                return builder.Node<SetSlotName>((setName) => {
                    setName.Instance.Target = statusSlot;
                    setName.Name.Target = builder.Node<ConcatenateString>((concat) => {
                        concat.A.Target = statusPrefix;
                        concat.B.Target = builder.ObjectInput($": {message}");
                    });
                    setName.Next.Target = valid ? setStatusPassed : setStatusFailed;
                });
            }
            ISyncNodeOperation Fail(string message) {
                return SetStatus(false, $"Failed - {message}");
            }
            ISyncNodeOperation Pass() {
                return SetStatus(true, "Passed");
            }
            var onReadCalled = builder.Node<StoredValue<bool>>((node) => { });
            var onReadValue = builder.Node<StoredObject<object>>((node) => { });
            var onReadReceiver = builder.Node<DynamicImpulseReceiverWithObject<object>>((receiver) => {
                builder.SetGlobalValue(receiver.Tag, "ReadValue.OnRead");
                receiver.OnTriggered.Target = builder.Node<ObjectWrite<object>>((writeValue) => {
                    writeValue.Variable.Target = onReadValue;
                    writeValue.Value.Target = receiver.Value;
                    writeValue.OnWritten.Target = builder.Node<ValueWrite<bool>>((writeCalled) => {
                        writeCalled.Variable.Target = onReadCalled;
                        writeCalled.Value.Target = builder.ValueInput(true);
                    });
                });
            });
            ISyncNodeOperation ResetOnRead(ISyncNodeOperation next) {
                return builder.Node<ValueWrite<bool>>((writeCalled) => {
                    writeCalled.Variable.Target = onReadCalled;
                    writeCalled.Value.Target = builder.ValueInput(false);
                    writeCalled.OnWritten.Target = next;
                });
            }
            ISyncNodeOperation Read(ISyncNodeOperation next) {
                return builder.Node<DynamicImpulseTriggerWithObject<Slot>>((call) => {
                    call.TargetHierarchy.Target = builder.DynamicObjectInput<Slot>("Handler/ReadValue").Value;
                    call.Tag.Target = builder.ObjectInput("ReadValue");
                    call.Value.Target = builder.ReferenceInput(onReadReceiver.Slot);
                    call.Next.Target = builder.If(
                        builder.Node<ValueNotEquals<int>>((notEquals) => {
                            notEquals.A.Target = call.TriggeredCount;
                        }),
                        onTrue: next,
                        onFalse: Fail("No ReadValue receiver")
                    );
                });
            }
            ISyncNodeOperation Write(ISyncNodeOperation next) {
                return builder.Node<DynamicImpulseTriggerWithObject<object>>((call) => {
                    call.TargetHierarchy.Target = builder.DynamicObjectInput<Slot>("Handler/WriteValue").Value;
                    call.Tag.Target = builder.ObjectInput("WriteValue");
                    call.Value.Target = testCase.Value;
                    call.Next.Target = builder.If(
                        builder.Node<ValueNotEquals<int>>((notEquals) => {
                            notEquals.A.Target = call.TriggeredCount;
                        }),
                        onTrue: next,
                        onFalse: Fail("No WriteValue receiver")
                    );
                });
            }
            var keyWriteFailure = Fail("Failed to write Key");
            ISyncNodeOperation SetKey(string key, ISyncNodeOperation next) {
                return builder.Node<WriteDynamicObjectVariable<string>>((write) => {
                    write.Path.Target = builder.ObjectInput("Key");
                    write.Value.Target = builder.ObjectInput(key);
                    write.OnSuccess.Target = next;
                    write.OnNotFound.Target = keyWriteFailure;
                    write.OnFailed.Target = keyWriteFailure;
                });
            }
            const long INITIAL_OFFSET = -99999L;
            var runTestReceiver = builder.Node<DynamicImpulseReceiver>((receiver) => {
                var record = builder.DynamicObjectInput<Slot>("Record").Value;
                builder.SetGlobalValue(receiver.Tag, "RunTests");
                ISyncNodeOperation PrepareStep(ISyncNodeOperation next) {
                    return builder.Node<Sequence>((steps) => {
                        steps.Calls.Add(Fail("Unknown error"));
                        steps.Calls.Add(builder.Node<SetSlotOrderOffset>((setOrderOffset) => {
                            setOrderOffset.Instance.Target = record;
                            setOrderOffset.OrderOffset.Target = builder.ValueInput(INITIAL_OFFSET);
                            setOrderOffset.Next.Target = next;
                        }));
                    });
                }
                ISyncNodeOperation AssertNoValue(ISyncNodeOperation next) {
                    return builder.If(
                        onReadCalled,
                        onTrue: Fail($"Unexpected call to {onReadReceiver.Tag.Value}"),
                        onFalse: next
                    );
                }
                ISyncNodeOperation AssertValue(ISyncNodeOperation next) {
                    return builder.If(
                        onReadCalled,
                        onTrue: builder.If(
                            builder.Node<ObjectEquals<object>>((equals) => {
                                equals.A.Target = onReadValue;
                                equals.B.Target = testCase.Value;
                            }),
                            next,
                            Fail($"Unexpected value returned via {onReadReceiver.Tag.Value}")
                        ),
                        onFalse: Fail($"Missing call to {onReadReceiver.Tag.Value}")
                    );
                }
                ISyncNodeOperation ReadNothingStep(ISyncNodeOperation next) {
                    return ResetOnRead(SetKey("Nothing", Read(AssertNoValue(next))));
                }
                ISyncNodeOperation WriteReadStep(string key, ISyncNodeOperation next) {
                    return ResetOnRead(SetKey(key, Write(Read(AssertValue(next)))));
                }
                ISyncNodeOperation AssertOrderOffset(long expectedOffset, string expectation, ISyncNodeOperation next) {
                    return builder.If(
                        builder.Node<ValueEquals<long>>((equals) => {
                            equals.A.Target = builder.Node<GetSlotOrderOffset>((getOffset) => getOffset.Instance.Target = record);
                            equals.B.Target = builder.ValueInput(expectedOffset);
                        }),
                        onTrue: next,
                        onFalse: Fail($"Expectation OrderOffset={expectedOffset} failed")
                    );
                }
                receiver.OnTriggered.Target = PrepareStep(
                    next: ReadNothingStep(
                        next: WriteReadStep(
                            "Test",
                            next: AssertOrderOffset(
                                INITIAL_OFFSET,
                                "OrderOffset has been changed with key != \"OrderOffset\"",
                                next: WriteReadStep(
                                    "OrderOffset",
                                    AssertOrderOffset(
                                        testCase.OrderOffset,
                                        $"OrderOffset has not been set to {testCase.OrderOffset}",
                                        Pass()
                                    )
                                )
                            )
                        )
                    )
                );
            });
            return runTestReceiver.Slot;
        });
    }

    public abstract TestCase BuildTestCase(NodeBuilder builder);
}
