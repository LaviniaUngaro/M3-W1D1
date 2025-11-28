using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrecciaAbstract : ProiettileAbstract
{
    public FrecciaAbstract(float v) : base(v)
    {
       
    }

    public override void Lancia()
    {
        Debug.Log($"È stata lanciata una freccia a velocità {GetVelocita()}");
    }
}
