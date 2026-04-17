using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculos : MonoBehaviour
{
    public int num1;
    public int num2;
    private int resultado;

    void Start()
    {
        resultado = num1 + num2;
        Debug.Log("Resultado: " + resultado);
    }
}
