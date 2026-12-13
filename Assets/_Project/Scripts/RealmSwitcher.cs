using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// tab으로 계 전환, 1~3으로 특정 계로 전환
public class RealmSwitcher : MonoBehaviour
{
    public GameObject[] realms;           // 0 명계, 1 현계, 2 천계
    public int startRealm = 1;
    public int current;                   // 지금 켜진 계
    public Transform player;
    public CubeRotator rotator;
    public Camera view;
    public Color[] fogColors;             // 계마다 안개 색 (= 카메라 배경색)
    public Color[] ambientColors;         // 계마다 환경광 색

    void Start()
    {
        ResetRealm();
    }


    //setActive(true)인 오브젝트를 StaticBatchingUtility의 Combine()이라는 메서드를 사용해 드로우콜을 줄인다.
    //MazeBuilder가 방 배치 후 호출해야 함.
    public void CombineRooms()
    {
        for (int i = 0; i < 3; i++)
        {
            realms[i].SetActive(true);
            List<GameObject> parts = new List<GameObject>();
            foreach (MeshFilter mesh in realms[i].GetComponentsInChildren<MeshFilter>())
            {
                if (mesh.GetComponentInParent<KeyPickup>() == null) parts.Add(mesh.gameObject);
            }
            StaticBatchingUtility.Combine(parts.ToArray(), realms[i]);
            realms[i].SetActive(i == current);
        }
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb.digit1Key.wasPressedThisFrame) TrySwitch(0);
        if (kb.digit2Key.wasPressedThisFrame) TrySwitch(1);
        if (kb.digit3Key.wasPressedThisFrame) TrySwitch(2);
        if (kb.tabKey.wasPressedThisFrame) TrySwitch((current + 1) % 3);
    }

    void TrySwitch(int index)
    {
        if (rotator.rotating) return;
        if (index == current) return;

        realms[current].SetActive(false);
        realms[index].SetActive(true);

        // 플레이어가 다른 계로 전환했을 때 겹침 체크.
        // 바닥에 닿는 것은 겹침에서 제외하기 위해 캡슐 콜라이더를 사용.
        Physics.SyncTransforms();
        Vector3 top = player.position + Vector3.up * 0.5f;
        Vector3 bottom = player.position - Vector3.up * 0.5f;
        int mask = ~(1 << 2);
        if (Physics.CheckCapsule(top, bottom, 0.35f, mask, QueryTriggerInteraction.Ignore))
        {
            // 겹치면 계 전환 취소
            realms[index].SetActive(false);
            realms[current].SetActive(true);
            return;
        }

        current = index;
        ApplyMood();
    }

    public void ResetRealm()
    {
        for (int i = 0; i < 3; i++) realms[i].SetActive(i == startRealm);
        current = startRealm;
        ApplyMood();
    }

    void ApplyMood()
    {
        RenderSettings.fogColor = fogColors[current];
        RenderSettings.ambientLight = ambientColors[current];
        view.backgroundColor = fogColors[current];
    }
}
