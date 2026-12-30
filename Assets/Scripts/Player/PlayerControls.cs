using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PlayerControls : MonoBehaviour
{
    public static PlayerControls Instance { get; private set; }

    private InputSystem_Actions controls;

    public InputSystem_Actions.PlayerActions Player => controls.Player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        controls?.Enable();
    }

    private void OnDisable()
    {
        controls?.Disable();
    }

    private void OnDestroy()
    {
        controls?.Dispose();

        if (Instance == this)
            Instance = null;
    }
}