# `Slot`

This object is always part of a pair:
The [`EventLink`](../../Sources/Templates/EventLink.md) goes into an [`EventSource`](../../Sources/Templates/EventSource.md).
The `EventLinkReference` goes into a [`Table`](Table.md).

Partial saving, copying and deletion (as in [`Metadata`](Metadata.md)) should be handled.

### Properties

|Name|Type|Access|Description|
|-|-|-|-|
|Name|`string`||reserved|
|Active|`bool`||reserved|
|Tag|`string`||reserved|
|OrderOffset|`long`||reserved|

### Space: LinkReference

|Name|Type|Access|Description|
|-|-|-|-|
|Link|`Slot`|Read only|reference to an [`EventLink`](../../Sources/Templates/EventLink.md)|
|IndividualDataSources|`SyncRefDictionary<string,Slot>`|Read only, Collection: Read/Write|references a dictionary that is unique to the link (alternative to shared dictionary `AllDataSources`), TODO: ???|
