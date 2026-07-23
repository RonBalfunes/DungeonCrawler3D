using System.Collections.Generic;
using UnityEngine;

namespace DungeonCrawler
{
    public class DungeonGenerator : MonoBehaviour
    {
        [SerializeField] private int _roomCount = 8;
        [SerializeField] private Vector2Int _minRoomSize = new Vector2Int(4, 4);
        [SerializeField] private Vector2Int _maxRoomSize = new Vector2Int(8, 8);
        [SerializeField] private Vector2Int _gridSize = new Vector2Int(60, 60);
        [SerializeField] private int _maxPlacementAttempts = 30;

        public List<Room> Rooms { get; private set; } = new();
        public List<Corridor> Corridors { get; private set; } = new();

        public void Generate()
        {
            Rooms.Clear();
            Corridors.Clear();

            PlaceRooms();
            ConnectRooms();
            AssignRoomTypes();
        }

        private void PlaceRooms()
        {
            for (int i = 0; i < _roomCount; i++)
            {
                for (int attempt = 0; attempt < _maxPlacementAttempts; attempt++)
                {
                    Vector2Int size = new Vector2Int(
                        Random.Range(_minRoomSize.x, _maxRoomSize.x + 1),
                        Random.Range(_minRoomSize.y, _maxRoomSize.y + 1)
                    );

                    Vector2Int position = new Vector2Int(
                        Random.Range(1, _gridSize.x - size.x - 1),
                        Random.Range(1, _gridSize.y - size.y - 1)
                    );

                    Room candidate = new Room(position, size);

                    bool overlaps = false;
                    foreach (Room existing in Rooms)
                    {
                        if (candidate.Overlaps(existing))
                        {
                            overlaps = true;
                            break;
                        }
                    }

                    if (!overlaps)
                    {
                        Rooms.Add(candidate);
                        break;
                    }
                }
            }
        }

        private void ConnectRooms()
        {
            if (Rooms.Count < 2) return;

            List<Room> connected = new List<Room> { Rooms[0] };
            List<Room> unconnected = new List<Room>(Rooms);
            unconnected.RemoveAt(0);

            while (unconnected.Count > 0)
            {
                Room bestA = null, bestB = null;
                float bestDist = float.MaxValue;

                foreach (Room c in connected)
                {
                    foreach (Room u in unconnected)
                    {
                        float dist = Vector2Int.Distance(c.Center, u.Center);
                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            bestA = c;
                            bestB = u;
                        }
                    }
                }

                bestA.ConnectedRooms.Add(bestB);
                bestB.ConnectedRooms.Add(bestA);
                Corridors.Add(new Corridor(bestA, bestB));
                connected.Add(bestB);
                unconnected.Remove(bestB);
            }
        }

        private void AssignRoomTypes()
        {
            if (Rooms.Count == 0) return;

            Rooms[0].Type = RoomType.Start;
            Rooms[Rooms.Count - 1].Type = RoomType.Boss;

            for (int i = 1; i < Rooms.Count - 1; i++)
                Rooms[i].Type = Random.value < 0.25f ? RoomType.Treasure : RoomType.Combat;
        }
    }
}
