
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using Unity.AI.Navigation;

public class NavMeshRebuilder : MonoBehaviour
{
    public NavMeshSurface surface;

    public void RebuildNavMeshAsync()
    {
        StartCoroutine(RebakeCoroutine());
    }

    private IEnumerator RebakeCoroutine()
    {
        // Esperar 1 frame antes del rebake
        yield return null;

        surface.BuildNavMesh(); // Síncrono, pero ya fuera del evento inmediato
    }
}
