using FrooxEngine.ProtoFlux;

namespace FlightDataRecorder.Generators;

internal record struct ReadValueElements(ISyncNodeOperation? Action, INodeValueOutput<bool>? Exists, INodeObjectOutput<object>? Value) {
}