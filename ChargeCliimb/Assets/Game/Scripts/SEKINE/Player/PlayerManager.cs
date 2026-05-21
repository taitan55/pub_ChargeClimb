using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    //Playerの機能
    [SerializeField] private PlayerAnim anim;
    [SerializeField] private PlayerMove move;
    [SerializeField] private PlayerStamina stam;
    [SerializeField] private PlayerSE se;

    //読み取り専用にするために使用
    public PlayerAnim Anim => anim;
    public PlayerMove Move => move;
    public PlayerStamina Stam => stam;

    public PlayerSE SE => se;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
