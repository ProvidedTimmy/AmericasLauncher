# Testing backlog

Findings awaiting work or confirmation. Manual checks for the integration build are in [test-pending.md](test-pending.md).

From upstream issues and discussions:

- Runtime downloads with the Vodka source available still need a live network check (discussions #678 and #687). The missing-source message is in this build.
- Moving Vodka's folder moves the cache, saves and mods only; the installed build stays on the system drive (issue #747)
- FoxHound has no button to remove its download; ReVIctory has one (discussion #710)

From the work on `launch-page-runners` (merged upstream as #759):

- While a runner builds or a game runs, the runner list is locked: FoxHound and ReVIctory cannot be opened, and a running ReVIctory cannot be stopped until the other job ends
- ReVIctory's gear, FoxHound's gear and **Check for updates** can be used while another runner's game runs
- The 11 translated READMEs still describe a FoxHound page and **Open FoxHound**
- Fork only: the schedule of "Sync main with upstream" has never started a run (manual runs work)

From the app review:

- Darner Install old uses bundled links that have expired
- Check the rest of Settings below 1125 px. Save and Mods have new small-window layouts.
- Confirm which remaining downloads publish a trusted digest. Check fallback behavior when a digest is unavailable.
- Check that runner URLs cannot be interpreted as Git options
- CNF runner cards work with the mouse only
- Source files say GPL-2.0-only, `LICENSE` is GPL-3.0
- Upstream CI builds the launcher. Propose test coverage separately from the fork workflow.
