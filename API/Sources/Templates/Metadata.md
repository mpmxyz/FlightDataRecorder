# `Slot`

This is an extension to [`Table`](../../Tables/Templates/Table.md)'s [`Metadata`](../../Tables/Templates/Metadata.md).

### Space: "Metadata"

|Name|Type|Access|Description|
|-|-|-|-|
|EventsEnabled.Global|`bool`|Read/Write|must be true to add events|
|EventsEnabled.Global|`IField<bool>`|Read only|property of `EventsEnabled.Global:bool`|
|EventsEnabled.PerUser|`bool`|Read/Write|made local with `ValueUserOverride`, must be true for the local user to add events|
|EventsEnabled.PerUser|`IField<bool>`|Read only|property of `EventsEnabled.PerUser:bool`|
|RateLimiter|`Slot`|Read only|a shared [`RateLimiter`](RateLimiter.md) that is assigned to new [`EventLink`](EventLink.md)s if `RateLimiter.Shared:bool` is set to `true` and used as a template otherwise.|
|RateLimiter.IsShared|`bool`|Read/Write|If `true` it will assign `RateLimiter:Slot` to new event links. Otherwise linking will duplicate `RateLimiter:Slot`, parent the duplicate within the [`EventLink`](EventLink.md) and assign the link's `EventLink:Slot` with the duplicate.|
|RateLimiter.IsShared|`IField<bool>`|Read only|property of `RateLimiter.IsShared:bool`|
|MaxRecordCount|`int`|Read/Write|TODO: outsource to `OnRecordAdded` handler?|
|MaxRecordCount|`IField<int>`|Read only|property of `MaxRecordCount:int`|
|CoreDataSources|`Slot`|Read only|contains instances of [`DataSourceReference`](DataSourceReference.md), [`DataSource`](EventSource.md)s that are read even if the event source is a data source and "only value changes" are recorded (TODO: define option)|
|ExternalDataSources|`Slot`|Read only|contains instances of [`DataSourceReference`](DataSourceReference.md), [`DataSource`](EventSource.md)s that are read except if the event source is a data source and "only value changes" are recorded (TODO: define option)|
|AllDataSources|`SyncRefDictionary<string,Slot>`|Read only, Collection: Read/Write|[`Key`](../../Records/Values/Key.md) -> [`DataSource`](DataSource.md), locally(?) curated [index](TODO) of `CoreDataSources:Slot` and `ExternalDataSources:Slot`, may be used in [`EventLink`](EventLink.md)|
|EventLinks|`Slot`|Read only|contains instances of [`EventLinkReference`](EventLinkReference.md)|
|KnownColumns|`Slot`||post MVP: contains instances of [`KnownColumn`](TODO)|

TODO:
- record initial value of linked data sources (post MVP)