using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PallaMagicaAbstract : ProiettileAbstract
{
    public PallaMagicaAbstract(float v) : base(v)
    {

    }

    public override void Lancia()
    {
        Debug.Log($"È stata lanciata una palla magica a velocità {GetVelocita()}");
    }
}
