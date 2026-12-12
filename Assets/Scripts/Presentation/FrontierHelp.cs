using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class FrontierHelp : MonoBehaviour
{
    private static FrontierHelp activeHelp;
    private GameObject previousSelection;
    public static bool IsOpen => activeHelp != null;

    public void Open() => gameObject.SetActive(true);
    public void Close() => gameObject.SetActive(false);

    private void OnEnable()
    {
        activeHelp = this;
        var events = EventSystem.current;
        if (events == null) return;
        previousSelection = events.currentSelectedGameObject;
        events.SetSelectedGameObject(GetComponentInChildren<Button>().gameObject);
    }

    private void OnDisable()
    {
        if (activeHelp == this) activeHelp = null;
        var events = EventSystem.current;
        if (events != null && previousSelection != null && previousSelection.activeInHierarchy)
            events.SetSelectedGameObject(previousSelection);
        previousSelection = null;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }
}
