Implement `CooldownScheduler`, which decides whether a button press fires an ability.

- `new CooldownScheduler(globalCooldown)`: a negative global cooldown throws `ArgumentOutOfRangeException`.
- `AddAbility(name, cooldown)`: adds an ability that is ready from time 0. A negative cooldown throws `ArgumentOutOfRangeException`; adding a name that already exists throws `ArgumentException`.
- `TryUse(name, time)`: the ability fires only if `time` is at or after **both** its own ready time and the global ready time. If it fires: the ability's ready time becomes `time + its cooldown`, the global ready time becomes `time + globalCooldown`, and it returns true. If it doesn't fire, **nothing changes** and it returns false. An ability with cooldown 0 is still blocked by the global cooldown.
- `ReadyAt(name)`: the earliest time the ability could fire: the later of its own and the global ready time.
- Times only move forward: a `TryUse` with a time earlier than the latest time passed to `TryUse` so far (fired or not) throws `ArgumentException`.
- An unknown ability name throws `KeyNotFoundException` (in `TryUse` and `ReadyAt`).
- Times are seconds as `double`; compare them exactly.
