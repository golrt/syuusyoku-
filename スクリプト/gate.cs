using UnityEngine;
using TMPro;

public class RandomGate : MonoBehaviour
{
    public enum Type { Add, Sub, Multi, Div }

    [Header("コンポーネント（インスペクターで割り当てて）")]
    public TextMeshPro textDisplay;
    public SpriteRenderer gateRenderer;

    [Header("色の設定")]
    public Color plusColor = Color.cyan;
    public Color minusColor = Color.red;

    private Type gateType;
    private int value;

    // ★変更：外部（Manager）から直接ゲートの性能を決定できるようにする
    public void InitializeGate(Type type, int targetValue)
    {
        gateType = type;
        value = targetValue;

        textDisplay.color = Color.white;

        // タイプに合わせてテキストと色を決定
        switch (gateType)
        {
            case Type.Add:
                textDisplay.text = "+" + value;
                gateRenderer.color = plusColor;
                break;

            case Type.Sub:
                textDisplay.text = "-" + value;
                gateRenderer.color = minusColor;
                break;

            case Type.Multi:
                textDisplay.text = "×" + value;
                gateRenderer.color = plusColor;
                break;

            case Type.Div:
                textDisplay.text = "÷" + value;
                gateRenderer.color = minusColor;
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.UpdateValue(gateType, value);
            }

            // ★変更：相方のゲートも一緒に消すために、親（Manager）に破壊を通知するか、
            // シンプルにこのレーンのゲートセットごと消す場合は Transform.parent を消す
            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject); // ペアの親ごと削除
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}