Implement `RunClock.Format(double seconds)`, which shows a run's time on the results screen.

- Under one hour: `m:ss.t`: minutes without leading zeros, seconds as two digits, then tenths of a second. Example: 65.4 → `1:05.4`.
- One hour or more: `h:mm:ss`, with no tenths. Example: 3661.7 → `1:01:01`.
- Time is **truncated**, never rounded: 65.99 → `1:05.9`, and 3599.99 stays under the hour as `59:59.9`.
- Negative values, NaN and infinity all show `0:00.0`.

Examples: 0 → `0:00.0`, 5.25 → `0:05.2`, 600 → `10:00.0`, 36000 → `10:00:00`.
