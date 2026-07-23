using UnityEngine;
using UnityEngine.InputSystem;

namespace DungeonCrawler
{
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private float _interactionRange = 2.5f;
        [SerializeField] private LayerMask _interactionLayer;

        private Camera _camera;
        private IInteractable _currentTarget;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            DetectInteractable();

            if (_currentTarget != null && Keyboard.current.eKey.wasPressedThisFrame)
                _currentTarget.Interact();
        }

        private void DetectInteractable()
        {
            Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, _interactionRange, _interactionLayer))
            {
                if (hit.collider.TryGetComponent(out IInteractable interactable))
                    _currentTarget = interactable;
                else
                    _currentTarget = null;
            }
            else
            {
                _currentTarget = null;
            }
        }

        public string GetCurrentPrompt() => _currentTarget?.GetInteractionPrompt();
    }
}
