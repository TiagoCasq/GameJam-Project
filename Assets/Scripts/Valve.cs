using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Valve : MonoBehaviour, Interaction
{
    [SerializeField] private AudioSource SFXPlayer;
    [SerializeField] private AudioClip ValveTurning;

    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration = 0f;
    [SerializeField] private ValvePuzzle AssociatedPuzzle;
    [SerializeField] private bool turned = false;

    private Vector3 currentAngle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(turned == true)
        {
            AssociatedPuzzle.TurnValve(turned);
        }
        currentAngle = transform.eulerAngles;
    }

    private void PlaySound(AudioClip Clip)
    {

        AudioSource localSource = Instantiate(SFXPlayer);
        localSource.transform.position = gameObject.transform.position;

        localSource.PlayOneShot(Clip);

        Destroy(localSource.gameObject, Clip.length);
    }

    public void Interact()
    {
        turned = !turned;
        PlaySound(ValveTurning);
        StartCoroutine(SpinValve());
        AssociatedPuzzle.TurnValve(turned);
    }

    private IEnumerator SpinValve()
    {

        float AngleIncremental = 60 / 1;
        float Step = 0;

        float current_angle = transform.rotation.eulerAngles.y;
        float GoalAngle = (!turned) ? current_angle + 60 : current_angle - 60;

        while ((AngleIncremental < 0 && Step > 60) || (AngleIncremental >= 0 && Step < 60))
        {
            Step += (AngleIncremental) * Time.deltaTime;
            transform.rotation = (turned) ? Quaternion.Euler(0, current_angle + Step, 0) : Quaternion.Euler(0, current_angle - Step, 0);
 
            yield return new WaitForFixedUpdate();
        }

        transform.rotation = Quaternion.Euler(0, GoalAngle, 0);
        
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
