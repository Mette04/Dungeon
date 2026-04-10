using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerMove : MonoBehaviour
{
    [SerializeField]
    float
          playerWalkSpeed,
          rotationSpeed,
          gravity = -9.82f,
          verticalVelocity;

    [SerializeField] Transform body;
    [SerializeField] Transform firePoint;

    CharacterController CC;
    Vector2
        lookInput,
        moveInput;

    Interactable inter;

    [SerializeField] Transform fireBall;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CC = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 moveDirection = Vector3.right * moveInput.x + Vector3.forward * moveInput.y;

        if (!CC.isGrounded)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        else
        {
            verticalVelocity = 0;
        }

        moveDirection.y -= verticalVelocity;

        CC.Move(moveDirection * playerWalkSpeed * Time.deltaTime);

        if (lookInput.sqrMagnitude > 0.01f)
        {
            float targetAngle = Mathf.Atan2(lookInput.x, lookInput.y) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);
            body.rotation = Quaternion.Slerp(body.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

    }

    void OnMove(InputValue dir)
    {
        moveInput = dir.Get<Vector2>();
    }

    void OnLook(InputValue dir)
    {
        lookInput = dir.Get<Vector2>();
    }

    void OnInteract()
    {
        if(inter != null)
        {
            inter.runEvent();
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<Interactable>() != null)
        {
           inter = other.GetComponent<Interactable>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        inter = null; 
    }

    void OnAttack()
    {
        Transform projectileClone = Instantiate(fireBall, firePoint.transform);
        projectileClone.parent = null;
        projectileClone.GetComponent<Rigidbody>().linearVelocity = body.transform.forward * 25;
    }


}
