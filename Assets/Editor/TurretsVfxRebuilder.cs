using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TurretsVfxRebuilder
{
    private const string SoftTexPath = "Assets/Materials/VFX_SoftParticle.png";
    private const string AdditiveMatPath = "Assets/Materials/VFX_Particle_Additive.mat";

    [MenuItem("Tools/Turrets/Rebuild Built-In VFX Prefabs")]
    public static void RebuildAll()
    {
        Material vfxMat = EnsureParticleMaterial();

        RebuildExplosionDamageArea(vfxMat);
        RebuildFlameThrowerFire(vfxMat);
        RebuildGroundFireCircle(vfxMat);

        DeleteAssetIfExists("Assets/Prefabs/CFXR2 WW Explosion.prefab");
        DeleteAssetIfExists("Assets/JMO Assets");
        DeleteAssetIfExists("Assets/VFXPACK_FIRE_WALLCOEUR");
        DeleteAssetIfExists("Assets/TutorialInfo");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Validate Game.unity has no broken references
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Game.unity", OpenSceneMode.Single);
        int missingScripts = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            }
        }

        Debug.Log($"[TurretsVfxRebuilder] Done! Scene '{scene.name}' validated. Missing scripts: {missingScripts}");
        if (missingScripts > 0)
        {
            throw new System.Exception($"Scene still has {missingScripts} missing scripts!");
        }
    }

    private static Material EnsureParticleMaterial()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
        {
            AssetDatabase.CreateFolder("Assets", "Materials");
        }

        if (!File.Exists(SoftTexPath))
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - center) / center;
                    float dy = (y - center) / center;
                    float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                    float a = Mathf.Pow(1f - d, 2.2f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            File.WriteAllBytes(SoftTexPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(SoftTexPath, ImportAssetOptions.ForceUpdate);

            if (AssetImporter.GetAtPath(SoftTexPath) is TextureImporter importer)
            {
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }

        Texture2D softTex = AssetDatabase.LoadAssetAtPath<Texture2D>(SoftTexPath);
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(AdditiveMatPath);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
                            ?? Shader.Find("Particles/Standard Unlit")
                            ?? Shader.Find("Sprites/Default");
            mat = new Material(shader) { name = "VFX_Particle_Additive" };
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", softTex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", softTex);
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f); // Transparent
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 2f); // Additive
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            AssetDatabase.CreateAsset(mat, AdditiveMatPath);
        }
        return mat;
    }

    private static void RebuildExplosionDamageArea(Material mat)
    {
        const string prefabPath = "Assets/Prefabs/DamageArea/ExplosionDamageArea.prefab";
        using (var scope = new PrefabUtility.EditPrefabContentsScope(prefabPath))
        {
            GameObject root = scope.prefabContentsRoot;
            for (int i = root.transform.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(root.transform.GetChild(i).gameObject);
            }

            var vfxObj = new GameObject("ExplosionVFX");
            vfxObj.transform.SetParent(root.transform, false);
            var ps = vfxObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.6f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 6.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 1.3f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.2f), new Color(1f, 0.35f, 0.05f));
            main.maxParticles = 60;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 36) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.35f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.9f, 0.4f), 0f), new GradientColorKey(new Color(1f, 0.25f, 0.05f), 0.5f), new GradientColorKey(new Color(0.2f, 0.1f, 0.1f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = grad;

            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.4f, 1f, 1.6f));

            var renderer = vfxObj.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = mat;
        }
    }

    private static void RebuildFlameThrowerFire(Material mat)
    {
        const string prefabPath = "Assets/Prefabs/Fire.prefab";
        var root = new GameObject("Fire");
        var ps = root.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 1f;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(7f, 10f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.45f, 1.1f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.78f, 0.15f), new Color(1f, 0.35f, 0.05f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 120;

        var emission = ps.emission;
        emission.rateOverTime = 55f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 12f;
        shape.radius = 0.12f;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.92f, 0.45f), 0f), new GradientColorKey(new Color(1f, 0.32f, 0.04f), 0.65f), new GradientColorKey(new Color(0.35f, 0.08f, 0.02f), 1f) },
            new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0.75f, 0.6f), new GradientAlphaKey(0f, 1f) }
        );
        col.color = grad;

        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.4f, 1f, 1.5f));

        var renderer = root.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = mat;

        // Replace prefab contents while keeping the exact .meta GUID!
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
    }

    private static void RebuildGroundFireCircle(Material mat)
    {
        const string prefabPath = "Assets/Prefabs/VFX_GroundFire_Circle.prefab";
        var root = new GameObject("VFX_GroundFire_Circle");
        root.transform.localPosition = new Vector3(0f, 0.1f, 0f);
        var ps = root.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 1f;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.1f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 1.0f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.72f, 0.18f), new Color(1f, 0.3f, 0.04f));
        main.maxParticles = 100;

        var emission = ps.emission;
        emission.rateOverTime = 45f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 1.4f;
        shape.rotation = new Vector3(-90f, 0f, 0f);

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.85f, 0.25f), 0f), new GradientColorKey(new Color(1f, 0.28f, 0.04f), 0.65f), new GradientColorKey(new Color(0.25f, 0.05f, 0.02f), 1f) },
            new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.65f, 0.6f), new GradientAlphaKey(0f, 1f) }
        );
        col.color = grad;

        var renderer = root.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = mat;

        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
    }

    private static void DeleteAssetIfExists(string assetPath)
    {
        if (AssetDatabase.AssetPathExists(assetPath))
        {
            AssetDatabase.DeleteAsset(assetPath);
        }
    }
}
