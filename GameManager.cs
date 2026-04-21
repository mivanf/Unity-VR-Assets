using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private ResettableBottle[] bottles;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        bottles = FindObjectsOfType<ResettableBottle>();
    }

    public void ResetGame()
    {
        // Reset score
        ScoreManager.Instance.ResetScore();

        // Reset semua botol
        foreach (var bottle in bottles)
        {
            bottle.ResetBottle();
        }
    }
}
