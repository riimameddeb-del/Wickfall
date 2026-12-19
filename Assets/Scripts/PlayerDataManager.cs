
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;

// CLIENT (jeu Wickfall) : à mettre sur un objet vide de la scène MainMenu.
// Lit et écrit la base de données JSON partagée avec le serveur.
public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;

    private PlayerData playerData;
    private string filePath;
    private bool isLoading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // SharedDB à côté des deux projets (ex : C:\Users\pc\SharedDB)
        filePath = Path.GetFullPath(Path.Combine(
            Application.dataPath, "..", "..",
            "SharedDB", "playerData.json"
        ));

        Debug.Log("Database path: " + filePath);

        LoadData();
    }

    public bool LoadData()
    {
        return Lire(true);
    }

    // Lecture du fichier JSON (log = false pour les sauvegardes automatiques)
    private bool Lire(bool log)
    {
        playerData = null;

        if (!File.Exists(filePath))
        {
            if (log) Debug.LogWarning("Database file not found: " + filePath);
            return false;
        }

        try
        {
            string json = File.ReadAllText(filePath);
            playerData = JsonUtility.FromJson<PlayerData>(json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Cannot read database: " + e.Message);
            return false;
        }

        if (playerData == null)
            return false;

        if (log) Debug.Log("Database loaded. Scene: " + playerData.currentScene);
        return true;
    }

    private bool JoueurValide()
    {
        return playerData != null && !string.IsNullOrEmpty(playerData.playerId);
    }

    // ---------- MAIN MENU : bouton Play (nouvelle partie) ----------
    public void NouvellePartie(string premiereScene)
    {
        playerData = new PlayerData
        {
            playerId = "Player01",
            currentScene = premiereScene,
            lastCompletedLevel = 0,
            isGameCompleted = false,
            positionAuDepart = true,
            transform = new PlayerTransformData { scaleX = 1f, scaleY = 1f }
        };

        WriteJSON();
    }

    // ---------- MAIN MENU : bouton Continuer ----------
    public void ContinueGame()
    {
        if (isLoading)
            return;

        // Récupère les dernières données (éventuellement corrigées par le serveur)
        if (!LoadData() || !JoueurValide())
        {
            Debug.LogError("Continue failed: no saved data.");
            return;
        }

        if (string.IsNullOrEmpty(playerData.currentScene))
        {
            Debug.LogError("Saved gameplay scene is empty.");
            return;
        }

        if (playerData.currentScene == "MainMenu")
        {
            Debug.LogError("Main Menu cannot be a saved gameplay scene.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(playerData.currentScene))
        {
            Debug.LogError("Scene not found in Build Settings: " +
                playerData.currentScene);
            return;
        }

        StartCoroutine(LoadSavedGame(playerData.currentScene));
    }

    private IEnumerator LoadSavedGame(string sceneName)
    {
        isLoading = true;

        // 1. Fondu au noir puis chargement de la scène (script FonduScene)
        FonduScene.ChargerScene(sceneName);

        // 2. Attendre que la scène soit complètement chargée
        float limite = Time.realtimeSinceStartup + 15f;
        while (SceneManager.GetActiveScene().name != sceneName)
        {
            if (Time.realtimeSinceStartup > limite)
            {
                Debug.LogError("Loading timeout: " + sceneName);
                isLoading = false;
                yield break;
            }
            yield return null;
        }

        // Attendre que le joueur s'initialise (Awake / Start)
        yield return null;

        // 3. Retrouver le joueur et 4. appliquer le Transform sauvegardé
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogError("No Player tagged object found in " + sceneName);
        }
        else if (playerData.positionAuDepart)
        {
            Debug.Log("Player starts at the level spawn point.");
        }
        else
        {
            RestoreTransform(player.transform);
            RecentrerCamera(player.transform);
            Debug.Log("Player restored successfully.");
        }

        isLoading = false;

        // 5. FonduScene fait disparaître le noir tout seul : le jeu reprend
    }

    // La caméra se place directement sur le joueur (pas de glissement visible)
    private void RecentrerCamera(Transform player)
    {
        CameraSuivi cam = FindFirstObjectByType<CameraSuivi>();
        if (cam == null) return;

        cam.transform.position = new Vector3(
            player.position.x + cam.decalage.x,
            player.position.y + cam.decalage.y,
            cam.transform.position.z
        );
    }

    // ---------- JEU : appelé par le GameManager quand un niveau est gagné ----------
    public void NiveauTermine(int niveau)
    {
        if (!Lire(false) && File.Exists(filePath))
            Lire(false); // deuxième essai si le serveur écrivait au même moment

        if (!JoueurValide())
        {
            playerData = new PlayerData
            {
                playerId = "Player01",
                currentScene = SceneManager.GetActiveScene().name,
                transform = new PlayerTransformData { scaleX = 1f, scaleY = 1f }
            };
        }

        if (niveau > playerData.lastCompletedLevel)
            playerData.lastCompletedLevel = niveau;

        // Le dernier niveau est la dernière scène du Build Profiles
        if (niveau >= SceneManager.sceneCountInBuildSettings - 1)
            playerData.isGameCompleted = true;

        WriteJSON();
    }

    // ---------- GAMEPLAY ONLY : enregistrer un nouveau joueur ----------
    public void RegisterPlayer(Transform player)
    {
        if (isLoading || player == null)
            return;

        if (!IsGameplayScene())
        {
            Debug.Log("Main Menu detected. Player registration skipped.");
            return;
        }

        // Déjà enregistré seulement si le fichier contient un vrai joueur
        // (le serveur peut créer un fichier vide "{}")
        if (File.Exists(filePath) && Lire(false) && JoueurValide())
        {
            Debug.Log("Player already registered.");
            return;
        }

        playerData = new PlayerData();

        playerData.playerId = "Player01";
        playerData.currentScene = SceneManager.GetActiveScene().name;
        playerData.lastCompletedLevel = 0;
        playerData.isGameCompleted = false;

        SaveTransform(player);
        WriteJSON();
    }

    // ---------- GAMEPLAY ONLY : sauvegarde automatique (PlayerSaver) ----------
    public void SaveCheckpoint(Transform player)
    {
        if (isLoading || player == null || !IsGameplayScene())
            return;

        // On relit le fichier pour garder les changements faits par le serveur.
        // Fichier illisible (en cours d'écriture par le serveur) : on réessaie au prochain tour
        if (!Lire(false) && File.Exists(filePath))
            return;

        if (!JoueurValide())
        {
            RegisterPlayer(player);
            return;
        }

        playerData.currentScene = SceneManager.GetActiveScene().name;
        playerData.positionAuDepart = false;

        SaveTransform(player);
        WriteJSON();
    }

    private void SaveTransform(Transform player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        Vector2 position = rb != null
            ? rb.position
            : (Vector2)player.position;

        float rotation = rb != null
            ? rb.rotation
            : player.eulerAngles.z;

        playerData.transform = new PlayerTransformData
        {
            positionX = position.x,
            positionY = position.y,

            rotationX = 0f,
            rotationY = rotation,

            scaleX = player.localScale.x,
            scaleY = player.localScale.y
        };
    }

    public void RestoreTransform(Transform player)
    {
        if (playerData == null || playerData.transform == null)
        {
            Debug.LogError("Saved transform is missing.");
            return;
        }

        PlayerTransformData saved = playerData.transform;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        Vector2 position = new Vector2(
            saved.positionX,
            saved.positionY
        );

        // Le Transform est placé tout de suite, le Rigidbody aussi
        player.position = new Vector3(position.x, position.y, player.position.z);
        player.rotation = Quaternion.Euler(0f, 0f, saved.rotationY);

        if (rb != null)
        {
            rb.position = position;
            rb.rotation = saved.rotationY;
        }

        // Une échelle à 0 rendrait le joueur invisible
        float sx = saved.scaleX == 0f ? 1f : saved.scaleX;
        float sy = saved.scaleY == 0f ? 1f : saved.scaleY;

        player.localScale = new Vector3(sx, sy, player.localScale.z);

        Debug.Log("2D Transform restored successfully.");
    }

    private void WriteJSON()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath));

        string json = JsonUtility.ToJson(playerData, true);
        File.WriteAllText(filePath, json);

        Debug.Log("DATABASE UPDATED:\n" + json);
    }

    private bool IsGameplayScene()
    {
        return SceneManager.GetActiveScene().buildIndex >= 1;
    }

    public PlayerData GetPlayerData()
    {
        return playerData;
    }
}
