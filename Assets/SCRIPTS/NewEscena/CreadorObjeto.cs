
using UnityEngine;

public class CreadorObjeto : MonoBehaviour
{
    [SerializeField]
    GameObject prefabRerence;

    GameObject pelotaActual;
    void Start()
    {
        pelotaActual = CrearPelota(Vector3.zero);
    }

    GameObject CrearPelota(Vector3 position)
    {
        //return Instantiate(prefabRerence, new Vector3(Random.Range(-11f, 13f), 0.4f, Random.Range(-25f, 0.0f)), Quaternion.identity);
        GameObject pelotaTiemp = Instantiate(prefabRerence, position, Quaternion.identity);
        LeanTween.scale(pelotaTiemp, Vector3.zero, 0.0f);
        LeanTween.scale(pelotaTiemp, Vector3.one, 0.25f).setEaseInElastic();
    }
    void Update()
    {
       if (Input.GetKeyUp(KeyCode.Space))
        {
            CrearPelota();
        }
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        pelotaActual.SetActive(false);
        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log("Colisiona con algo " + hit.collider.gameObject.name + "EN LA POSICION " + hit.point);
            pelotaActual.transform.position = hit.point + Vector3.up * 0.47f;
        }
        else
        {
            Debug.Log("NO HAY NADA!!");
        }
        pelotaActual.SetActive(true);
    }
}
