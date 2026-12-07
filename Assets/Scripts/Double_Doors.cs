using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Double_Doors : MonoBehaviour, Interaction, DoorInterface
{

    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration;
    [SerializeField] private float OpenAngle;
    [SerializeField] private float AnimDuration;
    [SerializeField] private Transform Right_Door;
    [SerializeField] private Transform Left_Door;

    [SerializeField] private AudioSource SFXPlayer;
    [SerializeField] private AudioClip OpenSFX;
    [SerializeField] private AudioClip CloseSFX;
    [SerializeField] private AudioClip LockedSFX;
    [SerializeField] private AudioClip Slam;

    private bool Open = false;
    private bool Animating = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

    }

    IEnumerator DoorAnim()
    {
        if (!Open)
        {
            Object_Text = "Close Door";
            PlaySound(OpenSFX);
        }

        float AngleIncremental = OpenAngle/AnimDuration;
        float Step = 0;

        float current_angle = Right_Door.rotation.eulerAngles.y;
        float lCurrent_angle = Left_Door.rotation.eulerAngles.y;
        float GoalAngle = (!Open) ? current_angle + OpenAngle : current_angle - OpenAngle;
        float LGoalAngle = (!Open) ? lCurrent_angle - OpenAngle : lCurrent_angle + OpenAngle;

        while (Step < OpenAngle)
        {
            Step += (math.abs(AngleIncremental)) * Time.deltaTime;
            Right_Door.rotation = (!Open) ? Quaternion.Euler(0, current_angle + Step, 0) : Quaternion.Euler(0, current_angle - Step, 0);
            Left_Door.rotation = (!Open) ? Quaternion.Euler(0, lCurrent_angle - Step, 0) : Quaternion.Euler(0, lCurrent_angle + Step, 0);
            //Debug.Log(Step);
            yield return new WaitForFixedUpdate();
        }

        if (Open)
        {
            Object_Text = "Open Door";
            PlaySound(CloseSFX);
        }

        Right_Door.rotation = Quaternion.Euler(0, GoalAngle, 0);
        Left_Door.rotation = Quaternion.Euler(0, LGoalAngle, 0);
        Open = !Open;
        Animating = false;
        tag = "Interactible";
        Right_Door.gameObject.tag = "Interactible";
        Left_Door.gameObject.tag = "Interactible";
    }

    public void ForceInteract(bool OpenClose)
    {
        if (OpenClose != Open)
        {
            if (!Animating)
            {
                PlaySound(Slam);
                Animating = true;
                tag = "Untagged";
                StartCoroutine(DoorAnim());
            }
        }
    }
    public void Interact()
    {
        if (!Animating)
        {
            Animating = true;
            tag = "Untagged";
            Right_Door.gameObject.tag = "Untagged";
            Left_Door.gameObject.tag = "Untagged";
            StartCoroutine(DoorAnim());
        }

        return;
    }

    private void PlaySound(AudioClip Clip)
    {

        AudioSource localSource = Instantiate(SFXPlayer);
        localSource.transform.position = gameObject.transform.position;

        localSource.PlayOneShot(Clip);

        Destroy(localSource.gameObject, Clip.length);
    }
    public string GetText()
    {
        return Object_Text;
    }

    public float GetDuration()
    {
        return Hold_Duration;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
