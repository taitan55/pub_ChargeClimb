//using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class smartPhonInput : MonoBehaviour
{
#if false
    [SerializeField] PlayerManager managar;
    public InputActionReference jumpActionRef;

    public void OnJumpPressed()
    {
        jumpActionRef.action?.Trigger();  // ƒRƒŒ‚¾‚¯
    }
#endif
    [SerializeField] PlayerManager manager;

    PlayerAction controls;
    Vector2 moveInput;
    [SerializeField] float speed;


    private void Awake()
    {
        controls = new PlayerAction();
    }
}
