using UnityEngine;

public class SemaforoEnum : MonoBehaviour
{
   public enum EstadoEnumSemaforo
    {
        enRojo,
        enVerde,
        enAmarillo
    }

    [SerializeField]
    EstadoEnumSemaforo estadoSemaforo = EstadoEnumSemaforo.enRojo;

    float timer = 0.0f;

    [SerializeField]
    GameObject luzRoja, luzVerde, luzAmarillo;

    // Update is called once per frame
    void Update()
    {
      switch (estadoSemaforo)
        {
            case EstadoEnumSemaforo.enRojo:
                EjecutarSemaforoRojo();
                break;

            case EstadoEnumSemaforo.enAmarillo:
                 EjecutarSemaforoAmarillo();
                break;           
            case EstadoEnumSemaforo.enVerde:
                EjecutarSemaforoVerde();
                break;
             


        }
    }
   void SetLuces(bool verde, bool naranja, bool rojo)
    {
        luzVerde.SetActive(verde);
        luzAmarillo.SetActive(naranja);
        luzRoja.SetActive(rojo);

    }
    
    
    
    void EjecutarSemaforoRojo()
    {
        if (timer > 10.0f)
        {
            //PONER LUZ VERDE
            estadoSemaforo = EstadoEnumSemaforo.enVerde;
            SetLuces(true, false, false);
            timer = 0;
        }    

    }
    void EjecutarSemaforoAmarillo()
    {
        if (timer > 2f)
        {
            estadoSemaforo = EstadoEnumSemaforo.enRojo;
            SetLuces(false, false, true);
            timer = 0; 
        }
    }
    void EjecutarSemaforoVerde()
    {
        if (timer > 15f )
        {
            estadoSemaforo = EstadoEnumSemaforo.enAmarillo;
            SetLuces(false, true, false);
            timer = 0f;
        }
    }


}
