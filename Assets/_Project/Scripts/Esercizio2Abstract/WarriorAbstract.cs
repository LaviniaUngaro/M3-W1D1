using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarriorAbstract : CharacterAbstract
{
    public WarriorAbstract(string name, int hp) : base(name, hp)
    {

    }

    public override void Attack()
    {
        TakeDamage(10);
        Debug.Log($"{GetName()} ha attaccato");

    }

    public override void TakeDamage(int damage)
    {
        SetHP(GetHP() - damage);
    }
}
