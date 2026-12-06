using FlightDataRecorder.ProtoFluxHelpers;

using FrooxEngine.ProtoFlux;

namespace FlightDataRecorder.Generators;

internal delegate INodeValueOutput<long> OrderOffsetConverterGenerator<in InputOutput>(NodeBuilder builder, InputOutput input);