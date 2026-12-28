using UnityEngine.InputSystem;

/// Central access point for the project-wide Player input actions
/// defined in InputSystem_Actions.inputactions.
public sealed class PlayerControls
{
    private static PlayerControls instance;

    public static PlayerControls Instance => instance ??= new PlayerControls();

    private readonly InputActionAsset asset;

    private PlayerControls()
    {
        asset = InputSystem.actions;
        Player = new PlayerActions(asset != null ? asset.FindActionMap("Player", true) : null);
    }

    public PlayerActions Player { get; }

    public struct PlayerActions
    {
        private readonly InputActionMap map;

        internal PlayerActions(InputActionMap actionMap)
        {
            map = actionMap;
        }

        public InputAction Move => map?.FindAction("Move");
        public InputAction Look => map?.FindAction("Look");
        public InputAction Attack => map?.FindAction("Attack");
        public InputAction Interact => map?.FindAction("Interact");
        public InputAction Crouch => map?.FindAction("Crouch");
        public InputAction Jump => map?.FindAction("Jump");
        public InputAction Previous => map?.FindAction("Previous");
        public InputAction Next => map?.FindAction("Next");
        public InputAction Sprint => map?.FindAction("Sprint");
        public InputAction HandVertical => map?.FindAction("HandVertical");
        public InputAction ToggleMode => map?.FindAction("ToggleMode");
        public InputAction Recenter => map?.FindAction("Recenter");
        public InputAction ToggleCursor => map?.FindAction("ToggleCursor");
        public InputAction LockCursor => map?.FindAction("LockCursor");

        public void Enable() => map?.Enable();
        public void Disable() => map?.Disable();
    }
}
