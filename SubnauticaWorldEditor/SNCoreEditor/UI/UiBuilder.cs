using UnityEngine;
namespace SNCoreEditor.UI;


internal static class UiBuilder
{
    extension(GameObject gameObject)
    {
        internal PrefabHierarchyBuilder StartBuilder() 
            => new PrefabHierarchyBuilder(gameObject);
    }
}

public class PrefabHierarchyBuilder
{
    private Transform transform;

    internal PrefabHierarchyBuilder(GameObject gameObject)
    {
        transform = gameObject.transform;
    }
    
    public PrefabHierarchyBuilder Add(string name)
    {
        GameObject newGameObject = new GameObject();
        newGameObject.transform.SetParent(transform);
        return this;
    }

    public PrefabHierarchyBuilder Add(string name, Action<PrefabHierarchyBuilder> callback)
    {
        GameObject newGameObject = new GameObject();
        newGameObject.transform.SetParent(transform);
        callback.Invoke(new PrefabHierarchyBuilder(newGameObject));
        return this;
    }
}
