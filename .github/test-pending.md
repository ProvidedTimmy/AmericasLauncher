**To test in this build** (not in a pull request yet)

- Launch, FoxHound and ReVIctory (branch `launch-page-runners`): the sidebar has no FoxHound or ReVIctory entry under Launch; both are cards on the Launch page.
- FoxHound card, not installed: the big button says **Install** and opens **Install last** / **Install old**. Install last downloads and unpacks it; the status line shows the progress and then "Installed in ...".
- FoxHound card, installed: **Launch Game** starts `Foxhound.exe`; **Install ▾** and **Check for updates** are in the row beside it. The gear at the top right of the banner (and the gear on the card) opens the FoxHound settings pop-up; change a value, **Save settings**, open it again: the value is kept.
- ReVIctory card: **Install last** downloads `victory.exe` into the Game Folder. **Launch Game** starts it, its output appears in the log under the buttons, a line typed in the input box reaches it, and **Stop Game** ends it.
- ReVIctory gear (top right of the banner, and the gear on the card): **Delete victory.exe in folder** and **Delete everything about ReVIctory** work as before; after either the card shows "Not installed".
- Cards: click through every card in any order (not-installed ones too). Each card must show its own buttons, version line and status: no missing **Install / Update** on VIctory - SandBar, no grey **Launch Game**.
- Same layout on every card: each card shows the name with "by ..." beside it, a gear at the top right of the banner, the big button, the row of buttons beside it with **Check for updates**, the version line and the status line, all in the same places. The gear opens that card's own settings or options (Darner: its page).
- Window at its smallest size (1024x620), every card, also in German or Russian: no button is cut off (the row of buttons goes to a second line), and the version line and the links under it are visible. The description may lose lines; its tooltip has the full text.
- Gear on Vodka's banner (Larp Based, Vodka built): opens **Settings > Launch Options** with Vodka in the Runner box.
- VIctory - SandBar: **Check for updates** is greyed out while a build or a game runs and usable again afterwards.
- Vodka on Larp Based after a FoxHound or ReVIctory card was selected: the panel shows Vodka's own buttons and status. Back on Launch, the card that was selected before is selected again.
- While a game runs: open Larp Based, click Vodka, go back to Launch. The big button stays **Stop Game** and stops the game; afterwards the card has its normal buttons.
- Window at its smallest size (1024x620), FoxHound installed: both button rows and the "Emulator version" line are visible.
- Another language (for example German): the FoxHound and ReVIctory descriptions, buttons and the F1 tip are translated, and the title follows the selected card.
- Vodka on a profile where it was never installed (upstream issue #739): open **Launch > Larp Based > Vodka**. **Install Source ▾**, **Check for updates** and **Build** must be shown, and the log must not ask for buttons that are not there. Try it with a not-installed Darner, FoxHound or ReVIctory card selected on Launch before.
- Launcher update while busy: with Auto Update on and an update waiting, start an install, a build or a game right after the launcher opens. The banner must say the update is ready and installs when it has finished, and the launcher must restart only after that. **Update Now** waits the same way.

**Not started** (none approved yet; updated 2026-12-12 from the app review, the work on `launch-page-runners`, the UI audit and upstream issues and discussions)

From upstream issues and discussions:

- Vodka's buttons cannot all be seen at 300 % display scaling (issue #742)
- Runtime: **Install** and **Download All** do nothing for some users (discussions #678 and #687)
- FoxHound has no button to remove its download; ReVIctory has one (discussion #710)
- A build fails with "exit code 255" when the system `PATH` has an entry with a stray `"`; the launcher does not say why (issue #693)

From the work on `launch-page-runners`:

- Vodka on Larp Based at 1024x620: the version line and the GitHub link are cut off, and the Resolution box is too wide
- ReVIctory: **Delete victory.exe in folder** deletes without asking
- While a runner builds or a game runs, the runner list is locked: FoxHound and ReVIctory cannot be opened, and a running ReVIctory cannot be stopped until the other job ends
- ReVIctory's gear, FoxHound's gear and **Check for updates** can be used while another runner's game runs
- A profile without game paths at 1024x620: the Launch panel is taller than the window
- The 11 translated READMEs still describe a FoxHound page and **Open FoxHound**
- Fork only: the schedule of "Sync main with upstream" has never started a run (manual runs work)

From the UI audit (reported there, not checked again here):

- Gimzzy: **Game Settings** fails on the second open and other cards stop opening after it
- **Check for updates** on Vodka leaves its button state wrong when the check fails
- Quick Play with Vodka
- The collapsed sidebar shows a scrollbar in short windows

From the app review:

- Choose CNF folder renames the picked folder to `CNF-Larp` without asking
- Storage deletes a runner or a cache on one click
- Darner Install old uses bundled links that have expired
- Save, Mods and Settings cut off their right side below about 1125 px width
- Downloaded files are not checked against a digest
- Git URLs for runners can carry options; a custom runner URL keeps the old `origin`
- CNF runner cards work with the mouse only
- Source files say GPL-2.0-only, `LICENSE` is GPL-3.0
- CI builds but runs no tests
