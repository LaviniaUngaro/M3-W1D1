using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio1 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Freccia freccia = new Freccia(5, 10, 10);
        PallaMagica pallaMagica = new PallaMagica(10, 5, 20);

        freccia.Lancia();
        pallaMagica.Lancia();
    }

}

