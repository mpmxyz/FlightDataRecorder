# `Slot`

An `EventLink` represents a connection from an [`EventSource`](EventSource.md) to a [`Table`](../../Tables/Templates/Table.md).

### Properties

|Name|Type|Access|Description|
|-|-|-|-|
|Name|`string`||reserved|
|Active|`bool`||reserved*|
|Tag|`string`||reserved|
|OrderOffset|`long`|Read/Write|user-local and usually defined by logger-specific logic, must be `<=0` for links that are _enabled_ (can trigger events) and `>0` for links that are _disabled_ (no events)*|

### Space: "EventLink"

|Name|Type|Access|Description|
|-|-|-|-|
|API|`Slot`|Read/Write|the [`API`](../../API.md) used to append to the `Log`|
|Table|`Slot`|Read/Write|the [`Table`](../../Tables/Templates/Table.md) the records will be appended to|
|EventSource|`Slot`|Read/Write|the [`EventSource`](EventSource.md) this link is part of**|
|DataSources|`SyncRefDictionary<string,Slot>`|Read/Write, may be shared by multiple links|[`Key`](../../Records/Values/Key.md) -> [`DataSource`](DataSource.md), the data sources that should be instructed to add data to the [`Record`](../../Records/Templates/Record.md) when this link is used (Refer to the [Logging API](../ProtoFlux.md) documentation for details!)|


*) It was originally intended to use the `Active` property to signal if a link is active. Encoding it in `OrderOffset` allows checking `LinkParent.GetChild(0).OrderOffset <= 0` to confirm if _any_ links are enabled. The practive of using both `Active` and `OrderOffset` like in the original Flight Data Recorder has been discontinued because it introduces redundancy that needs to be handled whenever a value is changed.

**) The original Flight Data Recorder assumed that a link is a child of a source. This specification is more explicit in case there is a use-case to not do that.