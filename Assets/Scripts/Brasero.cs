using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Brasero : MonoBehaviour
{
    public Sprite spriteAllume;
    public Light2D lumiere;
    public float cireRendue = 100f;

    bool allume = false;

    void Start()
    {
        if (lumiere != null) lumiere.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Cire c = other.GetComponent<Cire>();
        if (c == null) return;

        c.RecupererCire(cireRendue);
        c.pointDeControle = transform.position + Vector3.down * 1f;

        if (!allume)
        {
            allume = true;
            GetComponent<SpriteRenderer>().sprite = spriteAllume;
            if (lumiere != null) lumiere.enabled = true;
            AudioManager.JouerBrasero();
            if (GameManager.Instance != null) GameManager.Instance.BraseroAllume();
        }
    }
}