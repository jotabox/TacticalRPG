using TacticalRPG.Map;

namespace TacticalRPG.Tests
{
    public static class TestTerrains
    {
        public static TerrainType Plains()
        {
            return TerrainType.Create("Planície", 0,
                (MovementType.Walking, 1), (MovementType.Flying, 1));
        }

        public static TerrainType Forest()
        {
            return TerrainType.Create("Floresta", 15,
                (MovementType.Walking, 2), (MovementType.Flying, 1));
        }

        public static TerrainType Water()
        {
            return TerrainType.Create("Água", 0, (MovementType.Flying, 1));
        }
    }
}