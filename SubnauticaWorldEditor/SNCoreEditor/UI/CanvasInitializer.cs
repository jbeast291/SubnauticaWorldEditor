using GoatLib.PrefabInitialization;
using SNCoreEditor.UI.Theme;
using UnityEngine;


namespace SNCoreEditor.UI;

internal static class CanvasInitializer
{
    internal static IEnumerator InstantiateCanvas(WaitScreenHandler.WaitScreenTask task)
    {
        Plugin.Logger.LogInfo($"LOADING {Assets.CoreBundle == null}");
        AssetBundleRequest request = Assets.CoreBundle.LoadAssetAsync<GameObject>("SNEditorCanvas");
        yield return request;
        if (request.asset == null) throw new Exception("Failed to load editor canvas!");

        GameObject gameObject = UWE.Utils.InstantiateDeactivated(request.asset as GameObject);

        gameObject.StartBuilder()
            .Add("CursorManager")
            .Add("BackgroundRaycastCatcher", t=>t
                .Add("LeftHotBar")
            )
            .Add("HotBars")
            .Add("Windowing")
            .Add("AlwaysOnTop")
            .Add("TooltipManager", t=>t
                .Add("TooltipParent", t=>t
                    .Add("Tooltip", t=>t
                        .Add("TooltipText")
                    )
                )
            );

        yield return gameObject.StartPrefabScriptModification(m => m
            .AddScript<EditorCanvasManager>("EditorCanvasManager")
            .AddScript<ThemeManager>("ThemeManager")
        );
    }
}