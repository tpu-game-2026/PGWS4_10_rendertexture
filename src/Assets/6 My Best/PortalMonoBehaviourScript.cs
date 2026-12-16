using UnityEngine;

// ポータル: 対になるポータルの向こう側の景色をレンダーテクスチャに描画し、
// プレイヤーが面を通り抜けたら対のポータルへ移動させる
[DefaultExecutionOrder(100)] // プレイヤーの移動より後に判定する
public class PortalMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] PortalMonoBehaviourScript linkedPortal = default!; // 対になるポータル
    [SerializeField] Camera portalCamera = default!;                    // このポータルに映す絵を撮るカメラ
    [SerializeField] Transform player = default!;
    [SerializeField] float radius = 1.6f;                               // 通り抜けられる半径

    [Header("このポータルがある世界の背景")]
    [SerializeField] bool useSkybox = true;
    [SerializeField] Color backgroundColor = Color.black;
    [SerializeField] Material skyboxMaterial = default!; // この世界の空(カメラごとに差し替える)

    [Header("このポータルから出てきた時の画面演出の色")]
    [SerializeField, ColorUsage(false, true)] Color warpColor = Color.white;

    // 通り抜けた時に呼ばれる(引数: 出口側のポータルの演出色)
    public static event System.Action<Color> Teleported;

    // 面の少し手前で移動させる。面に触れるまで近づくと、面が近クリップ面より手前に来て消え、裏側が一瞬見えてしまう
    const float CROSS_MARGIN = 0.1f;

    // ポータルの表(-Z側)と裏(+Z側)をつなぐための180度回転
    static readonly Matrix4x4 Flip = Matrix4x4.Rotate(Quaternion.Euler(0.0f, 180.0f, 0.0f));

    Camera mainCamera = default!;
    float previousSide;

    void Start()
    {
        mainCamera = Camera.main;
        previousSide = Side();

        // 映すのは対のポータル側の世界なので、背景も対のポータルに合わせる
        linkedPortal.ApplyBackground(portalCamera);
    }

    // プレイヤーがポータル面のどちら側にいるか(負: 表側, 正: 裏側)
    float Side()
    {
        return Vector3.Dot(transform.forward, player.position - transform.position);
    }

    void ApplyBackground(Camera camera)
    {
        camera.clearFlags = useSkybox ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
        camera.backgroundColor = backgroundColor;

        // カメラに Skybox コンポーネントを付けると、そのカメラだけ別の空を描ける
        if (skyboxMaterial != null)
        {
            if (!camera.TryGetComponent<Skybox>(out var skybox)) skybox = camera.gameObject.AddComponent<Skybox>();
            skybox.material = skyboxMaterial;
        }
    }

    void Update()
    {
        float side = Side();

        // 表から裏へ面をまたいだら対のポータルへ移動
        if (previousSide < -CROSS_MARGIN && -CROSS_MARGIN <= side)
        {
            Vector3 local = transform.InverseTransformPoint(player.position);
            if (new Vector2(local.x, local.y).magnitude < radius)
            {
                Matrix4x4 m = linkedPortal.transform.localToWorldMatrix * Flip * transform.worldToLocalMatrix * player.localToWorldMatrix;
                player.SetPositionAndRotation(m.GetColumn(3), m.rotation);

                linkedPortal.ApplyBackground(mainCamera);
                linkedPortal.previousSide = linkedPortal.Side();
                Teleported?.Invoke(linkedPortal.warpColor);
                side = Side();
            }
        }

        previousSide = side;
    }

    void LateUpdate()
    {
        // メインカメラとこのポータルの位置関係を、対のポータル側にそのまま写す
        Matrix4x4 m = linkedPortal.transform.localToWorldMatrix * Flip * transform.worldToLocalMatrix * mainCamera.transform.localToWorldMatrix;
        portalCamera.transform.SetPositionAndRotation(m.GetColumn(3), m.rotation);

        // 対のポータルより手前にある物が映り込まないよう、ポータル面を近クリップ面にする(斜めクリップ)
        Transform clipPlane = linkedPortal.transform;
        int dot = System.Math.Sign(Vector3.Dot(clipPlane.forward, clipPlane.position - portalCamera.transform.position));
        Vector3 cameraSpacePosition = portalCamera.worldToCameraMatrix.MultiplyPoint(clipPlane.position);
        Vector3 cameraSpaceNormal = portalCamera.worldToCameraMatrix.MultiplyVector(clipPlane.forward) * dot;
        float cameraSpaceDistance = -Vector3.Dot(cameraSpacePosition, cameraSpaceNormal);

        if (Mathf.Abs(cameraSpaceDistance) > 0.2f)
        {
            Vector4 plane = new Vector4(cameraSpaceNormal.x, cameraSpaceNormal.y, cameraSpaceNormal.z, cameraSpaceDistance);
            portalCamera.projectionMatrix = mainCamera.CalculateObliqueMatrix(plane);
        }
        else
        {
            portalCamera.projectionMatrix = mainCamera.projectionMatrix;
        }
    }
}
