# API Specification


### Space: ???

|Name|Type|Access|Description|
|-|-|-|-|
|Table|`Slot` ([`Table`](Templates/Table.md))|Read/Write||
|AddTableTo|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AddTableTo"(Slot)`|
|AddSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AddSource"(Slot)`|
|RemoveSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "RemoveSource"(Slot)`|
|LinkEventSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "LinkEventSource"(Slot)`|
|UnlinkEventSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "UnlinkEventSource"(Slot)`|
|AssignDataSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AssignDataSource"(Slot)`|
|AssignCoreDataSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AssignCoreDataSource"(Slot)`|
|UnassignDataSource|`Slot`|Read only|reference to the dynamic impulse receiver `sync "UnassignDataSource"()`|
|UpdateAllEventLinks|`Slot`|Read only|reference to the dynamic impulse receiver `sync "UpdateAllEventLinks"()`|
|UpdateEventLink|`Slot`|Read only|reference to the dynamic impulse receiver `sync "UpdateEventLink"(Slot)`|
|EnsureSourceMetadata|`Slot`|Read only|reference to the dynamic impulse receiver `sync "EnsureSourceMetadata"()`|


### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|sync|AddTableTo|`Slot`|creates a new [`Table`](Templates/Table.md) instance and parents it under the given slot, then assigns `Table:Slot` to the new instance|
|sync|AddSource|`Slot` ([`Source`](../Sources/Templates/Source.md))|calls `sync "LinkEventSource"(Slot)` and/or `sync "AssignDataSource"(Slot)` depending on the kind of source (uses a random `UUID` as the `Key` for previously unknown data sources, TODO: how to reassign known data sources to their previous key)|
|sync|RemoveSource|`Slot` ([`Source`](../Sources/Templates/Source.md))|removes all usages of the given source (calls `sync "UnlinkEventSource"(Slot)` and/or `sync "UnassignDataSource"(Slot)` as needed)|
|sync|LinkEventSource|`Slot` ([`EventSource`](../Sources/Templates/EventSource.md))|adds an [`EventLink`](../Sources/Templates/EventLink.md) to the [`EventSource`](../Sources/Templates/EventSource.md) and an [`EventLinkReference`](Templates/EventLinkReference.md) to the `Table:Slot` metadata's `EventLinks:Slot` hierarchy if the event source is not linked to this table, yet|
|sync|UnlinkEventSource|`Slot` ([`EventSource`](../Sources/Templates/EventSource.md))|removes all links between the [`EventSource`](../Sources/Templates/EventSource.md) and `Table:Slot`|
|sync|AssignDataSource|`Slot` ([`DataSource`](../Sources/Templates/DataSource.md))|assigns the given [`DataSource`](../Sources/Templates/DataSource.md) to the currently set [`Key`](../Records/Values/Key.md)`:string` and adjusts all [`EventLink`](../Sources/Templates/EventLink.md)s to accomodate the change|
|sync|AssignCoreDataSource|`Slot` ([`DataSource`](../Sources/Templates/DataSource.md))|the same as `sync AssignCoreDataSource(DataSource:Slot)` but also marks the link with `CoreDataSource:bool=true` which will record the given value even for value change events|
|sync|UnassignDataSource|`Slot` ([`DataSource`](../Sources/Templates/DataSource.md))|removes all assignments to the given data source and adjusts all [`EventLink`](../Sources/Templates/EventLink.md)s to accomodate the change|
|sync|UnassignDataSourceKey|`string` ([`Key`](../Records/Values/Key.md))|removes all data source assignments for the given key and adjusts all [`EventLink`](../Sources/Templates/EventLink.md)s to accomodate the change|
|sync|UpdateAllEventLinks|N/A|used to update all [`EventLink`](../Sources/Templates/EventLink.md)s (mainly updates the data sources)|
|sync|UpdateEventLink|`Slot` ([`EventLinkReference`](Templates/EventLinkReference.md))|used to update a specific [`EventLink`](../Sources/Templates/EventLink.md) (mainly to update the data sources)|
|sync|EnsureSourceMetadata|N/A|makes sure that [`Source`](../Sources/Templates/Source.md)-related metadata variables exist|

TODO: Clear data
TODO: augment metadata with change markers (i.e. 1 local and 1 synced long, assigned to random value on every change)
- to apply data sources on event links
- to apply enabled state on links
-> metadata reference to a bound API -> allows efficient change callbacks