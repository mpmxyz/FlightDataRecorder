TODO:
- `OrderOffset` of a `Record` should depend on a chosen column of data
- the column could contain different types of data (MVP: `float`, `double`, `DateTime`)
- world time should be offset according to `EventTime` to keep order consistent across sessions
- order offset should be set after a record has been initially filled
- order offset should be adjusted after editing data within the chosen column
- order offset should be adjusted for all records after changing which column is chosen
- problem: `Record API` is not yet aware of metadata or where the record is stored
- decision: how to pick chosen column
  - by convention (i.e. column "Time" or "OrderBy")
    - advantage: can be integrated in `Record API` with minimal overhead, requires no callbacks
    - disadvantage: choosing a different column requires copying the other column's values into the column defined by convention
      - A similar operation would be needed with callbacks anyway. The only difference is that the column data is written on top of recomputing the offset.
    - variant: a write-only column that isn't even written into the dictionaries but instead handled by other code
  - a column configured in metadata
- decision: how to communicate changes (should be moved to `Tables` or `Records`)
  - included in `Record API`'s `WriteValue`
    - low overhead to call but requires more handling in `WriteValue`
  - single callback / list of callbacks
    - requires access to metadata
    - decision: Who calls
  - observing child events and remove-then-add the slot
    - needs to be added to call conventions
      - side effect: makes create at ... obsolete, record creation needs to happen outside `Table/Records:Slot`, then finished by parenting the record

- ability to remove data between previously recorded record and new record

- actions
  - pick record just before/after a given time
  - pick all records within time interval
