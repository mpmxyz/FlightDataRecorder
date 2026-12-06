using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Actions;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;

namespace FlightDataRecorder.Generators;
internal class ObjectHandler<T> : BaseHandler<T> where T : class, IEquatable<T> {
    private readonly OrderOffsetConverterGenerator<INodeObjectOutput<T>>? orderOffsetConverterGenerator;
    internal ObjectHandler(OrderOffsetConverterGenerator<INodeObjectOutput<T>>? orderOffsetConverterGenerator = null) {
        if (!Coder<T>.IsEnginePrimitive) {
            throw new ArgumentException($"Invalid type argument: {typeof(T)}");
        }

        this.orderOffsetConverterGenerator = orderOffsetConverterGenerator;
    }

    protected override Slot BuildTemplate(Slot templates) {
        var template = templates.AddSlot();
        var dictionary = template.AttachComponent<ValueDictionary<string, T>>();
        template.AttachComponent<DynamicReferenceVariable<SyncFieldDictionary<string, T>>>(beforeAttach: (variable) => {
            variable.VariableName.Value = "Values";
            variable.Reference.Target = dictionary.Values;
        });
        return template;
    }

    protected override ISyncNodeOperation BuildReadValue(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        var values = builder.ReadDynamicObject<SyncFieldDictionary<string, T>>(record, "Values");
        return builder.If(
            builder.ContainsObjectKey(values.Value, key),
            onTrue: builder.Node<DynamicImpulseTriggerWithObject<object>>((trigger) => {
                trigger.Tag.Target = builder.ObjectInput("ReadValue.OnRead");
                trigger.TargetHierarchy.Target = callback;
                var value = builder.GetObjectWithObjectKey(values.Value, key);
                trigger.Value.Target = builder.ObjectCast<T, object>(value);
                //TODO: OnError when there is no receiver
            })
        );
    }

    protected override WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value) {
        var values = builder.ReadDynamicObject<SyncFieldDictionary<string, T>>(record, "Values");
        var typedValue = builder.ObjectCast<object, T>(value);
        ISyncNodeOperation action = builder.SetObjectWithObjectKey(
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
                        node.Next.Target = builder.SetObjectWithObjectKey(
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

        var isValidType = builder.Node<NotNull<T>>((nullcheck) => nullcheck.Instance.Target = typedValue);
        var orderOffset = orderOffsetConverterGenerator?.Invoke(builder, typedValue) ?? builder.ValueInput(0L);
        return new(action, isValidType, orderOffset);
    }
}
