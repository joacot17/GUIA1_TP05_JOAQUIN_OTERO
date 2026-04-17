using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DeclaracionDeVariables : MonoBehaviour
{
    void Start()
    {
        int entero = 10;
        float flotante = 3.14f;
        string texto = "Hola Unity";
        bool booleano = true;

        Debug.Log("Int: " + entero);
        Debug.Log("Float: " + flotante);
        Debug.Log("String: " + texto);
        Debug.Log("Bool: " + booleano);
    }
}