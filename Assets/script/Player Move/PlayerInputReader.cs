using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    /// <summary>
    /// Input System 입력을 읽어 이동 값과 점프 입력 상태를 다른 모듈에 제공한다.
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private InputAction moveAction;
        private InputAction jumpAction;
        private float lastJumpPressTime = float.NegativeInfinity;

        public float MoveX { get; private set; }
        public bool JumpHeld { get; private set; }
        public float LastJumpPressTime => lastJumpPressTime;

        private void Awake()
        {
            moveAction = new InputAction("Move", InputActionType.Value);

            moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d");

            moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/rightArrow");

            jumpAction = new InputAction(
                "Jump",
                InputActionType.Button,
                "<Keyboard>/space"
            );

            jumpAction.started += OnJumpStarted;
            jumpAction.canceled += OnJumpCanceled;
        }

        private void OnEnable()
        {
            moveAction.Enable();
            jumpAction.Enable();
        }

        private void Update()
        {
            MoveX = Mathf.Clamp(moveAction.ReadValue<float>(), -1f, 1f);
        }

        private void OnDisable()
        {
            moveAction.Disable();
            jumpAction.Disable();
            MoveX = 0f;
            JumpHeld = false;
        }

        private void OnDestroy()
        {
            jumpAction.started -= OnJumpStarted;
            jumpAction.canceled -= OnJumpCanceled;
            moveAction.Dispose();
            jumpAction.Dispose();
        }

        private void OnJumpStarted(InputAction.CallbackContext context)
        {
            JumpHeld = true;
            lastJumpPressTime = Time.time;
        }

        private void OnJumpCanceled(InputAction.CallbackContext context)
        {
            JumpHeld = false;
        }

        // 점프가 실행되면 기록된 입력을 비워 중복 점프를 막는다.
        public void ConsumeJump()
        {
            lastJumpPressTime = float.NegativeInfinity;
        }
    }
}
