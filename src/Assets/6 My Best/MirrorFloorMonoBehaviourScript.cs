using UnityEngine;
using UnityEngine.Rendering;

// 鏡面の床: 床を見ているカメラを床面で鏡写しにしたカメラで、反射像をレンダーテクスチャに描画する
[DefaultExecutionOrder(200)] // ポータル用カメラの位置が決まった後に計算する
public class MirrorFloorMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] Camera reflectionCamera = default!; // 反射像を撮るカメラ
    [SerializeField] Camera portalCamera = default!;     // この床をポータル越しに見るカメラ
    [SerializeField] float activeRange = 120.0f;         // メインカメラがこの距離内にいれば直接見ているとみなす

    Camera mainCamera = default!;

    void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
        GL.invertCulling = false;
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        // 床を見ているのは、メインカメラかポータル用カメラのどちらか
        bool direct = (mainCamera.transform.position - transform.position).magnitude < activeRange;
        Camera viewer = direct ? mainCamera : portalCamera;

        // 床の平面 n・x + d = 0
        Vector3 n = transform.up;
        float d = -Vector3.Dot(n, transform.position);
        Matrix4x4 reflection = ReflectionMatrix(n, d);

        // ビュー行列に鏡映を挟む。射影は同じなので、画面上の同じ位置に反射像が描かれる
        reflectionCamera.worldToCameraMatrix = viewer.worldToCameraMatrix * reflection;
        reflectionCamera.projectionMatrix = viewer.projectionMatrix;
        reflectionCamera.transform.position = reflection.MultiplyPoint(viewer.transform.position);
    }

    // 鏡映すると面の表裏が反転するので、反射カメラの描画中だけカリングを逆にする
    void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        if (camera == reflectionCamera) GL.invertCulling = true;
    }

    void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        if (camera == reflectionCamera) GL.invertCulling = false;
    }

    static Matrix4x4 ReflectionMatrix(Vector3 n, float d)
    {
        Matrix4x4 m = Matrix4x4.identity;
        m.m00 = 1.0f - 2.0f * n.x * n.x; m.m01 = -2.0f * n.x * n.y; m.m02 = -2.0f * n.x * n.z; m.m03 = -2.0f * d * n.x;
        m.m10 = -2.0f * n.y * n.x; m.m11 = 1.0f - 2.0f * n.y * n.y; m.m12 = -2.0f * n.y * n.z; m.m13 = -2.0f * d * n.y;
        m.m20 = -2.0f * n.z * n.x; m.m21 = -2.0f * n.z * n.y; m.m22 = 1.0f - 2.0f * n.z * n.z; m.m23 = -2.0f * d * n.z;
        return m;
    }
}
