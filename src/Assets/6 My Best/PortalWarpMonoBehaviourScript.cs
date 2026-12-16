using UnityEngine;

// ポータルを通り抜けた瞬間に、画面全体を歪ませて光らせる
public class PortalWarpMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] Renderer warpRenderer = default!; // カメラの前に置いた全画面Quad
    [SerializeField] float DURATION = 0.8f;

    static readonly int WarpId = Shader.PropertyToID("_Warp");
    static readonly int FlashColorId = Shader.PropertyToID("_Flash_Color");

    Material material = default!;
    float remain = 0.0f; // 1 → 0

    void OnEnable()
    {
        PortalMonoBehaviourScript.Teleported += OnTeleported;
    }

    void OnDisable()
    {
        PortalMonoBehaviourScript.Teleported -= OnTeleported;
    }

    void Start()
    {
        material = warpRenderer.material;
        warpRenderer.enabled = false;
    }

    void OnTeleported(Color color)
    {
        remain = 1.0f;
        material.SetColor(FlashColorId, color);
        material.SetFloat(WarpId, 1.0f);
        warpRenderer.enabled = true;
    }

    void Update()
    {
        if (remain <= 0.0f) return;

        remain -= Time.deltaTime / DURATION;
        if (remain <= 0.0f)
        {
            remain = 0.0f;
            warpRenderer.enabled = false;
        }

        // 最初は強く、だんだんゆっくり収まる
        material.SetFloat(WarpId, remain * remain);
    }
}
