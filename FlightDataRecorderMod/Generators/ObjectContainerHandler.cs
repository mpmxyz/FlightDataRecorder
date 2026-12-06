using FlightDataRecorder.ProtoFluxHelpers;

using FrooxEngine;
using FrooxEngine.ProtoFlux;

namespace FlightDataRecorder.Generators;
internal class ObjectContainerHandler : BaseHandler<object> {
    public override string Name => "ObjectContainer";

    protected override Slot? BuildTemplate(Slot templates) {
        //TODO: create and format ProtoFlux
        throw new NotImplementedException();
    }

    protected override ISyncNodeOperation BuildReadValue(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<Slot> callback) {
        throw new NotImplementedException();
    }

    protected override WriteValueElements BuildWriteValueCore(NodeBuilder builder, INodeObjectOutput<Slot> record, INodeObjectOutput<string> key, INodeObjectOutput<object> value) {
        throw new NotImplementedException();
    }
}
