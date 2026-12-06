using FrooxEngine.ProtoFlux;

namespace FlightDataRecorder.Generators;

internal record struct WriteValueElements(ISyncNodeOperation? Action, INodeValueOutput<bool> IsValidType, INodeValueOutput<long> OrderOffset) {
}