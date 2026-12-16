# `Slot`

TODO: Tables are now built on top of the definitions of sources. -> source metadata is maintained by the linking/unlinking operations of this module
TODO: move metadata info to the proper places, move this generic info up
TODO: move linking/unlinking into a separate module
TODO: think about generalizing metadata property creation (add templates with field references plus create-if-missing logic to type handlers?)

Metadata is information that is not part of the actual data but can be associated with it.

Examples include:
- a list of known data columns
- currently linked sources
- logging options
- export options

Each application can create and interact with its own or shared metadata.
The known definitions will be described separate `Metadata` template definitions within the respective modules' documentation.

The primary way to find metadata should be dynamic variables.
If a specific kind of information is only meant to be used within an application its variable name should be prefixed appropriately. (i.e. with "AwesomeEditor.")

If objects are instantiated once for a table and then referenced as metadata they should be parented under the metadata slot.

Clearing a metadata hierarchy of all variables and child slots should be a valid operation. Use `DestroyProxy` to propagate the cleanup to instanced objects that are stored externally!

Applications need to be able to handle missing information and should be careful about changes to the expected data structures. A change in schema should either migrate the data properly or reset it to a clean state.

Partial duplication or saving need to be handled in case part of or the whole referenced construct are located outside the metadata hierarchy.
"Partial" in this case means actions where either only the metadata or only the external object are affected.
Similarly handling of destruction of externally referenced objects is recommended. (i.e. via `DestroyProxy`)

### Properties

_Not used_

### Space: "Metadata"

The space "Metadata" can be filled with application-specific dynamic variables.
There are multiple dimensions to choose from:
- persistent / non-persistent
- synced / local per user (`ValueCopy`) / local per user (`ValueUserOverride`)
- single values / lists / dictionaries / slots with children
- primitive values / instantiated objects
  - If the attached values should be discoverable consider maintaining them in a [`Record`](../../Records/Templates/Record.md)!
- writable by everyone or only `World/AuthorityUser ?? HostUser`

The following variables are always present:
|Name|Type|Access|Description|
|-|-|-|-|
|Table|`Slot`|Read only|[`Table`](Table.md) this `Metadata` instance belongs to|
|Metadata|`Slot`|Read only|the root of the `Metadata` instance|

TODO: change token to efficiently trigger updates on authority user