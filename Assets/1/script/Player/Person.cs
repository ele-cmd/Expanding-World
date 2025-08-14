using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class Person
{
    private string name;
    private Job job;
 
    public Person(string name, Job job)
    {
        this.name = name;
        this.job = job;
 
        switch (this.job)
        {
            case Job.Brave:
                Debug.Log("職業が勇者の" + this.name + "が誕生した！");
                break;
            case Job.Mage:
                Debug.Log("職業が魔法使いの" + this.name + "が誕生した！");
                break;
            case Job.Monk:
                Debug.Log("職業が僧侶の" + this.name + "が誕生した！");
                break;
            case Job.Warrior:
                Debug.Log("職業が戦士の" + this.name + "が誕生した！");
                break;
            default:
                Debug.Log("職業が存在しません");
                break;
        }
    }
}