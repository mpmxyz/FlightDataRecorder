using FlightDataRecorder.ProtoFluxHelpers;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Actions;

namespace FlightDataRecorder.Generators;
internal class NullHandler : BaseHandler<object> {
    public override string Name => "Null";

    protected override Slot? BuildTemplate(Slot templates) {
        return null;
    }
    protected override ISyncNodeOperation BuildReadValue(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        return builder.Node<DynamicImpulseTriggerWithObject<object>>((trigger) => {
            trigger.Tag.Target = builder.ObjectInput("ReadValue.OnRead");
            trigger.TargetHierarchy.Target = callback;
            //no input value -> sends null
            //TODO: OnError when there is no receiver
        });
    }

    protected override WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value) {
        var isValidType = builder.Node<IsNull<object>>((isNull) => isNull.Instance.Target = value);
        var orderOffset = builder.ValueInput(long.MinValue);
        return new(null, isValidType, orderOffset);
    }
}
