using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Flag GameObjects")]
    public GameObject unraisedFlag;
    public GameObject raisedFlag;

    [Header("Game State")]
    public int coinsCollected = 0;
    public int coinsNeeded = 3;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddCoin()
    {
        coinsCollected++;
        Debug.Log("Coins collected: " + coinsCollected);

        if (coinsCollected >= coinsNeeded)
        {
            UnlockFlag();
        }
    }
    
    
    private void UnlockFlag()
    {
        if (unraisedFlag != null && raisedFlag != null)
        {
            unraisedFlag.SetActive(false);
            raisedFlag.SetActive(true);
            Debug.Log("Flag unlocked! You can now finish the level.");
        }

        else
        {
            Debug.LogWarning("Flag GameObjects not assigned in LevelManager.");
        }
    }

    public void FinishLevel()
    {
        Debug.Log("Level Complete!");
    }
}
