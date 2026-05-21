using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class assistFloor : MonoBehaviour
{
    [SerializeField] GameObject hojoyukaObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private async void OnTriggerEnter(Collider other)
    {
        // タグが "Player" のオブジェクトだけ反応
        if (other.CompareTag("Player"))
        {
            
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));//画面が白くなったタイミング
            hojoyukaObj.SetActive(true);
            
        }
    }
}
