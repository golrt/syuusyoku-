using UnityEngine;
using TMPro; // TextMeshProを使うために必要
using UnityEngine.SceneManagement; // シーン遷移をする場合に必要

public class CountdownTimer : MonoBehaviour
{
    [Header("設定")]
    [SerializeField] private float totalTime = 60f; // 制限時間（秒）
    [SerializeField] private TextMeshProUGUI timerText; // 画面に表示するUIテキスト

    private float currentTime;
    private bool isTimeUp = false;

    void Start()
    {
        // 初期化
        currentTime = totalTime;
        UpdateTimerDisplay();
    }

    void Update()
    {
        // タイムアップ後は処理しない
        if (isTimeUp) return;

        // 毎フレームの経過時間を引いていく
        currentTime -= Time.deltaTime;

        // 0秒以下になったらタイマーを止めてタイムアップ処理
        if (currentTime <= 0)
        {
            currentTime = 0;
            isTimeUp = true;
            OnTimeUp();
        }

        // 表示の更新
        UpdateTimerDisplay();
    }

    // タイマーの表示を「分:秒」にフォーマットする
    void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);

        // 「01:23」のような形式でテキストを更新
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // 時間切れになった時の処理
    void OnTimeUp()
    {
        Debug.Log("タイムアップ！");

        // 【カスタマイズ例】
        // ゲームオーバーシーンへ遷移する場合（シーン名を"GameOver"とする）
         SceneManager.LoadScene("Game Over");
    }
}