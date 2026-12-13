using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Màn hình bắt đầu: SPACE/ENTER vào game, ESC thoát.</summary>
public class MenuController : MonoBehaviour
{
    public string gameScene = "Restaurant";
    public Text prompt;

    float t;

    void Update()
    {
        // nhấp nháy dòng "nhấn phím"
        t += Time.unscaledDeltaTime;
        if (prompt != null)
        {
            var c = prompt.color;
            c.a = 0.45f + 0.55f * Mathf.PingPong(t * 0.9f, 1f);
            prompt.color = c;
        }

        if (StartPressed())
        {
            GameManager.SkipTitle = true;
            SceneManager.LoadScene(gameScene);
        }

        if (QuitPressed())
        {
#if !UNITY_EDITOR
            Application.Quit();
#endif
        }
    }

    static bool StartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        return kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
#endif
    }

    static bool QuitPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        return kb != null && kb.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
