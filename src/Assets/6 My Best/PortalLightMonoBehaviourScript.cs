using UnityEngine;

// ポータルの光: 渦に合わせて明るさをゆらがせる
[RequireComponent(typeof(Light))]
public class PortalLightMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] float baseIntensity = 30.0f;
    [SerializeField, Range(0.0f, 1.0f)] float flicker = 0.5f;
    [SerializeField] float speed = 3.0f;

    Light targetLight = default!;
    float seed;

    void Start()
    {
        targetLight = GetComponent<Light>();
        seed = transform.position.z * 0.37f;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * speed, seed); // 0..1
        targetLight.intensity = baseIntensity * (1.0f - flicker + 2.0f * flicker * noise);
    }
}
