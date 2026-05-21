using UnityEngine;

public class PlayerCheck : MonoBehaviour
{
    [SerializeField] PlayerManager manager;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("hit");
        if (other.TryGetComponent<IInteractableByPlayer>(out var interactable))
        {
            Debug.Log("SuperHit");
            // プレイヤーが触れたオブジェクトに対して共通処理を呼び出す
            interactable.Interact(manager); // プレイヤー自身を渡す
        }
    }
}
