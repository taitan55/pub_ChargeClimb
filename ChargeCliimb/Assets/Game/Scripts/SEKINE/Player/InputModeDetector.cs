using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class InputModeDetector : MonoBehaviour
{
    public enum InputType { MouseKeyboard, Gamepad }
    public static InputType CurrentInputType { get; private set; } = InputType.MouseKeyboard;

    private void OnEnable()
    {
        // イベントに登録するのではなく、コールバック用の wrapper を使用
        InputSystem.onEvent += HandleInputEvent;
    }

    private void OnDisable()
    {
        InputSystem.onEvent -= HandleInputEvent;
    }

    private void HandleInputEvent(InputEventPtr eventPtr, InputDevice device)
    {
        if (device is Gamepad)
        {
            CurrentInputType = InputType.Gamepad;
        }
        else if (device is Mouse || device is Keyboard)
        {
            CurrentInputType = InputType.MouseKeyboard;
        }
    }
}
