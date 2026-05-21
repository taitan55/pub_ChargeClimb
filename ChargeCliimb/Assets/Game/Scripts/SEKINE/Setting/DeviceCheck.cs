using TMPro;
using UnityEngine;

public class DeviceCheck : MonoBehaviour
{
    [SerializeField] private GameObject mobileUI;
    [SerializeField] private GameObject desktopUI;

    void Awake()
    {
        mobileUI.SetActive(true);
        desktopUI.SetActive(false);

        Debug.Log("FontLoaderDebug Start が呼ばれました");
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/NotoSansJP-VariableFont_wght SDF");
        if (font != null)
        {
            Debug.Log("フォント読み込み成功！");
            text.font = font;
        }
        else
        {
            Debug.LogError("フォントの読み込みに失敗しました");
        }

    }

    [SerializeField] private TMP_Text text;  // 対象のTextMeshPro Text


}