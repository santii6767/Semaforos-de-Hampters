using UnityEngine;
using System.Collections;

public class ModoAutomatico : MonoBehaviour
{
    public GameObject[] BloquesColores;
    public bool flag;

    //Corrutina, normalmente private
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarRojo();
    yield return new WaitForSeconds(2.5f);
    CambiarAmarillo();
    yield return new WaitForSeconds(2.5f);
    CambiarVerde();
    yield return new WaitForSeconds(2.5f);
    RotarAutomatico();
        flag = false;
    }
//Función que llame a la corrutina
public void RotarAutomatico()
{
    if (flag == false)
        {
            StartCoroutine(CorrutinaRotarAutomatico());
            flag = true;
        }
    
}


public void CambiarRojo()
{
    //enciendo el índice 0 del array de bloques, que es el rojo
    BloquesColores[0].SetActive(true);
    //Aoago los índices 1 y 2 del array de bloques, que son el amarillo y el verde
    BloquesColores[1].SetActive(false);
    BloquesColores[2].SetActive(false);
}
public void CambiarAmarillo()
{
    BloquesColores[0].SetActive(false);
    BloquesColores[1].SetActive(true);
    BloquesColores[2].SetActive(false);

}
public void CambiarVerde()
{
    BloquesColores[0].SetActive(false);
    BloquesColores[1].SetActive(false);
    BloquesColores[2].SetActive(true);

}

}