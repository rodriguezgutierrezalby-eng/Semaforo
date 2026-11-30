public interface IEstadoSemafo
{
    void Entrar(SemaforoStateiMachi semaforo);
    void Ejecutar(SemaforoStateiMachi semaforo);
    void Salir(SemaforoStateiMachi semaforo);
}