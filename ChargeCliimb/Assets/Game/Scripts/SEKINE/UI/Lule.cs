using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lule : MonoBehaviour
{
    [SerializeField] private UIPadNavigator padNavigator; // Inspectorでアタッチ
    [SerializeField] private TitleUINavigator titleNavigator;

    //メイン要素
    [SerializeField] private GameObject[] page;
    private int pageNum;
    [SerializeField] private TextMeshProUGUI pageNumText;

    //追加要素
    [SerializeField] private TextMeshProUGUI forwardText;
    [SerializeField] private TextMeshProUGUI backText;
    [SerializeField] private SEHub SEHub;

    private float inputRepeatDelay = 0.2f; // スティック操作の繰り返し間隔
    private float lastInputTime = 0f;
    public void OnNavigate(InputAction.CallbackContext context)
    {
        Debug.Log("luleMove");
        if (!gameObject.activeSelf) return;
        if (!context.performed) return;

        // ここでクールタイム判定
        if (Time.unscaledTime < lastInputTime + inputRepeatDelay) return;

        

        Vector2 input = context.ReadValue<Vector2>();

        if (input.x > 0.5f || input.y > 0.5f)
        {
            PageForward();
            lastInputTime = Time.unscaledTime; // 時刻更新
        }
        else if (input.x < -0.5f || input.y < -0.5f)
        {
            PageBack();
            lastInputTime = Time.unscaledTime;
        }
    }



    //void Update()
    //{
    //    Debug.Log("待機");
    //    if ((Input.GetKeyDown(KeyCode.UpArrow) ||//いづれかが押されたら
    //           (Input.GetKeyDown(KeyCode.RightArrow)) ||
    //           (Input.GetKeyDown(KeyCode.W)) ||
    //           (Input.GetKeyDown(KeyCode.D))))
    //    {
    //        PageForward();
    //    }
    //    else if (Input.GetKeyDown(KeyCode.DownArrow) ||//いづれかが押されたら
    //           (Input.GetKeyDown(KeyCode.LeftArrow)) ||
    //           (Input.GetKeyDown(KeyCode.S)) ||
    //           (Input.GetKeyDown(KeyCode.A)))
    //    {
    //        PageBack();
    //    }
    //}
    public void Open()
    {
       
        if (padNavigator != null)
        {
            padNavigator.RefImg();
            padNavigator?.SetActive(false); // カーソルUI停止
        }
        else
        {
            //titleNavigator.RefImg();
           // titleNavigator?.SetActive(false); // カーソルUI停止
        }
        SEHub.ButtonSE1();//音　追加要素
        page[pageNum].SetActive(false);
        this.gameObject.SetActive(true);//このスクリプトをつけたオブジェが対象になる
        PageRiset();
    }

    public void Close()
    {
        Debug.Log("colse");
        if (padNavigator != null)
        {
            padNavigator.SetImg();
            padNavigator?.SetActive(true); // カーソルUI復帰
        }
        else
        {
            //titleNavigator.SetImg();
            //titleNavigator?.SetActive(true); // カーソルUI復帰
        }
        SEHub.ButtonSE1();//音　追加要素
        //page[pageNum].SetActive(false);
        this.gameObject.SetActive(false);//このスクリプトをつけたオブジェが対象になる
    }

    public void PageForward()
    {
        SEHub.ButtonSE1();//音　追加要素
        //Debug.Log("pageNum:"+pageNum+"  pageLength"+page.Length);
        if (pageNum + 1 < page.Length)//セットされているものよりページが小さければ実行
        {
            page[pageNum].SetActive(false);
            pageNum++;
            page[pageNum].SetActive(true);
            TextChange();

            if (pageNum == 1)//反対側の解除　追加要素
            {
                backText.color = Color.white;
            }
        }
        if(pageNum+1==page.Length) //最後のページの時に押されたら　追加要素
        { 
            forwardText.color= Color.red;
        }
    }

    public void PageBack()
    {
        SEHub.ButtonSE1();//音　追加要素
        if (pageNum > 0)//一番最初のページでなければ実行
        {
            page[pageNum].SetActive(false);
            pageNum--;
            page[pageNum].SetActive(true);
            TextChange();

            if (pageNum+2==page.Length)//反対側の解除　追加要素
            {
                forwardText.color= Color.white;
            }
        }
        if(pageNum==0) //最初のページで押されたら　追加要素
        {
            backText.color= Color.red;
        }
    }

    public void PageRiset()
    {
        if (pageNum + 1 == page.Length) //もし最後のページが開かれていたらテキストの色を戻す　追加要素
        {
            forwardText.color = Color.white;
        }

        page[0].SetActive(true);
        pageNum = 0;
        TextChange();
        backText.color= Color.red;
    }

    public void TextChange()
    {
        pageNumText.text=(pageNum+1).ToString()+"/"+page.Length.ToString();//Textに_現在のページ/全体のページ数を更新
    }
}
