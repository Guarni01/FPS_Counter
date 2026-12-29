using System.Collections.Generic;
using UnityEngine;

public class SpawnZone : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject NemicoPrefab;

    [Header("Punti di spawn (trascina qui i cilindri)")]
    public List<Transform> SpawnerNemici = new List<Transform>();

    // Serve per spawnare una volta sola
    private bool attivato = false;

    // Chiamato da Unity quando qualcosa entra nel trigger
    private void OnTriggerEnter(Collider other)
    {
        if (!attivato && other.CompareTag("Player"))
        {
            attivato = true;
            spawnNemici();
        }
    }

    // Crea un nemico su ogni cilindro della lista, tutti insieme
    private void spawnNemici()
    {
        foreach (Transform punto in SpawnerNemici)
        {
            Instantiate(NemicoPrefab, punto.position, punto.rotation);
        }
    }
}
