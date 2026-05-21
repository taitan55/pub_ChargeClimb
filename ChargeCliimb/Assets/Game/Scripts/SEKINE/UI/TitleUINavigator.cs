using System;
using System.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.AudioSettings;


public class TitleUINavigator : MonoBehaviour
{
    [SerializeField] private GameObject[] cursors = new GameObject[4]; // カーソル画像
    [SerializeField] private title titleManager; // ← title.cs の参照を持たせる！

    private int currentIndex = 0;
    private float inputDelay = 0.2f;
    
    private float lastInputTime = 0f;

    private bool isActive = true;
    //private bool shouldCloseLule = false;


    [SerializeField] private Lule lule;

    private int cursolNum = 0;
    [SerializeField] private GameObject[] cursolImage = new GameObject[6];



 

    [SerializeField] private Slider[] sliders = new Slider[3]; // UnityEngine.UI.Slider

    // private float horizontalRepeatDelay = 0.2f;
    // private float lastHorizontalInputTime = 0f;

    [SerializeField] private GameObject leftArrow;
    [SerializeField] private GameObject rightArrow;

    [SerializeField] private float horizontalInputDelay = 0.05f;
    private float lastArrowInputTime = 0f;



    [SerializeField] private Button[] bottomButtons = new Button[2]; // 4,5対応

    private bool cleditActive;
    public bool lulePathNav;

    [SerializeField] private Scrollbar creditSlider;
    private float inputRepeatDelay = 0.2f; // 入力を連続で受け付ける間隔（調整可能）

    bool isHolding = false;//ボタンが長押しされていれば常にtrueで長押しに対応
    private Vector2 heldInput = Vector2.zero;//Keyを代入し押されている間Updateで変更をし長押しに対応

    private float sceneStartTime = -1f;
    [SerializeField] private float submitIgnoreTime = 0.2f; // 無視する時間（秒）


   // [SerializeField] private GameObject RayLockUI;
    [SerializeField] private GameObject mobileUI;

    public bool blEnd;
    private void Start()
    {
        sceneStartTime = Time.unscaledTime;

        cursors[0].SetActive(false);//webglだと反応しないことがあるため
        //if (Application.isMobilePlatform)//スマホならカーソルを出さない
        //{
        //    cursors[0].SetActive(false);
        //}
        //else//パソコンならuiを非表示
        //{
        //    mobileUI.SetActive(false);
        //}
    }
    public void OnNavigate(InputAction.CallbackContext context)
    {
        if (lulePathNav && lule != null)//ルールに捜査情報を橋渡し
        {
            lule.OnNavigate(context); // ルールに渡して処理してもらう
            return;
        }
        

        //if (!isActive && lule != null)
        //{
        //    lule.OnNavigate(context); // ルールに渡して処理してもらう
        //    return;
        //}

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

#if false
        // 今の時間が前回入力＋遅延時間より前なら無視
        if (Time.unscaledTime < lastInputTime + inputDelay) return;
        if (!context.started) return;

        if (cleditActive == true) { return; }//クレジット画面なら動作を行わない

        Vector2 input = context.ReadValue<Vector2>();



       



        Debug.Log(isActive);
        if (isActive)
        {
            if (input.y < -0.5f)
            {
                titleManager.SE0();//SE Play
                MoveDown();
            }
            else if (input.y > 0.5f)
            {
                titleManager.SE0();//SE Play
                MoveUp();
            }


            if (!isActive && lule != null)
            {
                lule.OnNavigate(context); // ルールに渡して処理してもらう
                return;
            }
        }

        else
        {
            Debug.Log("setingMove");



            if (input.y < -0.5f)
            {
                titleManager.SE0();//SE Play
                MoveCursorDown();
                lastInputTime = Time.unscaledTime;
            }
            else if (input.y > 0.5f)
            {
                titleManager.SE0();//SE Play
                MoveCursorUp();
                lastInputTime = Time.unscaledTime;
            }

            // 横方向のスライダー入力（スティック倒してる間、ずっと動く）
            if (IsSlider(cursolNum))
            {
                HandleSliderInput(sliders[cursolNum], input.x);
            }


            if (cursolNum == 3 && Time.unscaledTime >= lastArrowInputTime + horizontalInputDelay)
            {
                if (input.x > 0.5f)
                {
                    // →ボタン処理（右に送る）
                    Debug.Log("右へ送る");
                    titleManager.SE0();//SE Play
                    rightArrow.GetComponent<Button>().onClick.Invoke(); // ボタン処理を直接呼ぶ
                    lastArrowInputTime = Time.unscaledTime;
                }
                else if (input.x < -0.5f)
                {
                    // ←ボタン処理（左に送る）
                    Debug.Log("左へ送る");
                    titleManager.SE0();//SE Play
                    leftArrow.GetComponent<Button>().onClick.Invoke(); // ボタン処理を直接呼ぶ
                    lastArrowInputTime = Time.unscaledTime;
                }
            }

            if (cursolNum >= 4 && input.y > 0.5f)
            {
                titleManager.SE0();//SE Play
                SetCursor(3);
                lastInputTime = Time.unscaledTime;
                return; // 他の処理を飛ばす
            }

            // カーソルが 4〜7 のとき、左右キーでカーソル移動
            if (cursolNum >= 4 && cursolNum <= 5 && Time.unscaledTime >= lastArrowInputTime + horizontalInputDelay)
            {
                titleManager.SE0();//SE Play
                if (input.x > 0.5f)
                {
                    int nextIndex = (cursolNum == 4) ? 5 : 4;
                    SetCursor(nextIndex);
                    lastArrowInputTime = Time.unscaledTime;
                }
                else if (input.x < -0.5f)
                {
                    int nextIndex = (cursolNum == 5) ? 4 : 5;
                    SetCursor(nextIndex);
                    lastArrowInputTime = Time.unscaledTime;
                }
            }
        }

        lastInputTime = Time.unscaledTime;//連続入力対策
#endif
    }


