using System.Threading;
using UnityEngine;

public class EstadoVerde : IEstadoSemafo
 {
    float timer = 0.0f;
    public void Entrar(SemaforoStateiMachi EstateMachi)
    {
        EstateMachi.SetLuces(true, false, false);
    }
    public void Ejecutar(SemaforoStateiMachi EstateMachi)
    {
        timer += Time.deltaTime;
        if (timer > 15f)
        {
            EstateMachi.CambiarEstado(new EstadoVerde());
        }
    }
    public void Salir(SemaforoStateiMachi EstateMachi)
    {
        timer = 0.0f;
        EstateMachi.SetLuces(false, false, false);
    }
 

}