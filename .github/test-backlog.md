# Testing backlog

Findings awaiting work or confirmation. Manual checks for the integration build are in [test-pending.md](test-pending.md).

From upstream issues and discussions:

- Vodka's buttons cannot all be seen at 300 % display scaling (issue #742)
- Runtime: **Install** and **Download All** do nothing for some users (discussions #678 and #687). Without Vodka's source the window gave no reason; fixed on branch `vodka-runtime-no-source`, not in this build
- Vodka's folder cannot be changed once it is not found: every button of its Folders row is grey (issue #747). Fixed on branch `vodka-folder-missing`, not in this build
- Moving Vodka's folder moves the cache, saves and mods only; the installed build stays on the system drive (issue #747)
- FoxHound has no button to remove its download; ReVIctory has one (discussion #710)

From the work on `launch-page-runners` (merged upstream as #759):

- ReVIctory: **Delete victory.exe in folder** deletes without asking
- While a runner builds or a game runs, the runner list is locked: FoxHound and ReVIctory cannot be opened, and a running ReVIctory cannot be stopped until the other job ends
- ReVIctory's gear, FoxHound's gear and **Check for updates** can be used while another runner's game runs
- A profile without game paths at 1024x620: the Launch panel is taller than the window
- Vodka on Larp Based at 1024x620: the resolution box is partly cut off (193 of 270 units)
- The 11 translated READMEs still describe a FoxHound page and **Open FoxHound**
- Fork only: the schedule of "Sync main with upstream" has never started a run (manual runs work)

From the UI audit (reported there, not checked again here):

- **Check for updates** on Vodka leaves its button state wrong when the check fails
- Quick Play with Vodka
- The collapsed sidebar shows a scrollbar in short windows

Fixes on their own branches, not in this build and without a pull request yet:

- `cnf-install-runner`: a CNF install or update stays with the version it was started for
- `launch-button-state`: **Stop Game** stays clickable when a settings change or the health check runs during a game
- `quickplay-cnf-setup-result`: Quick Play says the CNF setup is completed only when configure finished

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
