using System.Globalization;

using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Actions;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Operators;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Utility;


namespace FlightDataRecorder.Generators;
internal class ObjectContainerHandler : BaseHandler<object> {
    public override string Name => "ObjectContainer";

    protected override Slot? BuildTemplate(Slot templates) {
        var holderTemplate = templates.AddSlot($"{Name}s");
        holderTemplate.AttachComponent<DynamicReferenceVariable<Slot>>(beforeAttach: (variable) => {
            variable.VariableName.Value = "Containers";
            variable.Reference.Target = holderTemplate;
        });
        holderTemplate.AttachComponent<DynamicReferenceVariable<SyncRefDictionary<string, Slot>>>(beforeAttach: (variable) => {
            variable.VariableName.Value = "Containers";
            variable.Reference.Target = holderTemplate.AttachComponent<ReferenceDictionary<string, Slot>>().References;
        });
        var objectContainerTemplate = templates.AddSlot($"{Name}");
        var builder = new NodeBuilder(objectContainerTemplate);
        var existsStore = builder.Node<StoredValue<bool>>((node) => { node.Slot.Name = "Exists"; });
        var valueStore = builder.Node<StoredObject<object>>((node) => { node.Slot.Name = "Value"; });
        builder.Node<DynamicImpulseReceiverWithObject<object>>((writeValueReceiver) => {
            builder.SetGlobalValue(writeValueReceiver.Tag, "WriteValue");
            writeValueReceiver.OnTriggered.Target = builder.Node<ObjectWrite<object>>((valueWrite) => {
                valueWrite.Variable.Target = valueStore;
                valueWrite.Value.Target = writeValueReceiver.Value;
                valueWrite.OnWritten.Target = builder.Node<ValueWrite<bool>>((valueWrite) => {
                    valueWrite.Variable.Target = existsStore;
                    valueWrite.Value.Target = builder.ValueInput(true);
                });
            });
        });
        builder.Node<DynamicImpulseReceiverWithObject<Slot>>((readValueReceiver) => {
            builder.SetGlobalValue(readValueReceiver.Tag, "ReadValue");
            readValueReceiver.OnTriggered.Target = builder.If(
                existsStore,
                onTrue: builder.Node<DynamicImpulseTriggerWithObject<object>>((trigger) => {
                    trigger.Tag.Target = builder.ObjectInput("ReadValue.OnRead");
                    trigger.TargetHierarchy.Target = readValueReceiver.Value;
                    trigger.Value.Target = valueStore;
                    //TODO: error handling?
                })
            );
        });
        builder.FormatNodes();
        templates.AttachComponent<DynamicReferenceVariable<Slot>>(beforeAttach: (variable) => {
            variable.VariableName.Value = $"Handler/{Name}Template";
            variable.Reference.Target = objectContainerTemplate;
        });
        return holderTemplate;
    }

    protected override ReadValueElements BuildReadValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        var containers = builder.ReadDynamicObject<SyncRefDictionary<string, Slot>>(record, "Containers");
        return new(
             builder.Node<DynamicImpulseTriggerWithObject<Slot>>((trigger) => {
                 trigger.Tag.Target = builder.ObjectInput("ReadValue");
                 trigger.TargetHierarchy.Target = builder.GetReferenceWithObjectKey(containers.Value, key);
                 trigger.Value.Target = callback;
                 trigger.Next.Target = builder.If(
                     builder.Node<ValueEquals<int>>((equals) => {
                         equals.A.Target = trigger.TriggeredCount;
                     }),
                     onTrue: builder.OnError($"ReadValue: No receiver found on {Name}")
                 );
            }),
            builder.ContainsObjectKey(containers.Value, key),
            null
        );

    }

    protected override WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value) {
        var containers = builder.ReadDynamicObject<SyncRefDictionary<string, Slot>>(record, "Containers");
        var dictionaryIsAvailable = builder.ElementExists(containers.Value);
        var containerParent = builder.ReadDynamicObject<Slot>(record, "Containers");
        var parentIsAvailable = builder.ElementExists(containerParent.Value);
        var container = builder.GetReferenceWithObjectKey(containers.Value, key);
        var containerExists = builder.ElementExists(container);

        var writeToContainer = builder.Node<DynamicImpulseTriggerWithObject<object>>((trigger) => {
            trigger.Tag.Target = builder.ObjectInput("WriteValue");
            trigger.TargetHierarchy.Target = container;
            trigger.Value.Target = value;
            trigger.Next.Target = builder.If(
                builder.Node<ValueEquals<int>>((equals) => {
                    equals.A.Target = trigger.TriggeredCount;
                }),
                onTrue: builder.OnError($"WriteValue: No receiver found on {Name}")
            );
        });
        var createNewContainer = builder.If(
            builder.Node<AND_Bool>((and) => {
                and.A.Target = parentIsAvailable;
                and.B.Target = dictionaryIsAvailable;
            }),
            onTrue: builder.Node<DuplicateSlot>((duplicateSlot) => {
                duplicateSlot.Template.Target = builder.DynamicObjectInput<Slot>($"Handler/{Name}Template").Value;
                duplicateSlot.OverrideParent.Target = containerParent.Value;
                duplicateSlot.Next.Target = builder.SetReferenceWithObjectKey(
                    containers.Value,
                    key,
                    duplicateSlot.Duplicate,
                    onSet: writeToContainer,
                    onFail: builder.OnError($"Handler.WriteValue: Failed to remember {Name}")
                );
            }),
            onFalse: builder.OnError($"Handler.WriteValue: Invalid/missing {Name}")
        );
        var writeOrCreateContainer = builder.If(
            containerExists,
            onTrue: writeToContainer,
            onFalse: createNewContainer
        );

        ISyncNodeOperation action = builder.If(
            dictionaryIsAvailable,
            onTrue: writeOrCreateContainer,
            onFalse: builder.If(
                builder.ElementExists(record),
                onTrue: builder.Node<DuplicateSlot>((node) => {
                    node.Template.Target = builder.DynamicObjectInput<Slot>("Handler/Template").Value;
                    node.OverrideParent.Target = record;
                    node.Next.Target = createNewContainer;
                }),
                onFalse: builder.OnError("Handler.WriteValue: invalid/missing Record")
            )
        );

        var isValidType = builder.ValueInput(true);
        var orderOffset = builder.ValueInput(0L);
        return new(action, isValidType, orderOffset);
    }

    public override IEnumerable<TestCase> BuildTestCases(NodeBuilder builder) {
        return [new(builder.ObjectCast<CultureInfo, object>(builder.Node<CurrentCulture>(null)),
                    builder.ValueInput(0L))
        ];
    }
}
