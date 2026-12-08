using UnityEngine;
using UnityEngine.SceneManagement; // ゲームオーバー時にシーンを再読み込みする場合に必要

public class HazardController : MonoBehaviour
{
    // トリガーコライダーに何かが触れたときに実行される
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 触れたオブジェクトのタグが "Player" の場合
        if (collision.CompareTag("Player"))
        {
            GameOver();
        }
        // それ以外の場合
        else
        {
            // 触れたオブジェクトを消す
            Destroy(collision.gameObject);
        }
    }

    // ゲームオーバー時の処理
    private void GameOver()
    {
        Debug.Log("ゲームオーバー！");

        // 【例】現在のシーンを最初からやり直す場合
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // ※ UIで「Game Over」と表示したい場合は、ここにその処理を書きます。
    }
}