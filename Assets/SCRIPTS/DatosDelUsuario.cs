using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour

{
    public string nombre;
    public int edad;
    public float estatura;
    public bool esDonante;

    void Start()
    {
        string esONoDonante = esDonante ? "verdad" : "mentira";
        Debug.Log("Mi nombre es " + nombre + ", tengo " + edad + ", mido " + estatura + " metros y es " + esONoDonante + " que soy donante de órganos.");
    }
}