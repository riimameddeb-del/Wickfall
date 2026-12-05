using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GoutteLueur : MonoBehaviour
{
    [Header("Lumière de la goutte (trouvée toute seule si vide)")]
    public Light2D lumiere;

    [Header("Pulsation de la lumière")]
    public float intensiteMin = 0.5f;
    public float intensiteMax = 1.1f;
    public float rayonMin = 1.2f;
    public float rayonMax = 2f;
    public float vitessePulsation = 2.5f;

    [Header("Petit flottement de la goutte")]
    public float amplitudeFlottement = 0.06f;
    public float vitesseFlottement = 2f;

    float decalage;
    Vector3 positionDepart;

    void Start()
    {
        // Chaque goutte a un rythme légèrement différent
        decalage = Random.Range(0f, 10f);
        positionDepart = transform.position;

        if (lumiere == null) lumiere = GetComponentInChildren<Light2D>();
    }

    void Update()
    {
        float t = (Mathf.Sin((Time.time + decalage) * vitessePulsation) + 1f) / 2f;

        if (lumiere != null)
        {
            lumiere.intensity = Mathf.Lerp(intensiteMin, intensiteMax, t);
            lumiere.pointLightOuterRadius = Mathf.Lerp(rayonMin, rayonMax, t);
        }

        float flottement = Mathf.Sin((Time.time + decalage) * vitesseFlottement) * amplitudeFlottement;
        transform.position = positionDepart + Vector3.up * flottement;
    }
}