# Limits

Limits are used to prevent uncontrolled growth of logs or excessive instantiation of objects.

### Rate Limit

Rate limits define how many records may be created in a given time interval. See [`RateLimiter`](Templates/RateLimiter.md) for more details on their definition.

[`Metadata`](Templates/Metadata.md) contains information on how the rate limits of new links are set up.

Creation of further records is suspended while the limit is exceeded.
TODO: define how auxiliary information describing the excess is created (dedicated record (per broken rate limit?), additional column in last created record?)

### Size Limits

Size limits restrict how much data a table contains.
If a record is added to a table that already contains the maximum allowed number of records the first record in the table will be deleted.
TODO: definition (could be a module that observes slots being added)
-> post-MVP