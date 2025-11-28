using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RPGManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<Character> Personaggi = new List<Character>();
        Character warrior = new Warrior("Xena", 100);
        Character mage = new Mage("Merlino", 100);
        Character archer = new Archer("Legolas", 100);
        Personaggi.Add(warrior);
        Personaggi.Add(mage);

        foreach (Character character in Personaggi)
        {
            character.Attack(archer);
            character.TakeDamage(Random.Range(1, 21));
            Debug.Log($"{archer.GetName()} subisce danno e ora ha {archer.GetHp()} di vita");
        }
    }
}
