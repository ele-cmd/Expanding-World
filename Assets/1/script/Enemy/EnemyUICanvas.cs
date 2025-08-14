using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyUICanvas : MonoBehaviour
{
    private Canvas canvas;

    // Start is called before the first frame update
    void Start()
    {
        canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        
        // UIのサイズ調整
        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
    }

    // Update is called once per frame
    void Update()
    {
        // UIが常にカメラの方を向くように
        transform.rotation = Camera.main.transform.rotation;
    }
}
