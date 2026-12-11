using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;

namespace FlightDataRecorder.Generators;
internal class ObjectHandler<T> : BaseHandler<T> where T : class, IEquatable<T> {
    private readonly T testValue;
    private readonly long testOrderOffset;
    private readonly OrderOffsetConverterGenerator<INodeObjectOutput<T>>? orderOffsetConverterGenerator;
    internal ObjectHandler(T testValue, long testOrderOffset, OrderOffsetConverterGenerator<INodeObjectOutput<T>>? orderOffsetConverterGenerator = null) {
        if (!Coder<T>.IsEnginePrimitive) {
            throw new ArgumentException($"Invalid type argument: {typeof(T)}");
        }
        this.testValue = testValue;
        this.testOrderOffset = testOrderOffset;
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

    protected override ReadValueElements BuildReadValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        var values = builder.ReadDynamicObject<SyncFieldDictionary<string, T>>(record, "Values");
        return new(
            null, builder.ContainsObjectKey(values.Value, key),
            builder.ObjectCast<T, object>(builder.GetObjectWithObjectKey(values.Value, key))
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

    public override IEnumerable<TestCase> BuildTestCases(NodeBuilder builder) {
        return [new(builder.ObjectCast<T, object>(builder.ObjectInput(testValue)),
                    builder.ValueInput(testOrderOffset)
        )];
    }
}
