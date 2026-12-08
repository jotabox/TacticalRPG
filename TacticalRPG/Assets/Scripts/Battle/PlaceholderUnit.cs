using TacticalRPG.Map;
using UnityEngine;

namespace TacticalRPG.Battle
{
    public class PlaceholderUnit : MonoBehaviour
    {
        [SerializeField] private Vector2Int startCell;
        [SerializeField] private int movementPoints = 4;
        [SerializeField] private MovementType movementType = MovementType.Walking;

        public Vector2Int StartCell => startCell;
        public int MovementPoints => movementPoints;
        public MovementType MoveType => movementType;
        public Vector2Int CellPosition { get; private set; }

        public void Place(Vector2Int cell, Vector3 worldPosition)
        {
            CellPosition = cell;
            transform.position = worldPosition;
        }
    }
}
