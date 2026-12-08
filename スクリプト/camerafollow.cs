using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("追尾する対象")]
    public Transform target;

    [Header("追尾のスムーズさ（値が小さいほど遅れて付いてくる）")]
    [Range(0.1f, 10f)]
    public float smoothSpeed = 5f;

    [Header("カメラのオフセット（位置のズレ調整）")]
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    void LateUpdate()
    {
        if (target == null) return;

        // Y軸はカメラ自身の位置（transform.position.y）で固定する
        Vector3 targetPosition = new Vector3(target.position.x + offset.x, transform.position.y, offset.z);

        // カメラのZ軸は常に一定（通常は-10）に保つ
        targetPosition.z = offset.z;

        // SmoothDampやLerpを使って滑らかに移動させる
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

        // カメラの位置を更新
        transform.position = smoothedPosition;
    }
}