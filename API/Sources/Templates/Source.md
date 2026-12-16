# `Slot`

Base template for objects that can be linked to a [`Table`](../../Tables/Templates/Table.md).
Specific implementations are:
- [`DataSource`](DataSource.md)
- [`EventSource`](EventSource.md)
- [`LogSource`](../../Logging/Templates/LogSource.md)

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
|Name|`string`|Read/Write|user-defined name|
|Name|`IField<string>`|Read/Write|reference to `Name:string`|

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|sync|FlightDataRecorder.QuerySources|`Slot` (`sync "FlightDataRecorder.QuerySources.OnSource"(Slot (`[`Source`](Source.md)`))`)|This impulse is used to find all sources within a hierarchy. It is supposed to be answerered with an impulse to the given receiver for each source with a reference to the source.|