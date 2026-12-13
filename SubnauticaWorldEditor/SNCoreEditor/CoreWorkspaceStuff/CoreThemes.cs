using SNCoreEditor.UI.Theme;
using UnityEngine;

namespace SNCoreEditor.CoreWorkspaceStuff;

internal static class CoreThemes
{
    internal static void CreateCoreThemes()
    {
        //TODO: add some kind of IAssetSupplier or something so we can just give asset names?
        var builder = ThemeBuilder.Build("SubnauticaTheme", t => t
            .AddLayer(ThemeLayerID.Root, l => l
                .Add<ButtonThemeDefinition>(new() {
                    baseSprite = Assets.LoadAsset<Sprite>("Panel-Subnautica"),
                    disabledSprite = Assets.LoadAsset<Sprite>("Panel-Highlighted"),
                    highlightedSprite = Assets.LoadAsset<Sprite>("Panel-Pressed"),
                    pressedSprite = Assets.LoadAsset<Sprite>("Panel-Selected"),
                    selectedSprite = Assets.LoadAsset<Sprite>("Panel-Disabled"),
                })
                .Add<IconThemeDefinition>(new())
                .Add<ScrollbarThemeDefinition>(new() {
                    baseSprite = Assets.LoadAsset<Sprite>("Panel-Subnautica"),
                    disabledSprite = Assets.LoadAsset<Sprite>("Panel-Highlighted"),
                    highlightedSprite = Assets.LoadAsset<Sprite>("Panel-Pressed"),
                    pressedSprite = Assets.LoadAsset<Sprite>("Panel-Selected"),
                    selectedSprite = Assets.LoadAsset<Sprite>("Panel-Disabled"),
                })
                .Add<TextThemeDefinition>(new())
                .Add<BackgroundThemeDefinition>(new() {
                    backgroundSprite = Assets.LoadAsset<Sprite>("Panel-Subnautica"),
                })
            )
            .AddLayer(ThemeLayerID.Hotbar, l => l
                .Add<ButtonThemeDefinition>(new() {
                    baseSprite = Assets.LoadAsset<Sprite>("Panel-Subnautica"),
                    pressedSprite = Assets.LoadAsset<Sprite>("ToolSelected"),
                })
            )
        );
        ThemeManager.Register(builder);
    }
}