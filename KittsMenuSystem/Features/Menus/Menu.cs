using CommandSystem.Commands.Console;
using KittsMenuSystem.Features.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UserSettings.ServerSpecific;

namespace KittsMenuSystem.Features.Menus;

public abstract class Menu
{
    #region Inherited
    /// <summary>
    /// Gets or sets name of <see cref="Menu"/>.
    /// </summary>
    public abstract string Name { get; }

    /// <summary>
    /// Gets Hash of <see cref="Menu"/> based on <see cref="Name"/>. 
    /// Used to seperate menu settings.
    /// </summary>
    public int Hash => Mathf.Abs(Name.GetHashCode() % 100000);

    /// <summary>
    /// Gets or sets the id of <see cref="Menu"/> (Must be greater than 0).
    /// </summary>
    public abstract int Id { get; }

#nullable enable
    /// <summary>
    /// Parent <see cref="Menu"/>.
    /// </summary>
    public virtual Type? ParentMenu { get; set; } = null;
#nullable disable

    /// <summary>
    /// Should menu register automatically.
    /// </summary>
    public virtual bool AutoRegister { get; set; } = true;

    /// <summary>
    /// Gets in-built settings.
    /// </summary>
    public virtual List<BaseSetting> Settings(ReferenceHub hub) => [];

    /// <summary>
    /// <see cref="Menu"/> avaliable to <see cref="ReferenceHub"/>.
    /// </summary>
    /// <param name="hub">The target <see cref="ReferenceHub"/>.</param>
    /// <returns><see cref="ReferenceHub"/> can use menu.</returns>
    public virtual bool CheckAccess(ReferenceHub hub) => true;

    /// <summary>
    /// Executed when <see cref="ReferenceHub"/> opens the <see cref="Menu"/>.
    /// </summary>
    /// <param name="hub">Target <see cref="ReferenceHub"/>.</param>
    protected internal virtual void OnOpen(ReferenceHub hub) { }

    /// <summary>
    /// Executed when <see cref="ReferenceHub"/> closes the <see cref="Menu"/>.
    /// </summary>
    /// <param name="hub">Target <see cref="ReferenceHub"/>.</param>
    protected internal virtual void OnClose(ReferenceHub hub) { }

    /// <summary>
    /// Called when the <see cref="Menu"/> is registered.
    /// </summary>
    protected internal virtual void OnRegistered() { }
    #endregion

    #region Settings
    /// <summary>
    /// Additional settings to insert relative to existing settings,
    /// based on a target setting ID and insert mode.
    /// </summary>
    public List<AddedSetting> AddedSettings { get; set; } = [];

    /// <summary>
    /// Determines where an <see cref="AddedSetting"/> should be inserted
    /// relative to the target setting.
    /// </summary>
    public enum InsertMode
    {
        /// <summary>
        /// Inserts the setting after the target setting.
        /// </summary>
        After,

        /// <summary>
        /// Inserts the setting before the target setting.
        /// </summary>
        Before
    }

    /// <summary>
    /// Represents a setting that should be inserted into a menu
    /// relative to another setting identified by <see cref="TargetId"/>.
    /// </summary>
    public class AddedSetting(int? targetId, BaseSetting setting, InsertMode mode = InsertMode.After)
    {
        /// <summary>
        /// The ID of the target setting that this setting should be positioned relative to.
        /// </summary>
        public int? TargetId { get; set; } = targetId;

        /// <summary>
        /// The setting instance to insert into the menu.
        /// </summary>
        public BaseSetting Setting { get; set; } = setting;

        /// <summary>
        /// Determines whether the setting is inserted before or after the target setting.
        /// </summary>
        public InsertMode Mode { get; set; } = mode;
    }

    /// <summary>
    /// Original definitions for built settings.
    /// </summary>
    internal Dictionary<int, ServerSpecificSettingBase> DefinitionCache { get; } = [];

    /// <summary>
    /// Built settings per <see cref="ReferenceHub"/> for this <see cref="Menu"/>.
    /// </summary>
    internal Dictionary<ReferenceHub, List<BaseSetting>> BuiltSettings { get; } = [];

