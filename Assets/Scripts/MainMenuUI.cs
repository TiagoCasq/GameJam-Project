using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Canvas settingsUI;
    [SerializeField] private Canvas MainMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {

    }

    public void StartBtn()
    {
        SceneManager.LoadScene("UIScene");
    }

    public void Settingsbtn()
    {

    }
   public void QuitBtn()
    {
        Application.Quit();
    }
    
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
