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

**Not in this build** (test was rebuilt on upstream `main`, which rewrote the CNF page; these fixes no longer apply and are not ported)

- CNF: an install or update stays with the runner it was started for (branch `cnf-install-runner`)
- Quick Play: CNF setup is completed only when configure finished (branch `quickplay-cnf-setup-result`)
- Launch: Stop Game stays clickable while the game runs (branch `launch-button-state`)
- CNF configure with non-ASCII letters in the path, and newest stable release for Larpcity and Larp-AMD: upstream now has its own code for both; check them there.

**Changed upstream**

- Larpcity in Quick Play: upstream added its own CNF setup to Quick Play, so the runner from PR #405 was dropped here. The `larpcity/larp` rename is still only on this branch.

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
