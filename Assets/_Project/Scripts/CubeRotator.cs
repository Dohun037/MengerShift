using UnityEngine;
using UnityEngine.InputSystem;

// shift를 누른 채 w, a, s, d로 큐브 전체(세 계 모두)를 90도 굴림.

public class CubeRotator : MonoBehaviour
{
    public PlayerController player;
    public float duration = 0.5f; // 한 번 도는 시간(초)
    public bool rotating;         // 도는 중

    Quaternion from;
    Quaternion to;
    float t;
    Quaternion playerRotation;

    void Update()
    {
        if (rotating)
        {
            t += Time.deltaTime / duration;
            transform.rotation = Quaternion.Slerp(from, to, t);
            player.transform.rotation = playerRotation; // 시점 유지를 위해 플레이어의 rotation은 고정
            if (t >= 1f) EndRotation();
            return;
        }

        Keyboard kb = Keyboard.current;
        if (!kb.shiftKey.isPressed) return; // 양쪽 shift

        // 내 오른쪽, 정면을 가까운 월드 축으로 맞춤.
        Vector3 right = Snap(player.transform.right);
        Vector3 forward = Snap(player.transform.forward);
        if (kb.wKey.wasPressedThisFrame) StartRotation(right, 90f);
        if (kb.sKey.wasPressedThisFrame) StartRotation(right, -90f);
        if (kb.aKey.wasPressedThisFrame) StartRotation(forward, 90f);
        if (kb.dKey.wasPressedThisFrame) StartRotation(forward, -90f);
    }

    void StartRotation(Vector3 axis, float angle)
    {
        rotating = true;
        t = 0f;
        from = transform.rotation;
        to = Quaternion.AngleAxis(angle, axis) * from;
        playerRotation = player.transform.rotation;

        player.SetFrozen(true);                // 입력, 충돌 끔
        player.transform.SetParent(transform); // 플레이어 위치가 회전하는 큐브에 따라가도록 부모 설정
    }

    void EndRotation()
    {
        rotating = false;
        transform.rotation = to;
        player.transform.SetParent(null);
        player.transform.rotation = playerRotation;
        Physics.SyncTransforms(); // 돌아간 충돌체 위치를 물리에 반영.
        player.SetFrozen(false);
    }

    // 수평 벡터를 가까운 월드 축으로 맞춘다. 그렇게 해야 회전 축이 정확히 x축이나 z축이 됨.
    Vector3 Snap(Vector3 v)
    {
        if (Mathf.Abs(v.x) > Mathf.Abs(v.z)) return new Vector3(Mathf.Sign(v.x), 0f, 0f);
        return new Vector3(0f, 0f, Mathf.Sign(v.z));
    }
}
