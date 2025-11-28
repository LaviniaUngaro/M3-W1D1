using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MageAbstract : CharacterAbstract
{
    public MageAbstract(string name, int hp) : base(name, hp)
    {

    }

    public override void Attack()
    {
        TakeDamage(12);
        Debug.Log($"{GetName()} lancia una magia");

    }

    public override void TakeDamage(int damage)
    {
        SetHP(GetHP() - damage);
    }

}
