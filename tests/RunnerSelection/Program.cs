// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static void Reject(Action action)
{
    try { action(); }
    catch (ArgumentException) { return; }
    throw new InvalidOperationException("Accepted an invalid card.");
}

static RunnerProfile Profile(string id) => new() { Id = id };

static void CheckCards()
{
    foreach (var runner in Enum.GetValues<CnfRunner>())
    {
        var card = RunnerCard.ForCnf(runner);
        Check(RunnerRegistry.CnfFromId(card.RunnerId.ToUpperInvariant()) == runner, "CNF key did not round-trip.");
        Check(card.Cnf == runner && card.Profile == null && !card.IsLmb, runner.ToString());
        Check(card.EmbeddedLogKey == card.RunnerId, "A CNF runner has a separate console ID.");
    }
    Check(RunnerRegistry.CnfFromId("vodka") == null, "A profile was parsed as a CNF runner.");
    var lmb = new RunnerRegistry([]).LmbCard;
    Check(lmb.Title == BuiltInRunners.Lmb.Title, "The short card label replaced the full LMB title.");
    Check(lmb.IsLmb && lmb.RunnerId == "lmb", "Unexpected LMB key.");
}

static void CheckStoredIds()
{
    foreach (var id in new[]
    {
        "vodka", "vodka-rdna", "victory-bogdy", "kovak", "darner", "revictory", "foxhound", "minixs",
        "sandbar", "custom", "custom2", "custom3", "lmb", "cnf-community", "cnf-amd", "cnf-original", "cnf-gimzzy"
    })
    {
        var runner = BuiltInRunners.Find(id.ToUpperInvariant());
        Check(runner?.Id == id && !string.IsNullOrWhiteSpace(runner.Title), $"Missing catalog entry for {id}.");
        Check(RunnerIdMigration.FromStorage(id.ToUpperInvariant()) == id, $"Failed to normalize {id}.");
        Check(RunnerIdMigration.FromShortcut(id) == id, $"Shortcut changed {id}.");
    }

    foreach (var customId in new[] { "My-Runner", "AMD", "Community", "custom42", "cnf:future" })
        Check(RunnerIdMigration.FromStorage(customId) == customId, $"Changed user ID {customId}.");
}

static void CheckCustomSlots()
{
    Check(RunnerIds.CustomSlots.SequenceEqual(["custom", "custom2", "custom3"]), "The settings slots changed.");
    foreach (var id in RunnerIds.CustomSlots)
        Check(Profile(id.ToUpperInvariant()).IsCustom, "Slot lookup depends on case.");

    var profiles = new[] { Profile("custom42"), Profile("CustomTest"), Profile("custom1") };
    var registry = new RunnerRegistry(profiles);
    var visible = registry.OtherRunnerCards([]).ToList();
    Check(visible.Take(profiles.Length).Select(card => card.Profile).SequenceEqual(profiles),
        "Other Runners lost the order of hand-added profiles.");
    foreach (var profile in profiles)
    {
        Check(!profile.IsCustom, "A hand-added profile became a slot: " + profile.Id);
        Check(!profile.Definition.Offers(InstallationKind.GitHubRelease), "A hand-added profile inherited slot actions.");
    }
}

static void CheckRunnerNames()
{
    var user = Profile("My-Runner");
    var vodka = Profile("VoDkA");
    var registry = new RunnerRegistry([user, vodka]);
    Check(vodka.DisplayName == BuiltInRunners.Vodka.Title && vodka.Definition.Id == "vodka", "Built-in ID lookup depends on case.");
    Check(registry.FindCard("VODKA")?.Profile == vodka, "The registry lost a mixed-case built-in profile.");
    Check(user.Id == "My-Runner" && user.DisplayName == "My-Runner" && user.Definition.Id == "my-runner",
        "An unknown profile needs its original ID as a fallback name.");
    Check(registry.FindCard("MY-RUNNER")?.RunnerId == "My-Runner", "A custom ID changed spelling.");
    Check(registry.DisplayName("LMB") == BuiltInRunners.Lmb.Title, "A runner without a profile lost its catalog title.");
    Check(registry.DisplayName("Removed-Runner") == "Removed-Runner", "Unknown IDs must retain their spelling.");
    Check(BuiltInRunners.Find(user.Id) == null, "A custom runner leaked into the built-in catalog.");
    Check(Profile("custom").DisplayName == BuiltInRunners.Custom.Title && Profile("custom3").DisplayName == BuiltInRunners.Custom3.Title,
        "Missing custom slot names.");
    Check(registry.FindProfile("revictory")?.DisplayName == BuiltInRunners.ReVictory.Title, "A dedicated runner needs a name without JSON.");
    foreach (var cnf in Enum.GetValues<CnfRunner>())
    {
        var runner = BuiltInRunners.Find(RunnerRegistry.CnfId(cnf));
        Check(runner?.Title == RunnerRegistry.CnfDisplayName(cnf), "CNF title mismatch for " + cnf);
        Check(registry.CnfCard(cnf).Title == runner!.Title, "The CNF link and its panel disagree.");
    }

    Reject(() => new RunnerDefinition(" ", RunnerPage.OtherRunners, [InstallationKind.GitSource],
        new(CanCloseOnStart: true, CanCloseOnExit: true)));
}

