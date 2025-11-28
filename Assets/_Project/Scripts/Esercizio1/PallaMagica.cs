using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PallaMagica : Proiettile
{
    private int _maxRimbalzi;

    // COSTRUTTORE
    public PallaMagica(int r, float v, float g) : base(v, g)
    {
        SetMaxRimbalzi(r);
    }

    //GET E SET
    public int GetMaxRimbalzi() => _maxRimbalzi;
    public void SetMaxRimbalzi(int rimbalzi) => _maxRimbalzi = rimbalzi;

    //OVERRIDE
    public override void Lancia()
    {
        int numCasuale = Random.Range(0, _maxRimbalzi + 1);
        Debug.Log($"PallaMagica ha rimbalzato {numCasuale}, alla velocità {GetVelocita()} ed è rimbalzata ad un'altezza di {GetGittata()}");
    }
}
