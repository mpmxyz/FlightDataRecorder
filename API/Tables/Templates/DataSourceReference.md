# `Slot`


### Properties

|Name|Type|Access|Description|
|-|-|-|-|
|Name|`string`|Read only|[`Key`](../../Records/Values/Key.md), unique key of the source|
|Active|`bool`||reserved|
|Tag|`string`||reserved|
|OrderOffset|`long`||reserved|

### Space: SourceReference

|Name|Type|Access|Description|
|-|-|-|-|
|Source|`Slot`|Read/Write|reference to a [`DataSource`](../../Sources/Templates/DataSource.md)|
|IsCoreDataSource|`bool`|Read/Write|true if the data source is even read if the event source is of [type](../../Sources/Values/EventType.md) "ValueChanged" and "only value changes" (TODO: define option) are recorded |
|IsCoreDataSource|`IField<bool>`|Read only|true if the data source is even read if the event source is of [type](../../Sources/Values/EventType.md) "ValueChanged" and "only value changes" are recorded (TODO: define option)|
TODO: think of extension with auxiliary information