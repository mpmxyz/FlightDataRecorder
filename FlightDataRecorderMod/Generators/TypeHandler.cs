using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Actions;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots;

namespace FlightDataRecorder.Generators;
internal class TypeHandler : BaseHandler<Type> {
    private readonly OrderOffsetConverterGenerator<INodeObjectOutput<Type>>? orderOffsetConverterGenerator;
    internal TypeHandler(OrderOffsetConverterGenerator<INodeObjectOutput<Type>>? orderOffsetConverterGenerator = null) {
        this.orderOffsetConverterGenerator = orderOffsetConverterGenerator;
    }

    protected override Slot BuildTemplate(Slot templates) {
        var template = templates.AddSlot();
        var dictionary = template.AttachComponent<TypeDictionary<string>>();
        template.AttachComponent<DynamicReferenceVariable<SyncTypeDictionary<string>>>(beforeAttach: (variable) => {
            variable.VariableName.Value = "Values";
            variable.Reference.Target = dictionary.Types;
        });
        return template;
    }

    protected override ReadValueElements BuildReadValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        var values = builder.ReadDynamicObject<SyncTypeDictionary<string>>(record, "Values");
        return new(
            null, builder.ContainsObjectKey(values.Value, key),
            builder.ObjectCast<Type, object>(builder.GetTypeWithObjectKey(values.Value, key))
        );
    }

    protected override WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value) {
        var values = builder.ReadDynamicObject<SyncTypeDictionary<string>>(record, "Values");
        var typedValue = builder.ObjectCast<object, Type>(value);
        ISyncNodeOperation action = builder.SetTypeWithObjectKey(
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
                        //TODO: unset value if type is type of type?
                        node.Next.Target = builder.SetTypeWithObjectKey(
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

        var isValidType = builder.Node<NotNull<Type>>((nullcheck) => nullcheck.Instance.Target = typedValue);
        var orderOffset = orderOffsetConverterGenerator?.Invoke(builder, typedValue) ?? builder.ValueInput(0L);
        return new(action, isValidType, orderOffset);
    }

    public override IEnumerable<TestCase> BuildTestCases(NodeBuilder builder) {
        return [new(builder.ObjectCast<Type, object>(builder.TypeInput(typeof(Slot))),
                    builder.ValueInput(0L))
        ];
    }
}
