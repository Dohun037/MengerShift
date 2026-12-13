using UnityEngine;

// 플레이어가 닿으면 열쇠 획득
public class KeyPickup : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World); // 눈에 띄게 회전
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameState.keys++;
        Destroy(gameObject);
    }
}
