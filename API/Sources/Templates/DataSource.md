# `Slot`
This is an extension to [`Source`](Source.md).

### Properties

|Name|Type|Access|Description|
|-|-|-|-|
|Name|`string`||reserved|
|Active|`bool`||reserved|
|Tag|`string`||reserved|
|OrderOffset|`long`||reserved|

### Space: Source

|Name|Type|Access|Description|
|-|-|-|-|
|ReadSource|`Slot`|Read only|reference to `sync "ReadSource"(Slot)`|
|TryWriteSource|`Slot`|Read only|Optional, reference to `sync "TryWriteSource"(Slot)`|

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|sync|ReadSource|`Slot` ([`Record API`](../../Records/ProtoFlux.md))|reads data from the source and writes it to the [`Record`](../../Records/Templates/Record.md) and [`Key`](../../Records/Values/Key.md) currently set within the `Record API` (preferably using the included impulse receivers like `WriteValue`)<br/>A `DataSource` may choose to add more than one value but they should be under the prefix `Key` (like when using the TODO: bulk writing methods)|
|sync|TryWriteSource|`Slot` ([`Record API`](../../Records/ProtoFlux.md))|Optional, reads data from the [`Record`](../../Records/Templates/Record.md) and [`Key`](../../Records/Values/Key.md) currently set within the `Record API` (i.e. using the included impulse receivers like `ReadValue`) and applies it on the source, gives feedback by writing the API's `TryWriteSource.HasWritten`|

