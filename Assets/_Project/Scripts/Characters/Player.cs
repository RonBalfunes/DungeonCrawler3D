using UnityEngine;

namespace DungeonCrawler
{
    public class Player : CharacterBase
    {
        private PlayerController _controller;
        private PlayerInteraction _interaction;

        protected override void Awake()
        {
            base.Awake();
            _controller = GetComponent<PlayerController>();
            _interaction = GetComponent<PlayerInteraction>();
        }

        public override void Die()
        {
            EventBus.Publish(new PlayerDiedEvent());
            gameObject.SetActive(false);
        }
    }
}
