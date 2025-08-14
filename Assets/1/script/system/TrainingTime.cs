using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TrainingTime : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI trainingTimeText;
    private float trainingTime = 0;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            trainingTimeText.gameObject.SetActive(true);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   
        trainingTime += Time.deltaTime;
        trainingTimeText.text = trainingTime.ToString("F1");
    }
}
