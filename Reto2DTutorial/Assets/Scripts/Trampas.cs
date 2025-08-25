using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampas : MonoBehaviour
{

    public Inventario inventario;
    // Start is called before the first frame update
    void Start()
    {
        inventario = FindObjectOfType<Inventario>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
            inventario.AnadirObjeto(new Botas());

        if (Input.GetKeyDown(KeyCode.I))
            inventario.AnadirObjeto(new Chaleco());

        if (Input.GetKeyDown(KeyCode.O))
            inventario.AnadirObjeto(new CristalRubi());

        if (Input.GetKeyDown(KeyCode.P))
            inventario.AnadirObjeto(new Daga());

        if (Input.GetKeyDown(KeyCode.J))
            inventario.AnadirObjeto(new Energetica());

        if (Input.GetKeyDown(KeyCode.K))
            inventario.AnadirObjeto(new PerlaRejuvenecimiento());

        if (Input.GetKeyDown(KeyCode.L))
            inventario.AnadirObjeto(new Cohete());

        if (Input.GetKeyDown(KeyCode.Semicolon)) // La ñ suele ser ; en teclados internacionales
            inventario.AnadirObjeto(new RompeCorazones());
    }
}
