using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;

namespace FlightDataRecorder.Generators;
internal class NullHandler : BaseHandler<object> {
    public override string Name => "Null";
    public override bool HasConditionalRead => false;

    protected override Slot? BuildTemplate(Slot templates) {
        return null;
    }
    protected override ReadValueElements BuildReadValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        //no input value -> always sends null
        return new(null, null, null);
    }

    protected override WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value) {
        var isValidType = builder.Node<IsNull<object>>((isNull) => isNull.Instance.Target = value);
        var orderOffset = builder.ValueInput(long.MinValue);
        return new(null, isValidType, orderOffset);
    }

    public override IEnumerable<TestCase> BuildTestCases(NodeBuilder builder) {
        return [new(builder.ObjectCast<string, object>(builder.ObjectInput<string>(null)),
                    builder.ValueInput(long.MinValue))
        ];
    }
}
