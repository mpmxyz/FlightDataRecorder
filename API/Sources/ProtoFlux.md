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
|TryWriteSource.HasWritten|`bool`|Read/Write|`true` if the last call to a [`DataSource`](Templates/DataSource.md)'s `TryWriteSource` has written data|

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|sync|AddCleanEventRecord|`Slot` ([`EventLink`](Templates/EventLink.md))|The call will create a [`Record`](../Records/Templates/Record.md) which is pre-filled with metadata of the event but no additional data. The new record is assigned to `Record:Slot`.|
|sync|AddFullEventRecord|`Slot` ([`EventLink`](Templates/EventLink.md))|The call will create a [`Record`](../Records/Templates/Record.md) which is pre-filled with metadata of the event and the data gathered from all [`DataSource`](Templates/DataSource.md)s. The new record is assigned to `Record:Slot`.|



