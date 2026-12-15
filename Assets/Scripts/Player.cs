using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    InputAction moveAction;
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        Debug.Log(moveAction);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 playerMovement = moveAction.ReadValue<Vector2>();
        transform.position = transform.position + (Vector3)playerMovement * speed;

        /*if (playerMovement.x > 0)
        {
            transform.position = transform.position + (Vector3)playerMovement * speed;

        }
        else if (playerMovement.x < 0)
        {
            transform.position = transform.position + (Vector3)playerMovement * speed;
        }
        else if (playerMovement.y < 0)
        {
            transform.position = transform.position - (Vector3)playerMovement * speed;
        }
        else if (playerMovement.y > 0)
        {
            transform.position = transform.position - (Vector3)playerMovement * speed;
        }*/

    }
}
