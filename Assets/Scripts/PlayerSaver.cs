using UnityEngine;
using System.Collections;

// Attach this to the Player in every level.
public class PlayerSaver : MonoBehaviour
{
    [SerializeField] private float saveInterval = 2f;

    private IEnumerator Start()
    {
        if (PlayerDataManager.Instance == null)
        {
            Debug.LogError(
                "Cannot save: no PlayerDataManager. Press Play from MainMenu."
            );
            yield break;
        }

        while (true)
        {
            yield return new WaitForSeconds(saveInterval);
            Save();
        }
    }

    private void OnApplicationQuit()
    {
        Save();
    }

    private void Save()
    {
        if (PlayerDataManager.Instance != null)
            PlayerDataManager.Instance.SaveCheckpoint(transform);
    }
}