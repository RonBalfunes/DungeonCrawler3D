using UnityEngine;
using UnityEngine.InputSystem;

namespace DungeonCrawler
{
    [RequireComponent(typeof(CharacterController), typeof(Player))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _jumpHeight = 1.5f;
        [SerializeField] private float _gravity = -25f;

        private CharacterController _characterController;
        private Player _player;
        private Transform _cameraTransform;
        private Vector3 _velocity;
        private bool _isGrounded;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _player = GetComponent<Player>();
        }

        private void Start()
        {
            _cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (!_player.IsAlive) return;

            HandleGravity();
            HandleMovement();
            HandleJump();
        }

        private void HandleGravity()
        {
            _isGrounded = Physics.CheckSphere(transform.position + Vector3.down * 0.9f, 0.15f);
            if (_isGrounded && _velocity.y < 0f)
                _velocity.y = -2f;

            _velocity.y += _gravity * Time.deltaTime;

            _characterController.Move(_velocity * Time.deltaTime);
        }

        private void HandleMovement()
        {
            Vector2 input = Vector2.zero;
            if (Keyboard.current.wKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed) input.y -= 1f;
            if (Keyboard.current.aKey.isPressed) input.x -= 1f;
            if (Keyboard.current.dKey.isPressed) input.x += 1f;

            Vector3 move = _cameraTransform.forward * input.y + _cameraTransform.right * input.x;
            move.y = 0f;
            move.Normalize();

            _characterController.Move(move * _player.Stats.MoveSpeed * Time.deltaTime);
        }

        private void HandleJump()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame && _isGrounded)
                _velocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }
    }
}
