using Il2CppSLZ.Marrow.SceneStreaming;
using Il2CppSLZ.Marrow.Warehouse;
using MelonLoader;
using System.Collections;
using UnityEngine;
using Il2CppSLZ.Marrow.Pool;
using Il2CppSLZ.Marrow;
using Il2CppSLZ.Marrow.Data;

namespace CustomCampaignTools.Utilities;

public static class FadeLoader
{
    private static bool _loadInProgress = false;

    public static void Load(Barcode level, Barcode loadScene)
    {
        Load(new LevelCrateReference(level), new LevelCrateReference(loadScene));
    }

    public static void Load(LevelCrateReference level, LevelCrateReference loadScene)
    {
        MelonCoroutines.Start(FadeCoroutine(level, loadScene));
    }

    public static IEnumerator FadeCoroutine(LevelCrateReference level, LevelCrateReference loadScene)
    {
        if(_loadInProgress) yield break;
        _loadInProgress = true;

        Spawnable fadeoutVfx = MarrowSettings.RuntimeInstance.DefaultFadeoutVfx.ToSpawnable();
        yield return new AwaitTask(AssetSpawner.RegisterAsync(fadeoutVfx.crateRef.Barcode));
        yield return new AwaitTask<Poolee>(AssetSpawner.SpawnAsync(fadeoutVfx, Vector3.zero, Quaternion.identity, new(Vector3.one), null, true, new()));

        yield return new WaitForSeconds(2);

        if(loadScene == null || !loadScene.TryGetCrate(out _))
            loadScene = MarrowSettings.RuntimeInstance.DefaultLoadingLevel;

        _loadInProgress = false;
        try
        {
            // This call errors when it tries to run .Forget but i've never ran into an issue with it
            // I think it has to do with my LevelLoadingPatches
            SceneStreamer.Load(level, loadScene);
        }
        catch { }
    }
}