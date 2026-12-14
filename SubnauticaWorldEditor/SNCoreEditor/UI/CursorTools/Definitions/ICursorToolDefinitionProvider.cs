namespace SNCoreEditor.UI.CursorTools.Definitions;


public interface ICursorToolDefinitionProvider {
    [UninitializedContext] CursorToolDefinition Definition();
}
