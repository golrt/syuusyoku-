using UnityEngine;
using TMPro; // TextMeshProを使用するために必要

public class PowerDisplay : MonoBehaviour
{
    [Header("参照設定")]
    [SerializeField] private PlayerController playerController; // プレイヤーの参照
    [SerializeField] private TextMeshProUGUI powerText;       // UIテキストの参照

    [Header("表示設定")]
    [SerializeField] private string prefix = "Power: "; // 数値の前に出す文字（例: "Lv." や "パワー: "）

    void Start()
    {
        // もしインスペクターでプレイヤーが未設定なら自動探査
        if (playerController == null)
        {
            playerController = Object.FindAnyObjectByType<PlayerController>();
        }

        // テキストコンポーネントがアタッチされているかチェック
        if (powerText == null)
        {
            powerText = GetComponent<TextMeshProUGUI>();
        }

        // 初期表示の更新
        UpdateText();
    }

    void Update()
    {
        // 毎フレームプレイヤーの数値をチェックしてUIに反映
        if (playerController != null && powerText != null)
        {
            UpdateText();
        }
    }

    /// <summary>
    /// UIテキストの内容を更新する
    /// </summary>
    private void UpdateText()
    {
        powerText.text = prefix + playerController.currentPower.ToString();
    }
}