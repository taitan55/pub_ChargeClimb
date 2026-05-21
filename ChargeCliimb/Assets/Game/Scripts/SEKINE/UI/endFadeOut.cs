using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class endFadeOut : MonoBehaviour
{
    [SerializeField] private GameObject endWhiteOutUI;
    [SerializeField] private GameObject mainObj;
    [SerializeField] private GameObject GoalUI;
    [SerializeField] private GameObject fadeText;
    [SerializeField] private GameObject fadeButton;

    [SerializeField] private GameObject newInputObj;//playerInputの着いたobjをactiveにして画面遷移を可能にする
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private async void OnTriggerEnter(Collider other)
    {
        // タグが "Player" のオブジェクトだけ反応
        if (other.CompareTag("Player"))
        {
            endWhiteOutUI.SetActive(true);
            await UniTask.Delay(TimeSpan.FromSeconds(2.5f));//画面が白くなったタイミング
            mainObj.SetActive(false);
            GoalUI.SetActive(true);
            await UniTask.Delay(TimeSpan.FromSeconds(1f));
            fadeText.SetActive(true);  
            await UniTask.Delay(TimeSpan.FromSeconds(2f));
            fadeButton.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            newInputObj.SetActive(true);
        }
    }

    public void LoadTitle()
    {
        SceneManager.LoadScene("Title");
    }
}
