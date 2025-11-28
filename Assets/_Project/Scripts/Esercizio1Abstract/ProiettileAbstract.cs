using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ProiettileAbstract
{
    private float _velocita;

    public ProiettileAbstract(float v)
    {
        _velocita = v;
    }

    public float GetVelocita() => _velocita;
    public void SetVelocita(float velocita) => _velocita = velocita;

    public abstract void Lancia();
}
