Implement `Bookings.Merge(IEnumerable<Slot> slots)`, which turns overlapping arena bookings into one timeline.

- A `Slot` covers the half-open time range `[Start, End)`. Slots with `End <= Start` are ignored.
- At every moment, the arena belongs to the covering slot with the **highest `Priority`**. If two covering slots have the same priority, the one that comes **earlier in the input** wins.
- Return the timeline as non-overlapping slots sorted by `Start`. Each returned slot has the winner's `Priority` and `Owner`, and covers the time that winner holds.
- Neighbouring pieces that touch (one's `End` equals the next's `Start`) and have the **same `Owner` and `Priority`** are joined into one slot. Pieces with the same owner but a different priority stay separate.
- Times that no slot covers are simply absent.

Example: A `[0,10)` priority 1 and B `[5,15)` priority 2 → A `[0,5)`, B `[5,15)`.
