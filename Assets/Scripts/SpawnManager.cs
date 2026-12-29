using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject NemicoPrefab;
    public GameObject BossPrefab;

    [Header("Punti di spawn (trascina qui i cilindri)")]
    public List<Transform> SpawnerNemici = new List<Transform>();
    public List<Transform> SpawnerBoss = new List<Transform>();

    [Header("Porta da distruggere")]
    public GameObject Porta;

    // Nemici dell'ondata in corso
    private List<GameObject> nemiciVivi = new List<GameObject>();

    // Il boss spawnato nella terza ondata
    private GameObject bossAttuale;

    // Serve per far partire le ondate una volta sola
    private bool attivato = false;

    // Chiamato da Unity quando qualcosa entra nel trigger
    private void OnTriggerEnter(Collider other)
    {
        if (!attivato && other.CompareTag("Player"))
        {
            attivato = true;
            StartCoroutine(gestisciOndate());
        }
    }

    // Gestisce le tre ondate, una dopo l'altra
    private IEnumerator gestisciOndate()
    {
        // Prima ondata: 2 nemici
        spawnNemici(2);
        yield return new WaitUntil(tuttiSconfitti);

        // Seconda ondata: 4 nemici
        spawnNemici(4);
        yield return new WaitUntil(tuttiSconfitti);

        // Terza ondata: 6 nemici + boss
        spawnNemici(6);
        spawnBoss();

        // Aspetta la morte del boss (un oggetto distrutto risulta null)
        yield return new WaitUntil(() => bossAttuale == null);

        // Apre la porta
        Destroy(Porta);
    }

    // Crea i nemici in spawner scelti a caso
    private void spawnNemici(int quantita)
    {
        nemiciVivi.Clear();

        // Copia della lista, per non usare subito due volte lo stesso cilindro
        List<Transform> disponibili = new List<Transform>(SpawnerNemici);

        for (int i = 0; i < quantita; i++)
        {
            // Se i cilindri sono finiti, ricomincia da capo
            if (disponibili.Count == 0)
            {
                disponibili.AddRange(SpawnerNemici);
            }

            int indice = Random.Range(0, disponibili.Count);
            Transform punto = disponibili[indice];
            disponibili.RemoveAt(indice);

            GameObject nemico = Instantiate(NemicoPrefab, punto.position, punto.rotation);
            nemiciVivi.Add(nemico);
        }
    }

    // Crea il boss in uno dei suoi spawner
    private void spawnBoss()
    {
        int indice = Random.Range(0, SpawnerBoss.Count);
        Transform punto = SpawnerBoss[indice];

        bossAttuale = Instantiate(BossPrefab, punto.position, punto.rotation);
    }

    // Restituisce true quando tutti i nemici dell'ondata sono stati distrutti
    private bool tuttiSconfitti()
    {
        foreach (GameObject nemico in nemiciVivi)
        {
            if (nemico != null)
            {
                return false;
            }
        }

        return true;
    }
}
