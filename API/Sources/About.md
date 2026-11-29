

TODO: change access to "read by" "written by"

### How a log record is created

1. An [`EventSource`](Sources/Templates/EventSource.md) decides to fire an event.
2. It will iterate all [`EventLink`](Sources/Templates/EventLink.md)s that are children of `EventLinks:Slot`.
3. Only event links with a negative `OrderOffset` are active. (`>=0` is ignored.)
4. The event source will use the [`API`](API.md) referenced in the link to create and fill a `Record`. There are two options:  
    1. call [`AddFullEventRecord(Slot)`](Sources/ProtoFlux.md) with the event link to create an event record including the data of all data sources referenced within the event link (the usual way to do it)
    2. call [`AddCleanEventRecord(Slot)`](Sources/ProtoFlux.md) with the event link to create an empty record that is filled with data by the event source manually (details in the [next section](#how-data-sources-are-instructed-to-attach-data), used in exceptional circumstances like when using "custom ProtoFlux nodes" that are expected to attach data from the current ProtoFlux context)
5. The event source writes source-specific data using the [`Record API`](Records/ProtoFlux.md). (see [How data is added to a record](#how-data-is-added-to-a-record))

### How data sources are instructed to attach data

It is expected that the [`Record API`](Records/ProtoFlux.md)'s property `Record:Slot` is assigned with a record.
[`AddRecordTo(Slot)`](Records/ProtoFlux.md), [`AddFullEventRecord(Slot)`](Sources/ProtoFlux.md) or [`AddCleanEventRecord(Slot)`](Sources/ProtoFlux.md) do that as a side-effect.

The [`EventLink`](Sources/Templates/EventLink.md) used to create the record contains `DataSources`, a dictionary of [`Key`](Records/Values/Key.md)s and [`DataSource`](Sources/Templates/DataSource.md)s.
The following steps are done for each entry:

1. The [`Record API`](Records/ProtoFlux.md)'s `Key` property is assigned to the key of the entry.
2. [`ReadSource(Slot)`](Sources/Templates/DataSource.md) is called on the data source with a reference to the [`Record API`](Records/ProtoFlux.md).
3. The data source is responsible to add the data. (see [next section](#how-data-is-added-to-a-record))

### How data is added to a record

Both `Record:Slot` and `Key:string` of the [`Record API`](Records/ProtoFlux.md) are expected to be assigned.

Simple values can be assigned with a call to [`WriteValue(object)`](Records/ProtoFlux.md).

A data source can also write data to more than one key. In that case the originally set key should be used as a prefix for all written data. (TODO: mention bulk writing when it is implemented)