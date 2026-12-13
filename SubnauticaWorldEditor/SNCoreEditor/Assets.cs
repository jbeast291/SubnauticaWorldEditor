using System;
using System.Collections;
using System.IO;
using Nautilus.Handlers;
using UnityEngine;

namespace SNCoreEditor;

internal static class Assets {
    private const string BundleName = "coreassets";

    //TODO: why is this shit publicly accessible??
    internal static AssetBundle CoreBundle { get; private set; }

    internal static IEnumerator LoadAssetBundle(WaitScreenHandler.WaitScreenTask task) {
        if (CoreBundle != null) yield break;

        AssetBundleCreateRequest assetBundleRequest = AssetBundle.LoadFromFileAsync(
            Path.Combine(Path.GetDirectoryName(Plugin.Assembly.Location)!, "Assets", BundleName)
        );
        yield return assetBundleRequest;
        if(assetBundleRequest.assetBundle == null) {
            throw new Exception("Failed to load core asset bundle!");
        }
        CoreBundle = assetBundleRequest.assetBundle;
    }

    public static T LoadAsset<T>(string assetName) where T : UnityEngine.Object {
        T asset = CoreBundle.LoadAsset<T>(assetName);
        return asset != null 
            ? asset
            : throw new Exception($"Failed to load \"{assetName}\"!");
    }
}