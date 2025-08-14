using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshProを使用するために追加
using UnityEngine.Events;
using UnityEngine.UI;

public class UiSystem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI testext;
    [SerializeField] private TextMeshProUGUI playerattack2text;
    
    public PlayerAttack playerAttack;
    public Slider castBar;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCastBar();
        UpdateFireballCooldownText();

        float skill1Remaining = Cooltime.GetRemainingTime("Skill1");
        float skill2Remaining = Cooltime.GetRemainingTime("Skill2");
        if (skill1Remaining > 0)
        {
            playerattack2text.text =  $"Skill1: {skill1Remaining:F1}" + "\n" + $"Skill2: {skill2Remaining:F1}";
        }
        /*
        if (skill2Remaining > 0)
        {
            playerattack2text.text = playerattack2text.text + $"Skill2 クールタイム残り: {skill2Remaining:F1}秒";
        }
        */
    }

    void UpdateCastBar()
    {

        if (playerAttack.isCastingFireball == true)
        {
            castBar.gameObject.SetActive(true);
            Debug.Log("詠唱中");
            float elapsedTime = Time.time - playerAttack.fireballAnimationStartTime;
            float progress = Mathf.Clamp01(elapsedTime / playerAttack.fireballAnimationDuration);
            castBar.value = 100 - (progress * 100); // 100から0の範囲で進行状況を反映
        }
        else
        {
            castBar.gameObject.SetActive(false);
        }
    }

    void UpdateFireballCooldownText()
    {
        float fireballRemainingTime = playerAttack.fireballAnimationDuration - (Time.time - playerAttack.lastFireballTime);
        if (fireballRemainingTime > 0)
        {
            testext.text = fireballRemainingTime.ToString("F1");
            testext.gameObject.SetActive(true);
        }
        else
        {
            testext.gameObject.SetActive(false);
        }
    }
}


