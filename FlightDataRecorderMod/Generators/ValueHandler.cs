using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;

namespace FlightDataRecorder.Generators;
internal class ValueHandler<T> : BaseHandler<T> where T : unmanaged, IEquatable<T> {
    private readonly IEnumerable<(T testValue, long testOrderOffset)> cases;

    private readonly OrderOffsetConverterGenerator<INodeValueOutput<T>>? orderOffsetConverterGenerator;

    internal ValueHandler(IEnumerable<(T testValue, long testOrderOffset)> cases, OrderOffsetConverterGenerator<INodeValueOutput<T>>? orderOffsetConverterGenerator = null) {
        if (!Coder<T>.IsEnginePrimitive) {
            throw new ArgumentException($"Invalid type argument: {typeof(T)}");
        }
        this.cases = cases;
        this.orderOffsetConverterGenerator = orderOffsetConverterGenerator;
    }

    internal ValueHandler(T testValue, long testOrderOffset, OrderOffsetConverterGenerator<INodeValueOutput<T>>? orderOffsetConverterGenerator = null) {
        if (!Coder<T>.IsEnginePrimitive) {
            throw new ArgumentException($"Invalid type argument: {typeof(T)}");
        }
        this.cases = [(testValue, testOrderOffset)];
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
            null,
            builder.ContainsObjectKey(values.Value, key),
            builder.Box(builder.GetValueWithObjectKey(values.Value, key))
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

    public override IEnumerable<TestCase> BuildTestCases(NodeBuilder builder) {
        return cases.Select((c) => new TestCase(
            builder.Box(builder.ValueInput(c.testValue)),
            builder.ValueInput(c.testOrderOffset)
        ));
    }
}
