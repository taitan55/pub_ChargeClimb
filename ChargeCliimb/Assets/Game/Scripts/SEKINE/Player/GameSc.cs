using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameSc : MonoBehaviour
{
    private bool blSlow = false;
    private bool isHoldingSlow = false;

    [SerializeField] private OptionToggle opToggle;
    [SerializeField] private float slowFactor = 0.2f;
    private float defaultTimeScale = 1f;

    void Update()
    {
        Slowmotion();
    }

    void Slowmotion()
    {
        if (isHoldingSlow)
        {
            if (opToggle.blPause) return;

            if (!blSlow)
            {
                Time.timeScale = slowFactor;
                Time.fixedDeltaTime = 0.02f * Time.timeScale;
                blSlow = true;
            }
        }
        else
        {
            if (blSlow)
            {
                if (opToggle.blPause) return;

                Time.timeScale = defaultTimeScale;
                Time.fixedDeltaTime = 0.02f;
                blSlow = false;
            }
        }
    }

    // ▼ Input System から呼ばれる（"Slow"アクションに対応）
    public void OnSlow(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            isHoldingSlow = true;
        }
        else if (context.phase == InputActionPhase.Canceled)
        {
            isHoldingSlow = false;
        }
    }

    public void RetryScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void TitleScene()
    {
        SceneManager.LoadScene("Title");
    }
}