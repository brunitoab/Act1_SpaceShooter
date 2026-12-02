using Unity.Mathematics;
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
    }

    void OnMove(InputAction.CallbackContext ctx)
    {
        rawmovement = ctx.ReadValue<Vector2>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

}
