using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Freccia : Proiettile
{
    private int _numeroFrecceSimultanee;

    // COSTRUTTORE
    public Freccia(int n, float v, float g) : base(v, g)
    {
        SetNumeroFrecceSimultanee (n);
    }

    //GET E SET
    public int GetNumeroFrecceSimultanee() => _numeroFrecceSimultanee;
    public void SetNumeroFrecceSimultanee(int numeroFrecceSimultanee) => _numeroFrecceSimultanee = numeroFrecceSimultanee;

    //OVERRIDE
    public override void Lancia()
    {
        Debug.Log($"Freccia ha scoccato {_numeroFrecceSimultanee} frecce simultanee, a velocità {GetVelocita()} e a gittata {GetGittata()}");
    }
}
