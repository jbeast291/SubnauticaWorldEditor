using System;
using System.Collections.Generic;
using UnityEngine;

namespace SNCoreEditor.UI.Theme;

public sealed class ThemeBuilder {
    internal EditorTheme _editorTheme { get; init; }
    private bool isValid = true;

    public static ThemeBuilder Build(string themeLanguageKey, Action<ThemeBuilder> build)
    {
        ThemeBuilder themeBuilder = new() {
            _editorTheme = new EditorTheme(themeLanguageKey)
        };
        build.Invoke(themeBuilder);
        themeBuilder.isValid = false;
        return themeBuilder;
    }

    private ThemeBuilder() { }

    public ThemeBuilder AddLayer(ThemeLayerID layerID, Action<LayerBuilder> build) {
        if (!isValid) throw new Exception("Theme Builder invalid at this point");
        LayerBuilder layerBuilder = new(_editorTheme, layerID);
        build.Invoke(layerBuilder);
        layerBuilder.Complete();
        return this;
    }

    public sealed class LayerBuilder {
        private readonly EditorTheme.Layer _themeLayer;
        private bool isValid = true;

        internal LayerBuilder(EditorTheme _editorTheme, ThemeLayerID layerID) {
            _themeLayer = _editorTheme.AddLayer(layerID);
        }

        public LayerBuilder Add<T>(T componentDefinition) where T : IComponentThemeDefinition {
            if (!isValid) throw new Exception("ThemeLayer Builder invalid at this point");
            _themeLayer._themeDefinitions.Add(componentDefinition.GetType(), componentDefinition);
            return this;
        }

        public void Complete() => isValid = false;
    }
}

internal sealed class EditorTheme(string name) {
    internal readonly string name = name;
    internal Dictionary<ThemeLayerID, Layer> layers = new();

    internal Layer AddLayer(ThemeLayerID layerID) {
        Layer layer = new(layerID);
        layers.Add(layerID, layer);
        return layer;
    }

    internal sealed class Layer(ThemeLayerID layerID) {
        internal ThemeLayerID _layerID = layerID;
        internal Dictionary<Type, IComponentThemeDefinition> _themeDefinitions = new();
    }
}

public enum ThemeLayerID {
    Root,
    Hotbar
}

public interface IComponentThemeDefinition { }

public sealed class BackgroundThemeDefinition : IComponentThemeDefinition {
    public Sprite backgroundSprite;
}

public sealed class ButtonThemeDefinition : IComponentThemeDefinition {
    public Sprite baseSprite { get; init; }
    public Sprite highlightedSprite { get; init; }
    public Sprite pressedSprite { get; init; }
    public Sprite selectedSprite { get; init; }
    public Sprite disabledSprite { get; init; }
}

public sealed class IconThemeDefinition : IComponentThemeDefinition
{
    public Color color { get; init; } = Color.white;
}

public sealed class TextThemeDefinition : IComponentThemeDefinition {
    public Color color { get; init; } = Color.white;
    public Color inputGlyphColor { get; init; } = new Color32(173, 248, 255, 255);
}

public sealed class ScrollbarThemeDefinition : IComponentThemeDefinition {
    public Sprite baseSprite { get; init; }
    public Sprite highlightedSprite { get; init; }
    public Sprite pressedSprite { get; init; }
    public Sprite selectedSprite { get; init; }
    public Sprite disabledSprite { get; init; }
}