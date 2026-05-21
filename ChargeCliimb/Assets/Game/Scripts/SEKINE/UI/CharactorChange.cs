using UnityEngine;
public class CharactorChange : MonoBehaviour
{
    public static int ChaNum = 0;
    public int normalNum = 0;
    [SerializeField] GameObject[] demoCha = new GameObject[9];
    [SerializeField] GameObject[] mainCha = new GameObject[9];

    [SerializeField] private SEHub SEHub;
    [SerializeField] GameObject camObj;
    [SerializeField] GameObject charaObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        for (int i = 0; i < demoCha.Length; i++)
        {
            if (i == ChaNum)
            {
                mainCha[i].SetActive(true);
                demoCha[i].SetActive(true);
            }
            else
            {
                mainCha[i].SetActive(false);
                demoCha[i].SetActive(false);
            }
        }
    }


    public void FB()
    {
        SEHub.ButtonSE1();
        demoCha[ChaNum].SetActive(false);
        ChaNum++;
        if (ChaNum > 8) { ChaNum = 0; }
        demoCha[ChaNum].SetActive(true);
    }
    public void BB()
    {
        SEHub.ButtonSE1();
        demoCha[ChaNum].SetActive(false);
        ChaNum--;
        if (ChaNum < 0) { ChaNum = 8; }
        demoCha[ChaNum].SetActive(true);
    }
    public void CamOp()
    {
        camObj.SetActive(true);
        charaObj.SetActive(true);
    }

    public void CamCl()
    {
        camObj.SetActive(false);
        charaObj.SetActive(false);
    }
    public void ChangeMain()
    {
        if (ChaNum != normalNum)
        {
            normalNum = ChaNum;
            Debug.Log("Change");
            for (int i = 0; i < demoCha.Length; i++)
            {
                if (i == ChaNum)
                {
                    mainCha[i].SetActive(true);
                }
                else
                {
                    mainCha[i].SetActive(false);
                }
            }
        }

    }
}