static void CheckRegistry()
{
    var darner = Profile("darner");
    var custom = Profile("custom2");
    var userProfile = Profile("hand-edited");
    var registry = new RunnerRegistry([darner, custom, userProfile]);
    Check(registry.FindProfile("DARNER") == darner && registry.FindProfile("unknown") == null, "Incorrect ID lookup.");
    foreach (var profile in registry.DedicatedProfiles)
        Check(profile.Definition.Offers(InstallationKind.DedicatedRelease) && registry.FindProfile(profile.Definition.Id) == profile, "Two instances of " + profile.Id);

    var customCard = registry.FindCard(custom.Id)!;
    var changed = new List<string?>();
    customCard.PropertyChanged += (_, e) => changed.Add(e.PropertyName);
    custom.HealthState = RunnerHealthState.UpdateAvailable;
    custom.SetCustomName("Edited name");
    Check(changed.Contains(nameof(RunnerCard.HealthState)) && changed.Contains(nameof(RunnerCard.Title)),
        "Profile status or title changes were not forwarded to the list.");
    Check(registry.DisplayName("CUSTOM2") == "Edited name", "The catalog title hid a renamed custom slot.");
    Check(customCard.Title == custom.DisplayName, "The card cached the default title after renaming a slot.");
    Check(registry.FindProfile("CUSTOM2")?.DisplayName == custom.DisplayName, "The registry copied a mutable custom profile.");
    custom.SetCustomName(null);
    Check(customCard.Title == BuiltInRunners.Custom2.Title, "Removing a slot left its previous name on the card.");
    Check(custom.Definition.InstallationMethods.SequenceEqual([InstallationKind.GitSource, InstallationKind.GitHubRelease]),
        "A custom runner needs both source and release actions.");
    Check(userProfile.Definition.InstallationMethods.SequenceEqual([InstallationKind.GitSource]),
        "An unknown runners.json profile lost its Git workflow.");
    Check(!RunnerRegistry.IsProfileId("CNF:original") && !RunnerRegistry.IsProfileId("LMB"),
        "Reserved cards can be shadowed by a profile.");
    var registryWithReservedIds = new RunnerRegistry([Profile("lmb"), Profile("cnf:amd"), Profile("cnf-amd"), Profile("amd")]);
    Check(registryWithReservedIds.ConfiguredProfiles.Count == 1 &&
        registryWithReservedIds.FindCard("amd")?.Profile?.Id == "amd" &&
        registryWithReservedIds.FindCard("cnf-amd")?.Cnf == CnfRunner.Amd, "Home tags and saved profile IDs collided.");
    Check(registry.LmbCard.Definition.DefaultInstallationMethod == InstallationKind.LmbPackage, "LMB lost its own installer.");
    var secondRegistry = new RunnerRegistry([]);
    Check(secondRegistry.FindProfile(RunnerIds.MiniXs) != registry.FindProfile(RunnerIds.MiniXs), "Mutable page profiles leaked between windows.");

    Check(registry.FindCard("lmb") == registry.LmbCard && registry.FindCard("custom2")?.Profile == custom,
        "Quick Play lost a runner without a built-in profile.");
    Check(registry.FindCard("removed") == null, "Unknown Quick Play ID silently chose a different card.");
    foreach (var (runner, id, legacy) in new[]
    {
        (CnfRunner.Original, "cnf-original", "original-cnf"),
        (CnfRunner.Community, "cnf-community", "larpcity"),
        (CnfRunner.Amd, "cnf-amd", "larp-amd"),
        (CnfRunner.Gimzzy, "cnf-gimzzy", "gimzzy")
    })
    {
        var panel = registry.FindCard(id);
        Check(panel?.Cnf == runner && panel.RunnerId == id && panel.EmbeddedLogKey == id, "Wrong panel or log for " + id);
        Check(RunnerRegistry.CnfId(runner) == id, "Changed stored ID for " + runner);
        foreach (var alias in new[] { id, id.Replace('-', ':'), legacy, legacy.ToUpperInvariant() })
            Check(RunnerIdMigration.FromShortcut(alias) == id, "Lost shortcut " + alias);
    }
    Check(RunnerIdMigration.FromShortcut("community") == "cnf-community", "Lost Community shortcut.");
    Check(RunnerIdMigration.FromShortcut("cnf:lmb") == "lmb", "Lost legacy LMB ID.");
    Check(RunnerIdMigration.FromShortcut("amd") == "amd" && RunnerIdMigration.FromStorage("community") == "community",
        "A short name was interpreted as a CNF ID outside its original context.");

    var legacyProfile = Profile("nvidia");
    _ = legacyProfile.Definition;
    legacyProfile.Id = "darner";
    Check(legacyProfile.Definition.Offers(InstallationKind.DedicatedRelease) && legacyProfile.Definition.Id == RunnerIds.Darner && legacyProfile.DisplayName == BuiltInRunners.Darner.Title, "ID migration retained a stale definition.");
    var options = new LauncherOptions(CanCloseOnStart: true, CanCloseOnExit: true);
    Reject(() => new RunnerDefinition(RunnerIds.Vodka, RunnerPage.LaunchGame, [], options));
    Reject(() => new RunnerDefinition(RunnerIds.Vodka, RunnerPage.LaunchGame,
        [InstallationKind.GitSource, InstallationKind.GitSource], options));
}

