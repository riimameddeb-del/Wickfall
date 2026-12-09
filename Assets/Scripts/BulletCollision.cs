using UnityEngine;

// À mettre sur le prefab de la balle (avec Bullet).
// Le Collider2D de la balle doit avoir "Is Trigger" coché.
// Les ennemis doivent avoir le tag "Enemy".
public class BulletCollision : MonoBehaviour
{
    [Header("Dégâts infligés à un ennemi")]
    public int degats = 1;

    bool dejaTouche = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Une balle ne touche qu'une seule chose
        if (dejaTouche) return;

        // Ennemi touché (reconnu grâce au tag "Enemy")
        if (collision.CompareTag("Enemy"))
        {
            dejaTouche = true;

            // On passe par la vie de l'ennemi : le son, le clignotement
            // et le compteur du GameManager (victoire) fonctionnent
            Ennemi ennemi = collision.GetComponent<Ennemi>();
            if (ennemi != null) ennemi.PrendreDegats(degats);
            else Destroy(collision.gameObject); // ennemi sans script Ennemi

            Destroy(gameObject); // Détruit la balle
            return;
        }

        // La balle ignore le golem qui l'a tirée
        if (collision.GetComponent<Cire>() != null) return;

        // Les triggers (gouttes, braseros, autres balles) sont traversés.
        // Un vrai obstacle (mur, décor) arrête la balle.
        if (!collision.isTrigger)
        {
            dejaTouche = true;
            Destroy(gameObject);
        }
    }
}