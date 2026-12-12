**To test in this build** (merged upstream in PR #721; the Vodka mods fix was run in game, the rest has not been run yet)

- Vodka mods: on the Mods page, install World Smith Trainer VI with **Vodka** ticked. The new **Vodka Mods Folder** row must show `%LOCALAPPDATA%\larp\mods` with `worldsmith.dll` in it. Start Vodka: the log must say `Mod worldsmith loaded` and the trainer must open in game.
- Vodka mods, Clear: **Clear all mods** on the Vodka row empties the folder and World Smith is no longer listed as installed for Vodka.
- Vodka mods, description: the World Smith text on the Mods page names Vodka, also in another language.
- Vodka folder moved (Folders page, Vodka, **Move folder**), same drive: the `cache`, `data` and `mods` folders are in the new folder, the Save page and the Mods page show the new paths, and the game starts with its saves, its mods and no new shader compile.
- Vodka folder moved to another drive: a progress window with a percentage, then the same result. Nothing is left in the old folder.
- Vodka folder moved while busy: during a build or a running game the launcher says "Wait until the install, build or game on the Launch page has finished." and moves nothing.
- Vodka folder moved into a folder that already has a non-empty `cache`, `data` or `mods`: it is refused and nothing moves.
- Vodka folder moved to a drive root (for example `D:\`): the folders arrive in `D:\cache`, `D:\data`, `D:\mods` and the game finds its saves.
- Folders page, Darner: the **Darner** section shows the folder `darner.exe` is in, and **Add local folder** and **Move folder** work on that folder. A second section, **Darner saves and mods**, shows `%LOCALAPPDATA%\darner` (the folder the Save and Mods pages show) and can only be opened.
- Mods page, Gimzzy: a **Gimzzy Mods Folder** row shows `%LOCALAPPDATA%\gimzzylarp\mods` with a red note that Gimzzy does not load mods yet. Open is enabled only when the folder exists. World Smith does not offer Gimzzy.

**To test in this build** (not in a pull request yet)

- Launch, FoxHound and ReVIctory (branch `launch-page-runners`): the sidebar has no FoxHound or ReVIctory entry under Launch; both are cards on the Launch page.
- FoxHound card, not installed: the big button says **Install** and opens **Install last** / **Install old**. Install last downloads and unpacks it; the status line shows the progress and then "Installed in ...".
- FoxHound card, installed: **Launch Game** starts `Foxhound.exe`; **Install ▾**, **Check for updates** and **Settings** are in the row beside it. **Settings** (and the gear on the card) opens the FoxHound settings pop-up; change a value, **Save settings**, open it again: the value is kept.
- ReVIctory card: **Install last** downloads `victory.exe` into the Game Folder. **Launch Game** starts it, its output appears in the log under the buttons, a line typed in the input box reaches it, and **Stop Game** ends it.
- ReVIctory gear (top right of the banner, and the gear on the card): **Delete victory.exe in folder** and **Delete everything about ReVIctory** work as before; after either the card shows "Not installed".
- Cards: click through every card in any order (not-installed ones too). Each card must show its own buttons, version line and status: no missing **Install / Update** on VIctory - SandBar, no grey **Launch Game**.
- Vodka on Larp Based after a FoxHound or ReVIctory card was selected: the panel shows Vodka's own buttons and status. Back on Launch, the card that was selected before is selected again.
- While a game runs: open Larp Based, click Vodka, go back to Launch. The big button stays **Stop Game** and stops the game; afterwards the card has its normal buttons.
- Window at its smallest size (1024x620), FoxHound installed: both button rows and the "Emulator version" line are visible.
- Another language (for example German): the FoxHound and ReVIctory descriptions, buttons and the F1 tip are translated, and the title follows the selected card.
- Launcher update while busy: with Auto Update on and an update waiting, start an install, a build or a game right after the launcher opens. The banner must say the update is ready and installs when it has finished, and the launcher must restart only after that. **Update Now** waits the same way.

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

**Not in this build** (test was rebuilt on upstream `main`, which rewrote the CNF page; these fixes no longer apply and are not ported)

- CNF: an install or update stays with the runner it was started for (branch `cnf-install-runner`)
- Quick Play: CNF setup is completed only when configure finished (branch `quickplay-cnf-setup-result`)
- Launch: Stop Game stays clickable while the game runs (branch `launch-button-state`)
- CNF configure with non-ASCII letters in the path, and newest stable release for Larpcity and Larp-AMD: upstream now has its own code for both; check them there.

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
