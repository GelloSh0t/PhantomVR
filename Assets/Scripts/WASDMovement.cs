using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WASDMovement : MonoBehaviour

{

    public float movementSpeed = 5f; // Adjust movement speed as needed



    void Update()

    {

        float horizontalInput = Input.GetAxis("Horizontal"); 

        float verticalInput = Input.GetAxis("Vertical"); 



        Vector3 moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

        transform.position += moveDirection * movementSpeed * Time.deltaTime; 

    }

} 