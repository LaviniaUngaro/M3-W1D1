using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Proiettile
{
    private float _velocita;
    private float _gittata;

    public virtual void Lancia()
    {

    }

    // COSTRUTTORE
    public Proiettile(float v, float g)
    {
        SetVelocita(v);
        SetGittata(g);
    }


    //GET E SET
    public float GetVelocita() => _velocita;
    public void SetVelocita(float velocita) => _velocita = velocita;


    public float GetGittata() => _gittata;
    public void SetGittata(float gittata) => _gittata = gittata;
}
