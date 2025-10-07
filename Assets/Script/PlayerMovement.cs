using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public Vector2 Direction;
    public Rigidbody2D Rigidbody;
    public float WalkSpeed;

    private void FixedUpdate()
    {
        Rigidbody.linearVelocity = Direction.normalized * WalkSpeed;
    }

    public void OnMove(InputValue value)
    {
        Direction = value.Get<Vector2>();
        Debug.Log("direction : " + Direction);
    }
}
