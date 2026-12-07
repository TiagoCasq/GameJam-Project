using UnityEngine;

public class ArmEvents : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private MainInput Main;

    private void Start()
    {
        if (MainInput.InputHandler != null)
        {
            Main = MainInput.InputHandler;
        }
    }
    public void OpenBook()
    {
        Main.OpenBook();
    }

    public void EndAnim()
    {
        Main.EndAnimation();
    }
}
