# `Slot`

A rate limits restricts the speed at which objects are created.
There are two parts:
- How many records can be created until reaching the limit?
- How long does it take to reset the limit? The Flight Data Recorder resets the counter at a fixed world time interval, starting at world time 0. (or every update cycle if the interval is 0)

A `RateLimiter` is an object that combines the definitions of a limit with its current usage. A single instance can be referenced by multiple [`EventLink`](EventLink.md)s to form a _shared_ limit.

The absence of a rate limiter is to be seen as _no limit_.

The reaction to exceeding rate limits is described in the documentation of [limits](../Limits.md).

### Space: "RateLimiter"

|Name|Type|Access|Description|
|-|-|-|-|
|LimitCount|`int`|Read/Write|>0, maximum number of records that can be created within the same interval|
|LimitCount|`IField<int>`|Read only|reference to property of `LimitCount:int`|
|LimitInterval|`double`|Read/Write|>=0, length of an interval in seconds, 0=limit is valid per update cycle|
|LimitInterval|`IField<double>`|Read only|reference to property of `LimitInterval:double`|
|LastCheck.UsageCount|`int`|Read/Write|usage of the current/previous interval, `ValueCopy` with `WriteBack=true` to make local per user, `DynamicValueVariableReset` on load/duplicate/paste to `0`|
|LastCheck.WorldTime|`double`|Read/Write|last world time the check was done, `ValueCopy` with `WriteBack=true` to make local per user, `DynamicValueVariableReset` on load/duplicate/paste to `-1`|