    private void Update()
    {
        // if (!isActive) return;
        if (cleditActive == true)
        {
            // スライダーの値を更新する（縦スライダーなら0～1の範囲）
            // 上方向が正ならheldInput.yは正の値
            // 値を滑らかに動かす場合はTime.deltaTimeを使うと良い

            float scrollSpeed = 0.5f; // 1秒でスライダー半分動く速度

            // スライダーの値は0～1の範囲なのでClampで制限
            creditSlider.value = Mathf.Clamp01(creditSlider.value + heldInput.y * scrollSpeed * Time.deltaTime);

            return;
        }


        // 横方向のスライダー入力（スティック倒してる間、ずっと動く）
        if (IsSlider(cursolNum))
        {
            HandleSliderInput(sliders[cursolNum], heldInput.x);
        }

        if (isHolding && Time.unscaledTime >= lastInputTime + inputDelay)
        {


            //Vector2 input = context.ReadValue<Vector2>();

            //if (cleditActive == true)
            //{ //クレジット画面なら動作を行わない
            //    return;
            //}






            Debug.Log(isActive);
            if (isActive)
            {
                if (heldInput.y < -0.5f)
                {
                    titleManager.SE0();//SE Play
                    MoveDown();

                    lastArrowInputTime = Time.unscaledTime;
                }
                else if (heldInput.y > 0.5f)
                {
                    titleManager.SE0();//SE Play
                    MoveUp();

                    lastArrowInputTime = Time.unscaledTime;
                }

            }

            else
            {
                Debug.Log("setingMove");



                if (heldInput.y < -0.5f)
                {
                    titleManager.SE0();//SE Play
                    MoveCursorDown();
                    lastInputTime = Time.unscaledTime;
                }
                else if (heldInput.y > 0.5f)
                {
                    titleManager.SE0();//SE Play
                    MoveCursorUp();
                    lastInputTime = Time.unscaledTime;
                }



                if (cursolNum == 3 && Time.unscaledTime >= lastArrowInputTime + horizontalInputDelay)
                {
                    if (heldInput.x > 0.5f)
                    {
                        // →ボタン処理（右に送る）
                        Debug.Log("右へ送る");
                        titleManager.SE0();//SE Play
                        rightArrow.GetComponent<Button>().onClick.Invoke(); // ボタン処理を直接呼ぶ
                        lastArrowInputTime = Time.unscaledTime;
                    }
                    else if (heldInput.x < -0.5f)
                    {
                        // ←ボタン処理（左に送る）
                        Debug.Log("左へ送る");
                        titleManager.SE0();//SE Play
                        leftArrow.GetComponent<Button>().onClick.Invoke(); // ボタン処理を直接呼ぶ
                        lastArrowInputTime = Time.unscaledTime;
                    }
                }

                if (cursolNum >= 4 && heldInput.y > 0.5f)
                {
                    titleManager.SE0();//SE Play
                    SetCursor(3);
                    lastInputTime = Time.unscaledTime;
                    return; // 他の処理を飛ばす
                }

                // カーソルが 4〜7 のとき、左右キーでカーソル移動
                if (cursolNum >= 4 && cursolNum <= 5 && Time.unscaledTime >= lastArrowInputTime + horizontalInputDelay)
                {
                    titleManager.SE0();//SE Play
                    if (heldInput.x > 0.5f)
                    {
                        int nextIndex = (cursolNum == 4) ? 5 : 4;
                        SetCursor(nextIndex);
                        lastArrowInputTime = Time.unscaledTime;
                    }
                    else if (heldInput.x < -0.5f)
                    {
                        int nextIndex = (cursolNum == 5) ? 4 : 5;
                        SetCursor(nextIndex);
                        lastArrowInputTime = Time.unscaledTime;
                    }
                }
            }
            lastInputTime = Time.unscaledTime;//連続入力対策


        }
    }


    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (!context.started) return;

        if (blEnd)//終了待機状態で押されたなら
        {
            titleManager.ReloadCurrentScene();
        }


        // シーン開始直後の入力を無視
        if (Time.unscaledTime < sceneStartTime + submitIgnoreTime)
        {
            Debug.Log("Submit入力を無視（早すぎ）");
            return;
        }



