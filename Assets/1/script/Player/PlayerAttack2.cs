using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class PlayerAttack2 : MonoBehaviour
{
     bool sukill1cooltime = false;
     [SerializeField] GameObject barrier;
    public bool isbarrier = false;

    // Start is called before the first frame update
    void Start()
    {
        sukill1cooltime = false;
     
        
    }

    // Update is called once per frame
    void Update()
    {
        //シフト＋Sを押したら
        if(Input.GetKeyDown(KeyCode.S) && Input.GetKey(KeyCode.LeftShift) && !Cooltime.IsCoolingDown("Skill1"))
        {
            //前方にテレポート
            //Cooltime.StartCooltime(this, "Skill1", 5f, () => CreateBarrier());
            CreateBarrier();
        }
        if(Input.GetKeyDown(KeyCode.B) && Input.GetKey(KeyCode.LeftShift) && !Cooltime.IsCoolingDown("Skill2"))
        {
            Cooltime.StartCooltime(this, "Skill2", 2f, () => UpMove());
        }
        
    }
//バリアを作成
    void CreateBarrier()
    {
         
        //バリアを作成
        //transform.Translate(Vector3.forward * 10f);
        isbarrier = true;
        Instantiate(barrier, transform.position, Quaternion.identity);
        StartCoroutine(BarrierRoutine());
    }

    void UpMove()
    {
        transform.Translate(Vector3.up * 10f);
    }
    IEnumerator BarrierRoutine()
    {
        yield return new WaitForSeconds(5f);
        Destroy(barrier);
        isbarrier = false;
    }
}   
