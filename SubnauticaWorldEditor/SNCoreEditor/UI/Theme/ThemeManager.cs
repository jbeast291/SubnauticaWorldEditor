using System;
using System.Collections.Generic;
using System.Linq;
using Nautilus.Handlers;
using SNCoreEditor.CoreWorkspaceStuff;
using UnityEngine;

namespace SNCoreEditor.UI.Theme;

public sealed class ThemeManager : MonoBehaviour {
    private static ThemeManager _instance;

    private static readonly HashSet<EditorTheme> Themes = new();
    private static EditorTheme _activeTheme;

    private static bool CoreThemesRegistered;

    private void Awake() {
        if (_instance != null) {
            DestroyImmediate(this);
            throw new Exception("Duplicate ThemeManager detected!");
        }
        _instance = this;
    }

    internal static void Initialize(WaitScreenHandler.WaitScreenTask task) {
        if(CoreThemesRegistered) return;
        CoreThemes.CreateCoreThemes();
        SetActiveTheme("SubnauticaTheme");
        CoreThemesRegistered = true;
    }

    public static void Register(ThemeBuilder builder) {
        Themes.Add(builder._editorTheme);
    }

    internal static void SetActiveTheme(string name, bool refresh = false)
    {
        EditorTheme theme = Themes.FirstOrDefault(t => t._name == name);
        if (theme == null)
        {
            throw new Exception("Invalid theme name attempted to active! Falling back to previous (if it exists)");
        }
        _activeTheme = theme;
        if (refresh) _instance?.RefreshThemeAssigners();
    }

    internal static EditorTheme.Layer GetRegionTheme(ThemeLayerID regionName)
        => _activeTheme._layers[regionName];

    internal void RefreshThemeAssigners()
    {
        ThemeAssigner[] assigners = GetComponentsInChildren<ThemeAssigner>(includeInactive: true);
        foreach (ThemeAssigner assigner in assigners)
        {
            assigner.AssignTheme(_activeTheme);
        }
    }

    internal static EditorTheme GetActiveTheme() => _activeTheme;
}