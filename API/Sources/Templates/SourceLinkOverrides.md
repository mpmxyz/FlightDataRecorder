# `Slot`

This is a dynamic variable space that can be used to mark hierarchies as invisible to the Flight Data Recorder.

It is usually used to hide template hierarchies that contain templates with sources.

### Space: SourceLinkOverrides (with `OnlyDirectBinding=true`)

|Name|Type|Access|Description|
|-|-|-|-|
|DisableSourceLinking|`bool`|Read only|`true` to prevent linking with contained [`Source`](../../Sources/Templates/Source.md)s, should be respected by implementations of "QuerySources.OnSource" |

