using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class title : MonoBehaviour
{
    public int currentNum=0;
    private bool blMoveLock;

    private bool blStartStay;

    [SerializeField] private Animator anim;
    [SerializeField] private GameObject[] slidePanel;

    [SerializeField] private GameObject settingPanel;
    [SerializeField] private GameObject credit;

    [SerializeField] private CharactorChange chaChange;
    [SerializeField] private AudioSource[] sound;

    [SerializeField] private TitleUINavigator titleNav;
    [SerializeField] private GameObject quitOverlay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        settingPanel.SetActive(false);

        blStartStay = false;//GameStartの処理を一度だけ可能に変更
    }

  
    // TitleUINavigatorから現在選ばれた番号を更新してもらう
    public void SetCurrentIndex(int index)
    {
        currentNum = index;
    }

    public void SE0()
    {
        sound[0].PlayOneShot(sound[0].clip);
    }

    public void SE1()
    {
        sound[1].PlayOneShot(sound[1].clip);
    }

    public void SE2()
    {
        sound[2].PlayOneShot(sound[2].clip);
    }

    public async void GameStart()
    {
        if(blStartStay) return;//一度だけ可能　それ以外はreturn
        blStartStay = true;

        anim.SetBool("blfall", true);
        sound[2].PlayOneShot(sound[2].clip);
        await UniTask.Delay(TimeSpan.FromSeconds(1f));
        SceneManager.LoadScene("ClimbGame");

    }

    public void SetOpen()
    {
        blMoveLock = true;
        settingPanel.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void SetClose()
    {
        settingPanel.SetActive(false);
        blMoveLock = false;

        chaChange.ChangeMain();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void CleOpen()
    {
        blMoveLock = true;
        credit.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void CleClose()
    {
        credit.SetActive(false);
        blMoveLock = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }



    public void ReloadCurrentScene()
    {
        // 現在のシーン名を取得して再読み込み
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        // Unityエディタ上で停止（プレイモードを終了）
        UnityEditor.EditorApplication.isPlaying = false;

#elif UNITY_WEBGL
    // WebGL（unityroom）用の処理
    Debug.Log("WebGLではアプリを終了できないため、終了画面を表示します");
    if (quitOverlay != null)
    {
        quitOverlay.SetActive(true);
    }
    Time.timeScale = 0f;
    Cursor.visible = true;
    Cursor.lockState = CursorLockMode.None;

    titleNav.blEnd=true;
#else
    // ビルド版（.exeなど）ではアプリケーションを終了
    Application.Quit();

#endif
    }
}
