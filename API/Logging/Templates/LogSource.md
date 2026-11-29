# `Slot`
This is an extension to [`Source`](../../Sources/Templates/Source.md).

TODO: This is a source that would instantiate a `Logger` from the API
The usage would be:
1. implement a `LogSource` including the `QuerySources(Slot)` receiver
2. let the library instantiate a `Logger` if it is missing when linking
3. use simple dynamic impulse triggers within the user code
(a logger can be shared by instantiated objects to keep things efficient -> up to the user, TODO: make sure the logger receivers can be reached by such items)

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

TODO: parent for `Logger` instance -> identifies this as a `LogSource`
TODO: reference to current logger instance
TODO: custom name so you can identify systems (or: dictionary of tags so you can tell apart instances with a shared logger?)
TODO: think about easy ways to attach observed values

### Dynamic Impulses

|(A)Sync|Tag|Type|Description|
|-|-|-|-|
|???||||
