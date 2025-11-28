using UnityEngine;


public class Warrior : Character
{
    //COSTRUTTORE
    public Warrior(string name, int hp):base(name,hp)
    {

    }

    //FUNZIONI
    public override void Attack(Character target)
    {
        target.TakeDamage(10);
        Debug.Log($"{GetName()} colpisce con la spada");
    }
}
