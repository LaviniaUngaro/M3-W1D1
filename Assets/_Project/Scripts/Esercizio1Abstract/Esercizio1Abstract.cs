using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio1Abstract : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<ProiettileAbstract> proiettili = new List<ProiettileAbstract>();
        ProiettileAbstract freccia = new FrecciaAbstract(10);
        ProiettileAbstract pallaMagica = new PallaMagicaAbstract(5);
        proiettili.Add(freccia);
        proiettili.Add(pallaMagica);

        foreach(ProiettileAbstract proiettile in proiettili)
        {
            proiettile.Lancia();
        }

    }
}
