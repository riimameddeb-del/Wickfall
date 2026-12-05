using UnityEngine;

public class Ennemi : MonoBehaviour
{
    public float vitesse = 1.8f;
    public float rayonDetection = 4f;
    public float distanceAttaque = 1f;
    public float degats = 15f;
    public float delaiAttaque = 1f;
    public int vie = 3;

    Rigidbody2D rb;
    Cire joueur;
    Vector2 deplacement;
    float prochaineAttaque = 0f;
    bool mort = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        joueur = FindFirstObjectByType<Cire>();
    }

    void Update()
    {
        deplacement = Vector2.zero;

        // Rien ne bouge pendant la pause
        if (Time.timeScale == 0f) return;
        if (joueur == null) return;

        float distance = Vector2.Distance(transform.position, joueur.transform.position);

        // Détection : l'ennemi se dirige vers le joueur
        if (distance <= rayonDetection && distance > distanceAttaque)
        {
            deplacement = ((Vector2)joueur.transform.position - (Vector2)transform.position).normalized;
        }

        // Attaque : il enlève de la cire au joueur
        if (distance <= distanceAttaque && Time.time >= prochaineAttaque)
        {
            joueur.PerdreCire(degats);
            prochaineAttaque = Time.time + delaiAttaque;
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + deplacement * vitesse * Time.fixedDeltaTime);
    }

    public void PrendreDegats(int quantite)
    {
        if (mort) return;

        vie -= quantite;
        if (vie <= 0)
        {
            mort = true;
            AudioManager.JouerMortEnnemi();
            if (GameManager.Instance != null) GameManager.Instance.EnnemiTue();
            Destroy(gameObject);
            return;
        }

        AudioManager.JouerCoupEnnemi();
        StartCoroutine(Clignoter());
    }

    System.Collections.IEnumerator Clignoter()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rayonDetection);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanceAttaque);
    }
}