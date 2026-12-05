using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Cire : MonoBehaviour
{
    public float cireMax = 100f;
    public float cire = 100f;

    public int objetsRamasses = 0;
    public int objetsTotal = 5;

    public Vector3 pointDeControle;

    public Light2D lumiere;
    public float rayonMin = 1.5f;
    public float rayonMax = 6f;
    public float intensiteMin = 0.5f;
    public float intensiteMax = 1.2f;

    [Header("Effet quand le golem est touché")]
    public Color couleurDegats = new Color(1f, 0.25f, 0.25f);
    public float dureeEffetDegats = 0.15f;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Color couleurNormale;
    Coroutine effetEnCours;
    bool mort = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) couleurNormale = sr.color;
    }

    void Start()
    {
        cire = cireMax;
        pointDeControle = transform.position;
        MettreAJourLumiere();
    }

    public void PerdreCire(float quantite)
    {
        if (mort) return;

        cire = Mathf.Clamp(cire - quantite, 0f, cireMax);
        MettreAJourLumiere();

        // Effet rouge à chaque coup reçu
        if (sr != null)
        {
            if (effetEnCours != null) StopCoroutine(effetEnCours);
            effetEnCours = StartCoroutine(EffetDegats());
        }

        if (cire <= 0f) Mourir();
        else AudioManager.JouerDegatsJoueur();
    }

    public void RecupererCire(float quantite)
    {
        if (mort) return;

        cire = Mathf.Clamp(cire + quantite, 0f, cireMax);
        MettreAJourLumiere();
    }

    IEnumerator EffetDegats()
    {
        sr.color = couleurDegats;
        yield return new WaitForSeconds(dureeEffetDegats);
        sr.color = couleurNormale;
        effetEnCours = null;
    }

    void Mourir()
    {
        AudioManager.JouerMortJoueur();

        if (GameManager.Instance != null)
        {
            mort = true;
            GameManager.Instance.Perdre();
            return;
        }

        // Sans GameManager : retour au dernier brasero
        transform.position = pointDeControle;
        if (rb != null) rb.position = pointDeControle;
        cire = cireMax;
        MettreAJourLumiere();
    }

    void MettreAJourLumiere()
    {
        if (lumiere == null) return;
        float t = cire / cireMax;
        lumiere.pointLightOuterRadius = Mathf.Lerp(rayonMin, rayonMax, t);
        lumiere.intensity = Mathf.Lerp(intensiteMin, intensiteMax, t);
    }
}