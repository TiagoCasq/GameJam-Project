using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class MediumUI : MonoBehaviour
{
    public static MediumUI Instance;

    private GhostHandler MainHandler;

    [SerializeField] private TextMeshProUGUI Text;
    [SerializeField] private GameObject Spirit;

    public void Close()
    {
        gameObject.SetActive(false);
        Spirit.SetActive(false);
    }

    IEnumerator SessionCoroutine()
    {
        string[] total_attributes = MainHandler.GetAttributes();

        string attribute = total_attributes[Random.Range(0, total_attributes.Count())];

        Text.text = "I Remember...";

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gameObject.SetActive(true);
        Spirit.SetActive(true);

        yield return new WaitForSeconds(3);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Text.text = attribute;
    }

    public void Session()
    {
        StartCoroutine(SessionCoroutine());
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (MediumUI.Instance != null)
        {
            Destroy(this);
            return;
        }

        MediumUI.Instance = this;
    }

    private void Start()
    {
        MainHandler = GhostHandler.Instance;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