static void CheckSetupOrder()
{
    // An edited runners.json can put MiniXS before Vodka and still contain
    // old CNF and Kovak rows. Neither picker should add a second MiniXS or CNF.
    string[] ids = ["minixs", "custom2", "cnf-original", "hand-edited", "kovak", "foxhound", "vodka", "darner"];
    var registry = new RunnerRegistry(ids.Select(Profile));
    IEnumerable<string> Configured(IEnumerable<RunnerCard> cards) =>
        cards.Where(card => card.Profile != null && ids.Contains(card.RunnerId)).Select(card => card.RunnerId);

    var quick = registry.QuickPlayCards.ToArray();
    var steam = registry.SteamCards(["CUSTOM2"]).ToArray();
    foreach (var cards in new[] { quick, steam })
    {
        foreach (var runner in Enum.GetValues<CnfRunner>())
            Check(cards.Single(card => card.RunnerId == RunnerRegistry.CnfId(runner)) == registry.CnfCard(runner),
                $"Setup lost or copied the {runner} panel.");
        Check(cards.Count(card => card == registry.LmbCard) == 1, "Setup lost or duplicated LMB.");
        Check(cards.All(card => card.RunnerId != "kovak"), "Setup exposed a retired runner.");
    }
    Check(Configured(quick).SequenceEqual(["minixs", "hand-edited", "vodka", "darner"]),
        "Quick Play changed profile order or exposed a runner without setup.");
    Check(Configured(steam).SequenceEqual(["minixs", "custom2", "hand-edited", "foxhound", "vodka", "darner"]),
        "Steam lost, duplicated or reordered configured profiles.");
}

