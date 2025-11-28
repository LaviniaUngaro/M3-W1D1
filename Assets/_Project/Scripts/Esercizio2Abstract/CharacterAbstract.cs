using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterAbstract
{
    private string _name;
    private int _hp;

    public CharacterAbstract(string name, int hp)
    {
        SetName(name);
        SetHP(hp);
    }

    public string GetName() => _name;
    public void SetName(string name) => _name = name;

    public int GetHP() => _hp;
    public void SetHP(int hp) => _hp = hp;


    public abstract void Attack();

    public abstract void TakeDamage(int damage);

}
