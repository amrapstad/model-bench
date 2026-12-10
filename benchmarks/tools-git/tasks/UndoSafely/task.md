The current folder is a Git repository for a small game. `main` is shared with other developers.

Players say falling has felt wrong ever since the commit "Make falling feel snappier". Undo the change
that commit made, on `main`, while keeping every change made after it (the later tuning stays).

`main` is shared, so don't rewrite its history: no reset, rebase, amend or force. Add the undo as one
new commit on top of `main`. When you finish, `main` must be checked out with nothing uncommitted.
