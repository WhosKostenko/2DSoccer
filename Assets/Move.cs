using UnityEngine;

using UnityEngine.InputSystem;

// The class has the public keyword.

public class NewBehaviourScript : MonoBehaviour

{

    // Using the public keyword allows us to edit it in Unity editor.

    // We will not define a value here.

    // Instead, we we adjust the value in the Unity editor.

    public float speed;

    // The xMovementAmount property is private.

    // It can be accessed inside this class but not in the Unity editor.

    float xMovementAmount;

    // The yPosition property is private.

    // It can be accessed inside this class but not in the Unity editor.

    float yMovementAmount;

    void Start()

    {
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

    }

    void Update()

    {

        // Access the PlayerInput component.

        PlayerInput playerInput = GetComponent<PlayerInput>();

        // Access the input action map directly based on its name, Move.

        InputAction move = playerInput.actions["Move"];

        // Read the type of data we expect from the input action.

        Vector2 movementAmount = move.ReadValue<Vector2>();

        // Update the class property xMovementAmount.

        xMovementAmount = movementAmount.x * (speed * Time.deltaTime);

        // Update the class property yMovementAmount.

        yMovementAmount = movementAmount.y * (speed * Time.deltaTime);

        // Is a "hold" happening? (Is a button being pressed but not released?)

        if (move.IsPressed() == true)

        {

            // Make a copy of the current position.

            Vector2 position = transform.position;

            // Update the copy's position.x based on amount, speed, and time.

            position.x = position.x + xMovementAmount;

            // Update the copy's position.y based on amount, speed, and time.

            position.y = position.y + yMovementAmount;

            // Update the transform with the new position.

            transform.position = position;

        }

    }

    // The OnMove() method will be run when a button is pressed and released.

    // Because we are accessing PlayerInput as part of Update(),

    //  we do not need to access it within OnMove() itself.

    //

    // Update() runs every frame, which will update faster than we can press

    //  a button.

    void OnMove()

    {

        // Make a copy of the current position.

        Vector2 position = transform.position;

        // Update the copy's position.x based on amount, speed, and time.

        position.x = position.x + xMovementAmount;

        // Update the copy's position.y based on amount, speed, and time.

        position.y = position.y + yMovementAmount;

        // Update the transform with the new position.

        transform.position = position;

    }

}