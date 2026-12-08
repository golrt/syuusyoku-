using UnityEngine;

public class GatePairManager : MonoBehaviour
{
    [Header("左右のゲートオブジェクト")]
    public RandomGate leftGate;
    public RandomGate rightGate;

    void Start()
    {
        // プレイヤーの現在値を取得（PlayerControllerに現在の数値を返すプロパティがあると仮定）
        // 例: player.CurrentCount など。ここでは仮に「10」として処理するロジックを組みます
        PlayerController player = Object.FindAnyObjectByType<PlayerController>();
        int playerCurrentValue = 10; // デフォルト値
        if (player != null)
        {

            // playerCurrentValue = player.currentCount; 
        }

        SetupAllGates(playerCurrentValue);
    }

    void SetupAllGates(int playerValue)
    {
        // 1. 赤(Sub, Div)が出る確率を高める（例：赤の出る確率を60%にする）
        // ランダム値を0〜99で生成し、60未満なら赤、それ以外なら青（Add, Multi）とする
        RandomGate.Type leftType = GetWeightedRandomType(60);
        RandomGate.Type rightType = GetWeightedRandomType(60);

        // 2. 【詰み防止チェック①】両方ともマイナス効果になってしまった場合
        // 調整はそのまま維持しますが、確率が高くなった分、ここが重要になります
        if (IsMinusEffect(leftType) && IsMinusEffect(rightType))
        {
            // 両方赤の場合は、片方を強制的に青にする（あえて残すことで難易度を保つ）
            if (Random.value > 0.5f) leftType = GetRandomPlusEffect();
            else rightType = GetRandomPlusEffect();
        }

        // ... 以下、GenerateValidValue呼び出し以降は変更なし
        int leftValue = GenerateValidValue(leftType, playerValue);
        int rightValue = GenerateValidValue(rightType, playerValue);

        if (leftGate != null) leftGate.InitializeGate(leftType, leftValue);
        if (rightGate != null) rightGate.InitializeGate(rightType, rightValue);
    }

    // 重み付けでタイプを決定するヘルパー関数
    RandomGate.Type GetWeightedRandomType(int redProbability)
    {
        // redProbability (0~100) が高いほど赤が出やすくなる
        if (Random.Range(0, 100) < redProbability)
        {
            // 赤（SubかDiv）をランダムで返す
            return Random.value > 0.5f ? RandomGate.Type.Sub : RandomGate.Type.Div;
        }
        else
        {
            // 青（AddかMulti）をランダムで返す
            return GetRandomPlusEffect();
        }
    }

    // マイナス効果（引き算・割り算）かどうかの判定
    bool IsMinusEffect(RandomGate.Type type)
    {
        return type == RandomGate.Type.Sub || type == RandomGate.Type.Div;
    }

    // ランダムにプラス効果を返す
    RandomGate.Type GetRandomPlusEffect()
    {
        return Random.value > 0.5f ? RandomGate.Type.Add : RandomGate.Type.Multi;
    }

    // 【詰み防止チェック②】プレイヤーが即死しない安全な数値を生成する
    int GenerateValidValue(RandomGate.Type type, int playerValue)
    {
        int generatedValue = 0;

        switch (type)
        {
            case RandomGate.Type.Add:
                generatedValue = Random.Range(1, 51);
                break;

            case RandomGate.Type.Multi:
                generatedValue = Random.Range(2, 5);
                break;

            case RandomGate.Type.Sub:
                // プレイヤーの値を引いたときに0以下にならないよう制限（最低でも1は残るようにする）
                // 例: プレイヤーが5なら、引き算の最大値は4にする
                int maxSub = Mathf.Max(1, playerValue - 1);
                int limitSub = Mathf.Min(21, maxSub); // 元々の仕様の最大20（21未満）に合わせる
                generatedValue = Random.Range(1, limitSub + 1);
                break;

            case RandomGate.Type.Div:
                // 割り算も同様。プレイヤーの値が小さすぎるときに÷2すると0になるのを防ぐ
                // 2Dアクションの仕様に合わせて、最低1未満（死亡）にならない範囲にする
                generatedValue = Random.Range(2, 4);
                if (playerValue / generatedValue < 1)
                {
                    // もし割って0になるなら、安全に引き算（AddやSub）に変えるか、値を調整
                    // ここではシンプルに割り切るか、最低値を保証
                    generatedValue = 2;
                }
                break;
        }

        return generatedValue;
    }
}