static void CheckRunnerLists()
{
    var registry = new RunnerRegistry(new[]
    {
        "custom", "custom2", "custom3", "darner", "sandbar", "victory-bogdy", "vodka", "vodka-rdna", "kovak", "hand-edited"
    }.Select(Profile));

    // These are the choices offered by the original Desktop shortcut dialogs.
    // They must survive moving a card or changing the way a runner is installed.
    void CheckOptions(string id, bool canCloseOnStart, bool canCloseOnExit)
    {
        var card = registry.FindCard(id) ?? throw new Exception($"Missing card for {id}.");
        var expected = new LauncherOptions(canCloseOnStart, canCloseOnExit);
        Check(card.Definition.LauncherOptions == expected, $"Unexpected launcher options for {id}.");
    }

    foreach (var id in new[] { "vodka", "vodka-rdna", "victory-bogdy", "lmb", "sandbar", "kovak", "hand-edited", "custom", "custom2", "custom3" })
        CheckOptions(id, canCloseOnStart: true, canCloseOnExit: true);
    foreach (var id in new[] { "cnf-original", "cnf-community", "cnf-amd", "cnf-gimzzy" })
        CheckOptions(id, canCloseOnStart: false, canCloseOnExit: true);
    foreach (var id in new[] { "darner", "foxhound", "revictory", "minixs" })
        CheckOptions(id, canCloseOnStart: false, canCloseOnExit: false);

    // A stale or duplicated ID in the added slots must not enqueue another check.
    var other = registry.OtherRunnerCards(["custom3", "custom", "CUSTOM3", "vodka", "missing"]);
    Check(other.Where(card => card.IsCustom).Select(card => card.RunnerId).SequenceEqual(["custom3", "custom"]),
        "Other Runners changed the order of the added slots or listed a slot twice.");
    Check(registry.OtherRunnerCards([]).All(card => !card.IsCustom), "Removed slots stayed in the list.");
    Check(registry.FindCard("kovak")?.Profile != null, "A legacy shortcut lost its detail panel.");

    var minimal = new RunnerRegistry([]);
    Check(minimal.FindCard("vodka") == null && minimal.FindCard("darner") == null,
        "An absent profile gained a card.");
    Check(minimal.FindCard("minixs")?.Profile != null && minimal.FindCard("lmb")?.IsLmb == true,
        "A standalone runner required a configured profile.");

    // Issue 1204: opening Launch Game selects the top row, which is the first favourite.
    var cards = registry.LaunchGameCards.ToArray();
    var first = cards[1];
    var last = cards[^1];
    Check(registry.DefaultLaunchGameCard == cards[0], "Launch Game skipped its first card.");
    last.IsFavorite = true;
    first.IsFavorite = true;
    Check(registry.DefaultLaunchGameCard == first && registry.LaunchGameCardsInDisplayOrder
        .SequenceEqual(new[] { first, last }.Concat(cards.Where(card => card != first && card != last))),
        "Starring cards changed the order within a group or lost a card.");
    first.IsFavorite = false;
    Check(registry.DefaultLaunchGameCard == last, "Removing a star kept the old favourite selected.");
    last.IsFavorite = false;
    Check(registry.DefaultLaunchGameCard == cards[0] && registry.LaunchGameCardsInDisplayOrder.SequenceEqual(cards),
        "Removing every star did not restore the original list.");
}

static void CheckSharedCardState()
{
    var registry = new RunnerRegistry([new RunnerProfile { Id = "vodka", IsNew = true }]);
    var vodka = registry.FindCard("vodka")!;
    var changes = new List<string?>();
    vodka.PropertyChanged += (_, change) => changes.Add(change.PropertyName);
    Check(vodka.IsNew && vodka.NewTagKey == "runner:vodka", "Missing New badge for a flagged profile.");
    vodka.MarkSeen();
    vodka.MarkSeen();
    Check(!vodka.IsNew && changes.Count(name => name == nameof(RunnerCard.IsNew)) == 1,
        "Opening a card should clear its New badge once.");

    var gimzzy = registry.CnfCard(CnfRunner.Gimzzy);
    gimzzy.PropertyChanged += (_, change) => changes.Add(change.PropertyName);
    gimzzy.IsFavorite = true;
    gimzzy.SetPanelStatus(installed: true, hasUpdate: true);
    Check(changes.Contains(nameof(RunnerCard.IsFavorite)) && changes.Contains(nameof(RunnerCard.HealthState)),
        "Missing panel status or favourite notification.");
    var restored = registry.LaunchGameCards.Concat(registry.OtherRunnerCards([])).Single(card => card.Cnf == CnfRunner.Gimzzy);
    Check(restored == gimzzy && restored.IsFavorite && restored.HealthState == RunnerHealthState.UpdateAvailable,
        "Rebuilding the list reset the card.");
    Check(!vodka.IsFavorite, "Another runner inherited Gimzzy's favourite.");
    registry.LmbCard.SetPanelStatus(installed: false, hasUpdate: true);
    Check(registry.LmbCard.HealthState == RunnerHealthState.NotInstalled, "An absent installation showed an update.");
    var nextWindow = new RunnerRegistry([]).CnfCard(CnfRunner.Gimzzy);
    Check(!nextWindow.IsFavorite && nextWindow.HealthState == RunnerHealthState.NotInstalled,
        "A new window inherited card state before loading its own settings.");
}

