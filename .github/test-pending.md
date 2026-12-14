**Manual checks for this build**

**Shared saves: backups, restore and a movable folder ([#782](https://github.com/isaac-btw/AmericasLauncher/issues/782))**

This build still has no switch to turn shared saves on; that page is separate work. So the shared backup history, shared restore and the folder row cannot be reached yet. These checks make sure nothing else changed.

- [ ] On **Launch → MiniXS**, press **Play** twice quickly. The game should start once. After closing it, **Save → Backups** should show a new check a few seconds later ("game closed").
- [ ] Start Darner, ReVIctory, a CNF runner, Vodka and MiniXS as usual. Each should start as before, and a second game should still be refused while one is running.
- [ ] On **Save → Backups**, the sources, **Best save now** and **Backup history** should look as before. There should be no **Shared save backups** card and MiniXS should not be listed.
- [ ] **Back up**, **Lock**, **Unlock** and **Delete** on a backup should work as before. A deleted backup should not come back at the next automatic check.
- [ ] **Restore** should offer the same runners as before and restore into the one you pick.
- [ ] On **Save → Folders**, there should be no **Shared saves** row.
- [ ] On **Save**, **Install** and **Re-Save** should work as before, also when a runner's `saves` folder is a link you made yourself.
