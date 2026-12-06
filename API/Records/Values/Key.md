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
|OrderOffset|see [next section](#orderoffset)|implicitly applied to the record slot's order offset on write|

### OrderOffset
When writing the key `OrderOffset` the implementation is expected to additionally convert and apply the value as an order offset of the [`Record`](../Templates/Record.md) slot.
It is not required to have a defined order between values of different types.

### Other values

should be generated in a way that  (i.e. UUIDs)