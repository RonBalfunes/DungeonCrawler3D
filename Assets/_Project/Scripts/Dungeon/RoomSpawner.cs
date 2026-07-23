using System.Collections.Generic;
using UnityEngine;

namespace DungeonCrawler
{
    public class RoomSpawner : MonoBehaviour
    {
        [SerializeField] private DungeonGenerator _generator;
        [SerializeField] private GameObject _enemyPrefab;
        [SerializeField] private float _tileSize = 1f;

        private readonly List<GameObject> _spawnedObjects = new();

        public void SpawnAll()
        {
            ClearSpawned();

            foreach (Room room in _generator.Rooms)
                SpawnRoom(room);
        }

        private void SpawnRoom(Room room)
        {
            Vector3 center = new Vector3(
                (room.Position.x + room.Size.x * 0.5f) * _tileSize,
                1f,
                (room.Position.y + room.Size.y * 0.5f) * _tileSize
            );

            switch (room.Type)
            {
                case RoomType.Combat:
                    SpawnEnemy(center);
                    break;
                case RoomType.Boss:
                    SpawnEnemy(center);
                    SpawnEnemy(center + Vector3.right * 2f);
                    break;
            }
        }

        private void SpawnEnemy(Vector3 position)
        {
            if (_enemyPrefab == null) return;
            _spawnedObjects.Add(Instantiate(_enemyPrefab, position, Quaternion.identity));
        }

        private void ClearSpawned()
        {
            foreach (GameObject obj in _spawnedObjects)
                if (obj != null) Destroy(obj);
            _spawnedObjects.Clear();
        }
    }
}
