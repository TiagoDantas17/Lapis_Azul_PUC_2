using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Transform playerCamera;
    public float reach = 2.5f;

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, reach))
        {
            Door door = hit.collider.GetComponentInParent<Door>();
            if (door != null) door.Toggle();
        }
    }
}