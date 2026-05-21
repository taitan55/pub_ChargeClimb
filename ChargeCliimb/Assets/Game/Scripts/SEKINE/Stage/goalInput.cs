using UnityEngine;
using UnityEngine.InputSystem;

public class goalInput : MonoBehaviour
{
    [SerializeField] private endFadeOut end;
    public void OnSubmit(InputAction.CallbackContext context)
    {
        Debug.Log("UIŒˆ’èƒ{ƒ^ƒ“");
        if (!context.canceled) return;
        end.LoadTitle();
    }
}
