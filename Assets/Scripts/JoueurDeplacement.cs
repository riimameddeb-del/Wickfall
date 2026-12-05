using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class JoueurDeplacement : MonoBehaviour
{
    public float vitesse = 3f;
    public bool profilRegardeAGauche = true;
    public Vector2 regard = Vector2.down;
    public float dureeAttaque = 0.25f;

    [Header("Durée de l'animation de tir (Tir_Cote), en secondes")]
    public float dureeTir = 0.45f;

    [HideInInspector] public bool enAttaque = false;

    // Dernier côté vers lequel le golem a marché (sert pour le tir gauche / droite)
    public bool FaceDroite { get { return faceDroite; } }

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    Vector2 direction;
    string etatActuel = "";
    bool faceDroite = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (enAttaque)
        {
            direction = Vector2.zero;
            return;
        }

        direction = Vector2.zero;

        var clavier = Keyboard.current;
        if (clavier != null)
        {
            if (clavier.leftArrowKey.isPressed || clavier.aKey.isPressed) direction.x -= 1;
            if (clavier.rightArrowKey.isPressed || clavier.dKey.isPressed) direction.x += 1;
            if (clavier.upArrowKey.isPressed || clavier.wKey.isPressed) direction.y += 1;
            if (clavier.downArrowKey.isPressed || clavier.sKey.isPressed) direction.y -= 1;
        }

        var manette = Gamepad.current;
        if (manette != null && direction == Vector2.zero)
        {
            direction = manette.leftStick.ReadValue();
        }

        direction = direction.normalized;

        if (direction != Vector2.zero)
        {
            string etat;
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                etat = "Marche_Cote";
                sr.flipX = (direction.x > 0) == profilRegardeAGauche;
                regard = new Vector2(Mathf.Sign(direction.x), 0);
                faceDroite = direction.x > 0;
            }
            else
            {
                etat = direction.y > 0 ? "Marche_Haut" : "Marche_Bas";
                sr.flipX = false;
                regard = new Vector2(0, Mathf.Sign(direction.y));
            }

            if (etat != etatActuel)
            {
                anim.Play(etat);
                etatActuel = etat;
            }
            anim.speed = 1;
        }
        else
        {
            anim.speed = 0;
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + direction * vitesse * Time.fixedDeltaTime);
    }

    // Coup d'épée
    public void JouerAttaque()
    {
        if (!enAttaque) StartCoroutine(ActionRoutine("Attaque_Cote", dureeAttaque));
    }

    // Tir (appelée par BulletSpawner)
    public void JouerTir()
    {
        if (!enAttaque) StartCoroutine(ActionRoutine("Tir_Cote", dureeTir));
    }

    // Joue une animation de côté (épée ou tir), bloque le golem pendant ce temps,
    // puis revient à l'animation d'avant
    IEnumerator ActionRoutine(string etatAction, float duree)
    {
        enAttaque = true;
        direction = Vector2.zero;

        string etatAvant = etatActuel;
        bool flipAvant = sr.flipX;

        // Les images d'attaque et de tir regardent vers la droite
        sr.flipX = !faceDroite;
        anim.speed = 1;
        anim.Play(etatAction, 0, 0f); // repart toujours du début
        etatActuel = etatAction;

        yield return new WaitForSeconds(duree);

        sr.flipX = flipAvant;
        if (etatAvant != "")
        {
            anim.Play(etatAvant);
            anim.Update(0f);
        }
        etatActuel = etatAvant;
        enAttaque = false;
    }
}