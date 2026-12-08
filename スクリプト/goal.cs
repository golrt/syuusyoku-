using UnityEngine;
using TMPro;

public class Goal : MonoBehaviour
{
    [Header("ランダム値の範囲設定")]
    [SerializeField] private int minPower = 50;
    [SerializeField] private int maxPower = 150;

    [Header("UI設定")]
    [SerializeField] private TextMeshProUGUI goalText;
    [SerializeField] private GameObject clearUI; // ★追加：クリア時に表示したいパネル等のUI

    public int requiredPower = 100;

    private void Start()
    {
        requiredPower = Random.Range(minPower, maxPower + 1);
        UpdateGoalText();

        // 最初はクリアUIを非表示にしておく
        if (clearUI != null)
        {
            clearUI.SetActive(false);
        }
    }

    private void UpdateGoalText()
    {
        if (goalText != null)
        {
            goalText.text = $"GOAL: {requiredPower}";
        }
        else
        {
            Debug.LogWarning("[Goal] goalText がインスペクターで設定されていません！");
        }
    }

    // ★追加：クリア時に呼び出されるメソッド
    public void GameClear()
    {
        Debug.Log("ゴール到達！ ステージクリア！");

        // 1. 指定されたクリアUIを表示する
        if (clearUI != null)
        {
            clearUI.SetActive(true);
        }

        // 2. ゲームの時間を止める（プレイヤーの移動やタイマーが停止します）
        Time.timeScale = 0f;
    }
}