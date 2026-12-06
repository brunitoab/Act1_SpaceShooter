using System;
using Unity.Mathematics;
using UnityEditor.ShaderApiReflection;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    [Header("Shot")]
    [SerializeField] GameObject shotprefab;
    [SerializeField] Transform shotPosition;

    [SerializeField] float limiteInferior;
    [SerializeField] float limiteSuperior;
    [SerializeField] float limiteIzquierdo;
    [SerializeField] float limiteDerecho;

    [SerializeField] int vidas = 3;



    Vector2 rawmovement;

    bool mustShot =false;


    void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();
        shot.action.started += OnShot;
        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
    }

    void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();
        shot.action.started -= OnShot;
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
    }

    void OnShot(InputAction.CallbackContext ctx)
    {
        mustShot = true;
    }

    void Update()
    {
        transform.position += (Vector3)rawmovement * 10f * Time.deltaTime;
          if (mustShot)
        {
            mustShot =false;
            Instantiate(shotprefab, shotPosition.position, Quaternion.identity);
        }

        Vector3 dondeEstoy = transform.position;                               
        dondeEstoy.x = Mathf.Clamp(dondeEstoy.x, limiteIzquierdo, limiteDerecho);        
        dondeEstoy.y = Mathf.Clamp(dondeEstoy.y, limiteInferior, limiteSuperior);        
        transform.position = dondeEstoy;                            
    }

    void OnMove(InputAction.CallbackContext ctx)
    {
        rawmovement = ctx.ReadValue<Vector2>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            vidas--;
            if (vidas <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

}
