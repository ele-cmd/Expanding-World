using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
 
public class CharacterStatusScript : MonoBehaviour
{
    Animator anim;
    public UnityEvent onDieCallback = new UnityEvent();
 
    public int life = 100;
 
    public Slider hpBar;
    public PlayerAttack2 playerAttack2;

    public bool Barrier = false;
 
    void Start()
    {
        anim = GetComponent<Animator>();
 
        if(hpBar != null)
        {
            hpBar.value = life;
        }
    }
 
    public void Damage(int damage)
    {   
        if(Barrier) return;
        if(life <= 0) return;

        life -= damage;
        
        if(hpBar != null)
        {
            hpBar.value = life;
        }
        if(life <= 0)
        {
            OnDie();
        }
    }
 
    void OnDie()
    {
        anim.SetBool("Die", true);
        onDieCallback.Invoke();
    }
}
