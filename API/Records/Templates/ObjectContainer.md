# `Slot`

contains a single value of arbitrary type

### Properties

|Name|Type|Description|
|-|-|-|
|Name|`string`|[`Key`](../Values/Key.md) of the contained value|
|Active|`bool`|???|
|Tag|`string`|???|
|OrderOffset|`long`|???|

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|sync|WriteValue|`object`|stores the given value, updates `Text` and `Type` dictionaries of parent|
|sync|ReadValue|`Slot` (`sync "ReadValue.OnRead"(object)`)|sends the stored value to the provided impulse receiver|
