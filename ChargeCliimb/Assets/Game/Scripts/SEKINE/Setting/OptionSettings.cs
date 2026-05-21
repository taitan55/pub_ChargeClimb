using UnityEngine;
using UnityEngine.UI;
//using static UnityEngine.Rendering.DebugUI;

public class OptionSettings : MonoBehaviour
{
    public Slider sensitivitySlider;

    public TPSCamera cameraScript; // 感度変更先

    public static float sensitivitySize = -1;

    void Awake()
    {
        sensitivitySlider.maxValue = 1;

        if (sensitivitySize < 0f)
            sensitivitySize = 1f;

        sensitivitySlider.value = sensitivitySize;

        // スライダーの値をカメラに即反映
        SetSensitivity(sensitivitySlider.value); 
        Debug.Log("yonnda");

        // 最後にリスナー登録（値の変更イベントを防ぐ）
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
    }
    void SetSensitivity(float value)
    {
        sensitivitySize = sensitivitySlider.value;
        if (cameraScript)
        {
          

            if (cameraScript == null) { return; }
            cameraScript.sensitivity = value;
        }
    }

}