# `string`

never `null`, defines a property within a [`Record`](../Templates/Record.md)

### Known values

|`Key`|Associated Value Type|Description|
|-|-|-|
|Source|`Slot`|[`EventSource`](../../Sources/Templates/EventSource.md)||
|EventType|`string`|[`EventType`](../../Sources/Values/EventType.md)||
|User|`User`||
|User.ID|`string`||
|User.Name|`string`||
|Message|`string` or `object`||
|Level|`string`|[`Level`](../../Logging/Values/Level.md)||
|UTC|`DateTime`||
|WorldTime|`double`||
|EventTime|`double`|[`EventTime`](../../Sources/Values/EventTime.md)|
|OrderOffset|see [next section](#orderoffset)|implicitly applied to the record slot's order offset on write, TODO: Don't write value?|

### OrderOffset
When writing the key `OrderOffset` the implementation is expected to additionally convert and apply the value as an order offset of the [`Record`](../Templates/Record.md) slot.
It is not required to have a defined order between values of different types.

The following [data variants](Data.Variant.md) have a defined order - other variants should assign the order offset to 0. (TODO: long.MinValue? What about future upgrades?)

|Data|Order Offset Computation|
|-|-|
|`IWorldElement`|value of the element's `RefID`, currently extracted from its unsigned string representation, cast from `ulong` to `long`, shifted by `ulong.MinValue`|
|`bool`|0/1|
|`byte`|cast to `long`|
|`sbyte`|cast to `long`|
|`short`|cast to `long`|
|`ushort`|cast to `long`|
|`int`|cast to `long`|
|`uint`|cast to `long`|
|`long`|used as it is|
|`ulong`|cast to `long`, shifted by `ulong.MinValue`|
|`float`|TODO: cast to `double`, then the same steps as `double`|
|`double`|binary representation cast to `long`, flip other bits if sign bit is set to correct order for negative numbers|
|`char`|cast to `long`|
|`string`|APPROXIMATION: prefix of TODO characters, compression to an alphabet of "other" characters, 10 digits and 26 lowercase letters in that order, converted to a base 37 number|
|`Uri`|APPROXIMATION: convert to `string`, then the same steps as `string`|
|`DateTime`|`DateTime.Ticks`|
|`TimeSpan`|`TimeSpan.Ticks`|
|`decimal`|APPROXIMATION: cast to `double`, then the same steps as `double`|
|`Half`|binary representation cast to `long`, shifted left so that original sign bit is sign bit of order offset, flip other bits if sign bit is set to correct order for negative numbers|
|`RefID`|currently extracted from its unsigned string representation, cast from `ulong` to `long`, shifted by `ulong.MinValue`|

### Other values

should be generated in a way that  (i.e. UUIDs)