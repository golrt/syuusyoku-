using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public int requiredPower = 10; // 倒すのに必要な数値
    public int rewardPower = 10;   // 倒した時にもらえる数値
    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private string wallTag = "Ground"; // 壁も床と同じタグでOK

    [Header("崖チェック（任意）")]
    [SerializeField] private Transform edgeCheck;
    [SerializeField] private float checkRadius = 0.1f;

    private Rigidbody2D rb;
    private int moveDirection = 1; // 1: 右, -1: 左

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // 一定速度で移動
        rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);
    }

    // 壁に当たったら反転
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(wallTag))
        {
            Flip();
        }
    }

    private void Flip()
    {
        // 進行方向を逆にし、見た目を反転
        moveDirection *= -1;
        transform.localScale = new Vector3(moveDirection, 1, 1);
    }
}