using FlightDataRecorder.ProtoFluxHelpers;
using FlightDataRecorder.Tests;

using FrooxEngine;

namespace FlightDataRecorder.Generators;

internal interface IHandler {
    Slot Build(Slot parent);
    TestCase BuildTestCase(NodeBuilder builder);
}