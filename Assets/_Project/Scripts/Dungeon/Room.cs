using System.Collections.Generic;
using UnityEngine;

namespace DungeonCrawler
{
    public enum RoomType { Start, Combat, Treasure, Boss }

    public class Room
    {
        public Vector2Int Position { get; }
        public Vector2Int Size { get; }
        public RoomType Type { get; set; }
        public List<Room> ConnectedRooms { get; }

        public Vector2Int Center => new Vector2Int(Position.x + Size.x / 2, Position.y + Size.y / 2);

        public Room(Vector2Int position, Vector2Int size)
        {
            Position = position;
            Size = size;
            ConnectedRooms = new List<Room>();
        }

        public bool Overlaps(Room other, int padding = 1)
        {
            return Position.x - padding < other.Position.x + other.Size.x + padding &&
                   Position.x + Size.x + padding > other.Position.x - padding &&
                   Position.y - padding < other.Position.y + other.Size.y + padding &&
                   Position.y + Size.y + padding > other.Position.y - padding;
        }

        public bool ContainsTile(Vector2Int tile)
        {
            return tile.x >= Position.x && tile.x < Position.x + Size.x &&
                   tile.y >= Position.y && tile.y < Position.y + Size.y;
        }
    }
}
