**Manual checks for this build**

**Shared saves ([#782](https://github.com/isaac-btw/AmericasLauncher/issues/782))**

Shared saves is off until you turn it on. Close every game first. Your own saves are kept the whole time: while sharing is on, each runner's own folder waits beside it as `saves.before-sharing`.

*Turning it on*

- [ ] On **Save → Folders**, the **Shared saves** switch at the top should be off. Turn it on. A window should list your runners with their newest save, version and folder.
- [ ] Runners for a different game should be greyed out once you tick one. **Turn on** should stay disabled until two runners are ticked and one has **Start here**.
- [ ] Press **Cancel**. The switch should stay off and nothing should change.
- [ ] Turn it on again, tick two runners, choose **Start here** on one and press **Turn on**. The switch should be on and a **Shared save folder** row should appear.
- [ ] Start each of the two runners in turn. Both should show the saves of the runner you started from.

*While it is on*

- [ ] Save in one runner, close it, and press **View saves**. The slot you saved should say **Last saved by** that runner.
- [ ] On **Save → Backups**, there should be a **Shared save backups** card next to **Backup history**. **Back up**, **Lock**, **Unlock** and **Delete** on one card should not change the other.
- [ ] **Restore** on a shared backup should offer **Shared saves** and ask before replacing. Press **No** once (nothing changes), then **Yes** (both runners show the restored save).
- [ ] On **Save → Folders**, move the shared folder to another folder with the move button, start a runner, then use **Move back to the default folder**. The saves should be there each time.
- [ ] While a game is running, the switch and the move button should refuse with a message.

*A save folder in use*

- [ ] In File Explorer, open a folder two levels inside a runner's `saves` folder (for example `saves\user\profile`) and leave it open. Turn **Shared saves** on with that runner ticked. Instead of a Windows "access denied" error, a message should name the runner and its folder and tell you to close File Explorer tabs and apps. The switch should be off and nothing should stay on "Working...".
- [ ] Close the File Explorer window and turn the switch on again. It should work.
- [ ] With sharing on, turn the switch off several times in a row (on, off, on, off). It should never show "access denied", and each runner should get its own saves back every time.

*Turning it off*

- [ ] Turn the switch off. The question should name the runners and the folder. Press **No** once (still on), then **Yes**.
- [ ] Each runner should show its own old saves again. The **Shared save folder** row should stay.
- [ ] Turn the switch on again. The window should say **Resume** and tick the earlier runners, without **Start here**.

*Vodka-RDNA and Project-Kovak*

- [ ] On **Save → Backups**, **Vodka-RDNA** and **Project-Kovak** should each be listed with their own saves, not Vodka's. **Back up** and **Restore** should work for each.
- [ ] While Vodka-RDNA or Project-Kovak is running, the saves and backup shortcuts on its session page should open that runner's own folder.
- [ ] Both should appear in the **Shared saves** window and can be ticked together with Vodka.

*Nothing else changed*

- [ ] With sharing off: Darner, ReVIctory, a CNF runner, Vodka, Vodka-RDNA, Project-Kovak and MiniXS should start as before, and **Install**, **Re-Save**, **Back up** and **Restore** should work as before.
- [ ] A deleted backup should not come back at the next automatic check.