static void CheckInstallMethods()
{
    var vodka = Profile("vodka");
    var vodkaRdna = Profile("vodka-rdna");
    var bogdy = Profile("victory-bogdy");
    Check(vodka.Definition.DefaultInstallationMethod == InstallationKind.GitHubRelease && !vodka.UsesSourceChannels,
        "Vodka still uses a source channel.");
    Check(vodkaRdna.UsesSourceChannels && vodkaRdna.Definition.DefaultInstallationMethod.RequiresBuild(), "RDNA lost its build step.");
    Check(bogdy.Definition.DefaultInstallationMethod == InstallationKind.BogdyPackage, "Bogdy bypassed its package installer.");
    Check(vodka.Supports(RunnerCapability.ProPreset) && !vodkaRdna.Supports(RunnerCapability.ProPreset),
        "The three-way console switch must be specific to Vodka.");
    Check(!vodka.Supports(RunnerCapability.ShaderReplacement) && vodkaRdna.Supports(RunnerCapability.ShaderReplacement),
        "Wrong shader replacement action.");
    Check(bogdy.Supports(RunnerCapability.ConsolePicker) && !bogdy.Supports(RunnerCapability.ConsoleArgument),
        "Bogdy's picture mode must not enable --console in shortcuts.");
    Check(vodkaRdna.Supports(RunnerCapability.ConsoleArgument) && vodkaRdna.Supports(RunnerCapability.FirstInstallPresets),
        "RDNA lost its shortcut console or its first-install presets.");
    var kovak = Profile("kovak");
    Check(kovak.Supports(RunnerCapability.VodkaBuildTools) && !kovak.Supports(RunnerCapability.FirstInstallPresets),
        "Sharing build tools must not open another runner's first-install dialog.");
    Check(kovak.Definition.EnvironmentPrefix == "KOVAK_" && vodkaRdna.Definition.EnvironmentPrefix == "LARP_",
        "Incorrect launch option prefix.");
    foreach (var method in Enum.GetValues<InstallationKind>())
        Check(method.RequiresBuild() == (method is InstallationKind.GitSource or InstallationKind.ChannelSource),
            "Wrong Build availability for " + method);
}

static void CheckConsoleSelection()
{
    var state = new RunnerSelectionState();
    var registry = new RunnerRegistry([]);
    void Open(RunnerCard card)
    {
        if (card.Page == RunnerPage.LaunchGame) state.ShowLaunchGameCard(card);
        else
        {
            state.SelectOtherRunner(card);
            state.ShowOtherRunners();
        }
    }

    var fox = registry.FindCard("foxhound")!;
    Open(fox);
    Check(state.Current == fox && fox.EmbeddedLogKey == null, "An external console changed the selected profile.");
    Open(registry.FindCard("revictory")!);
    Check(state.Current?.EmbeddedLogKey == "revictory", "The next profile did not recover its embedded console.");
    Open(registry.LmbCard);
    Check(state.Current?.EmbeddedLogKey == "lmb", "LMB has a console without a profile.");
    Open(registry.CnfCard(CnfRunner.Amd));
    Check(state.Current?.EmbeddedLogKey == "cnf-amd", "CNF lost its version-specific console.");
}

static void CheckNavigation()
{
    var registry = new RunnerRegistry([Profile("first"), Profile("custom"), Profile("vodka"), Profile("vodka-rdna")]);
    var first = registry.FindCard("first")!;
    var custom = registry.FindCard("custom")!;
    var profile = registry.LaunchGameCards.First(card => card.Profile != null);
    var previous = registry.LaunchGameCards.First(card => card != profile);
    var state = new RunnerSelectionState();
    var seen = new List<RunnerCard?>();
    state.CurrentChanged += () => seen.Add(state.Current);

    state.RestoreOtherRunner([custom, first], "FIRST");
    Check(state.Current == null && state.OtherRunnersCard == first, "Startup activated a hidden card.");
    state.ShowOtherRunners();
    state.ShowOtherRunners();   // Re-entering the same page must not notify observers twice.
    state.RestoreOtherRunner([first, custom], first.RunnerId);
    state.SelectOtherRunner(custom);

    state.ShowLaunchGameCard(previous);
    state.ShowLaunchGameCard(profile);
    Check(state.OtherRunnersCard == custom, "Launch Game replaced the Other Runners selection.");
    state.RestoreOtherRunner([first], custom.RunnerId);
    Check(state.Current == profile, "Rebuilding Other Runners replaced the visible card.");
    state.ShowOtherRunners();
    Check(state.Current == first, "Removed custom runner was restored.");
    state.LeaveRunnerPages();
    state.LeaveRunnerPages();
    Check(!state.TryResumeLaunchGame(false), "A regular profile overrode the default Launch Game card.");
    Check(seen.SequenceEqual([first, custom, previous, profile, first, null]), "Unexpected navigation transitions.");
}

