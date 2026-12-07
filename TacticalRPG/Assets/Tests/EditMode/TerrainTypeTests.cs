using NUnit.Framework;
using TacticalRPG.Map;
using UnityEngine;

namespace TacticalRPG.Tests
{
    public class TerrainTypeTests
    {
        [Test]
        public void GetMovementCost_ReturnsTheCostOfThatMovementType()
        {
            TerrainType forest = TerrainType.Create(
                "Floresta", 15, (MovementType.Walking, 2), (MovementType.Flying, 1));

            Assert.AreEqual(2, forest.GetMovementCost(MovementType.Walking));
            Assert.AreEqual(1, forest.GetMovementCost(MovementType.Flying));
        }

        [Test]
        public void GetMovementCost_IsNullWhenTheTypeIsNotListed()
        {
            TerrainType water = TerrainType.Create(
                "Água profunda", 0, (MovementType.Flying, 1));

            Assert.IsNull(water.GetMovementCost(MovementType.Walking));
            Assert.AreEqual(1, water.GetMovementCost(MovementType.Flying));
        }

        [Test]
        public void GetMovementCost_WithNoCostsAtAll_IsNullForEveryType()
        {
            TerrainType wall = TerrainType.Create("Muralha", 0);

            Assert.IsNull(wall.GetMovementCost(MovementType.Walking));
            Assert.IsNull(wall.GetMovementCost(MovementType.Flying));
        }
    }
}
