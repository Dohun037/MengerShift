using UnityEngine;

// 큐브 밖으로 떨어지면 시작 위치로 복귀. 큐브 회전과 계 초기화.
public class KillZone : MonoBehaviour
{
    public float killY = -30f;
    public CubeRotator rotator;
    public RealmSwitcher realms;

    PlayerController player;
    Vector3 startPosition;
    Quaternion startRotation;

    void Start()
    {
        player = GetComponent<PlayerController>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        if (transform.position.y > killY) return;
        if (rotator.rotating) return;

        rotator.transform.rotation = Quaternion.identity;
        realms.ResetRealm();

        // CharacterController가 켜져 있으면 위치 변경이 무시되므로 잠깐 끈다.
        player.SetFrozen(true);
        transform.position = startPosition;
        transform.rotation = startRotation;
        Physics.SyncTransforms();
        player.SetFrozen(false);
    }
}
