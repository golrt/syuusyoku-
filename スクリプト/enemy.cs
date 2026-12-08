using UnityEngine;

public class Enemy : MonoBehaviour
{
    // インスペクターで敵の強さを設定
    public int requiredPower = 10; // 倒すのに必要な数値
    public int rewardPower = 10;   // 倒した時にもらえる数値
}