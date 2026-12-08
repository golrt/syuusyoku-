using UnityEngine;
// 新しいInput Systemを使用するための宣言
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;

    [Header("判定設定")]
    [SerializeField] private string groundTag = "Ground";
    public int currentPower = 5; // プレイヤーの現在の数値
    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;

    [Header("サウンド設定")]
    [SerializeField] private AudioSource audioSource; // 再生用のオーディオソース
    [SerializeField] private AudioClip jumpSFX;       // ジャンプ音
    [SerializeField] private AudioClip gateSFX;       // ゲート通過音
    [SerializeField] private AudioClip enemyDefeatSFX;// 敵撃破音
    [SerializeField] private AudioClip gameOverSFX;   // ゲームオーバー音
    [SerializeField] private AudioClip gameClearSFX;  // ゲームクリア音

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // もしインスペクターでAudioSourceがアタッチされていなければ、自動取得を試みる
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        // --- 新Input Systemによる入力取得 ---
        var keyboard = Keyboard.current;
        if (keyboard == null) return; // キーボードが接続されていない場合は処理しない

        // 左右入力 (A/Dキー)
        horizontalInput = 0f;
        if (keyboard.dKey.isPressed) horizontalInput = 1f;
        if (keyboard.aKey.isPressed) horizontalInput = -1f;

        // ジャンプ (Spaceキー / wasPressedThisFrame は GetButtonDown と同じ)
        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;

            // ★サウンド：ジャンプ音を再生
            PlaySound(jumpSFX);
        }

        FlipSprite();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    // --- 接地・衝突判定 (変更なし) ---
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(groundTag)) isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(groundTag)) isGrounded = false;
    }

    private void FlipSprite()
    {
        if (horizontalInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (horizontalInput < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    public void UpdateValue(RandomGate.Type type, int amount)
    {
        switch (type)
        {
            case RandomGate.Type.Add: currentPower += amount; break;
            case RandomGate.Type.Sub: currentPower -= amount; break;
            case RandomGate.Type.Multi: currentPower *= amount; break;
            case RandomGate.Type.Div: currentPower /= amount; break; // 整数同士の割り算
        }

        // ★サウンド：数値変動音を再生
        PlaySound(gateSFX);

        // UIを更新する処理などをここに書く
        Debug.Log("現在のパワー: " + currentPower);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ぶつかった相手が「Enemy」タグを持っていた場合
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 相手のEnemyスクリプトを取得
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();

            if (enemy != null)
            {
                // 自分の数値が敵以上なら勝利
                if (currentPower >= enemy.requiredPower)
                {
                    currentPower += enemy.rewardPower; // 数値を吸収
                    Destroy(collision.gameObject);     // 敵を消す
                    Debug.Log("敵を倒した！ 現在のパワー: " + currentPower);

                    // ★サウンド：敵撃破音を再生
                    PlaySound(enemyDefeatSFX);
                }
                // 自分の数値が足りなければ敗北
                else
                {
                    Debug.Log("パワー不足でやられた... ゲームオーバー");

                    // ★サウンド：ゲームオーバー音を再生
                    // 自身が非アクティブになる(SetActive(false))とAudioSourceの音が途切れてしまうため、
                    // カメラなどの位置で音を鳴らすか、非アクティブ化の直前に再生します。
                    if (audioSource != null && gameOverSFX != null)
                    {
                        // プレイヤーが消えても音が鳴り止まないように3D空間上に音を置いて消える
                        AudioSource.PlayClipAtPoint(gameOverSFX, transform.position);
                    }

                    // ここにゲームオーバー処理を書く（プレイヤーを消す、リザルト画面を出す等）
                    gameObject.SetActive(false);
                }
            }
        }

        else if (collision.gameObject.CompareTag("Goal"))
        {
            Goal goal = collision.gameObject.GetComponent<Goal>();

            if (goal != null)
            {
                // ゴールの要求数値を満たしているかチェック
                if (currentPower >= goal.requiredPower)
                {
                    // ★サウンド：ゲームクリア音を再生
                    PlaySound(gameClearSFX);

                    // ★ここを書き換え：ゴールのクリア処理を実行
                    goal.GameClear();
                }
                else
                {
                    Debug.Log("ゴールで数値不足... ゲームオーバー");

                    if (audioSource != null && gameOverSFX != null)
                    {
                        AudioSource.PlayClipAtPoint(gameOverSFX, transform.position);
                    }
                    SceneManager.LoadScene("Game Over");

                }
            }
        }
    }

    /// <summary>
    /// 効果音を安全に再生するヘルパーメソッド
    /// </summary>
    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            // PlayOneShotを使用することで、音が重なっても途切れずに綺麗に再生されます
            audioSource.PlayOneShot(clip);
        }
    }
}