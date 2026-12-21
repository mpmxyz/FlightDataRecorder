# API Specification

This part of the API 
TODO: "Logging" shares its dynamic variable space with "Records"
TODO: specify a dynamic variable under `World` space to easily access the API
TODO: implement a "manager" setup

### Space: ???

|Name|Type|Access|Description|
|-|-|-|-|
|AddCleanEventRecord|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AddCleanEventRecord"(Slot)`|
|AddFullEventRecord|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AddFullEventRecord"(Slot)`|
|WriteEventMetadata|`Slot`|Read only|reference to the dynamic impulse receiver `sync "WriteEventMetadata"(Slot)`|
|WriteEventData|`Slot`|Read only|reference to the dynamic impulse receiver `sync "WriteEventData"(IDictionary<string,Slot>)`|
|TryWriteSource.HasWritten|`bool`|Read/Write|`true` if the last call to a [`DataSource`](Templates/DataSource.md)'s `TryWriteSource` has written data|

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|sync|AddCleanEventRecord|`Slot` ([`EventLink`](Templates/EventLink.md))|The call will create a [`Record`](../Records/Templates/Record.md) which is pre-filled with metadata of the event but no additional data. The new record is assigned to `Record:Slot`. Does nothing and assigns `null` if the [rate limit](Limits.md#rate-limit) is exceeded.|
|sync|AddFullEventRecord|`Slot` ([`EventLink`](Templates/EventLink.md))|The call will create a [`Record`](../Records/Templates/Record.md) which is pre-filled with metadata of the event and the data gathered from all [`DataSource`](Templates/DataSource.md)s. The new record is assigned to `Record:Slot`. Does nothing and assigns `null` if the [rate limit](Limits.md#rate-limit) is exceeded.|
|sync|WriteEventMetadata|`Slot` ([`EventSource`](Templates/EventLink.md))|The call expects `Record:Slot` to be assigned and will fill it with metadata matching the event source. (included in `AddXEventRecord`)|
|sync|WriteEventData|`IDictionary<string,Slot>` ([`Key`](../Records/Values/Key.md) -> [`DataSource`](Templates/DataSource.md))|The call expects `Record:Slot` to be assigned and will fill it with data from the given sources. (included in `AddFullEventRecord`)|


TODO: include data sources for world time, UTC, User etc. -> test if including them in same node group improves performance by skipping a few computations (Skipping may need to check that link API is API where the source is implemented.)

TODO: keep internal list of tables for idempotent host actions, cleanup and observability-based actions, take care of dynvars not being linked when freshly created and impulse fired by SlotChildrenEvents