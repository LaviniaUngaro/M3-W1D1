using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character
{
    private string _name;
    private int _hp;

    //COSTRUTTORE
    public Character(string name, int hp)
    {
        SetName(name);
        SetHp(hp);
    }

    //GET & SET
    public string GetName() => _name;
    public void SetName(string name) => _name = name;

    public int GetHp() => _hp;
    public void SetHp(int hp) => _hp = hp;


    //FUNZIONI
    public virtual void Attack(Character target)
    {
        target.TakeDamage(1);
    }

    public int TakeDamage(int damage)
    {
        _hp = GetHp() - damage;
        return _hp;
    }
}
