using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Actions;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;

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

    public abstract TestCase BuildTestCase(NodeBuilder builder);
}
