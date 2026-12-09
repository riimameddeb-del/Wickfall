using UnityEngine;

// À mettre sur le prefab de la balle.
// Le prefab a besoin de : SpriteRenderer + Rigidbody2D + Collider2D (Is Trigger coché)
// + ce script + BulletCollision.
public class Bullet : MonoBehaviour
{
    [Header("Durée de vie de la balle, en secondes")]
    public float lifeTime = 3f;

    void Awake()
    {
        // Jeu vu de dessus : la balle ne doit pas tomber
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            // Évite qu'une balle rapide traverse un mur ou un ennemi sans le toucher
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }

    void Start()
    {
        // Appelé UNE seule fois : la balle disparaît toute seule après lifeTime secondes
        Destroy(gameObject, lifeTime);
    }
}