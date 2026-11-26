using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MeochonMovementWithBrake : MonoBehaviour
{
    [Header("移動パラメータ")]
    public float acceleration = 15f;     // 加速度（Aキー）
    public float maxSpeed = 10f;         // 最高速度
    public float brakePower = 20f;       // ブレーキの強さ（Rキー）
    public float turnSpeed = 120f;       // 左右の旋回速度（← / → または Q / E）

    [Header("操作・サバイバル設定")]
    public bool allowTurning = true;     // 向きを変えられるか
    public bool isBatteryDead = false;   // バッテリー（リモコン）切断フラグ

    private Rigidbody rb;

    /// <summary>現在の移動スピード（UIや演出・AI判定などに利用可能）</summary>
    public float CurrentSpeed => rb != null ? rb.linearVelocity.magnitude : 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isBatteryDead || !allowTurning) return;

        // 矢印キー（左右）または Q/E で向きを変える（進行方向＝transform.forward が変わる）
        float turnInput = 0f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.Q)) turnInput -= 1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.E)) turnInput += 1f;

        if (Mathf.Abs(turnInput) > 0.01f)
        {
            transform.Rotate(0f, turnInput * turnSpeed * Time.deltaTime, 0f, Space.World);
        }
    }

    void FixedUpdate()
    {
        if (isBatteryDead) return;

        // 【Rキー：ブレーキ（急減速）】
        if (Input.GetKey(KeyCode.R))
        {
            rb.linearVelocity = Vector3.Lerp(
                rb.linearVelocity,
                Vector3.zero,
                Time.fixedDeltaTime * (brakePower * 0.2f)
            );
        }
        // 【Aキー：加速】
        else if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(transform.forward * acceleration, ForceMode.Acceleration);

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
        // 【無入力：緩やかな自然減速】
        else
        {
            rb.linearVelocity = Vector3.Lerp(
                rb.linearVelocity,
                Vector3.zero,
                Time.fixedDeltaTime * 3f
            );
        }
    }

    /// <summary>外部からバッテリー切れを引き起こす</summary>
    public void TriggerBatteryFailure()
    {
        isBatteryDead = true;
        rb.linearVelocity = Vector3.zero;
    }

    /// <summary>バッテリーを復帰させる（イベント再開時など）</summary>
    public void RestoreBattery()
    {
        isBatteryDead = false;
    }
}