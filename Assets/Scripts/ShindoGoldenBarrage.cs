using UnityEngine;

public class ShindoGoldenBarrage : MonoBehaviour
{
    [Header("弾（金色のパチンコ玉）のプレハブ")]
    public GameObject goldenBallPrefab;

    [Header("発射口の位置（空のGameObjectなどを指定）")]
    public Transform firePoint;

    [Header("機関銃パラメータ")]
    public float fireRate = 0.05f;      // 発射間隔（0.05秒＝秒間20発の猛スピード！）
    public float launchSpeed = 35f;     // 弾速
    public float spreadAngle = 4.5f;    // 弾のバラけ具合（角度）
    public float ballLifeTime = 4f;     // 重くならないよう自動消滅するまでの秒数

    [Header("発射制御")]
    public bool isFiring = false;       // チェックを入れると自動連射
    public KeyCode manualFireKey = KeyCode.Space; // 手動テスト用キー

    private float nextFireTime = 0f;

    void Update()
    {
        // 自動連射フラグがON、または指定キーを押している間ぶっ放す
        if (isFiring || Input.GetKey(manualFireKey))
        {
            if (Time.time >= nextFireTime)
            {
                FireSingleBall();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    public void FireSingleBall()
    {
        if (goldenBallPrefab == null || firePoint == null) return;

        // 少しだけランダムに角度を散らして機関銃っぽさを出す
        Quaternion randomSpread = Quaternion.Euler(
            Random.Range(-spreadAngle, spreadAngle),
            Random.Range(-spreadAngle, spreadAngle),
            0f
        );

        Quaternion spawnRotation = firePoint.rotation * randomSpread;
        GameObject ball = Instantiate(goldenBallPrefab, firePoint.position, spawnRotation);

        // Rigidbody がついていれば猛スピードで飛ばす
        if (ball.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = ball.transform.forward * launchSpeed;
        }

        // 一定時間後に自動削除（画面が玉だらけで重くなるのを防止）
        Destroy(ball, ballLifeTime);
    }

    // 外部のイベント（パチンコ組員登場など）から発射を切り替える用
    public void SetBarrageActive(bool active)
    {
        isFiring = active;
    }
}
