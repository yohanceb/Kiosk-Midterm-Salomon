using UnityEngine;
using UnityEngine.UI; // Required for working with UI elements

public class ToggleObjectVisibility : MonoBehaviour
{
    // Drag the GameObject you want to toggle into this field in the Inspector
    public GameObject objectToToggle;

    // Public function to be called by the Button's OnClick event
    public void ToggleVisibility()
    {
        if (objectToToggle != null)
        {
            // Toggles the active state of the object
            objectToToggle.SetActive(!objectToToggle.activeInHierarchy);
        }
    }
}
