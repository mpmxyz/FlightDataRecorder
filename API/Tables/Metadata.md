

TODO:

- [ ] default link state for unknown links? -> XY problem -> The goal is to link data sources only for the data.
- ~~multiline -> denied (not useful)~~
- [ ] record restore data -> XY problem -> Option to prevent wasteful `ObjectContainer`s
- [`Limits`](../Sources/Limits.md)
  - location of global limit
  - default setting (individual/global limit)
  - default interval/max. count
  - option to retry on next interval for value changes if they hit the rate limit
- parent of counter-event-links 
- parent of counter-data-links or dictionary of Key->DataSource?
- default for new data links: Only record data on change or all values?
- recorded audio (asset, speed (?), offset, associated with (slot/user/key?))
- whatever may help filling gaps during playback
- known columns
  - order of columns
  - shown/hidden
  - editable labels (also used for export)
  - node/property pair for AnimJ
  - type statistics
  - other export config


Dimensions of Metadata
- synced vs. user-local
- single value vs. list vs. bag(=slot children) vs. dictionary
- 
- single, synced values
- single, local values
- single, synced values per link
- 