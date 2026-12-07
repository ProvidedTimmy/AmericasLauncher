**Needs testing in this build**

- Larpcity on the Launch page: the card, Install / Update, the Console button (Series X / S), Launch Game. Each opens Launch > CNF and runs there.
- Larpcity in Quick Play: Start Setup > Larpcity (Community), pick the console, then Check Update, Update and Play.
- Auto Save: Install and Re-Save keep the replaced saves as `saves.replaced`; Re-Save shows the date of the backup.
- FoxHound: Install over an existing copy.
- Settings: a damaged `config.json` falls back to `config.json.bak`.
- CNF: Install over an existing folder keeps `options.ini`.
- Cool Start: `data` and `mods` folders stay; a custom runners folder keeps everything except `sources`.
- Launch: start the launcher offline; runner cards must not turn red.
- Quick Play: Build and Play do nothing while a build or the game is running.
- Darner settings: Save for Series S and Series X.
- An error in the launcher shows a message and the launcher stays open.
- Community CNF-Larp: Check and Install read from `larpcity/larp`.
- UPDATE zip install with a custom Larpcity folder.

**Tested**

- UPDATE zip install: a real update worked on test build 2.

**No change needed**

- Intro video: `series-x.cmd` and `series-s.cmd` already skip it; the launcher starts the game through them.

**Not started** (found in the app review, none approved yet)

- Downloaded files are not checked against a digest
- Git URLs for runners can carry options; a custom runner URL keeps the old `origin`
- Downloads cannot be cancelled
- Window content is clipped below 820 px
- CNF runner cards work with the mouse only
- 8 languages are missing 270 to 320 strings
- Source files say GPL-2.0-only, `LICENSE` is GPL-3.0
- CI builds but runs no tests
