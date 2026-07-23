using System.Collections.Generic;
using UnityEngine;

namespace DungeonCrawler
{
    public class DungeonVisualizer : MonoBehaviour
    {
        [SerializeField] private DungeonGenerator _generator;
        [SerializeField] private float _tileSize = 1f;
        [SerializeField] private Transform _playerTransform;

        private static readonly Dictionary<RoomType, Color> RoomColors = new()
        {
            { RoomType.Start,    Color.green  },
            { RoomType.Combat,   Color.gray   },
            { RoomType.Treasure, Color.yellow },
            { RoomType.Boss,     Color.red    }
        };

        private GameObject _dungeonRoot;

        private void Start()
        {
            _generator.Generate();
            Visualize();
            PlacePlayerAtStart();
        }

        private void PlacePlayerAtStart()
        {
            if (_playerTransform == null || _generator.Rooms.Count == 0) return;

            Room startRoom = _generator.Rooms[0];
            Vector3 spawnPos = new Vector3(
                startRoom.Center.x * _tileSize,
                2f,
                startRoom.Center.y * _tileSize
            );
            _playerTransform.position = spawnPos;
        }

        public void Visualize()
        {
            if (_dungeonRoot != null)
                Destroy(_dungeonRoot);

            _dungeonRoot = new GameObject("DungeonLayout");

            foreach (Room room in _generator.Rooms)
                DrawRoom(room);

            foreach (Corridor corridor in _generator.Corridors)
                DrawCorridor(corridor);
        }

        private void DrawRoom(Room room)
        {
            Color color = RoomColors[room.Type];

            for (int x = 0; x < room.Size.x; x++)
            {
                for (int z = 0; z < room.Size.y; z++)
                {
                    Vector3 worldPos = new Vector3(
                        (room.Position.x + x) * _tileSize,
                        0f,
                        (room.Position.y + z) * _tileSize
                    );
                    SpawnTile(worldPos, color, $"Floor_{room.Type}");
                }
            }
        }

        private void DrawCorridor(Corridor corridor)
        {
            foreach (Vector2Int tile in corridor.Tiles)
            {
                Vector3 worldPos = new Vector3(tile.x * _tileSize, 0f, tile.y * _tileSize);
                SpawnTile(worldPos, Color.white, "Corridor");
            }
        }

        private void SpawnTile(Vector3 position, Color color, string tileName)
        {
            GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tile.name = tileName;
            tile.transform.SetParent(_dungeonRoot.transform);
            tile.transform.position = position;
            tile.transform.localScale = new Vector3(_tileSize, 0.1f, _tileSize);
            tile.GetComponent<Renderer>().material.color = color;
        }
    }
}
