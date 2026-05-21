using UnityEngine;
using UnityEngine.UI;
public class PlayerStamina : MonoBehaviour
{
    [SerializeField] PlayerManager _manager;

    private float currentPower;
    private float maxPower = 1000;
    [SerializeField] Slider pSlider;

    private void Awake()
    {
        {
            currentPower=maxPower;
            pSlider.maxValue = currentPower;//max値代入
            pSlider.value = currentPower;//スタート時のスタミナを代入
        }
    }
    public bool UsePower(float needPower)
    {
        if (currentPower > needPower)
        {
            currentPower -= needPower;
            pSlider.value = currentPower;//スライダー更新
            return true;//残りのパワーのほうが大きければ　ジャンプ可能
        }
        else
        {
            return false;//ジャンプ不可
        }
    }

    public float CallMaxPower()
    {
        return currentPower;
    }

    public void Heal(float healAmount)
    {
    
        float healRatio = healAmount / 100f;

        float newPower = maxPower * healRatio;

        if (currentPower < newPower)
        {
            _manager.SE.HeelSE1();
            currentPower = newPower;
            pSlider.value = currentPower; // スライダー更新
        }
    }

}
