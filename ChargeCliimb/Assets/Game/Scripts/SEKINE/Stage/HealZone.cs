using UnityEngine;

public class HealZone : MonoBehaviour,IInteractableByPlayer
{
    public float healAmount = 1000f;

    // オブジェクト側に処理を委譲することでPlayerCheckの肥大化を防ぐ
    public void Interact(PlayerManager player)
    {
        player.Stam.Heal(healAmount);
        Debug.Log("回復した！");
    }
}
