using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RPGManagerAbstract : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<CharacterAbstract> characters = new List<CharacterAbstract>();
        CharacterAbstract warrior = new WarriorAbstract("Xena", 100);
        CharacterAbstract mage = new MageAbstract("Merlino", 100);
        CharacterAbstract archer = new ArcherAbstract("Legolas", 100);
        characters.Add(warrior);
        characters.Add(mage);

        foreach(CharacterAbstract character in characters)
        {
            character.Attack();
            int danno = Random.Range(0, 21);
            archer.TakeDamage(danno);
            Debug.Log($"{character.GetName()} attacca {archer.GetName()} e gli fa {danno}. La sua vita rimanente è {archer.GetHP()}");
        }

    }
}
