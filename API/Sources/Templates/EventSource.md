# `Slot`
This is an extension to [`Source`](Source.md).
`EventSource`s can autonomously create [`Record`](../../Records/Templates/Record.md)s within linked [`Table`](../../Tables/Templates/Table.md)s.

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
|EventType|`string`|Read only|an [`EventType`](../Values/EventType.md)|
|EventLinks|`Slot`|Read only|contains instances of [`EventLink`](EventLink.md) which should be used to create log records|

TODO: post-MVP extension -> data sources local to an event source

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
