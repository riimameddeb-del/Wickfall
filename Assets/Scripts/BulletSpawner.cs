using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// À mettre sur le golem (le même objet que JoueurDeplacement et Cire).
// Touche F (ou gâchette droite de la manette) : joue l'animation Tir_Cote
// et tire vers la gauche ou la droite, du côté où regarde le golem.
public class BulletSpawner : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    [Tooltip("Objet vide enfant du Joueur, placé au bout du canon (côté droit). Laisse vide pour utiliser Position Canon.")]
    public Transform firePoint;
    public float bulletSpeed = 10f;

    [Header("Temps minimum entre deux tirs, en secondes")]
    public float delaiTir = 0.5f;

    [Header("Moment du flash dans l'animation (la balle part à cet instant)")]
    public float delaiAvantBalle = 0.2f;

    [Header("Position du canon si pas de firePoint (côté droit)")]
    public Vector2 positionCanon = new Vector2(0.6f, 0.4f);

    JoueurDeplacement mouvement;
    float prochainTir = 0f;

    void Awake()
    {
        mouvement = GetComponent<JoueurDeplacement>();
    }

    void Update()
    {
        // Pas de tir pendant la pause ni sur l'écran de victoire / défaite
        if (Time.timeScale == 0f) return;

        // Pas de tir pendant un coup d'épée ou un autre tir
        if (mouvement != null && mouvement.enAttaque) return;

        bool appuie = false;

        var clavier = Keyboard.current;
        if (clavier != null && clavier.fKey.wasPressedThisFrame) appuie = true;

        var manette = Gamepad.current;
        if (manette != null && manette.rightTrigger.wasPressedThisFrame) appuie = true;

        if (appuie && Time.time >= prochainTir)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("BulletSpawner : aucun prefab de balle branché.");
            return;
        }

        prochainTir = Time.time + delaiTir;

        // Seulement gauche ou droite
        bool droite = mouvement == null || mouvement.FaceDroite;

        if (mouvement != null) mouvement.JouerTir();
        StartCoroutine(TirerApres(droite));
    }

    IEnumerator TirerApres(bool droite)
    {
        // On attend le flash de l'animation avant de faire partir la balle
        yield return new WaitForSeconds(delaiAvantBalle);

        float sens = droite ? 1f : -1f;
        Vector2 direction = new Vector2(sens, 0f);
        // Le golem se retourne avec flipX (son Transform ne tourne pas) :
        // on prend la position du firePoint côté droit, et on l'inverse pour la gauche
        Vector2 canon = positionCanon;
        if (firePoint != null) canon = firePoint.position - transform.position;
        Vector2 depart = (Vector2)transform.position + new Vector2(Mathf.Abs(canon.x) * sens, canon.y);

        // Le sprite de la balle regarde vers la droite : on le retourne pour la gauche
        Quaternion rotation = droite ? Quaternion.identity : Quaternion.Euler(0f, 0f, 180f);

        // Son du tir, au moment du flash
        AudioManager.JouerTir();

        // Clone et fait apparaître la balle
        GameObject bullet = Instantiate(bulletPrefab, depart, rotation);

        // Mouvement
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * bulletSpeed;
        }
    }

    // Montre le bout du canon dans la Scene (objet sélectionné)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 p = transform.position;
        Vector2 canon = firePoint != null ? (Vector2)(firePoint.position - p) : positionCanon;
        Gizmos.DrawWireSphere(p + new Vector3(Mathf.Abs(canon.x), canon.y, 0f), 0.08f);
        Gizmos.DrawWireSphere(p + new Vector3(-Mathf.Abs(canon.x), canon.y, 0f), 0.08f);
    }
}