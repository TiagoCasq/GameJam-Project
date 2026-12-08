using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "New Player Stats", menuName = "Player Stats SO")]

public class PlayerStats : ScriptableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private int MaxHealth = 3;
    [SerializeField] private int CurrentHealth = 3;

    public void TakeDamage()
    {
        CurrentHealth--;
        if (CurrentHealth <= 0)
        {
            //SceneManager.LoadScene(0);
            if (GameOverScreen.GameOver != null)
            {
                GameOverScreen.GameOver.End();
            }
        }
    }

    public int GetLives()
    {
        return CurrentHealth;
    }

    public void ResetStats()
    {
        CurrentHealth = MaxHealth;
        return;
    }
}
