using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetMarker : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 50f;
    [SerializeField] private float hoverHeight = 2f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // ターゲットの周りを回転
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        
        // ターゲットの上に表示
        transform.localPosition = Vector3.up * hoverHeight;
    }
}
