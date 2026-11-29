# `Slot`
This is an extension to [`Source`](Source.md).

### Properties

|Name|Type|Access|Description|
|-|-|-|-|
|Name|`string`||reserved|
|Active|`bool`||reserved|
|Tag|`string`||reserved|
|OrderOffset|`long`||reserved|

### Space: Source

|Name|Type|Access|Description|
|-|-|-|-|
|EventType|`string`|Read only|an [`EventType`](../Values/EventType.md)|
|EventLinks|`Slot`|Read only|contains instances of [`EventLink`](EventLink.md) which should be used to create log records|

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
