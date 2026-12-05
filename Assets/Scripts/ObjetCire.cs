using UnityEngine;

public class ObjetCire : MonoBehaviour
{
    public float quantite = 25f;

    void OnTriggerEnter2D(Collider2D other)
    {
        Cire c = other.GetComponent<Cire>();
        if (c == null) return;

        c.RecupererCire(quantite);
        c.objetsRamasses++;
        AudioManager.JouerGoutte();
        Destroy(gameObject);
    }
}