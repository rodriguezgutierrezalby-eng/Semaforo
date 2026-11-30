using UnityEngine;

public class SemaforoStateiMachi : MonoBehaviour
{
    [SerializeField]
    public GameObject luzRoja, luzAmarilla, luzVerde;

    IEstadoSemafo estadoActualSemaforo;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CambiarEstado(new EstadoRojo());
        CambiarEstado(new EstadoVerde());
    }

    // Update is called once per frame
    void Update()
    {
        if (estadoActualSemaforo != null)
        {
            estadoActualSemaforo.Ejecutar(this);
        }
    }
    public void CambiarEstado(IEstadoSemafo nuevoEstado)
    {
        if (estadoActualSemaforo != null)
        {
            estadoActualSemaforo.Salir(this);
        }
        estadoActualSemaforo = nuevoEstado;
        estadoActualSemaforo.Entrar(this);

    }


    public void SetLuces(bool verde, bool naranja, bool rojo)
    {
        luzVerde.SetActive(verde);
        luzAmarilla.SetActive(naranja);
        luzRoja.SetActive(rojo);
    }

    

}