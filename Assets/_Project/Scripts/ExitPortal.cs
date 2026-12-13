using UnityEngine;
using UnityEngine.SceneManagement;

// 열쇠 3개를 모으면 초록(열림), 그 전에는 빨강(잠김). 열린 출구에 들어가면 다음 씬.
public class ExitPortal : MonoBehaviour
{
    public Color lockedColor = new Color(0.8f, 0.1f, 0.1f);
    public Color openColor = new Color(0.1f, 0.9f, 0.3f);

    Renderer rend;

    void Start()
    {
        rend = GetComponentInChildren<Renderer>(); // 자식 Mesh의 렌더러
    }

    void Update()
    {
        rend.material.color = GameState.keys >= 3 ? openColor : lockedColor;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || GameState.keys < 3) return;

        // 다음 빌드 인덱스의 씬. 마지막이면 처음으로.
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings) next = 0;
        SceneManager.LoadScene(next);
    }
}
