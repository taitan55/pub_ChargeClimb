using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Windows;


public class UIPadNavigator : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput; // InputSystemの管理

    [SerializeField] private SEHub SEHub;

    [SerializeField] private OptionToggle toggle;

    [SerializeField] private Lule lule;

    private int cursolNum=0;
    [SerializeField] private GameObject[] cursolImage=new GameObject [8];



    // 入力リピート制御
    private float inputDelay = 0.2f; // 連続入力を防ぐためのディレイ時間
    private float lastInputTime = 0f;

    [SerializeField] private Slider[] sliders = new Slider[3]; // UnityEngine.UI.Slider

   // private float horizontalRepeatDelay = 0.2f;
   // private float lastHorizontalInputTime = 0f;

    [SerializeField] private GameObject leftArrow;
    [SerializeField] private GameObject rightArrow;

    [SerializeField] private float horizontalInputDelay = 0.3f;
    private float lastArrowInputTime = 0f;

    [SerializeField] private Button[] bottomButtons = new Button[4]; // 4,5,6,7対応

    public bool isActive = true;

    bool isHolding = false;//ボタンが長押しされていれば常にtrueで長押しに対応
    private Vector2 heldInput = Vector2.zero;//Keyを代入し押されている間Updateで変更をし長押しに対応
    public void OnNavigate(InputAction.CallbackContext context)
    {
        //  if (!isActive) return;


        if (!isActive && lule != null)
        {
            lule.OnNavigate(context); // ルールに渡して処理してもらう
            return;
        }
        //if (!context.performed) return;

        // 今の時間が前回入力＋遅延時間より前なら無視
        //if (Time.unscaledTime < lastInputTime + inputDelay) return;

        Vector2 input = context.ReadValue<Vector2>();
        if (context.started)
        {
            // 押し始めた
            heldInput = input;
            isHolding = true;
            lastInputTime = 0f; // 最初の1回目は即反応できるように
        }
        else if (context.canceled)
        {
            // 離した
            heldInput = Vector2.zero;
            isHolding = false;
        }
    }

    void Update()
    {
        if (!isActive) return;

        if (isHolding && Time.unscaledTime >= lastInputTime + inputDelay)
        {
            



            if (heldInput.y < -0.5f)
            {
                MoveCursorDown();
                SEHub.ButtonSE1();//音　追加要素
                lastInputTime = Time.unscaledTime;
            }
            else if (heldInput.y > 0.5f)
            {
                MoveCursorUp();
                SEHub.ButtonSE1();//音　追加要素
                lastInputTime = Time.unscaledTime;
            }


            //Debug.Log(heldInput);

            // 横方向のスライダー入力（スティック倒してる間、ずっと動く）
            if (IsSlider(cursolNum))
            {
#if false //C#での #if0
            HandleSliderInput(sliders[cursolNum], input.x);
#endif
                KeyBord_HandleSliderInput(sliders[cursolNum], heldInput.x);
                //if (Keyboard.current != null && Keyboard.current.wasUpdatedThisFrame)
                //{
                //    KeyBord_HandleSliderInput(sliders[cursolNum], heldInput.x);
                //}
            }


            if (cursolNum == 3 && Time.unscaledTime >= lastArrowInputTime + horizontalInputDelay)
            {

                if (heldInput.x > 0.5f)
                {
                    // ボタン処理（右に送る）
                    Debug.Log("右へ送る");
                    SEHub.ButtonSE1();//音　追加要素
                    rightArrow.GetComponent<Button>().onClick.Invoke(); // ボタン処理を直接呼ぶ
                    lastArrowInputTime = Time.unscaledTime;
                }
                else if (heldInput.x < -0.5f)
                {
                    // ボタン処理（左に送る）
                    Debug.Log("左へ送る");
                    SEHub.ButtonSE1();//音　追加要素
                    leftArrow.GetComponent<Button>().onClick.Invoke(); // ボタン処理を直接呼ぶ
                    lastArrowInputTime = Time.unscaledTime;
                }


            }

            if (cursolNum >= 4 && heldInput.y > 0.5f)
            {
                SEHub.ButtonSE1();//音　追加要素
                SetCursor(3);
                lastInputTime = Time.unscaledTime;
                return; // 他の処理を飛ばす
            }

            // カーソルが 4-7 のとき、左右キーでカーソル移動
            if (cursolNum >= 4 && cursolNum <= 7 && Time.unscaledTime >= lastArrowInputTime + horizontalInputDelay)
            {
                SEHub.ButtonSE1();//音　追加要素
                if (heldInput.x > 0.5f)
                {
                    SetCursor((cursolNum - 3) % 4 + 4); // 4→5→6→7→4
                    lastArrowInputTime = Time.unscaledTime;
                }
                else if (heldInput.x < -0.5f)
                {
                    SetCursor((cursolNum - 5 + 4) % 4 + 4); // 4→7→6→5→4
                    lastArrowInputTime = Time.unscaledTime;
                }
            }
        }
    }




    public void OnSubmit(InputAction.CallbackContext context)
    {
        Debug.Log("UI決定ボタン");
        if (!isActive) return;
        

        // カーソルが4-7番だったら、その対応するボタンを呼び出す
        if (cursolNum >= 4 && cursolNum <= 7)
        {

            SEHub.ButtonSE1();//音　追加要素

            int btnIndex = cursolNum - 4;
            if (btnIndex >= 0 && btnIndex < bottomButtons.Length && bottomButtons[btnIndex] != null)
            {
                bottomButtons[btnIndex].onClick.Invoke();
                Debug.Log($"ボタン {btnIndex} 実行！");
            }
        }
    }


  //  private bool shouldCloseLule = false;

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (!context.started) return;

        if (!isActive)
        {
            lule.Close();
            return;
        }

        if (cursolNum >= 4)//ボタンでキャンセルされたら実行
        {
            OnSubmit(context);
            return;
        }


        if (!isActive)
        {
         
            return;
        }
  

            toggle?.Option();

    }


    public void SetActive(bool flag)
    {
        isActive = flag;
    }


    private void MoveCursorDown()
    {
        // 現在のカーソルを非表示
        cursolImage[cursolNum].SetActive(false);

        // カーソル番号を増やす（ループさせる）
        cursolNum = (cursolNum + 1) % cursolImage.Length;

        // 新しいカーソルを表示
        cursolImage[cursolNum].SetActive(true);
    }

    private void MoveCursorUp()
    {
        cursolImage[cursolNum].SetActive(false);

        cursolNum = (cursolNum - 1 + cursolImage.Length) % cursolImage.Length;

        cursolImage[cursolNum].SetActive(true);
    }


    private bool IsSlider(int index)
    {
        return index >= 0 && index < sliders.Length;
    }
    private void HandleSliderInput(Slider slider, float inputX)
    {
        float adjustSpeed = 0.5f; // 1秒で0.5変わるスピード
        float delta = adjustSpeed * Time.unscaledDeltaTime;

        if (inputX < -0.3f)
        {
            slider.value -= delta;
        }
        else if (inputX > 0.3f)
        {
            slider.value += delta;
        }
    }

    private void KeyBord_HandleSliderInput(Slider slider, float inputX)
    {
        float adjustSpeed = 0.5f; // 1秒で0.5変わるスピード
        float delta = adjustSpeed * Time.unscaledDeltaTime;


        Debug.Log($"inputX={inputX}, delta={delta}");

        if (heldInput.x < -0.3f)
        {
            slider.value -= delta;
        }
        else if (heldInput.x > 0.3f)
        {
            slider.value += delta;
        }
    }

    private void SetCursor(int index)
    {
        cursolImage[cursolNum].SetActive(false);
        cursolNum = index;
        cursolImage[cursolNum].SetActive(true);
    }

    public void ResetImg()
    {
        cursolImage[cursolNum].SetActive(false);
        cursolNum = 0;
    }

    public void RefImg()
    {
        cursolImage[cursolNum].SetActive(false);
    }

    public void SetImg()
    {
        if (Application.isMobilePlatform) return;//スマホならカーソルを出さない

        isActive = true;
        cursolImage[cursolNum].SetActive(true);
    }
}