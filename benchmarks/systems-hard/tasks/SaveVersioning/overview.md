# Feature: versioned save files

The game in this folder (read `README.md` first) saves the player's profile as text through
`src/Save/SaveSerializer.cs`. That format has no version number, so it can't change without
breaking old saves, and the reader silently skips anything it doesn't understand.

This feature adds versioned save files and migrates old saves without losing data, in four steps:

1. **Strict reading**: a `SaveDocument` class for the key=value text, and corrupt files are
   rejected with a `SaveFormatException` that says which line is wrong.
2. **Version 2** and keeping data the game doesn't know.
3. **Version 3** with a checksum, plus lifetime statistics.
4. **Writing version 3** and upgrading old files on load, keeping a backup.

The three formats, for the same profile:

```
# version 1 (today)    # version 2              # version 3
coins=120              version=2                version=3
best=3400              coins=120                coins=120
runs=7                 bestScore=3400           bestScore=3400
items=potion:1,gem:2   runs=7                   runs=7
scores=3400,2100       item.potion=1            kills=41
                       item.gem=2               floors=23
                       scores=3400,2100         item.potion=1
                                                item.gem=2
                                                score.1=3400
                                                score.2=2100
                                                checksum=<number>
```

The existing tests in `tests/` must keep passing at every step.