    /// <summary>
    /// Gets built settings for a given <see cref="ReferenceHub"/> in this <see cref="Menu"/>.
    /// </summary>
    /// <param name="hub">Target <see cref="ReferenceHub"/>.</param>
    /// <param name="callSettings">Should function call settings.</param>
    /// <param name="rebuildSettings">Should function rebuild settings.</param>
    /// <returns>List of built <see cref="BaseSetting"/>s.</returns>
    internal List<BaseSetting> GetSettings(ReferenceHub hub, bool callSettings = false, bool rebuildSettings = false)
    {
        BuiltSettings.TryGetValue(hub, out List<BaseSetting> settings);
        settings ??= BuildSettings(hub);

        if (!rebuildSettings && callSettings)
            Settings(hub);

        if (rebuildSettings)
            settings = RebuildSettings(hub);

        settings = [.. settings.Where(s => s.IsVisible.Invoke(hub) ?? true)];

        Log.Debug("Menu.GetSettings", $"Got {settings.Count} settings for {hub.nicknameSync.DisplayName} in {Name} ({Id})");

        return settings;
    }

    /// <summary>
    /// Builds the settings to display for a given <see cref="ReferenceHub"/>.
    /// </summary>
    /// <param name="hub">Target <see cref="ReferenceHub"/>.</param>
    /// <returns>List of <see cref="BaseSetting"/>s built.</returns>
    private List<BaseSetting> BuildSettings(ReferenceHub hub)
    {
        Log.Debug("Menu.BuildSettings", $"Building settings for {hub.nicknameSync.DisplayName}");

        List<BaseSetting> built = GenerateSettings(hub);

        BuiltSettings[hub] = built;

        foreach (BaseSetting s in built)
            DefinitionCache[s.Base.SettingId] = s.Base;

        Log.Debug("Menu.BuildSettings", $"Built {built.Count} settings for {hub.nicknameSync.DisplayName}");

        return built;
    }

    /// <summary>
    /// Rebuilds settings for a hub, keeping already-built settings and adding new ones.
    /// </summary>
    /// <param name="hub">Target <see cref="ReferenceHub"/>.</param>
    /// <returns>List of <see cref="BaseSetting"/>s rebuilt.</returns>
    private List<BaseSetting> RebuildSettings(ReferenceHub hub)
    {
        Log.Debug("Menu.RebuildSettings", $"Rebuilding settings for {hub.nicknameSync.DisplayName}");

        BuiltSettings.TryGetValue(hub, out List<BaseSetting> existing);
        existing ??= BuildSettings(hub);

        Dictionary<int, BaseSetting> existingMap = existing.ToDictionary(s => s.SettingId, s => s);

        List<BaseSetting> generated = GenerateSettings(hub);
        List<BaseSetting> rebuilt = new(generated.Count);

        foreach (BaseSetting gen in generated)
        {
            if (existingMap.TryGetValue(gen.SettingId, out BaseSetting old))
                rebuilt.Add(old);
            else
                rebuilt.Add(gen);
        }

        BuiltSettings[hub] = rebuilt;

        foreach (BaseSetting s in rebuilt)
            DefinitionCache[s.Base.SettingId] = s.Base;

        Log.Debug("Menu.RebuildSettings", $"Rebuilt {rebuilt.Count} settings for {hub.nicknameSync.DisplayName}");

        return rebuilt;
    }

