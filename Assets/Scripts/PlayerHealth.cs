using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;

    [Header("Danni")]
    public int DannoDamage = 10;
    public int DannoTroll = 30;
    public int DannoPirateBullets = 10;
    public int DannoPirateBossBullets = 20;
    public int DannoMegaBoss = 60;

 void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Damage")
        {
            DecreaseHealth(DannoDamage);
        }
        if(collision.gameObject.tag == "Troll")
        {
            DecreaseHealth(DannoTroll);
        }
        if(collision.gameObject.tag == "PirateBulets")
        {
            DecreaseHealth(DannoPirateBullets);
        }
        if(collision.gameObject.tag == "PirateBossBullets")
        {
            DecreaseHealth(DannoPirateBossBullets);
        }
        if(collision.gameObject.tag == "MEGABOSS")
        {
            DecreaseHealth(DannoMegaBoss);
        }
    }
    
void DecreaseHealth(int decreaseAmount)
    {
        health -= decreaseAmount;
        PlayerLook.Instance.AddShake(0.1f, 0.25f);
        UIManager.Instance.InstantiateHitUI();
        if(health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
       Time.timeScale = 0f;
    }


}
