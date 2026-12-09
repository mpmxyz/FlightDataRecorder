using FlightDataRecorder.Generators;
using FlightDataRecorder.ProtoFluxHelpers;

using FrooxEngine;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;

namespace FlightDataRecorder.Tests;

internal class TestBuilder {
    private readonly IEnumerable<IHandler> handlers;

    internal TestBuilder(IEnumerable<IHandler> handlers) {
        this.handlers = handlers;
    }

    internal void ReadNonExisting(Slot parent) {
        throw new NotImplementedException();
    }

    internal void WriteReadCycle(Slot parent) {
        var builder = new NodeBuilder(parent.AddSlot("ReadNonExisting"));
        var values = builder.Node<ObjectMultiplex<object>>((multiplex) => { });
        var expectedOrderOffsets = builder.Node<ValueMultiplex<long>>((multiplex) => { });
        foreach (var handler in handlers) {
            var testCase = handler.BuildTestCase(builder);
            values.Inputs.Add(testCase.Value);
            expectedOrderOffsets.Inputs.Add(builder.ValueInput(testCase.OrderOffset));
        }
        //TODO: setup record
        //TODO: setup OnError or expect it to be set?
        //TODO: loop through values
        //        - reset order offset of record
        //        - write value to unique key
        //        - order offset unchanged
        //        - write to "OrderOffset"
        //        - confirm order offset
        //        - read value from unique key (confirm impulse and value)
        //        - read value from "OrderOffset" (confirm impulse and value)

        builder.FormatNodes();
        throw new NotImplementedException();
    }
}
