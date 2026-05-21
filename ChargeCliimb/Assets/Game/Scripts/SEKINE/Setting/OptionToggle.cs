using UnityEngine;
using UnityEngine.InputSystem;

public class OptionToggle : MonoBehaviour
{
    public GameObject optionPanel;
    public bool blPause=false;

    [SerializeField] private GameObject luleObj;
    [SerializeField] private SEHub SEHub;

    [SerializeField] private CharactorChange chaChange;

    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private UIPadNavigator padNav;

    [SerializeField] private GameObject mobileUI;
    private void Start()
    {
        blPause = false;
        optionPanel.SetActive(false);
        Time.timeScale = 1f;


        chaChange.CamCl();

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        
    }
    public void OnTogglePause(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        Option();  // すでにトグル処理は Option() にまとまっているので、これだけでOK
    }

    public void Option()
    {
        //optionPanel.SetActive(!optionPanel.activeSelf);
        //Time.timeScale = optionPanel.activeSelf ? 0f : 1f;  // ゲームを止める/再開
        //Cursor.lockState = optionPanel.activeSelf ? CursorLockMode.None : CursorLockMode.Locked;
        //Cursor.visible = optionPanel.activeSelf;
        if (!blPause) {
            blPause = true;


            playerInput.SwitchCurrentActionMap("UI"); // ← ここでUI操作に切り替え

            mobileUI.SetActive(false);
            //if (Application.isMobilePlatform)//スマホだと非表示
            //{
            //    mobileUI.SetActive(false);
            //}

            chaChange.CamOp();
            optionPanel.SetActive(true);
            Time.timeScale = 0f;
            if (InputModeDetector.CurrentInputType == InputModeDetector.InputType.MouseKeyboard)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                padNav.SetImg();
            }

        }
        else
        {
            if (luleObj.activeSelf) { luleObj.SetActive(false); }//アクティブなら非アクティブにする


            playerInput.SwitchCurrentActionMap("Player"); // ← 元に戻す！

            mobileUI.SetActive(true);
            //if (Application.isMobilePlatform)//スマホだと表示
            //{
            //    mobileUI.SetActive(true);
            //}

            chaChange.CamCl();
            chaChange.ChangeMain();

            blPause = false;
            optionPanel.SetActive(false);
            Time.timeScale = 1f;
            Cursor.visible = false;
            Cursor.lockState=CursorLockMode.Locked;

            padNav.isActive = true;

            padNav.ResetImg();
        }
    }

    public void CloseButton() { SEHub.ButtonSE1(); Option(); }
}