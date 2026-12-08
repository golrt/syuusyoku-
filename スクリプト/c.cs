using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private float interval = 1.0f; // 色が変わる間隔（秒）
    private Renderer targetRenderer;
    private float timer;

    void Start()
    {
        // 自身のRendererコンポーネントを取得
        targetRenderer = GetComponent<Renderer>();
        timer = interval;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            // ランダムな色を設定
            targetRenderer.material.color = Random.ColorHSV();

            // タイマーをリセット
            timer = interval;
        }
    }
}