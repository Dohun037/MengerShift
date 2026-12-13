using UnityEngine;
using TMPro;

// 열쇠 개수와 화면 표시
public class GameState : MonoBehaviour
{
    public static int keys; // 모은 열쇠 수
    public TMP_Text keyText;

    int shown = -1; // 화면에 나와 있는 열쇠 수

    void Awake()
    {
        keys = 0; // static 값은 씬이 바뀌어도 남으므로 초기화.
    }

    void Update()
    {
        if (keys == shown) return; // 열쇠 수가 바뀔 때만 글자 갱신.
        shown = keys;
        keyText.text = "열쇠 " + keys + "/3";
    }
}
