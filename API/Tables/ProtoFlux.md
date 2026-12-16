# API Specification


### Space: ???

|Name|Type|Access|Description|
|-|-|-|-|
|Table|`Slot` ([`Table`](Tempalates/Table.md))|Read/Write||
|AddSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AddSource"(Slot)`|
|RemoveSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "RemoveSource"(Slot)`|
|LinkEventSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "LinkEventSource"(Slot)`|
|UnlinkEventSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "UnlinkEventSource"(Slot)`|
|AssignDataSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AssignDataSource"(Slot)`|
|AssignCoreDataSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AssignCoreDataSource"(Slot)`|
|UnassignDataSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "UnassignDataSource"()`|
|UpdateAllEventLinks|`Slot`|Read only|reference to the dynamic impulse receiver `sync "UpdateAllEventLinks"()`|
|UpdateEventLink|`Slot`|Read only|reference to the dynamic impulse receiver `sync "UpdateEventLink"(Slot)`|
|EnsureMetadata|`Slot`|Read only|reference to the dynamic impulse receiver `sync "EnsureMetadata"()`|


### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|sync|AddSource|`Slot` ([`Source`](../Sources/Templates/Source.md))|calls `sync "LinkEventSource"(Slot)` and/or `sync "AssignDataSource"(Slot)` depending on the kind of source (uses a random `UUID` as the `Key` for previously unknown data sources, TODO: how to reassign known data sources to their previous key)|
|sync|RemoveSource|`Slot` ([`Source`](../Sources/Templates/Source.md))|removes all usages of the given source (calls `sync "UnlinkEventSource"(Slot)` and/or `sync "UnassignDataSource"(Slot)` as needed)|
|sync|LinkEventSource|`Slot` ([`EventSource`](../Sources/Templates/EventSource.md))|adds an [`EventLink`](../Sources/Templates/EventLink.md) to the [`EventSource`](../Sources/Templates/EventSource.md) and an [`EventLinkReference`](Templates/EventLinkReference.md)|
|sync|UnlinkEventSource|`Slot` ([`EventSource`](../Sources/Templates/EventSource.md))||
|sync|AssignDataSource|`Slot` ([`DataSource`](../Sources/Templates/DataSource.md))||
|sync|AssignCoreDataSource|`Slot` ([`DataSource`](../Sources/Templates/DataSource.md))||
|sync|UnassignDataSource|N/A||
|sync|UpdateAllEventLinks|N/A||
|sync|UpdateEventLink|`Slot` ([`EventLinkReference`](Templates/EventLinkReference.md))||
|sync|EnsureMetadata|N/A||

TODO: Clear data