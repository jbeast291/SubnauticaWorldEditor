using System;
using UnityEngine;

namespace SNCoreEditor.UI.Theme;


public abstract class ThemeAssigner : MonoBehaviour
{
    private RegionThemeMarker _regionThemeMarker;

    private void Start()
    {
        _regionThemeMarker = GetComponentInParent<RegionThemeMarker>();
        if (_regionThemeMarker == null) {
            throw new Exception($"Failed to determine the RegionTheme for {gameObject.name}");
        }
        AssignTheme(ThemeManager.GetActiveTheme());
    }

    internal void AssignTheme(EditorTheme editorTheme)
    {
        RegionThemeMarker currentRegion = _regionThemeMarker;
        while (currentRegion != null)
        {
            EditorTheme.Layer layer = ThemeManager.GetRegionTheme(currentRegion.themeLayerID);
            if (layer != null)
            {
                return;
            }
            currentRegion = currentRegion.transform.parent?.GetComponentInParent<RegionThemeMarker>();
        }
        throw new Exception($"No Region Theme Definition could be found for '{gameObject.name}' within '{editorTheme.name}' could not be found!");
    }
}


public abstract class TypedThemeAssigner<CDef> : ThemeAssigner
    where CDef : IComponentThemeDefinition
{

}

public class BackgroundThemeAssigner : TypedThemeAssigner<BackgroundThemeDefinition>
{

}

public class ButtonTextAssigner : TypedThemeAssigner<ButtonThemeDefinition>
{

}

public class IconTextAssigner : TypedThemeAssigner<IconThemeDefinition>
{

}

public class TextThemeAssigner : TypedThemeAssigner<TextThemeDefinition>
{

}

public class ScrollbarTextAssigner : TypedThemeAssigner<ScrollbarThemeDefinition>
{

}