using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tesplayerscript : MonoBehaviour
{
    Vector3 startPos;
    CharacterStatusScript status;
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        status = GetComponent<CharacterStatusScript>();
    }

         // 指定地点に強制移動する
   public void MoveStartPos()
   {
 
      // moveDirection = Vector3.zero;
       transform.position = startPos + Vector3.up * 10f;
       transform.rotation = Quaternion.identity;
 
   }

    // Update is called once per frame
    void Update()
    {

      
      
    }
}
