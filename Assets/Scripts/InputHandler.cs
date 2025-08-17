using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public bool MouseButtonDownThisFrame { get; private set; }

    private void Update()
    {
        MouseButtonDownThisFrame = Input.GetMouseButtonDown(0);
    }
}