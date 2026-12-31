using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArenaSpawnManager : MonoBehaviour
{
    // Una riga della lista: quale nemico e da quale cilindro
    [System.Serializable]
    public class Spawn
    {
        public GameObject Prefab;
        public Transform Punto;
    }

    [Header("Ondata 1: i due minion")]
    public List<Spawn> Ondata1 = new List<Spawn>();

    [Header("Ondata 2: il mini boss")]
    public List<Spawn> Ondata2 = new List<Spawn>();

    [Header("Ondata 3: eventuali minion insieme al boss")]
    public List<Spawn> Ondata3 = new List<Spawn>();

    [Header("Boss finale")]
    public GameObject BossPrefab;
    public List<Transform> SpawnerBoss = new List<Transform>();

    [Header("Porta da distruggere")]
    public GameObject Porta;

    // Nemici dell'ondata in corso
    private List<GameObject> nemiciVivi = new List<GameObject>();

    private GameObject bossAttuale;
    private bool attivato = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!attivato && other.CompareTag("Player"))
        {
            attivato = true;
            StartCoroutine(gestisciOndate());
        }
    }

    private IEnumerator gestisciOndate()
    {
        spawnOndata(Ondata1);
        yield return new WaitUntil(tuttiSconfitti);

        spawnOndata(Ondata2);
        yield return new WaitUntil(tuttiSconfitti);

        spawnOndata(Ondata3);
        spawnBoss();

        // La porta si apre quando muore il boss
        yield return new WaitUntil(() => bossAttuale == null);
        Destroy(Porta);
    }

    // Spawna tutti i nemici scritti nella lista dell'ondata
    private void spawnOndata(List<Spawn> ondata)
    {
        nemiciVivi.Clear();

        foreach (Spawn spawn in ondata)
        {
            GameObject nemico = Instantiate(spawn.Prefab, spawn.Punto.position, spawn.Punto.rotation);
            nemiciVivi.Add(nemico);
        }
    }

    // Crea il boss in uno dei suoi spawner, scelto a caso
    private void spawnBoss()
    {
        int indice = Random.Range(0, SpawnerBoss.Count);
        Transform punto = SpawnerBoss[indice];

        bossAttuale = Instantiate(BossPrefab, punto.position, punto.rotation);
    }

    // True quando tutti i nemici dell'ondata sono stati distrutti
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
