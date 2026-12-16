using UnityEngine;
using UnityEngine.InputSystem;

// 一人称視点のプレイヤー
// W/S: 前後移動, A/D: 旋回, Tab: 自動歩行の切り替え
public class PortalPlayerMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] float MOVE_SPEED = 3.0f;
    [SerializeField] float TURN_SPEED = 90.0f;

    [Header("自動歩行(デモ用): 直進してポータルをくぐり、振り返って戻る")]
    [SerializeField] bool autoPilot = true;
    [SerializeField] float AUTO_WALK_TIME = 5.0f;
    [SerializeField] float AUTO_TURN_TIME = 2.0f;

    float autoTime = 0.0f;

    void Update()
    {
        var current = Keyboard.current;

        float forwardInput = 0.0f;
        float turnInput = 0.0f;

        if (current != null)
        {
            if (current.tabKey.wasPressedThisFrame) { autoPilot = !autoPilot; autoTime = 0.0f; }

            if (current.wKey.isPressed) forwardInput += 1.0f;
            if (current.sKey.isPressed) forwardInput -= 1.0f;
            if (current.aKey.isPressed) turnInput -= 1.0f;
            if (current.dKey.isPressed) turnInput += 1.0f;

            // キー操作があったら手動に切り替える
            if (forwardInput != 0.0f || turnInput != 0.0f) autoPilot = false;
        }

        if (autoPilot)
        {
            autoTime += Time.deltaTime;
            float t = Mathf.Repeat(autoTime, AUTO_WALK_TIME + AUTO_TURN_TIME);
            if (t < AUTO_WALK_TIME)
            {
                forwardInput = 1.0f;
            }
            else
            {
                // AUTO_TURN_TIME 秒でちょうど180度回る
                turnInput = 180.0f / (AUTO_TURN_TIME * TURN_SPEED);
            }
        }

        transform.Translate(Vector3.forward * forwardInput * MOVE_SPEED * Time.deltaTime);
        transform.Rotate(Vector3.up * turnInput * TURN_SPEED * Time.deltaTime);
    }
}
