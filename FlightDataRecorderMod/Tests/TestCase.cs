using FrooxEngine.ProtoFlux;

namespace FlightDataRecorder.Tests;

internal record struct TestCase(INodeObjectOutput<object> Value, INodeValueOutput<long> OrderOffset) {
}
