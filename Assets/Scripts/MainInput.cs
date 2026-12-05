using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MainInput : MonoBehaviour
{
    [SerializeField] private GameObject Book;
    [SerializeField] private GameObject Ghost;
    [SerializeField] private Material GemMat;
    [SerializeField] private TextMeshProUGUI TextTemplate;
    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private Camera Cam;
    [SerializeField] private GameObject IngameCursor;
    [SerializeField] private Canvas InteractUI;
    [SerializeField] private Clues ClueSO;
    [SerializeField] private PlayerStats PStats;

    [ColorUsage(true, true)]
    [SerializeField] private List<Color> LifeColor;
    [SerializeField] private float RotateIncrement = 2f;
    [SerializeField] private float LockTime = 3f;

    [SerializeField] private GameObject[] Pages = new GameObject[6];
    [SerializeField] private int MaxPairs = 3;

    [SerializeField] private Animator Right_Animator;
    [SerializeField] private Animator Left_Animator;

    private PlayerMovement PMovement;
    private PlayerCameraControl PCam;

    private Rigidbody RB;
    private Rigidbody Ghost_RB;
    public static MainInput InputHandler { get; private set; }

    private InputAction Book_Trigger;
    private InputAction MainAction;
    private InputAction SecondaryAction;

    private bool Book_Equipped = false;
    private int Current_Clues = 0;
    private int Current_Page = 1;
    private int Current_Pair = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    IEnumerator FaceGhost()
    {
        float TimeElapsed = 0;

        PMovement.enabled = false;
        PCam.enabled = false;

        while (TimeElapsed < LockTime)
        {
            transform.LookAt(Ghost.transform.position);

            TimeElapsed += Time.fixedDeltaTime;

            yield return new WaitForFixedUpdate();
        }

        PMovement.enabled = true;
        PCam.enabled = true;
    }

    public void Hit()
    {
        RB.linearVelocity = Vector3.zero;
        StartCoroutine(FaceGhost());
        GemMat.SetColor("_EmissionColor", LifeColor[PStats.GetLives() - 1]);
    }

    private void Awake()
    {
        if (MainInput.InputHandler != null)
        {
            Destroy(this);
            return;
        }

        MainInput.InputHandler = this;

        Book_Trigger = InputActions.FindAction("OpenClues");

        MainAction = InputActions.FindAction("MainAction");
        SecondaryAction = InputActions.FindAction("SecondaryAction");

        RB = GetComponent<Rigidbody>();
        Ghost_RB = Ghost.GetComponent<Rigidbody>();
        PMovement = GetComponent<PlayerMovement>();
        PCam = GetComponentInChildren<PlayerCameraControl>();

        PStats.ResetStats();
        GemMat.SetColor("_EmissionColor", LifeColor[PStats.GetLives() - 1]);
    }
    void Start()
    {
        if (ClueSO)
        {
            Dictionary<int, string[]> ClueDictionary = ClueSO.GetClues();

            foreach (var item in ClueDictionary)
            {
                WriteClue(item.Value[0], item.Value[1], false);
            }
        }
    }

    private void CyclePages(bool truefalse)
    {
        Pages[Current_Pair * 2 - 1].SetActive(truefalse);
        Pages[Current_Pair * 2 - 2].SetActive(truefalse);
    }

    // Update is called once per frame
    void Update()
    {
        if (Book_Trigger.WasPressedThisFrame())
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Cam.GetComponent<PlayerCameraControl>().enabled = false;
            IngameCursor.SetActive(false);
            Book.SetActive(!Book_Equipped);
            Book_Equipped = !Book_Equipped;
            Right_Animator.SetBool("Open", Book_Equipped);
            InteractUI.enabled = false;
            if (!Book_Equipped)
            {
                InteractUI.enabled = true;
                Cam.GetComponent<PlayerCameraControl>().enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                IngameCursor.SetActive(true);
                Right_Animator.SetTrigger("Close");
            }

        }

        if (Book_Equipped)
        {
            
            if (MainAction.WasPressedThisFrame())
            {
                if (Current_Pair < MaxPairs)
                {
                    CyclePages(false);

                    Current_Pair++;
                    Right_Animator.SetTrigger("Flip");
                    Left_Animator.SetTrigger("Flip");

                    CyclePages(true);
                }
            }
            else if (SecondaryAction.WasPressedThisFrame())
            {
                if (Current_Pair > 1)
                {
                    CyclePages(false);

                    Current_Pair--;
                    Right_Animator.SetTrigger("Flip");
                    Left_Animator.SetTrigger("Flip");

                    CyclePages(true);
                }
            }
        }
    }

    //Book Visuals
    public void WriteClue(string NewClue, string NewDescription, bool Save)
    {
        if (Current_Clues >= 12)
        {
            return;
        }

        GameObject NewHolder = Instantiate(TextTemplate.gameObject);

        TextMeshProUGUI NewText = NewHolder.GetComponent<TextMeshProUGUI>();
        NewText.text = NewClue + ": " + NewDescription;
        NewText.name = "NewClue";

        NewHolder.SetActive(true);

        NewHolder.GetComponent<RectTransform>().SetParent(Pages[Current_Page].GetComponent<Transform>(), false);

        Current_Clues++;

        Current_Page = (Current_Clues % 4 == 0) ? Current_Page + 1 : Current_Page;

        if (Save)
        {
            ClueSO.AddClue(NewClue, NewDescription);
        }
    }
}
