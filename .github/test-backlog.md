# Testing backlog

Findings awaiting work or confirmation. Manual checks for the integration build are in [test-pending.md](test-pending.md).

From upstream issues and discussions:

- Vodka's buttons cannot all be seen at 300 % display scaling (issue #742)
- Runtime: **Install** and **Download All** do nothing for some users (discussions #678 and #687)
- FoxHound has no button to remove its download; ReVIctory has one (discussion #710)
- A build fails with "exit code 255" when the system `PATH` has an entry with a stray `"`; the launcher does not say why (issue #693)

From the work on `launch-page-runners`:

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
- Upstream CI builds the launcher. Propose test coverage separately from the fork workflow.
