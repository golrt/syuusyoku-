using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BGMPlayer : MonoBehaviour
{
    [Header("BGM Settings")]
    [Tooltip("再生したいBGMの音声ファイルをセット")]
    [SerializeField] private AudioClip bgmClip;

    [Tooltip("チェックを入れるとループ再生、外すと1回だけ再生")]
    [SerializeField] private bool isLoop = true;

    [Tooltip("シーン開始時に自動で再生するかどうか")]
    [SerializeField] private bool playOnStart = true;

    private AudioSource audioSource;

    private void Awake()
    {
        // AudioSourceコンポーネントの取得と初期設定
        audioSource = GetComponent<AudioSource>();

        // シーン再生時の不要な自動再生を防ぐ（スクリプト側で制御するため）
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        if (playOnStart)
        {
            PlayBGM();
        }
    }

    /// <summary>
    /// 設定内容に従ってBGMを再生します
    /// </summary>
    public void PlayBGM()
    {
        if (bgmClip == null)
        {
            Debug.LogWarning("[BGMPlayer] BGMClipが割り当てられていません。");
            return;
        }

        audioSource.clip = bgmClip;
        audioSource.loop = isLoop; // インスペクターの設定を反映
        audioSource.Play();
    }

    /// <summary>
    /// BGMを停止します
    /// </summary>
    public void StopBGM()
    {
        audioSource.Stop();
    }
}