using UnityEngine;

public class PlayerCube : MonoBehaviour
{
    public JoystickController joystick;
    public float speed = 5f;

    private void Update()
    {
        Vector3 direction = Vector3.forward * joystick.Vertical() + Vector3.right * joystick.Horizontal();
        transform.Translate(direction * speed * Time.deltaTime);  
    }
}
