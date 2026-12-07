**Needs testing**

- UPDATE zip install with a custom Larpcity folder (the folder options upstream added after test build 2).

**Tested**

- UPDATE zip install: a real update worked on test build 2.

**Not started** (found in the app review, none approved yet)

- Cool Start deletes custom folders
- Auto Save can restore a stale `saves.old`
- Saves are deleted before the replacement is moved in
- A damaged `config.json` resets all settings
- FoxHound reinstall deletes the old install before the download succeeds
- Downloaded files are not checked against a digest
- Offline start marks runners as Broken
- Quick Play ignores the busy state
- Downloads cannot be cancelled
- Window content is clipped below 820 px
- 8 languages are missing 270 to 320 strings
- Community releases still point at `gamingwithhomie/larp` instead of `larpcity/larp`
- A FULL install overwrites `options.ini`
