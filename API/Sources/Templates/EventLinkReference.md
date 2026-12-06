# `Slot`

This object is always part of a pair:
The [`EventLink`](EventLink.md) goes into an [`EventSource`](EventSource.md).
The `EventLinkReference` goes into a [`Table`](../../Tables/Templates/Table.md).

Partial saving, copying and deletion (as in [`Metadata`](../../Tables/Templates/Metadata.md)) should be handled.

### Properties

|Name|Type|Access|Description|
|-|-|-|-|
|Name|`string`||reserved|
|Active|`bool`||reserved|
|Tag|`string`||reserved|
|OrderOffset|`long`||reserved|

### Space: SourceReference

|Name|Type|Access|Description|
|-|-|-|-|
|Link|`Slot`|Read only|reference to an [`EventLink`](EventLink.md)|
|IndividualDataSources|`SyncRefDictionary<string,Slot>`|Read only, Collection: Read/Write|references a dictionary that is unique to the link (alternative to shared dictionary `AllDataSources`)|
