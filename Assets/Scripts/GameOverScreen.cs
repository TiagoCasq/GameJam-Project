using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static GameOverScreen GameOver;

    private void Awake()
    {
        if (GameOverScreen.GameOver != null)
        {
            Destroy(this);
            return;
        }

        GameOverScreen.GameOver = this;
    }

    public void End()
    {
        gameObject.SetActive(true);
    }

    void Start()
    {

    }

    public void RetryButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitButton()
    {
        SceneManager.LoadScene(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
