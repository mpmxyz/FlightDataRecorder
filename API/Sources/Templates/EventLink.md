# `Slot`

An `EventLink` represents a connection from an [`EventSource`](EventSource.md) to a [`Table`](../../Tables/Templates/Table.md).

This object is always part of a pair:
The `EventLink` goes into an [`EventSource`](EventSource.md).
The [`EventLinkReference`](../../Tables/Templates/EventLinkReference.md) goes into a [`Table`](../../Tables/Templates/Table.md).

Partial saving, copying and deletion (as in [`Metadata`](../../Tables/Templates/Metadata.md)) should be handled.

### Properties

|Name|Type|Access|Description|
|-|-|-|-|
|Name|`string`||reserved|
|Active|`bool`||reserved*|
|Tag|`string`||reserved|
|OrderOffset|`long`|Read/Write|user-local and usually defined by logger-specific logic, must be `<=0` for links that are _enabled_ (can trigger events) and `>0` for links that are _disabled_ (no events)*, TODO: default value for joining users -> ValueUserOverride?|

### Space: "EventLink"

|Name|Type|Access|Description|
|-|-|-|-|
|API|`Slot`|Read/Write|the [`API`](../../API.md) used to append to the `Log`|
|Table|`Slot`|Read/Write|the [`Table`](../../Tables/Templates/Table.md) the records will be appended to|
|EventSource|`Slot`|Read/Write|the [`EventSource`](EventSource.md) this link is part of**|
|DataSources|`SyncRefDictionary<string,Slot>`|Read/Write, may be shared by multiple links|[`Key`](../../Records/Values/Key.md) -> [`DataSource`](DataSource.md), the data sources that should be instructed to add data to the [`Record`](../../Records/Templates/Record.md) when this link is used (Refer to the [Logging API](../ProtoFlux.md) documentation for details!)***|
|RateLimiter|`Slot`|Read/Write, may be shared by multiple links|a [`RateLimiter`](RateLimiter.md) that is used by the [Source API](../ProtoFlux.md) to enforce [limits](../Limits.md), `null` is equivalent to using no limiter|
|RateLimiter|`SyncRef<Slot>`|Read only|reference to `RateLimiter:Slot`|
|LinkRateLimiter|`Slot`|Read only|a [`RateLimiter`](RateLimiter.md) that is valid for this link only (only in active use when assigned to `RateLimiter:Slot`)|

*) It was originally intended to use the `Active` property to signal if a link is active. Encoding it in `OrderOffset` allows checking `LinkParent.GetChild(0).OrderOffset <= 0` to confirm if _any_ links are enabled. The practive of using both `Active` and `OrderOffset` like in the original Flight Data Recorder has been discontinued because it introduces redundancy that needs to be handled whenever a value is changed.

**) The original Flight Data Recorder assumed that a link is a child of a source. This specification is more explicit in case there is a use-case to not do that.

***) TODO: Is the option to share the dictionary worth the extra code? TODO: Newly created dynamic variables are only readable on another user after delay=0/delay=1 (=next frame) but not on slot event or after waiting for a local fire on change (=same frame). -> Make sure that dictionary updates are instant, eventually consistent and that added entries to a dictionary are _not reverted_ due to the delay until variables are read...