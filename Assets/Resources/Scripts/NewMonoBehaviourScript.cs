using UnityEngine;

public class ControladorMenu : MonoBehaviour
{
    public GameObject panel;
    public bool estaEncendido;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panel.SetActive(false);
    }

    // Update is called once per frame
    public void ControlPanel()
    {
        //Condicio, == es comparacion
        if (estaEncendido == false)
        {
            //Accion, esignifica asignacion
            estaEncendido = true;
            //Enciende el panel
            panel.SetActive(true);
            //lanzo el mensaje
            Debug.Log("he abierto el menu");
        }
        else
        {
            //Accion, esignifica asignacion
            estaEncendido = false;
            //Enciende el panel
            panel.SetActive(false);
            //lanzo el mensaje
            Debug.Log("he cerrado el menu");
        }
    }

}