static void CheckCnfNavigation()
{
    var registry = new RunnerRegistry([]);
    var panels = registry.Cards.Where(card => card.Cnf != null).ToArray();
    foreach (var panel in panels)
    {
        var state = new RunnerSelectionState();
        var onLaunch = panel.Page == RunnerPage.LaunchGame;
        if (onLaunch) state.ShowLaunchGameCard(panel);
        else
        {
            state.ShowLaunchGameCard(registry.LaunchGameCards.FirstOrDefault(card => card.Cnf != null) ?? registry.LaunchGameCards.First());
            var previous = state.LastCnf;
            state.RestoreOtherRunner([panel], panel.RunnerId);
            Check(state.LastCnf == previous, "A hidden favourite changed the active CNF folder.");
            state.ShowOtherRunners();
        }

        Check(state.LastCnf == panel.Cnf && state.Current == panel, $"Failed to activate {panel.RunnerId}.");
        foreach (var candidate in panels.Append(registry.LmbCard))
            Check(state.CanRestoreCard(candidate, cnfHoldsPage: true) == (candidate == panel),
                $"Wrong restoration of {candidate.RunnerId} during a {panel.RunnerId} prompt.");
        state.LeaveRunnerPages();
        Check(state.TryResumeLaunchGame(true) == onLaunch, $"Wrong resume page for {panel.RunnerId}.");
        if (!onLaunch) state.ShowOtherRunners();
        Check(state.Current == panel && state.Current.EmbeddedLogKey == panel.RunnerId,
            $"Returning from Home lost the {panel.RunnerId} panel or console.");
        var other = new RunnerSelectionState();
        Check(other.Current == null && other.LastCnf == CnfRunner.Original, "State leaked between windows.");
    }
}

static void CheckResume()
{
    var state = new RunnerSelectionState();
    var registry = new RunnerRegistry([Profile("fallback")]);
    state.ShowLaunchGameCard(registry.LaunchGameCards.First());
    var previous = state.LastCnf;
    state.ShowOtherRunners();
    Check(state.Current == null, "Empty Other Runners list showed a card from Launch Game.");
    state.RestoreOtherRunner([registry.FindCard("fallback")!], "vodka");
    Check(state.Current?.RunnerId == "fallback", "Legacy Vodka ID prevented Other Runners from loading.");
    var lmb = registry.LmbCard;
    if (lmb.Page == RunnerPage.LaunchGame)
    {
        state.ShowLaunchGameCard(lmb);
        state.ShowOtherRunners();
        Check(state.TryResumeLaunchGame(false) && state.Current == lmb, "Lost the LMB panel.");
    }
    else
    {
        state.SelectOtherRunner(lmb);
        state.LeaveRunnerPages();
        state.ShowOtherRunners();
        Check(state.Current == lmb, "Lost the LMB panel.");
    }
    Check(state.LastCnf == previous, "LMB changed the previous CNF version.");
}

static void CheckInvalidSelection()
{
    var state = new RunnerSelectionState();
    var launch = new RunnerRegistry([]).LaunchGameCards.First();
    state.ShowLaunchGameCard(launch);
    foreach (var id in new[] { "", " ", ReservedRunnerIds.AddCustomItem, "cnf:community", "cnf-community", "lmb" })
        Reject(() => RunnerCard.ForProfile(Profile(id)));
    Reject(() => state.SelectOtherRunner(launch));
    Reject(() => state.ShowLaunchGameCard(RunnerCard.ForProfile(Profile("user"))));
    Reject(() => RunnerCard.ForProfile(Profile("cnf-original")));
    Reject(() => RunnerCard.ForCnf((CnfRunner)999));
    Check(state.Current == launch && state.OtherRunnersCard == null, "Rejected card changed the selection.");
}

CheckCards();
CheckStoredIds();
CheckCustomSlots();
CheckRunnerNames();
CheckRegistry();
CheckSetupOrder();
CheckRunnerLists();
CheckSharedCardState();
CheckInstallMethods();
CheckConsoleSelection();
CheckNavigation();
CheckCnfNavigation();
CheckResume();
CheckInvalidSelection();
Console.WriteLine("Runner selection checks passed.");
