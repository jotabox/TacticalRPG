using UnityEngine;

namespace TacticalRPG.Map
{
    public class Cell 
    {
        public Vector2Int Position { get; }
        public TerrainType BaseTerrain { get; }

        public Cell (Vector2Int position , TerrainType baseTerrain)
        {
            Position = position;
            BaseTerrain = baseTerrain;
        }

        public int? GetMovementCost(MovementType movementType)
        {
            return BaseTerrain.GetMovementCost(movementType);
        }
        
    }
}
