using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{


    [SerializeField] private InputActionAsset InputActions;
    [SerializeField] private Transform Camera;
    [SerializeField] private float NormalSpeed;
    [SerializeField] private float SprintModifier;
    [SerializeField] private GameObject PlayerRadius;

    private float velocity;

    private InputAction moveAction;
    
    private Vector2 moveDirections;
    private float moveX;
    private float moveY;
    private Vector3 moveAmount;
    
    private Rigidbody rb;
    private Camera playerCam;

    private InputAction sprintAction;
    private bool isSprinting;
    [SerializeField] private float maxStamina;
    [SerializeField] private float minStamina;
    private float curStamina;
    private bool Exhausted;

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Player Bump");

        if (!isSprinting)
        {
            return;
        }


        GameObject Hit = other.gameObject;

        DoorInterface Handler = Hit.GetComponentInParent<DoorInterface>();

        if (Handler == null)
        {
            return;
        }

        Handler.ForceInteract(true);
    }

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    void Awake()
    {
        
        rb = GetComponent<Rigidbody>();
        playerCam = GetComponentInChildren<Camera>();
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        curStamina = maxStamina;
    }

    void Move()
    {

        rb.MovePosition(rb.position + moveAmount * (velocity * Time.fixedDeltaTime));
        
        //rb.linearVelocity = (rb.position + moveAmount * (velocity * Time.fixedDeltaTime)).normalized;

    }

    IEnumerator RegainStamina()
    {
        
        if(curStamina <= 0)
        {
            Exhausted = true;
        }

        while (isSprinting != true)
        {
            curStamina += Time.deltaTime;

            if(curStamina >= maxStamina)
            {
                curStamina = maxStamina;
                Exhausted = false;
                break;
            }

            yield return new WaitForEndOfFrame();
        }

    }

    IEnumerator LoseStamina()
    {
       
        while (isSprinting != false)
        {
            curStamina -= Time.deltaTime;
            
            if(curStamina <= 0)
            {
                isSprinting = false;
                break;
            }

            yield return new WaitForEndOfFrame();
        }

        StartCoroutine(RegainStamina());

    }

    // Update is called once per frame
    void Update()
    {

        if (sprintAction.IsPressed() == true && moveAction.IsPressed() == true)
        {
            if (isSprinting == false && curStamina > minStamina && Exhausted != true)
            {
                isSprinting = true;
                StartCoroutine(LoseStamina());

                float newVelo = NormalSpeed * SprintModifier;
                velocity = newVelo;
            }
            
        } else {

            isSprinting = false;

        }

        if(isSprinting == false || curStamina <= 0)
        {
            velocity = NormalSpeed;
        }

        Vector3 camRight = Camera.right;

        camRight.y = 0f;

        moveDirections = moveAction.ReadValue<Vector2>().normalized;

        moveX = moveDirections.x;
        moveY = moveDirections.y;

        Vector3 forwardRelative = moveY * transform.forward;
        Vector3 rightRelative = moveX * camRight;

        Vector3 movement = forwardRelative + rightRelative;

        moveAmount = new Vector3(movement.x, 0, movement.z);  

    }

    private void FixedUpdate()
    {
        Move();
        PlayerRadius.transform.position = transform.position;
    }


}
