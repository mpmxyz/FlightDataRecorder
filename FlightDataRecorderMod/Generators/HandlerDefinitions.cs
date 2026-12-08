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
        new TypeHandler(),
        new ReferenceHandler<IWorldElement>((builder, value) => {
            return RefIDToOrderOffset(builder, builder.Node<ReferenceID>((getRefID) => getRefID.Element.Target = value));
        }),

        new ValueHandler<bool>((builder, value) => builder.Node<Cast_int_To_long>((toLong) => {
            toLong.Input.Target = builder.Node<ZeroOneInt>((asInt) => {
                asInt.Boolean.Target = value;
            });
        })),
        new ValueHandler<bool2>(),
        new ValueHandler<bool3>(),
        new ValueHandler<bool4>(),

        new ValueHandler<byte>((builder, value) => builder.Node<Cast_byte_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<byte2>(),
        new ValueHandler<byte3>(),
        new ValueHandler<byte4>(),

        new ValueHandler<sbyte>((builder, value) => builder.Node<Cast_sbyte_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<sbyte2>(),
        new ValueHandler<sbyte3>(),
        new ValueHandler<sbyte4>(),

        new ValueHandler<short>((builder, value) => builder.Node<Cast_short_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<short2>(),
        new ValueHandler<short3>(),
        new ValueHandler<short4>(),

        new ValueHandler<ushort>((builder, value) => builder.Node<Cast_ushort_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<ushort2>(),
        new ValueHandler<ushort3>(),
        new ValueHandler<ushort4>(),

        new ValueHandler<int>((builder, value) => builder.Node<Cast_int_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<int2>(),
        new ValueHandler<int3>(),
        new ValueHandler<int4>(),

        new ValueHandler<uint>((builder, value) => builder.Node<Cast_uint_To_long>((toLong) => {
            toLong.Input.Target = value;
        })),
        new ValueHandler<uint2>(),
        new ValueHandler<uint3>(),
        new ValueHandler<uint4>(),

        new ValueHandler<long>((builder, value) => value),
        new ValueHandler<long2>(),
        new ValueHandler<long3>(),
        new ValueHandler<long4>(),

        new ValueHandler<ulong>((builder, value) => builder.Node<ValueAdd<long>>((add) =>{
            add.A.Target = builder.Node<Cast_ulong_To_long>((toLong) => {
                toLong.Input.Target = value;
            });
            add.B.Target = builder.ValueInput(long.MinValue);
        })),
        new ValueHandler<ulong2>(),
        new ValueHandler<ulong3>(),
        new ValueHandler<ulong4>(),

        new ValueHandler<float>((builder, value) => FloatBitsToOrderOffset(
            builder,
            builder.Node<Cast_uint_To_ulong>((cast) => {
                cast.Input.Target = builder.Node<FloatAsUInt>((asUnsigned) => asUnsigned.Value.Target = value);
            }),
            32
        )),
        new ValueHandler<float2>(),
        new ValueHandler<float3>(),
        new ValueHandler<float4>(),

        new ValueHandler<double>((builder, value) => FloatBitsToOrderOffset(
            builder,
            builder.Node<DoubleAsULong>((asUnsigned) => asUnsigned.Value.Target = value),
            64
        )),
        new ValueHandler<double2>(),
        new ValueHandler<double3>(),
        new ValueHandler<double4>(),

        new ValueHandler<floatQ>(),
        new ValueHandler<float2x2>(),
        new ValueHandler<float3x3>(),
        new ValueHandler<float4x4>(),

        new ValueHandler<doubleQ>(),
        new ValueHandler<double2x2>(),
        new ValueHandler<double3x3>(),
        new ValueHandler<double4x4>(),

        new ValueHandler<color>(),
        new ValueHandler<color32>(),
        new ValueHandler<colorX>(),

        new ValueHandler<char>((builder, value) => StringToOrderOffset(
            builder,
            builder.Node<CharToString>((cast) => { cast.Input.Target = value; }),
            SORTING_ALPHABET
        )),
        new ObjectHandler<string>((builder, value) => StringToOrderOffset(builder, value, SORTING_ALPHABET)),
        new ObjectHandler<Uri>((builder, value) => {
            var objectValue = builder.ObjectCast<Uri, object>(value);
            var stringValue = builder.Node<ToString_object>((toString) => toString.Object.Target = objectValue);
            return StringToOrderOffset(builder, stringValue, SORTING_ALPHABET);
        }),

        new ValueHandler<DateTime>((builder, value) => builder.Node<DateTimeTicks>((ticks) => {
            ticks.DateTime.Target = value;
        })),
        new ValueHandler<TimeSpan>((builder, value) => builder.Node<TimeSpanTicks>((ticks) => {
            ticks.TimeSpan.Target = value;
        })),

        new ValueHandler<Half>((builder, value) => FloatBitsToOrderOffset(
            builder,
            builder.Node<Cast_ushort_To_ulong>((cast) => {
                cast.Input.Target = builder.Node<HalfAsUShort>((asUnsigned) => asUnsigned.Value.Target = value);
            }),
            16
        )),
        new ValueHandler<decimal>((builder, value) => FloatBitsToOrderOffset(
            builder,
            builder.Node<DoubleAsULong>((asUnsigned) => {
                //approximate order with doubles
                asUnsigned.Value.Target = builder.Node<Cast_decimal_To_double>((toDouble) => toDouble.Input.Target = value);
            }),
            64
        )),

        new ValueHandler<Rect>(),
        new ValueHandler<BoundingBox>(),

        new ValueHandler<dummy>(),
        new ValueHandler<RefID>(RefIDToOrderOffset)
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
            add.B.Target = builder.ValueInput(long.MinValue);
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
                    builder.Node<IndexOfValue<SyncArray<char>, char>>((indexOf) => {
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

            }
        }
        return builder.Node<ValueAdd<long>>((add) => {
            add.A.Target = output!; //computed output has been computed as if unsigned
            add.B.Target = builder.ValueInput(long.MinValue); //correction so signed order matches the computed unsigned order
        });
    }

    private static INodeValueOutput<long> RefIDToOrderOffset(NodeBuilder builder, INodeValueOutput<RefID> id) {
        var idAsUlong = builder.Node<Parse_Ulong>((parse) => {
            parse.Str.Target = builder.Node<ReplaceFirstSubstring>((replace) => {
                replace.Str.Target = builder.Node<ToString_object>((toString) => {
                    toString.Object.Target = builder.Node<Box<RefID>>((box) => box.Input.Target = id);
                });
                replace.SearchFor.Target = builder.ObjectInput("ID");
                replace.ReplaceWith.Target = builder.ObjectInput("0x"); //hacky but should work: allows parsing RefIDs' hexadecimal id
            });
            parse.NumberStyle.Target = builder.ValueInput(NumberStyles.HexNumber);
            parse.FormatProvider.Target = builder.ObjectCast<CultureInfo, IFormatProvider>(builder.Node<InvariantCulture>((culture) => { }));
        });
        return builder.Node<ValueAdd<long>>((add) => {
            add.A.Target = builder.Node<Cast_ulong_To_long>((cast) => cast.Input.Target = idAsUlong.Value);
            add.B.Target = builder.ValueInput(long.MinValue); //correction so signed order matches the computed unsigned order
        });
    }
}
