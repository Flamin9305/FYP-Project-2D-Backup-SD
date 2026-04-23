using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    [Header("Menu UI")]
    public GameObject menuCanvas;

    [Header("Other UI That Also Pause The Game")]
    public GameObject[] blockingUIObjects;

    private InputAction openMenuAction;

    void Awake()
    {
        openMenuAction = new InputAction("OpenMenu", InputActionType.Button, "<Keyboard>/escape");
        openMenuAction.performed += ctx => ToggleMenu();
        openMenuAction.Enable();
    }

    void Start()
    {
        if (menuCanvas != null)
            menuCanvas.SetActive(false);
    }

    public void ToggleMenu()
    {
        if (menuCanvas == null)
            return;

        bool isOpening = !menuCanvas.activeSelf;
        menuCanvas.SetActive(isOpening);

        if (isOpening)
        {
            Time.timeScale = 0f;
        }
        else
        {
            if (!AnyOtherUIOpen())
                Time.timeScale = 1f;
        }
    }

    public void ResumeGame()
    {
        if (menuCanvas == null)
            return;

        menuCanvas.SetActive(false);

        if (!AnyOtherUIOpen())
            Time.timeScale = 1f;
    }

    bool AnyOtherUIOpen()
    {
        if (blockingUIObjects == null || blockingUIObjects.Length == 0)
            return false;

        for (int i = 0; i < blockingUIObjects.Length; i++)
        {
            if (blockingUIObjects[i] != null && blockingUIObjects[i].activeInHierarchy)
                return true;
        }

        return false;
    }

    void OnDestroy()
    {
        if (openMenuAction != null)
        {
            openMenuAction.Disable();
            openMenuAction.Dispose();
        }
    }
}