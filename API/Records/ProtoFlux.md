# API Specification

### Space: ???

|Name|Type|Access|Description|
|-|-|-|-|
|Record|`Slot`|Write only|[`Record`](Templates/Record.md) to be manipulated|
|Key|`string`|Write only|[`Key`](Values/Key.md), key of the value to be interacted with|
|ClearInputsOnCall|`bool`|Write only|`true` will reset inputs when calling a dynamic impulse. (helps detect errors) `false` will keep the inputs. (simplifies batch processing) |
|OnError|`Slot`|Write only|hierarchy containing a dynamic impulse receiver `sync OnError(string)`, called when errors (optional)|
|WriteValue|`Slot`|Read only|reference to the dynamic impulse receiver `sync "WriteValue"(object)`|
|ReadValue|`Slot`|Read only|reference to the dynamic impulse receiver `sync "ReadValue"(Slot)`|
|AddRecordTo|`Slot`|Read only|reference to the dynamic impulse receiver `sync "AddRecordTo"(Slot)`|

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|sync|WriteValue|`object`|stores the given value for the currently set `Record:Slot`and `Key:string`|
|sync|ReadValue|`Slot` (`sync "ReadValue.OnRead"(object)`)|sends the stored value for the currently set `Record:Slot`and `Key:string` to the given receiver|
|sync|AddRecordTo|`Slot`|creates a new [`Record`](Templates/Record.md) as a child of the given slot, also assigns `Record:Slot` with the new instance|