# `Slot`

Tables contain a list of flat semi-structured data where each line - [`Record`](../../Records/Templates/Record.md) in this specification - can have data associated with named columns - [`Key`](../../Records/Values/Key.md) in this specification.

The names `Record` and `Key` instead of `Line`/`Row` and `Column` have been chosen because the library mostly does not make assumptions on how items are arranged.
One could also work with individual items embedded in dedicated objects or with items connected as a graph.

There were two ideas on how to structure the items and their data:
1. dictionaries per key with simple slots to represent items
2. items with indidividual data dictionaries

In theory the first approach would result in less allocations per record.
Unfortunately its implementation is so complex (i.e. to handle concurrently created items) that it is even less performant in practice. (approx. double the runtime in a test)

For this reason each record is independent and contains its own data dictionaries.

### Properties

|Name|Type|Access|Description|
|-|-|-|-|
|Name|`string`||reserved|
|Active|`bool`||reserved|
|Tag|`string`||reserved|
|OrderOffset|`long`||reserved|

TODO: check which properties should be up to the user (i.e. to give logs a name within the inventory)

### Space: "Table"

|Name|Type|Access|Description|
|-|-|-|-|
|Records|`Slot`|Read only|contains instances of [`Record`](../../Records/Templates/Record.md) that each represent a log event|
|Metadata|`Slot`|Read only|a single [`Record`](../../Records/Templates/Record.md) that may only be edited by the authority user (TODO: `World/AuthorityUser ?? HostUser`?), used to store application-specific data about the table (i.e. information mapping columns to bones)|


