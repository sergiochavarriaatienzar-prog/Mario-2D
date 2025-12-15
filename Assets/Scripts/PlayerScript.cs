using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerScript : MonoBehaviour
{
    Rigidbody2D rb2D;
    public float speed = 10.0f;
    public float jumpForce = 10.0f;
    public Vector2 move;
    PlayerInput input;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        move = input.actions["Move"].ReadValue<Vector2>();

    if(Keyboard.current.eKey.wasPressedThisFrame)
    {
            Debug.Log("Cambia eñ action map");
            input.SwitchCurrentActionMap("CrazyActionMap");
    }

    }

    private void FixedUpdate()
    {
        rb2D.linearVelocityX = move.x * speed;
    }


    public void Jump(InputAction.CallbackContext callbackContext)
    {
        Debug.Log(callbackContext.phase);
        if(callbackContext.performed)
        {
            Debug.Log("Jumping");
            rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        }

    }
    public void Yelling(InputAction.CallbackContext callbackcontext)
    {
        Debug.Log("AAAAAAAAAAAAAAAAAAAAAAA");
        rb2D.AddForce(Vector2.up * 1000.0f, ForceMode2D.Impulse);
    }
public void OnControlsChanged(PlayerInput playerInput)
    {
        Debug.Log("Los controles han cambiado a " + playerInput.currentControlScheme);
    }

}
    
