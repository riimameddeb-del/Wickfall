using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// À mettre sur un objet de la scène du menu (par exemple le Canvas).
// Les fonctions publiques se branchent sur les boutons (On Click).
public class MenuPrincipal : MonoBehaviour
{
    [Header("Nom de la scène de jeu (premier niveau)")]
    [SerializeField] private string nomSceneJeu = "Jeu";

    [Header("Bouton Continue (grisé s'il n'y a pas de sauvegarde)")]
    [SerializeField] private Button boutonContinuer;

    [Header("Panneau des options")]
    [SerializeField] private GameObject panneauOptions;

    [Header("Slider du volume de la musique")]
    [SerializeField] private Slider sliderMusique;

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.volume = 1f; // plus de réglage global : seule la musique change

        if (boutonContinuer != null)
            boutonContinuer.interactable = PlayerPrefs.HasKey(GameManager.CleSauvegarde);

        // Le slider affiche le volume déjà choisi (sans déclencher de changement)
        if (sliderMusique != null)
            sliderMusique.SetValueWithoutNotify(AudioManager.VolumeMusiqueJoueur);
    }

    // Nouvelle partie : premier niveau
    public void Jouer()
    {
        PlayerPrefs.DeleteKey(GameManager.CleSauvegarde);
        FonduScene.ChargerScene(nomSceneJeu);
    }

    // Reprend au dernier niveau atteint
    public void Continuer()
    {
        int index = PlayerPrefs.GetInt(GameManager.CleSauvegarde, -1);

        if (index < 1 || index >= SceneManager.sceneCountInBuildSettings)
        {
            FonduScene.ChargerScene(nomSceneJeu);
            return;
        }

        string nom = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(index));
        FonduScene.ChargerScene(nom);
    }

    public void OuvrirOptions()
    {
        if (panneauOptions != null) panneauOptions.SetActive(true);
    }

    public void FermerOptions()
    {
        if (panneauOptions != null) panneauOptions.SetActive(false);
    }

    // Branchée sur le slider (On Value Changed, Dynamic float)
    public void ChangerVolume(float valeur)
    {
        AudioManager.ChangerVolumeMusique(valeur);
    }

    public void Quitter()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}