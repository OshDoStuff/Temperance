using UnityEngine;
using UnityEngine.InputSystem;

public class Aim : MonoBehaviour
{
    public CapsuleCollider2D capsule;
    public Camera cam;

    void Update()
    {
        Aiming();
    }

    void Aiming()
    {
        Vector2 mouseScreen = Pointer.current.position.ReadValue();
        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
        mouseWorld.z = 0f;

        // 🔥 Magic line
        Vector2 closestPoint = capsule.ClosestPoint(mouseWorld);

        transform.position = closestPoint;
    }
}
