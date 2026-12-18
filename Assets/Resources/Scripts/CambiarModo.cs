using UnityEngine;
using System.Collections;

public class CambiarModo : MonoBehaviour
{
    // Referencia al script ModoAutomatico
    public ModoAutomatico SModoAuto;

    public bool flag2 = false;

    public GameObject botonAuto;
    public GameObject botonManual;
    public GameObject botonRojo;
    public GameObject botonAmarillo;
    public GameObject botonVerde;


    // CAMBIAR A MODO MANUAL
    public void CambiarManual()
    {
        Debug.Log("Cambiando a modo manual");

        // Detener las corrutinas del modo automatico
        SModoAuto.StopAllCoroutines();

        // Desactivar modo automatico
        SModoAuto.flag = false;

        // Cambiar a rojo
        SModoAuto.CambiarRojo();

        // Mostrar botones correspondientes
        botonManual.SetActive(false);
        botonAmarillo.SetActive(true);

        botonAuto.SetActive(false);

        botonRojo.SetActive(true);
        botonVerde.SetActive(true);

        flag2 = false;
    }


    // CAMBIAR A MODO AUTOMATICO
    public void CambiarAuto()
    {
        if (flag2 == false)
        {
            Debug.Log("Cambiando a modo automatico");

            // Cambiar a rojo
            SModoAuto.CambiarRojo();

            // Activar modo automatico
            SModoAuto.flag = false;

            // Configurar botones
            botonManual.SetActive(false);
            botonAuto.SetActive(true);

            botonRojo.SetActive(false);
            botonAmarillo.SetActive(false);
            botonVerde.SetActive(false);

            flag2 = true;
        }
    }
}
