using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Troll : MonoBehaviour
{
    [Header("Movimento")]
    public float Velocita = 3f;

    [Header("Attacco")]
    public float ForzaSpintaPlayer = 8f;
    public float ForzaSpintaTroll = 5f;
    public float DurataStordimento = 0.5f;

    private Rigidbody rb;
    private Transform player;

    // Fino a questo momento il troll non cammina (sta subendo la spinta)
    private float fineStordimento = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Evita che la capsula si ribalti
        rb.freezeRotation = true;

        // I troll vengono spawnati, quindi cercano il player da soli
        GameObject oggettoPlayer = GameObject.FindGameObjectWithTag("Player");

        if (oggettoPlayer != null)
        {
            player = oggettoPlayer.transform;
        }
    }

    // FixedUpdate si usa per la fisica
    private void FixedUpdate()
    {
        if (player == null || Time.time < fineStordimento)
        {
            return;
        }

        Vector3 direzione = player.position - transform.position;
        direzione.y = 0f;
        direzione.Normalize();

        // Mantiene la velocità verticale, così la gravità funziona
        // (prima di Unity 6 scrivi "velocity" al posto di "linearVelocity")
        Vector3 nuovaVelocita = direzione * Velocita;
        nuovaVelocita.y = rb.linearVelocity.y;
        rb.linearVelocity = nuovaVelocita;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            attacca(collision.gameObject);
        }
    }

    // Spinge entrambi indietro (il danno lo gestisce PlayerHealth con il tag "Damage")
    private void attacca(GameObject bersaglio)
    {
        // Direzione dal troll verso il player
        Vector3 direzione = bersaglio.transform.position - transform.position;
        direzione.y = 0f;
        direzione.Normalize();

        Rigidbody rbPlayer = bersaglio.GetComponent<Rigidbody>();

        if (rbPlayer != null)
        {
            rbPlayer.AddForce(direzione * ForzaSpintaPlayer, ForceMode.Impulse);
        }

        // Il troll viene spinto dalla parte opposta
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(-direzione * ForzaSpintaTroll, ForceMode.Impulse);

        fineStordimento = Time.time + DurataStordimento;
    }
}
