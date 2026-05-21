using UnityEngine;
//using static PlayerMove;
using static PlayerMove;
public class PlayerAnim : MonoBehaviour
{
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        anim = GetComponent<Animator>();
        Debug.Log(anim);
    }

    private PlayerState beforeState;


    public void ChangeAnim(PlayerState currentState)
    {
        if (beforeState == currentState)//前と同じものが呼ばれたらreturn
        {
            return;
        }

        switch (beforeState)//前のアニメーションを切る
        {
            //case PlayerState.Idle:
            //    anim.SetBool("blWalk", false);
            //    break;

            case PlayerState.Walk:
                anim.SetBool("blWalk", false);
                break;

            case PlayerState.Jump:
                anim.SetBool("blJump", false);
                break;

            case PlayerState.Fall:
                anim.SetBool("blFall", false);
                break;

            case PlayerState.Climb:
                anim.SetBool("blClimb", false);
                break;

            case PlayerState.Charge:
                anim.SetBool("blCharge", false);
                break;

            default:
                break;
        }

        beforeState = currentState;//今のものに更新


        switch (currentState)//今のアニメーションをつける
        {
            case PlayerState.Idle:
                anim.SetBool("blWalk", false);
                anim.SetBool("blJump", false);
                anim.SetBool("blFall", false);
                anim.SetBool("blClimb", false);
                anim.SetBool("blCharge", false);
                break;

            case PlayerState.Walk:
                anim.SetBool("blWalk", true);
                break;

            case PlayerState.Jump:
                anim.SetBool("blJump", true);
                break;

            case PlayerState.Fall:
                anim.SetBool("blFall", true);
                break;

            case PlayerState.Climb:
                anim.SetBool("blClimb", true);
                break;

            case PlayerState.Charge:
                anim.SetBool("blCharge", true);
                break;

            default:
                break;
        }

    }

}
