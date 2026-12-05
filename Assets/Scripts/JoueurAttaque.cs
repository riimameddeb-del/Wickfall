using UnityEngine;
using UnityEngine.InputSystem;

public class JoueurAttaque : MonoBehaviour
{
    public int degats = 1;
    public float portee = 0.8f;
    public float rayonAttaque = 0.8f;
    public float delai = 0.5f;

    JoueurDeplacement mouvement;
    float prochaineAttaque = 0f;

    void Awake()
    {
        mouvement = GetComponent<JoueurDeplacement>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        var clavier = Keyboard.current;
        if (clavier == null) return;

        if (clavier.spaceKey.wasPressedThisFrame && Time.time >= prochaineAttaque && !mouvement.enAttaque)
        {
            Attaquer();
        }
    }

    Vector2 CentreAttaque()
    {
        return (Vector2)transform.position + Vector2.up * 0.4f + mouvement.regard * portee;
    }

    void Attaquer()
    {
        prochaineAttaque = Time.time + delai;
        mouvement.JouerAttaque();
        AudioManager.JouerAttaque();

        Collider2D[] touches = Physics2D.OverlapCircleAll(CentreAttaque(), rayonAttaque);
        foreach (Collider2D t in touches)
        {
            Ennemi e = t.GetComponent<Ennemi>();
            if (e != null) e.PrendreDegats(degats);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (mouvement == null) mouvement = GetComponent<JoueurDeplacement>();
        if (mouvement == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(CentreAttaque(), rayonAttaque);
    }
}