using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CastBar: MonoBehaviour
{
    [SerializeField] private Color maxHealthColor = Color.green;
    [SerializeField] private Color minHealthColor = Color.red;
    
    private Slider slider;
    private Image fillImage;

    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponent<Slider>();
        fillImage = transform.Find("Fill Area/Fill").GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        // HPの割合に応じて色を変化
        if (fillImage != null)
        {
            fillImage.color = Color.Lerp(minHealthColor, maxHealthColor, slider.value / slider.maxValue);
        }
    }
}
