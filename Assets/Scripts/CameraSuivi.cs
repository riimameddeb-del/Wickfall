using UnityEngine;

public class CameraSuivi : MonoBehaviour
{
    [Header("Le personnage à suivre (laisse vide : trouvé tout seul)")]
    public Transform cible;

    [Header("Zoom : plus la valeur est petite, plus la caméra est proche")]
    public float tailleCamera = 3f;

    [Header("Décalage pour centrer sur le corps du golem")]
    public Vector2 decalage = new Vector2(0f, 0.5f);

    [Header("Douceur du suivi (plus grand = plus rapide)")]
    public float douceur = 8f;

    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam != null && cam.orthographic) cam.orthographicSize = tailleCamera;

        if (cible == null)
        {
            JoueurDeplacement j = FindFirstObjectByType<JoueurDeplacement>();
            if (j != null) cible = j.transform;
        }

        // Démarre directement sur le joueur
        if (cible != null)
        {
            transform.position = new Vector3(cible.position.x + decalage.x,
                                             cible.position.y + decalage.y,
                                             transform.position.z);
        }
    }

    void LateUpdate()
    {
        if (cible == null) return;

        Vector3 voulue = new Vector3(cible.position.x + decalage.x,
                                     cible.position.y + decalage.y,
                                     transform.position.z);

        float t = 1f - Mathf.Exp(-douceur * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, voulue, t);
    }
}