using System.Collections.Generic;
using UnityEngine;

namespace DungeonCrawler
{
    public class Corridor
    {
        public Room RoomA { get; }
        public Room RoomB { get; }
        public List<Vector2Int> Tiles { get; }

        public Corridor(Room roomA, Room roomB)
        {
            RoomA = roomA;
            RoomB = roomB;
            Tiles = new List<Vector2Int>();
            BuildPath();
        }

        private void BuildPath()
        {
            Vector2Int start = RoomA.Center;
            Vector2Int end = RoomB.Center;
            Vector2Int corner = new Vector2Int(end.x, start.y);

            AddLine(start, corner);
            AddLine(corner, end);
        }

        private void AddLine(Vector2Int from, Vector2Int to)
        {
            int dx = (int)Mathf.Sign(to.x - from.x);
            int dy = (int)Mathf.Sign(to.y - from.y);

            Vector2Int current = from;
            while (current != to)
            {
                Tiles.Add(current);
                if (current.x != to.x) current.x += dx;
                else current.y += dy;
            }
            Tiles.Add(to);
        }
    }
}
