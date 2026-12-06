using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Actions;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;

namespace FlightDataRecorder.Generators;
internal class ValueHandler<T> : BaseHandler<T> where T : unmanaged, IEquatable<T> {

    private readonly OrderOffsetConverterGenerator<INodeValueOutput<T>>? orderOffsetConverterGenerator;
    internal ValueHandler(OrderOffsetConverterGenerator<INodeValueOutput<T>>? orderOffsetConverterGenerator = null) {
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
                var value = builder.GetValueWithObjectKey(values.Value, key);
                trigger.Value.Target = builder.Box(value);
            })
        );
    }


    protected override WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value) {
        var values = builder.ReadDynamicObject<SyncFieldDictionary<string, T>>(record, "Values");
        var typedValue = builder.Unbox<T>(value);
        ISyncNodeOperation action = builder.SetValueWithObjectKey(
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
                        node.Next.Target = builder.SetValueWithObjectKey(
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

        var isValidType = builder.Node<ObjectEquals<Type>>((equals) => {
            equals.A.Target = builder.Node<GetType>((getType) => {
                getType.Object.Target = value;
            });
            equals.B.Target = builder.Node<TypeObjectInput>((input) => {
                input.Type.Value = typeof(T);
            });
        });
        var orderOffset = orderOffsetConverterGenerator?.Invoke(builder, typedValue) ?? builder.ValueInput(0L);
        return new(action, isValidType, orderOffset);
    }
}
