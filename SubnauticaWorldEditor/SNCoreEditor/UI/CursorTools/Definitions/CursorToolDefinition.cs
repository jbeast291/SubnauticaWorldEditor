using System;
using System.Collections.Generic;
using UnityEngine;
namespace SNCoreEditor.UI.CursorTools.Definitions;


public sealed record CursorToolDefinition(
    string ID,
    Sprite Icon, 
    List<GameInput.Button> buttons,
    Func<ICursorTool> HotBarButtonFactory
);