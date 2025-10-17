using UnityEngine;

public class Cursor : MonoBehaviour
{
    public void Visible(bool value)
    {
        UnityEngine.Cursor.visible = value;
    }

    public void CursorLockModeNone()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
    }

    public void CursorLockModeLocked()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
    }

    public void CursorLockModeConfined()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.Confined;
    }
}
