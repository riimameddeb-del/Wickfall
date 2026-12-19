using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Clé de la sauvegarde (utilisée aussi par le menu principal)
    public const string CleSauvegarde = "NiveauSauvegarde";

    [Header("Panneaux (cachés automatiquement au départ)")]
    [SerializeField] private GameObject panneauPause;
    [SerializeField] private GameObject panneauGagne;
    [SerializeField] private GameObject panneauPerdu;

    [Header("Bouton pause (en haut à droite)")]
    [SerializeField] private GameObject boutonPause;

    [Header("Texte des objectifs (ennemis et braseros)")]
    [SerializeField] private TMP_Text texteObjectifs;

    private int ennemisTotal, ennemisTues;
    private int braserosTotal, braserosAllumes;
    private bool enPause;
    private bool fini;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (panneauPause != null) panneauPause.SetActive(false);
        if (panneauGagne != null) panneauGagne.SetActive(false);
        if (panneauPerdu != null) panneauPerdu.SetActive(false);
        if (boutonPause != null) boutonPause.SetActive(true);

        // Sauvegarde : on retient le niveau atteint (la scène 0 est le menu)
        int indexActuel = SceneManager.GetActiveScene().buildIndex;
        if (indexActuel > 0)
        {
            PlayerPrefs.SetInt(CleSauvegarde, indexActuel);
            PlayerPrefs.Save();
        }

        // Le niveau compte tout seul ce qu'il y a dans la scène
        ennemisTotal = FindObjectsByType<Ennemi>(FindObjectsSortMode.None).Length;
        braserosTotal = FindObjectsByType<Brasero>(FindObjectsSortMode.None).Length;
        MettreAJourTexte();
    }

    void Update()
    {
        if (fini) return;

        var clavier = Keyboard.current;
        if (clavier == null) return;

        if (clavier.escapeKey.wasPressedThisFrame)
        {
            if (enPause) Reprendre();
            else Pause();
        }
    }

    // ---------- Objectifs ----------

    public void EnnemiTue()
    {
        ennemisTues++;
        Verifier();
    }

    public void BraseroAllume()
    {
        braserosAllumes++;
        Verifier();
    }

    private void Verifier()
    {
        MettreAJourTexte();

        if (!fini && ennemisTues >= ennemisTotal && braserosAllumes >= braserosTotal)
        {
            fini = true;

            // Progression : ce niveau est terminé (numéro = index dans Build Profiles)
            if (PlayerDataManager.Instance != null)
                PlayerDataManager.Instance.NiveauTermine(SceneManager.GetActiveScene().buildIndex);

            Invoke(nameof(Gagner), 1f); // petite pause avant l'écran de victoire
        }
    }

    private void MettreAJourTexte()
    {
        if (texteObjectifs == null) return;
        texteObjectifs.text = "Ennemis : " + ennemisTues + " / " + ennemisTotal +
                              "\nBraseros : " + braserosAllumes + " / " + braserosTotal;
    }

    // ---------- Victoire et défaite ----------

    private void Gagner()
    {
        enPause = false;
        if (panneauPause != null) panneauPause.SetActive(false);
        if (boutonPause != null) boutonPause.SetActive(false);
        if (panneauGagne != null) panneauGagne.SetActive(true);
        Time.timeScale = 0f;
    }

    // Appelée par le script Cire quand il n'y a plus de cire
    public void Perdre()
    {
        if (fini) return;
        fini = true;
        CancelInvoke();

        enPause = false;
        if (panneauPause != null) panneauPause.SetActive(false);
        if (boutonPause != null) boutonPause.SetActive(false);
        if (panneauPerdu != null) panneauPerdu.SetActive(true);
        Time.timeScale = 0f;
    }

    // ---------- Pause ----------

    public void Pause()
    {
        if (fini) return;
        enPause = true;
        Time.timeScale = 0f;
        if (panneauPause != null) panneauPause.SetActive(true);
    }

    public void Reprendre()
    {
        enPause = false;
        Time.timeScale = 1f;
        if (panneauPause != null) panneauPause.SetActive(false);
    }

    // ---------- Changements de scène (à brancher sur les boutons) ----------

    public void Rejouer()
    {
        Time.timeScale = 1f;
        FonduScene.ChargerScene(SceneManager.GetActiveScene().name);
    }

    public void NiveauSuivant()
    {
        Time.timeScale = 1f;
        int suivant = SceneManager.GetActiveScene().buildIndex + 1;

        // Dernier niveau terminé : la partie est finie, on efface la sauvegarde et on retourne au menu
        if (suivant >= SceneManager.sceneCountInBuildSettings)
        {
            PlayerPrefs.DeleteKey(CleSauvegarde);
            PlayerPrefs.Save();
            FonduScene.ChargerScene(NomScene(0));
        }
        else
        {
            FonduScene.ChargerScene(NomScene(suivant));
        }
    }

    public void RetourMenu()
    {
        Time.timeScale = 1f;
        FonduScene.ChargerScene(NomScene(0)); // le menu est la scène 0 du Build Profiles
    }

    private string NomScene(int indexBuild)
    {
        return System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(indexBuild));
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        if (Instance == this) Instance = null;
    }
}