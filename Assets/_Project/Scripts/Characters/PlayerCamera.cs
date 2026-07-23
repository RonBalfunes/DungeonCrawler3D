using UnityEngine;
using UnityEngine.InputSystem;

namespace DungeonCrawler
{
    public class PlayerCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private float _sensitivity = 2f;
        [SerializeField] private float _distance = 4f;
        [SerializeField] private float _heightOffset = 1.5f;
        [SerializeField] private float _minVerticalAngle = -30f;
        [SerializeField] private float _maxVerticalAngle = 60f;

        private float _yaw;
        private float _pitch;

        private void Start()
        {
            _pitch = -15f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            _yaw += mouseDelta.x * _sensitivity;
            _pitch -= mouseDelta.y * _sensitivity;
            _pitch = Mathf.Clamp(_pitch, _minVerticalAngle, _maxVerticalAngle);

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 targetPosition = _target.position + Vector3.up * _heightOffset;
            transform.position = targetPosition - rotation * Vector3.forward * _distance;
            transform.rotation = rotation;
        }
    }
}
