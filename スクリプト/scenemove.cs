using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    /// <summary>
    /// 【基本】シーン名（文字列）でシーンを切り替えます（UIボタン用）
    /// </summary>
    public void ChangeSceneByName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("シーン名が空です。");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// 【基本】ビルドインデックス（数値）でシーンを切り替えます（UIボタン用）
    /// </summary>
    public void ChangeSceneByIndex(int sceneBuildIndex)
    {
        if (sceneBuildIndex < 0 || sceneBuildIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogWarning($"インデックス {sceneBuildIndex} はBuild Settingsに登録されていません。");
            return;
        }
        SceneManager.LoadScene(sceneBuildIndex);
    }

    /// <summary>
    /// 【リトライ】現在のシーンを最初からやり直します
    /// </summary>
    public void ReloadCurrentScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    /// <summary>
    /// 【おすすめ】非同期でシーンを読み込みます（ロード中のフリーズ防止）
    /// </summary>
    public void ChangeSceneAsync(string sceneName)
    {
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        // ロードが完了するまで待機（ここで演出を入れることも可能）
        while (!asyncLoad.isDone)
        {
            // asyncLoad.progress で進捗度（0.0〜1.0）を取得できます
            yield return null;
        }
    }
}