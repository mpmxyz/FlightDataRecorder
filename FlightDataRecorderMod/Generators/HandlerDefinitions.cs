using System.Globalization;

using Elements.Core;

using FlightDataRecorder.ProtoFluxHelpers;

using FrooxEngine;
using FrooxEngine.ProtoFlux;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Binary;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Casts;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Collections;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.References;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Operators;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.ParsingFormatting;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Strings;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Strings.Characters;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.TimeAndDate;
using FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Utility;

namespace FlightDataRecorder.Generators;

internal class HandlerDefinitions {
    private const string SORTING_ALPHABET = "0123456789abcdefghijklmnopqrstuvwxyz";
    public static IEnumerable<IHandler> AllHandlers => [
        new NullHandler(),
        new ObjectContainerHandler(),
        new TypeHandler(),
        new ReferenceHandler<IWorldElement>((builder, value) => {
            return RefIDToOrderOffset(builder, builder.Node<ReferenceID>((getRefID) => getRefID.Element.Target = value));
        }),

        new ValueHandler<bool>(true, 1, (builder, value) => builder.Node<Cast_int_To_long>((toLong) => {
            toLong.Input.Target = builder.Node<ZeroOneInt>((asInt) => {
                asInt.Boolean.Target = value;
            });
        })),
        new ValueHandler<bool2>(new(true, false), 0),
        new ValueHandler<bool3>(new(true, false, true), 0),
        new ValueHandler<bool4>(new(true, false, true, false), 0),

        new ValueHandler<byte>(1, 1, (builder, value) => builder.Node<Cast_byte_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<byte2>(new(1, 2), 0),
        new ValueHandler<byte3>(new(1, 2, 3), 0),
        new ValueHandler<byte4>(new(1, 2, 3, 4), 0),

        new ValueHandler<sbyte>(2, 2, (builder, value) => builder.Node<Cast_sbyte_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<sbyte2>(new(2, 3), 0),
        new ValueHandler<sbyte3>(new(2, 3, 4), 0),
        new ValueHandler<sbyte4>(new(2, 3, 4, 5), 0),

        new ValueHandler<short>(3, 3, (builder, value) => builder.Node<Cast_short_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<short2>(new(3, 4), 0),
        new ValueHandler<short3>(new(3, 4, 5), 0),
        new ValueHandler<short4>(new(3, 4, 5, 6), 0),

        new ValueHandler<ushort>(4, 4, (builder, value) => builder.Node<Cast_ushort_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<ushort2>(new(4, 5), 0),
        new ValueHandler<ushort3>(new(4, 5, 6), 0),
        new ValueHandler<ushort4>(new(4, 5, 6, 7), 0),

        new ValueHandler<int>(5, 5, (builder, value) => builder.Node<Cast_int_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<int2>(new(5, 6), 0),
        new ValueHandler<int3>(new(5, 6, 7), 0),
        new ValueHandler<int4>(new(5, 6, 7, 8), 0),

        new ValueHandler<uint>(6, 6, (builder, value) => builder.Node<Cast_uint_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<uint2>(new(6, 7), 0),
        new ValueHandler<uint3>(new(6, 7, 8), 0),
        new ValueHandler<uint4>(new(6, 7, 8, 9), 0),

        new ValueHandler<long>(7, 7, (builder, value) => value),
        new ValueHandler<long2>(new(7, 8), 0),
        new ValueHandler<long3>(new(7, 8, 9), 0),
        new ValueHandler<long4>(new(7, 8, 9, 10), 0),

        new ValueHandler<ulong>(8, 8 + long.MinValue, (builder, value) => builder.Node<ValueAdd<long>>((add) =>{
            add.A.Target = builder.Node<Cast_ulong_To_long>((toLong) => {
                toLong.Input.Target = value;
            });
            add.B.Target = builder.ValueInput(long.MinValue);
        })),
        new ValueHandler<ulong2>(new(8, 9), 0),
        new ValueHandler<ulong3>(new(8, 9, 10), 0),
        new ValueHandler<ulong4>(new(8, 9, 10, 11), 0),

        new ValueHandler<float>([(9, 0x4022000000000000), (-9, 0x3FDDFFFFFFFFFFFF + long.MinValue)], (builder, value) => FloatBitsToOrderOffset(
            builder,
            builder.Node<DoubleAsULong>((asUnsigned) => {
                asUnsigned.Value.Target = builder.Node<Cast_float_To_double>((cast) => {cast.Input.Target = value; });
            }),
            64
        )),
        new ValueHandler<float2>(new(9, 10), 0),
        new ValueHandler<float3>(new(9, 10, 11), 0),
        new ValueHandler<float4>(new(9, 10, 11, 12), 0),

        new ValueHandler<double>([(10, 0x4024000000000000), (-10, 0x3FDBFFFFFFFFFFFF + long.MinValue)], (builder, value) => FloatBitsToOrderOffset(
            builder,
            builder.Node<DoubleAsULong>((asUnsigned) => asUnsigned.Value.Target = value),
            64
        )),
        new ValueHandler<double2>(new(10, 11), 0),
        new ValueHandler<double3>(new(10, 11, 12), 0),
        new ValueHandler<double4>(new(10, 11, 12, 13), 0),

        new ValueHandler<floatQ>(new(1, 0, 0, 0), 0),
        new ValueHandler<float2x2>(new(1, 1, 0, 0), 0),
        new ValueHandler<float3x3>(new(1, 1, 1, 0, 0, 0, 0, 0, 0), 0),
        new ValueHandler<float4x4>(new(1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), 0),

        new ValueHandler<doubleQ>(new(2, 0, 0, 0), 0),
        new ValueHandler<double2x2>(new(2, 2, 0, 0), 0),
        new ValueHandler<double3x3>(new(2, 2, 2, 0, 0, 0, 0, 0, 0), 0),
        new ValueHandler<double4x4>(new(2, 2, 2, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), 0),

        new ValueHandler<color>(new(1, 1, 1, 1), 0),
        new ValueHandler<color32>(new(128, 128, 128, 128), 0),
        new ValueHandler<colorX>(new(0.3f, 0.3f, 0.3f, 0.3f), 0),

        new ValueHandler<char>('T', 'T', (builder, value) => builder.Node<Cast_char_To_long>((cast) => { cast.Input.Target = value; })),
        new ObjectHandler<string>("Test+", (((30L * 37 + 15) * 37 + 29) * 37 + 30) * 3512479453921 + long.MinValue, (builder, value) => StringToOrderOffset(builder, value, SORTING_ALPHABET)),
        new ObjectHandler<Uri>(new("https://test.com"), ((((18L * 37 + 30) * 37 + 30) * 37 + 26) * 37 + 29) * 94931877133 + (((30L * 37 + 15) * 37 + 29) * 37 + 30) + long.MinValue, (builder, value) => {
            var objectValue = builder.ObjectCast<Uri, object>(value);
            var stringValue = builder.Node<ToString_object>((toString) => toString.Object.Target = objectValue);
            return StringToOrderOffset(builder, stringValue, SORTING_ALPHABET);
        }),

        new ValueHandler<DateTime>(DateTime.Parse("2026-01-01T00:00", CultureInfo.InvariantCulture), DateTime.Parse("2026-01-01T00:00", CultureInfo.InvariantCulture).Ticks, (builder, value) => builder.Node<DateTimeTicks>((ticks) => {
            ticks.DateTime.Target = value;
        })),
        new ValueHandler<TimeSpan>(TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10).Ticks, (builder, value) => builder.Node<TimeSpanTicks>((ticks) => {
            ticks.TimeSpan.Target = value;
        })),

        new ValueHandler<Half>([((Half)11, 0x4980000000000000),(-(Half)11, 0x367FFFFFFFFFFFFF + long.MinValue)], (builder, value) => FloatBitsToOrderOffset(
            builder,
            builder.Node<Cast_ushort_To_ulong>((cast) => {
                //cannot convert to double because there is no cast for that -> prevents unification of computations
                cast.Input.Target = builder.Node<HalfAsUShort>((asUnsigned) => asUnsigned.Value.Target = value);
            }),
            16
        )),
        new ValueHandler<decimal>(12, 0x4028000000000000, (builder, value) => FloatBitsToOrderOffset(
            builder,
            builder.Node<DoubleAsULong>((asUnsigned) => {
                //approximate order with doubles
                asUnsigned.Value.Target = builder.Node<Cast_decimal_To_double>((toDouble) => toDouble.Input.Target = value);
            }),
            64
        )),

        new ValueHandler<Rect>(new(4,4,4,4), 0),
        new ValueHandler<BoundingBox>(new(new(3,3,3),new(3,3,3)), 0),

        new ValueHandler<dummy>(new(), 0),
        new ValueHandler<RefID>(new(0xABC), 0xABCL + long.MinValue, RefIDToOrderOffset)
    ];

    private static INodeValueOutput<long> FloatBitsToOrderOffset(NodeBuilder builder, INodeValueOutput<ulong> rawBits, int rawBitCount) {
        //with inspirations from https://stereopsis.com/radix.html
        if (rawBitCount < 64) { //shift left to move sign bit to proper position
            rawBits = builder.Node<ShiftLeft_Ulong>((shiftLeft) => {
                shiftLeft.A.Target = rawBits;
                shiftLeft.Shift.Target = builder.ValueInput(64 - rawBitCount);
            });
        }
        var signBit = builder.Node<ShiftRight_Ulong>((shiftRight) => {
            shiftRight.A.Target = rawBits;
            shiftRight.Shift.Target = builder.ValueInput(63);
        });
        var mask = builder.Node<OR_Ulong>((or) => {
            or.A.Target = builder.Node<ValueSub<ulong>>((sub) => { //invert all bits if negative
                //0 -> 0, 1 -> 111...111 (underflow)
                sub.B.Target = signBit;
            });
            or.B.Target = builder.ValueInput(1ul << 63); //always invert sign bit
        });
        var ulongOffset = builder.Node<XOR_Ulong>((xor) => {
            xor.A.Target = rawBits;
            xor.B.Target = mask;
        });
        return builder.Node<ValueAdd<long>>((add) => {
            add.A.Target = builder.Node<Cast_ulong_To_long>((cast) => {
                cast.Input.Target = ulongOffset;
            });
            add.B.Target = builder.ValueInput(long.MinValue); //TODO: This just toggles the first bit... -> could be combined with the xor mask (simplify after determining expected test result)
        });
    }

    private static INodeValueOutput<long> StringToOrderOffset(NodeBuilder builder, INodeObjectOutput<string> stringValue, string alphabet) {
        //best effort: sorts strings ignoring case and by a fixed-length prefix and a limited alphabet (letters outside the alphabet come first)
        if (alphabet.Length == 0) {
            throw new ArgumentException("must be non-empty", nameof(alphabet));
        }
        var alphabetSize = (ulong)alphabet.Length;
        ulong maxValue = 0;
        INodeValueOutput<long>? output = null;
        var factor = builder.ValueInput((long)alphabet.Length + 1);
        var alphabetArray = builder.Parent.AttachComponent<ValueArray<char>>();
        foreach (var c in alphabet) {
            ((ICollection<char>)alphabetArray.Values).Add(c);
        }
        var alphabetReference = builder.ReferenceInput(alphabetArray.Values);
        for (int i = 0; /*continuation confirmed by checking for overflow*/ ; i++) {
            try {
                checked {
                    maxValue = maxValue * (alphabetSize + 1) + alphabetSize;
                }
            } catch (OverflowException) {
                //exception is intended -> shows when it is not safe to add another character
                break;
            }
            INodeValueOutput<long> nextOutput = builder.Node<Cast_int_To_long>((cast) => {
                cast.Input.Target = builder.Node<ValueInc<int>>((inc) => {
                    inc.N.Target = builder.Node<IndexOfValue<SyncArray<char>, char>>((indexOf) => {
                        indexOf.Collection.Target = alphabetReference;
                        indexOf.Value.Target = builder.Node<FrooxEngine.ProtoFlux.Runtimes.Execution.Nodes.Strings.Characters.ToLower>((toLower) => {
                            toLower.Character.Target = builder.Node<GetCharacter>((getChar) => {
                                getChar.Str.Target = stringValue;
                                getChar.Index.Target = builder.ValueInput(i);
                            });
                        });
                    });
                });
            });
            if (output != null) {
                output = builder.Node<ValueAdd<long>>((add) => {
                    add.A.Target = builder.Node<ValueMul<long>>((mul) => {
                        mul.A.Target = output;
                        mul.B.Target = factor;
                    });
                    add.B.Target = nextOutput;
                });
            } else {
                output = nextOutput;
            }
        }
        return builder.Node<ValueAdd<long>>((add) => {
            add.A.Target = output!; //computed output has been computed as if unsigned
            add.B.Target = builder.ValueInput(long.MinValue); //correction so signed order matches the computed unsigned order
        });
    }

    private static INodeValueOutput<long> RefIDToOrderOffset(NodeBuilder builder, INodeValueOutput<RefID> id) {
        var formatProvider = builder.ObjectCast<CultureInfo, IFormatProvider>(builder.Node<InvariantCulture>((culture) => { }));
        var idAsUlong = builder.Node<Parse_Ulong>((parse) => {
            parse.Str.Target = builder.Node<ReplaceFirstSubstring>((replace) => {
                replace.Str.Target = builder.Node<ToString_object>((toString) => {
                    toString.Object.Target = builder.Node<Box<RefID>>((box) => box.Input.Target = id);
                    toString.FormatProvider.Target = formatProvider;
                });
                replace.SearchFor.Target = builder.ObjectInput("ID");
                replace.ReplaceWith.Target = builder.ObjectInput(""); //hacky but should work: allows parsing RefIDs' hexadecimal id
            });
            parse.NumberStyle.Target = builder.ValueInput(NumberStyles.HexNumber);
            parse.FormatProvider.Target = formatProvider;
        });
        return builder.Node<ValueAdd<long>>((add) => {
            add.A.Target = builder.Node<Cast_ulong_To_long>((cast) => cast.Input.Target = idAsUlong.Value);
            add.B.Target = builder.ValueInput(long.MinValue); //correction so signed order matches the computed unsigned order
        });
    }
}
