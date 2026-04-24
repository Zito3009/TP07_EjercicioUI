using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Ej07_Decrementar : MonoBehaviour
{
    public TMP_InputField input_IngresoNumero;
    public TextMeshProUGUI txt_ResultadoCalculo;
    int numero;
    int CantidadDeClicks;

    // Start is called before the first frame update
    void Start()
    {
        txt_ResultadoCalculo.gameObject.SetActive(false);
    }

    public void ShowResults(){
        if((numero-CantidadDeClicks) > 0){
            CantidadDeClicks = CantidadDeClicks + 1;
            txt_ResultadoCalculo.gameObject.SetActive(true);
            txt_ResultadoCalculo.text = "El resultado del decrecimiento es: " + (numero - CantidadDeClicks).ToString();
        }
        numero = int.Parse(input_IngresoNumero.text);
    }
}
