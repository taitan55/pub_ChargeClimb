using UnityEngine;

public class PlayerSE : MonoBehaviour
{
    [SerializeField] SEHub SEHub;
    //[SerializeField] AudioSource footSE;
    //[SerializeField] AudioSource downSE;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void FootSE()
    {
        SEHub.PlayerFoot1();
    }
    public void DownGroundSE()
    {
        SEHub.PlayerDownGround();
    }
    public void HeelSE1()
    {
        SEHub.Heel1();
    }

    public void ChargeSE()
    {
        SEHub.Charge();
    }
    public void ChargeMaxSE()
    {
        SEHub.ChargeMax();
    }
    public void ChargeJumpSE()
    {
        SEHub.ChargeJump();
    }
    public void SparkSE()
    {
        SEHub.ChargeSpark();
    }
    public void NonSparkSE()
    {
        SEHub.NonChargeSpark();
    }

    public void NormalJumpSE()
    {
        SEHub.NormalJump();
    }

    public void CanselSE()
    {
        SEHub.Cansel();
    }
}
