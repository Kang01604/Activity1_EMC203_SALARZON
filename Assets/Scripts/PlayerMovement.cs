using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;


    void Update()
    {
        //Input
        float moveX = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float moveY = Input.GetAxis("Vertical");   // W/S or Up/Down


        //Calculate Movement Vector
        Vector3 movement = new Vector3(moveX, moveY, 0f) * moveSpeed * Time.deltaTime;


        //Apply to Transform 
        transform.position += movement;
    }
}
