using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Prototype.Player
{
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;

        [Tooltip("Right-stick magnitude needed before gamepad aim takes over from the mouse.")]
        [SerializeField, Range(0.05f, 0.9f)] private float aimStickThreshold = 0.35f;

        private InputActionMap playerMap;
        private InputActionMap systemMap;
        private InputAction move, aimPointer, aimStick, dash, ability1, ability2, restart;
        private Vector2 lastPointerPosition;

        public event Action DashPressed;
        public event Action<int> AbilityPressed;
        public event Action RestartPressed;

        public Vector2 Move => move.ReadValue<Vector2>();
        public Vector2 PointerPosition => aimPointer.ReadValue<Vector2>();
        public Vector2 AimStick => aimStick.ReadValue<Vector2>();

        public bool UsingStickAim { get; private set; }

        private void Awake()
        {
            InputActionAsset instance = Instantiate(actions);
            playerMap = instance.FindActionMap("Player", throwIfNotFound: true);
            systemMap = instance.FindActionMap("System", throwIfNotFound: true);

            move = playerMap.FindAction("Move", true);
            aimPointer = playerMap.FindAction("AimPointer", true);
            aimStick = playerMap.FindAction("AimStick", true);
            dash = playerMap.FindAction("Dash", true);
            ability1 = playerMap.FindAction("Ability1", true);
            ability2 = playerMap.FindAction("Ability2", true);
            restart = systemMap.FindAction("Restart", true);
        }

        private void OnEnable()
        {
            dash.performed += OnDash;
            ability1.performed += OnAbility1;
            ability2.performed += OnAbility2;
            restart.performed += OnRestart;
            playerMap.Enable();
            systemMap.Enable();
        }

        private void OnDisable()
        {
            dash.performed -= OnDash;
            ability1.performed -= OnAbility1;
            ability2.performed -= OnAbility2;
            restart.performed -= OnRestart;
            playerMap.Disable();
            systemMap.Disable();
        }

        private void Update()
        {
            if (AimStick.sqrMagnitude >= aimStickThreshold * aimStickThreshold)
            {
                UsingStickAim = true;
            }
            else
            {
                Vector2 pointer = PointerPosition;
                if ((pointer - lastPointerPosition).sqrMagnitude > 4f)
                    UsingStickAim = false;
                lastPointerPosition = pointer;
            }
        }

        public void SetGameplayEnabled(bool isEnabled)
        {
            if (isEnabled) playerMap.Enable();
            else playerMap.Disable();
        }

        private void OnDash(InputAction.CallbackContext _) => DashPressed?.Invoke();
        private void OnAbility1(InputAction.CallbackContext _) => AbilityPressed?.Invoke(0);
        private void OnAbility2(InputAction.CallbackContext _) => AbilityPressed?.Invoke(1);
        private void OnRestart(InputAction.CallbackContext _) => RestartPressed?.Invoke();
    }
}