    /// <summary>
    /// Generate the settings to display for a given <see cref="ReferenceHub"/> in this <see cref="Menu"/>.
    /// Includes _pinned content, return/submenu buttons, headers, and any hub-specific overrides.
    /// </summary>
    /// <param name="hub">Target <see cref="ReferenceHub"/>.</param>
    /// <returns>List of <see cref="BaseSetting"/>s generated.</returns>
    private List<BaseSetting> GenerateSettings(ReferenceHub hub)
    {
        List<BaseSetting> settings = [];

        settings.AddRange(MenuManager.PinnedTopSettings.Values.SelectMany(p => p));

        if (ParentMenu != null)
            settings.Add(new Button(
                string.Format(KittsMenuSystem.Config.Translation.ReturnTo.Label, MenuManager.GetMenu(ParentMenu)?.Name ?? "Unknown"),
                KittsMenuSystem.Config.Translation.ReturnTo.ButtonText,
                (h, _) => h.LoadMenu(ParentMenu.GetMenu())
            ));
        else if (ParentMenu == null &&
            GetType() != typeof(CentralMainMenu) &&
            GetType() != typeof(GlobalMenu) &&
            MenuManager.RegisteredMenus.Count(m => m.CheckAccess(hub) && m.ParentMenu == null) > 1)
        {
            settings.Add(new Button(
                string.Format(KittsMenuSystem.Config.Translation.ReturnTo.Label, "Main Menu"),
                KittsMenuSystem.Config.Translation.ReturnTo.ButtonText,
                (h, _) => h.LoadMenu(null)
            ));
        }

        List<Menu> subMenus = [.. MenuManager.RegisteredMenus.Where(m => m.CheckAccess(hub) && m.ParentMenu == GetType())];

        if (!subMenus.IsEmpty())
        {
            settings.Add(new GroupHeader(KittsMenuSystem.Config.Translation.SubMenuTitle.Label, hint: KittsMenuSystem.Config.Translation.SubMenuTitle.Hint));
            foreach (Menu subMenu in subMenus)
                settings.Add(new Button(
                    string.Format(KittsMenuSystem.Config.Translation.OpenMenu.Label, subMenu.Name),
                    KittsMenuSystem.Config.Translation.OpenMenu.ButtonText,
                    (h, _) => h.LoadMenu(subMenu)
                ));
        }

        settings.Add(new GroupHeader(Name));
        settings.AddRange(Settings(hub));

        Dictionary<int, int> indexMap = settings
            .Select((s, i) => (s.SettingId, i))
            .ToDictionary(x => x.SettingId, x => x.i);

        foreach (AddedSetting setting in AddedSettings)
        {
            if (setting.TargetId == null)
            {
                settings.Add(setting.Setting);
                continue;
            }

            if (indexMap.TryGetValue(setting.TargetId ?? 0, out int index))
                settings.Insert(setting.Mode == InsertMode.After ? index + 1 : index, setting.Setting);
            else
                settings.Add(setting.Setting);
        }

        settings.AddRange(MenuManager.PinnedBottomSettings.Values.SelectMany(p => p));

        Dictionary<int, BaseSetting> seen = [];
        List<BaseSetting> final = [];

        foreach (BaseSetting setting in settings)
        {
            if (GetType() != typeof(GlobalMenu))
                setting.SettingId += Hash;

            int originalId = setting.SettingId;

            while (seen.ContainsKey(setting.SettingId))
                setting.SettingId++;

            if (originalId != setting.SettingId)
                Log.Debug("Menu.GenerateSettings", $"Adjusted ID in '{Name}' -> {setting.GetType().Name} '{setting.Label}' {originalId} -> {setting.SettingId}");

            seen[setting.SettingId] = setting;
            final.Add(setting);
        }

        return final;
    }
    #endregion

    #region Reloading
    /// <summary>
    /// Reload this <see cref="Menu"/> for <see cref="ReferenceHub"/>.
    /// </summary>
    /// <param name="hub">The target <see cref="ReferenceHub"/>.</param>
    /// <param name="versionOverride">Version of the menu.</param>
    public void ReloadFor(ReferenceHub hub, int? versionOverride = null) => hub.LoadMenu(this, versionOverride);

    /// <summary>
    /// Reload this <see cref="Menu"/> for all <see cref="ReferenceHub"/>s.
    /// </summary>
    /// <param name="versionOverride">Version of the menu.</param>
    public void ReloadForAll(int? versionOverride = null)
    {
        foreach (ReferenceHub hub in MenuManager.SyncedMenus.Where(x => x.Value == this).Select(x => x.Key).ToList())
            ReloadFor(hub, versionOverride);
    }
    #endregion
}
