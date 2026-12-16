using UnityEngine;
using UnityEngine.Rendering;

// 世界ごとの空気感: カメラがどちらの世界にいるかで、描画の直前に霧・太陽光・環境光を切り替える
// (ポータル越しに見える向こうの世界にも、向こうの設定がかかる)
public class WorldAtmosphereMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] float boundaryZ = 150.0f; // これより奥(Z+)は世界B
    [SerializeField] Light sun = default!;

    [Header("世界A")]
    [SerializeField] Color fogColorA = new Color(0.80f, 0.72f, 0.60f);
    [SerializeField] float fogDensityA = 0.012f;
    [SerializeField] float sunIntensityA = 1.5f;
    [SerializeField] float ambientIntensityA = 1.0f;
    [SerializeField] float reflectionIntensityA = 1.0f;

    [Header("世界B")]
    [SerializeField] Color fogColorB = new Color(0.02f, 0.0f, 0.06f);
    [SerializeField] float fogDensityB = 0.02f;
    [SerializeField] float sunIntensityB = 0.0f;
    [SerializeField] float ambientIntensityB = 0.15f;
    [SerializeField] float reflectionIntensityB = 0.2f;

    void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        Apply(false);
    }

    void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        Apply(camera.transform.position.z > boundaryZ);
    }

    void Apply(bool inWorldB)
    {
        RenderSettings.fogColor = inWorldB ? fogColorB : fogColorA;
        RenderSettings.fogDensity = inWorldB ? fogDensityB : fogDensityA;
        RenderSettings.ambientIntensity = inWorldB ? ambientIntensityB : ambientIntensityA;
        RenderSettings.reflectionIntensity = inWorldB ? reflectionIntensityB : reflectionIntensityA;
        if (sun != null) sun.intensity = inWorldB ? sunIntensityB : sunIntensityA;
    }
}
