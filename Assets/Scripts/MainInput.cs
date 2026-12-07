using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainInput : MonoBehaviour
{

    [Header("Objects")]
    [SerializeField] private GameObject Book;
    [SerializeField] private GameObject Ghost;
    [SerializeField] private Material GemMat;
    [SerializeField] private Camera Cam;
    [SerializeField] private ParticleSystem GhostHitParticles;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI TextTemplate;
    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private Image NotifImage;
    [SerializeField] private TextMeshProUGUI NotifText;
    [SerializeField] private float NotifAnimationTime = .5f;
    [SerializeField] private float NotifLifeTime = 2f;
    [SerializeField] private float NotifOffset = -120;
    [SerializeField] private GameObject IngameCursor;
    [SerializeField] private Canvas InteractUI;
    [SerializeField] private Clues ClueSO;
    [SerializeField] private Clues BodyClueSO;
    [SerializeField] private GameObject[] Pages = new GameObject[6];
    [SerializeField] private int MaxPairs = 3;

    [Header("Sounds")]
    [SerializeField] private AudioSource SFXPlayer;
    [SerializeField] private AudioClip PageTurning;
    [SerializeField] private AudioClip BookOpening;
    [SerializeField] private AudioClip BookClosing;
    [SerializeField] private AudioClip PopUpSFX;

    [Header("Hit System")]
    [ColorUsage(true, true)]
    [SerializeField] private List<Color> LifeColor;
    [SerializeField] private PlayerStats PStats;
    [SerializeField] private float RotateIncrement = 2f;
    [SerializeField] private float LockTime = 3f;

    [Header("Animating")]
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
    private InputAction InspectAction;

    private bool Busy = false;
    private bool Book_Equipped = false;
    private int Current_Clues = 0;
    private int Current_Page = 1;
    private int Current_Pair = 1;

    private List<string> ClueQueue = new List<string>();
    private List<string> FoundAttributes = new();
    private bool WaitRunning = false;
    private bool PopUpDisplayed = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    IEnumerator FaceGhost()
    {
        float TimeElapsed = 0;

        PMovement.enabled = false;
        PCam.enabled = false;

        while (TimeElapsed < LockTime)
        {
            Vector3 GhostPos = new Vector3(Ghost.transform.position.x, transform.position.y, Ghost.transform.position.z);
            Cam.transform.LookAt(Ghost.transform.position);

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

        ParticleSystem ParticleClone = Instantiate(GhostHitParticles, Ghost.transform.position, Quaternion.identity);
        ParticleClone.Play();
    }

    public void OpenBook()
    {
        Book.SetActive(true);
    }

    public void EndAnimation()
    {
        Busy = false;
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
        InspectAction = InputActions.FindAction("Inspect");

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
            ClueSO.Clear();
            //Dictionary<int, string[]> ClueDictionary = ClueSO.GetClues();

            //foreach (var item in ClueDictionary)
            //{
            //    WriteClue(item.Value[0], item.Value[1], false);
            //}
        }
    }

    private void CyclePages(bool truefalse)
    {
        Pages[Current_Pair * 2 - 1].SetActive(truefalse);
        Pages[Current_Pair * 2 - 2].SetActive(truefalse);
    }

    private void PlaySound(AudioClip Clip)
    {
        AudioSource localSource = Instantiate(SFXPlayer);
        localSource.transform.position = gameObject.transform.position;
        localSource.gameObject.transform.SetParent(transform);

        localSource.PlayOneShot(Clip);

        Destroy(localSource.gameObject, Clip.length);
    }

    // Update is called once per frame
    void Update()
    {
        if (Busy)
        {
            return;
        }

        if (Book_Trigger.WasPressedThisFrame())
        {

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Cam.GetComponent<PlayerCameraControl>().enabled = false;
            IngameCursor.SetActive(false);
            Book_Equipped = !Book_Equipped;
            Right_Animator.SetBool("Open", Book_Equipped);
            InteractUI.enabled = false;
            if (!Book_Equipped)
            {
                PlaySound(BookClosing);
                InteractUI.enabled = true;
                Cam.GetComponent<PlayerCameraControl>().enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                IngameCursor.SetActive(true);
                Right_Animator.SetTrigger("Close");
                Book.SetActive(false);
            } else
            {
                Right_Animator.SetTrigger("OpenBook");
                Left_Animator.SetTrigger("OpenBook");

                Busy = true;

                PlaySound(BookOpening);
            }

        }

        if (Book_Equipped)
        {
            
            if (MainAction.WasPressedThisFrame())
            {
                
                if (Current_Pair < MaxPairs)
                {
                    PlaySound(PageTurning);
                    CyclePages(false);

                    Current_Pair++;

                    Busy = true;

                    Right_Animator.SetTrigger("Flip");
                    Left_Animator.SetTrigger("Flip");

                    CyclePages(true);
                }
            }
            else if (SecondaryAction.WasPressedThisFrame())
            {
                
                if (Current_Pair > 1)
                {
                    PlaySound(PageTurning);
                    CyclePages(false);

                    Current_Pair--;

                    Busy = true;

                    Right_Animator.SetTrigger("Flip_Right");
                    Left_Animator.SetTrigger("Flip_Right");

                    CyclePages(true);
                }
            }
        }

        if (InspectAction.WasPressedThisFrame())
        {
            Debug.Log("Inspect");

            Busy = true;

            Left_Animator.SetTrigger("Show");
        }
    }

    

    IEnumerator WaitForEnd()
    {
        WaitRunning = true;
        while (PopUpDisplayed == true)
        {
            yield return new WaitForEndOfFrame();
        }

        if (ClueQueue.Count > 0)
        {
            StartCoroutine(PopClue(ClueQueue[0]));
            ClueQueue.RemoveAt(0);
            StartCoroutine(WaitForEnd());
        } else
        {
            WaitRunning = false;
        }

    }


    IEnumerator PopClue(string ClueName)
    {
        if (!PopUpDisplayed)
        {
            PopUpDisplayed = true;
            PlaySound(PopUpSFX);
            NotifText.text = ClueName;

            float Height = NotifImage.rectTransform.rect.height;
            NotifImage.rectTransform.anchoredPosition = new Vector2(NotifOffset, -Height);

            float Increment = 0;
            float ChangePace = ((Height * 1.5f) / (60 * NotifAnimationTime)) * 50f;

            while (Increment < Height * 1.5f)
            {
                Increment += ChangePace * Time.deltaTime;
                NotifImage.rectTransform.anchoredPosition = new Vector2(NotifOffset, -Height + Increment);

                yield return new WaitForEndOfFrame();
            }

            NotifImage.rectTransform.anchoredPosition = new Vector2(NotifOffset, Height / 2);

            float TimeElapsed = 0;

            while (TimeElapsed < NotifLifeTime)
            {
                TimeElapsed += Time.deltaTime;

                yield return new WaitForEndOfFrame();
            }

            Increment = 0;

            while (Increment < Height * 1.5f)
            {
                Increment += ChangePace * Time.deltaTime;
                NotifImage.rectTransform.anchoredPosition = new Vector2(NotifOffset, Height / 2 - Increment);

                yield return new WaitForEndOfFrame();
            }

            if (ClueName.Contains(ClueName))
            {
                ClueQueue.Remove(ClueName);
            }
            
            PopUpDisplayed = false;

        } 
        else
        {
            ClueQueue.Add(ClueName);
            if (!WaitRunning)
            {
                StartCoroutine(WaitForEnd());
            }
        }
        
    }

    //Book Visuals
    public void WriteClue(string NewClue, string NewDescription, bool Save, int type)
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

        if(type == 1)
        {
            NewHolder.GetComponent<RectTransform>().SetParent(Pages[Current_Page].GetComponent<Transform>(), false);
        } 
        else
        {
            NewHolder.GetComponent<RectTransform>().SetParent(Pages[0].GetComponent<Transform>(), false);
        }

        Current_Clues++;

        Current_Page = (Current_Clues % 4 == 0) ? Current_Page + 1 : Current_Page;

        if (Save && type == 1)
        {
            ClueSO.AddClue(NewClue, NewDescription);
        } 
        else if (Save && type == 0){
            BodyClueSO.AddClue(NewClue, NewDescription);
        }

        StartCoroutine(PopClue(NewClue));
    }
}
