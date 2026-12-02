using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Timeline.DirectorControlPlayable;

public class PlayerSurvivalSense : MonoBehaviour
{
    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private float SenseRange;
    [SerializeField] private Material OutlineEffect;
    [SerializeField] private int RevealDuration;
    [SerializeField] private int RevealCooldown;
    private bool Ready = true;

    [SerializeField] private GameObject RevealStateIdentifier;

    [SerializeField] private Sprite EyeClosed;
    [SerializeField] private Sprite EyeOpen;
    [SerializeField] private Sprite EyeReady;

    private InputAction action;
    private List<Collision> Collisions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        action = InputActions.FindActionMap("Player").FindAction("SurvivalSense");
        RevealStateIdentifier.GetComponent<Image>().sprite = EyeReady;

    }

    private IEnumerator Cooldown()
    {
        float timer = 0;

        while(timer < RevealCooldown)
        {
            timer += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        Ready = true;
        RevealStateIdentifier.GetComponent<Image>().sprite = EyeReady;
    }

    // Update is called once per frame
    void Update()
    {

        if (action.WasPressedThisFrame() && Ready == true)
        {
            Ready = false;
            StartCoroutine(Cooldown());

            RevealStateIdentifier.GetComponent<Image>().sprite = EyeOpen;

            Collider[] HitColliders = Physics.OverlapSphere(transform.position, SenseRange, LayerMask.GetMask("Interactibles"));

            foreach(Collider collider in HitColliders)
            {
                Material NormalMaterial = collider.GetComponent<MeshRenderer>().material;

                List<Material> NewMaterials = new List<Material>();
                NewMaterials.Add(NormalMaterial);
                NewMaterials.Add(OutlineEffect);

                collider.GetComponent<MeshRenderer>().SetMaterials(NewMaterials);

                StartCoroutine(ReturnOriginalMaterial(collider, NormalMaterial));
            }

        }

    }

    private IEnumerator ReturnOriginalMaterial(Collider Object, Material OriginalMaterial)
    {
        float timer = 0;

        while (timer < RevealDuration)
        {

            timer += Time.deltaTime;

            yield return new WaitForEndOfFrame();
        }
        RevealStateIdentifier.GetComponent<Image>().sprite = EyeClosed;

        List<Material> NewMaterials = new List<Material>();
        NewMaterials.Add(OriginalMaterial);

        if(Object.GetComponent<MeshRenderer>() != null)
        {
            Object.GetComponent<MeshRenderer>().SetMaterials(NewMaterials);
        }
        

    }

}