        if (!isActive)//設定画面を開いているかつルールの場所なら 違うなら
        {
            if (cursolNum == 4)
            {
                Debug.Log("lule");
                if (lulePathNav)
                {
                    lule.Close();
                    lulePathNav = false;
                    cursolImage[cursolNum].SetActive(true);
                }
                else
                {
                    lule.Open();
                    lulePathNav = true;
                    cursolImage[cursolNum].SetActive(false);
                }
                return;
            }
            else if (cursolNum == 5)
            {
                CloseSetting();
                return;
            }
        }



        if (!isActive) return;




        titleManager.SE1();//SE Play

       


        switch (titleManager.currentNum)
        {
            case 0:
                StartGame();
                break;
            case 1:
                // 設定画面を開く（設定画面UIが操作できる状態になる）
                SettingOpen();
                break;
            case 2:
                // クレジット画面を開く（戻るボタンで閉じる）
                CleditOpen();
                break;
            case 3:
                GameEnd();
                break;
        }

      
    }


    public void StartGame()
    {
        mobileUI.SetActive(false);
        //ボタンが押されたとき
        //if (Application.isMobilePlatform)//スマホだと非表示
        //{
        //    mobileUI.SetActive(false);
        //}
        titleManager.GameStart();
    }
    public void SettingOpen()
    {
        mobileUI.SetActive(false);
        //ボタンが押されたとき
        //if (Application.isMobilePlatform)//スマホだと非表示
        //{
        //    mobileUI.SetActive(false);
        //}
        titleManager.SetOpen();
        SetActive(false); // 自分は操作無効にする（設定画面が操作するため）
    }
    public void CleditOpen()
    {
        mobileUI.SetActive(false);
        //ボタンが押されたとき
        //if (Application.isMobilePlatform)//スマホだと非表示
        //{
        //    mobileUI.SetActive(false);
        //}
        titleManager.CleOpen();
        cleditActive = true; // 自分は操作無効にする
    }
    
    public void GameEnd()
    {
        mobileUI.SetActive(false);
        //ボタンが押されたとき
        //if (Application.isMobilePlatform)//スマホだと非表示
        //{
        //    mobileUI.SetActive(false);
        //}
        titleManager.QuitGame();
    }


    public void OnCancel(InputAction.CallbackContext context)
    {
        if (!context.started) return;//pratformedよりも複数呼ばれにくい
                                     // if (LogFormat)
                                     // Debug.Log("Call");

        if (blEnd)//終了待機状態で押されたなら
        {
            titleManager.ReloadCurrentScene();
        }

        //クレジットが開いていたら閉じる
        if (cleditActive)
        {    
            CloseCredit();
            return;
        }

        //何も開いていなれば今のカーソルの部分を開く　開いていれば閉じる
        if (isActive)
        {
            OnSubmit(context);
        }
        else
        {
            //Debug.Log("Close");
           
          
            if (!isActive)//設定画面を開いているかつルールの場所なら 違うなら
            {
                if (cursolNum == 4)
                {
                    if (lulePathNav)
                    {
                        lule.Close();
                        lulePathNav = false;
                        cursolImage[cursolNum].SetActive(true);
                    }
                    else
                    {
                        lule.Open();
                        lulePathNav = true;
                        cursolImage[cursolNum].SetActive(false);
                    }
                }
                else
                {
                    CloseSetting();
                }
                  
            }
        }
    }


    private void MoveDown()
    {
        cursors[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % cursors.Length;
        cursors[currentIndex].SetActive(true);

        titleManager.SetCurrentIndex(currentIndex); // 外部に共有
    }

    private void MoveUp()
    {
        cursors[currentIndex].SetActive(false);
        currentIndex = (currentIndex - 1 + cursors.Length) % cursors.Length;
        cursors[currentIndex].SetActive(true);

        titleManager.SetCurrentIndex(currentIndex); // 外部に共有
    }

    public void SetActive(bool flag)
    {
        isActive = flag;
    }
    public void CloseCredit()
    {
        mobileUI.SetActive(true);
        //if (Application.isMobilePlatform)//スマホだと表示
        //{
        //    mobileUI.SetActive(true);
        //}

        titleManager.CleClose(); // クレジット画面閉じる処理
        cleditActive=false;          // タイトルUIナビゲーターを復活させる
    }
    public void CloseSetting()
    {
        mobileUI.SetActive(true);
        //if (Application.isMobilePlatform)//スマホだと表示
        //{
        //    mobileUI.SetActive(true);
        //}

        cursolImage[cursolNum].SetActive(false);//今のカーソル画像を非表示
        cursolNum = 0;//カーソルの位置を初期化
        titleManager.SetClose(); // 設定画面閉じる処理
        SetActive(true);         // タイトルUIナビゲーター復活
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
    private void SetCursor(int index)//カーソルの位置に対応画像を生成
    {
     //   if (Application.isMobilePlatform) return;//スマホならカーソルを出さない

        cursolImage[cursolNum].SetActive(false);
        cursolNum = index;
        cursolImage[cursolNum].SetActive(true);
    }

 
}