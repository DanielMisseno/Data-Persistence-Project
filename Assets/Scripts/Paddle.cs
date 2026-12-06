using UnityEngine;
using UnityEngine.InputSystem; // MIGRATED: New Input System namespace

public class Paddle : MonoBehaviour
{
    public float speed = 2.0f;
    public float maxMovement = 2.0f;

    // MIGRATED: InputAction replaces Input.GetAxis("Horizontal")
    private InputAction _moveAction;

    // MIGRATED: build a 1D axis composite (A/D + Left/Right arrows) equivalent to the "Horizontal" axis
    private void Awake()
    {
        _moveAction = new InputAction("Move");
        _moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/d")
            .With("Positive", "<Keyboard>/rightArrow");
    }

    // MIGRATED: enable the action while the component is active
    private void OnEnable()
    {
        _moveAction.Enable();
    }

    // MIGRATED: disable the action when the component is inactive
    private void OnDisable()
    {
        _moveAction.Disable();
    }

    // Update is called once per frame
    private void Update()
    {
        var input = _moveAction.ReadValue<float>(); // MIGRATED: was Input.GetAxis("Horizontal")

        var pos = transform.position;
        pos.x += input * speed * Time.deltaTime;

        if (pos.x > maxMovement)
            pos.x = maxMovement;
        else if (pos.x < -maxMovement)
            pos.x = -maxMovement;

        transform.position = pos;
    }
}
