**To test in this build** (not in a pull request yet)

- CNF, Install last: click **Install last** on one runner and click another runner's card straight away. The other card must answer "Wait until CNF has finished." and the download must land in the runner you started with.
- CNF at startup: the yellow update dots appear, and the CNF page is usable at once with the runner you open staying open.
- Quick Play while CNF is busy: during a CNF install, configure or game, Check Update, Play and New Setup for a CNF version open the CNF page and say "Wait until CNF has finished." without changing the runner.
- Quick Play CNF setup, stopped: start a new setup for a CNF version that is not installed, press **Stop** during configure. It must say the setup was not completed. Choose the same version in Quick Play again: configure must run again (no download), and only then "Setup completed."
- Quick Play CNF setup, offline: start a new setup with no network, go online, then install any CNF runner from the CNF page. No "Setup completed." may appear.
- Quick Play CNF setup, normal: a setup that runs to the end still says "Setup completed."
- CNF folder with other letters in its path (for example a folder named `José`): Install and configure must work.
- Stop Game: start a game from the Launch page, then switch **Review Before Build** in Settings (or delete another runner in Storage). **Stop Game** must stay clickable and stop the game.
- Launcher update while busy: with Auto Update on and an update waiting, start an install, a build or a game right after the launcher opens. The banner must say the update is ready and installs when it has finished, and the launcher must restart only after that. **Update Now** waits the same way.
- Larpcity and Larp-AMD, latest release: **Check** and **Install last** must offer the newest stable release (Larpcity `v1.2.4` while `v1.2.5-rc.1` is a pre-release). **Install old** still lists the pre-releases.

**Tested in test build 14** (PR #402 is merged, #403 and #404 are open)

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

**Changed upstream**

- Larpcity in Quick Play: upstream added its own CNF setup to Quick Play, so the runner from PR #405 was dropped here. The `larpcity/larp` rename is still only on this branch.
- Translations: upstream filled in the missing strings for eight languages.

**No change needed**

- Intro video: `series-x.cmd` and `series-s.cmd` already skip it; the launcher starts the game through them.

**Not started** (found in the app review, none approved yet)

- Choose CNF folder renames the picked folder to `CNF-Larp` without asking
- Storage deletes a runner or a cache on one click
- Darner Install old uses bundled links that have expired
- Leila in Quick Play: Check Update always says it is not installed
- Save, Mods and Settings cut off their right side below about 1125 px width
- Downloaded files are not checked against a digest
- Git URLs for runners can carry options; a custom runner URL keeps the old `origin`
- CNF runner cards work with the mouse only
- Source files say GPL-2.0-only, `LICENSE` is GPL-3.0
- CI builds but runs no tests
