using UnityEngine;
using UnityEditor;

public class CreateSplashEffectPrefab : MonoBehaviour
{
    [MenuItem("Tools/Create Splash Effect Prefab")]
    public static void CreateSplashEffect()
    {
        GameObject splash = new GameObject("SplashEffect");
        var ps = splash.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.4f, 0.6f, 1f, 0.8f));
        main.startSpeed = 4.5f;
        main.startLifetime = 0.6f;
        main.startSize = 0.25f;
        main.loop = false;
        main.playOnAwake = true;
        main.duration = 1.0f;
        main.gravityModifier = 0.7f;

        var emission = ps.emission;
        emission.rateOverTime = 100f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 15f;
        shape.radius = 0.1f;
        shape.rotation = new Vector3(-90, 0, 0);

        // auto apply water-like material
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.material.color = new Color(0.5f, 0.7f, 1f, 0.6f);

        PrefabUtility.SaveAsPrefabAsset(splash, "Assets/Prefabs/SplashEffect.prefab");
        GameObject.DestroyImmediate(splash);
        Debug.Log("SplashEffect prefab created successfully at Assets/Effects/SplashEffect.prefab");
    }
}
