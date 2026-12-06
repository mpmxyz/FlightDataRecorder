using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Actions;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;

using Renderite.Shared;

namespace FlightDataRecorder.Generators;
internal class ReferenceHandler<T> : BaseHandler<T> where T : class, IWorldElement {
    private readonly OrderOffsetConverterGenerator<INodeObjectOutput<T>>? orderOffsetConverterGenerator;

    internal ReferenceHandler(OrderOffsetConverterGenerator<INodeObjectOutput<T>>? orderOffsetConverterGenerator = null) {
        this.orderOffsetConverterGenerator = orderOffsetConverterGenerator;
    }

    protected override Slot BuildTemplate(Slot templates) {
        var template = templates.AddSlot();
        var dictionary = template.AttachComponent<ReferenceDictionary<string, T>>();
        template.AttachComponent<DynamicReferenceVariable<SyncRefDictionary<string, T>>>(beforeAttach: (variable) => {
            variable.VariableName.Value = "Values";
            variable.Reference.Target = dictionary.References;
        });
        return template;
    }

    protected override ISyncNodeOperation BuildReadValue(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        var values = builder.ReadDynamicObject<SyncRefDictionary<string, T>>(record, "Values");
        return builder.If(
            builder.ContainsObjectKey(values.Value, key),
            onTrue: builder.Node<DynamicImpulseTriggerWithObject<object>>((trigger) => {
                trigger.Tag.Target = builder.ObjectInput("ReadValue.OnRead");
                trigger.TargetHierarchy.Target = callback;
                var value = builder.GetReferenceWithObjectKey(values.Value, key);
                trigger.Value.Target = builder.ObjectCast<T, object>(value);
                //TODO: OnError when there is no receiver
            })
        );
    }


    protected override WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value) {
        var values = builder.ReadDynamicObject<SyncRefDictionary<string, T>>(record, "Values");
        var typedValue = builder.ObjectCast<object, T>(value);

        ISyncNodeOperation action = builder.SetReferenceWithObjectKey(
            values.Value,
            key,
            typedValue,
            onFail: builder.If(
                values.FoundValue,
                onFalse: builder.If(
                    builder.ElementExists(record),
                    onTrue: builder.Node<DuplicateSlot>((node) => {
                        node.Template.Target = builder.DynamicObjectInput<Slot>("Handler/Template").Value;
                        node.OverrideParent.Target = record;
                        node.Next.Target = builder.SetReferenceWithObjectKey(
                            values.Value,
                            key,
                            typedValue,
                            onFail: builder.OnError("Failed to write")
                        );
                    }),
                    onFalse: builder.OnError("Handler.WriteValue: invalid/missing Record")
                )
            )
        );

        var orderOffset = orderOffsetConverterGenerator?.Invoke(builder, typedValue) ?? builder.ValueInput(0L);
        var isValidType = builder.Node<NotNull<T>>((notNull) => notNull.Instance.Target = typedValue);
        return new(action, isValidType, orderOffset);
    }
}
