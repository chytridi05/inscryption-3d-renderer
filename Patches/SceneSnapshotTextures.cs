using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiskCardGame.Patches;

internal sealed class SceneSnapshotTextures
{
    private readonly Dictionary<RenderTexture, RenderTexture> originals = new();
    private readonly HashSet<Camera> boundCameras = new();
    private readonly List<CardRenderCamera> renderCameras = new();

    internal void Bind(CardRenderCamera renderCamera)
    {
        RenderTexture originalMain = renderCamera.snapshotRenderTexture;
        RenderTexture originalEmission = renderCamera.snapshotEmissionRenderTexture;
        RenderTexture main = new(originalMain) { name = $"{renderCamera.name} (3DRenderer main snapshot)" };
        RenderTexture emission = new(originalEmission) { name = $"{renderCamera.name} (3DRenderer emission snapshot)" };
        originals.Add(main, originalMain);
        originals.Add(emission, originalEmission);

        foreach (Camera camera in renderCamera.GetComponentsInChildren<Camera>(includeInactive: true))
        {
            RenderTexture target = camera.targetTexture;
            if (target == originalMain)
            {
                camera.targetTexture = main;
            }
            else if (target == originalEmission)
            {
                camera.targetTexture = emission;
            }
            else
            {
                continue;
            }
            boundCameras.Add(camera);
        }

        renderCamera.snapshotRenderTexture = main;
        renderCamera.snapshotEmissionRenderTexture = emission;
        renderCameras.Add(renderCamera);
    }

    internal void Release(Scene scene, ManualLogSource logger)
    {
        int detached = 0;
        // A retained or inactive camera can still reference a snapshot from the departing scene.
        foreach (Camera camera in Resources.FindObjectsOfTypeAll<Camera>())
        {
            RenderTexture target = camera.targetTexture;
            if (target == null || !originals.TryGetValue(target, out RenderTexture original))
            {
                continue;
            }

            logger.LogDebug($"Detaching '{target.name}' from camera '{camera.name}' (ID {camera.GetInstanceID()}, scene '{camera.gameObject.scene.name}') while unloading '{scene.name}'.");
            camera.targetTexture = boundCameras.Contains(camera) ? AvailableOriginal(original) : null;
            detached++;
        }

        foreach (CardRenderCamera renderCamera in renderCameras)
        {
            if (renderCamera != null)
            {
                renderCamera.snapshotRenderTexture = RestoreReference(renderCamera.snapshotRenderTexture);
                renderCamera.snapshotEmissionRenderTexture = RestoreReference(renderCamera.snapshotEmissionRenderTexture);
            }
        }

        logger.LogDebug($"Releasing {originals.Count} snapshot textures for '{scene.name}' after detaching {detached} camera targets.");
        foreach (RenderTexture texture in originals.Keys)
        {
            if (texture != null)
            {
                texture.Release();
                UnityEngine.Object.Destroy(texture);
            }
        }
    }

    private RenderTexture RestoreReference(RenderTexture texture)
    {
        return texture != null && originals.TryGetValue(texture, out RenderTexture original) ? AvailableOriginal(original) : texture;
    }

    private RenderTexture AvailableOriginal(RenderTexture original)
    {
        return original != null && !originals.ContainsKey(original) ? original : null;
    }
}
