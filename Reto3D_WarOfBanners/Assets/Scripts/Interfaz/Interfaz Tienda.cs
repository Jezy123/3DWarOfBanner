using UnityEngine;
using UnityEngine.UI;


public class InterfazTienda : MonoBehaviour
{
    public GameObject[] prefabs; // Prefabs a construir
    public Transform spawnPoint; // Dónde se instanciarán los objetos

    public void Build(int prefabIndex)
    {
        Instantiate(prefabs[prefabIndex], spawnPoint.position, Quaternion.identity);
    }
}