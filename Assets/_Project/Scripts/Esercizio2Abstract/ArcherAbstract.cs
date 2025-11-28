using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcherAbstract : CharacterAbstract
{
    public ArcherAbstract(string name, int hp) : base(name, hp)
    {

    }

    public override void Attack()
    {
        for (int i = 0; i < 2; i++)
        {
            TakeDamage(7);
            Debug.Log($"{GetName()} ha lanciato la freccia numero {i+1}");
        }
    }

    public override void TakeDamage(int damage)
    {
        SetHP(GetHP() - damage);
    }
}
