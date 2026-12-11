using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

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

    protected override ReadValueElements BuildReadValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        var values = builder.ReadDynamicObject<SyncRefDictionary<string, T>>(record, "Values");
        return new(
            null, builder.ContainsObjectKey(values.Value, key),
            builder.ObjectCast<T, object>(builder.GetReferenceWithObjectKey(values.Value, key))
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

    public override IEnumerable<TestCase> BuildTestCases(NodeBuilder builder) {
        //TODO: The order offset check is a bit flaky
        return [new(builder.ObjectCast<Slot, object>(builder.Node<RootSlot>((node) => { })),
                    builder.ValueInput(((long)(ulong)builder.Parent.World.RootSlot.ReferenceID) + long.MinValue))
        ];
    }
}
