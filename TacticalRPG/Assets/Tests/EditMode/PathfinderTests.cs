using NUnit.Framework;
using System;
using TacticalRPG.Map;
using TTacticalRPG.Map;
using UnityEngine;

namespace TacticalRPG.Tests
{
    public class PathfinderTests
    {
        // A primeira  linha  é o topo do mapa (maior Y)
        private static BattleMap MapFrom(params string[] rows)
        {

            TerrainType plains = TestTerrains.Plains();
            TerrainType forest = TestTerrains.Forest();
            TerrainType water = TestTerrains.Water();

            int height = rows.Length;
            int width = rows[0].Length;
            var terrains = new TerrainType[width, height];

            for (int row = 0; row < height; row++)
            {
                int y = height - 1 - row;
                for (int x = 0; x < width; x++)
                {
                    terrains[x, y] = rows[row][x] switch
                    {
                        'P' => plains,
                        'F' => forest,
                        'W' => water,
                        _ => throw new ArgumentException($"Letra Inválida: {rows[row][x]}")
                    };
                }
            }

            return new BattleMap(terrains);
        }

        private static ReachableArea Walk(BattleMap map, Vector2Int start, int movement)
        {
            return Pathfinder.GetReachableCells(map, start, movement, MovementType.Walking);
        }

        [Test]
        public void OpenPlains_ReachesEveryCellWithinMovement()
        {
            BattleMap map = MapFrom("PPPPP", "PPPPP", "PPPPP", "PPPPP", "PPPPP");

            var reachable = Walk(map, new Vector2Int(2, 2), 2).Costs;

            Assert.AreEqual(13, reachable.Count);
            Assert.AreEqual(0, reachable[new Vector2Int(2, 2)]);
            Assert.AreEqual(2, reachable[new Vector2Int(4, 2)]);
        }

        [Test]
        public void Forest_CostsTwo()
        {
            BattleMap map = MapFrom("PFP");

            var reachable = Walk(map, new Vector2Int(0, 0), 2).Costs;

            Assert.AreEqual(2, reachable[new Vector2Int(1, 0)]);
            Assert.IsFalse(reachable.ContainsKey(new Vector2Int(2, 0)));
        }

        [Test]
        public void Water_BlocksEvenWithLargeMovement()
        {
            BattleMap map = MapFrom("PWP");

            var reachable = Walk(map, new Vector2Int(0, 0), 10).Costs;

            Assert.AreEqual(1, reachable.Count);
        }

        [Test]
        public void ChoosesCheapestPath_NotTheShortestInSteps()
        {
            // Direto pelo meio: 2+2+2+1 = 7. Contornando por baixo: 6.
            BattleMap map = MapFrom("PFFFP", "PPPPP");

            var reachable = Walk(map, new Vector2Int(0, 1), 10).Costs;

            Assert.AreEqual(6, reachable[new Vector2Int(4, 1)]);
        }

        [Test]
        public void ZeroMovement_ReachesOnlyTheStartCell()
        {
            BattleMap map = MapFrom("PPP");

            var reachable = Walk(map, new Vector2Int(1, 0), 0).Costs;

            Assert.AreEqual(1, reachable.Count);
            Assert.AreEqual(0, reachable[new Vector2Int(1, 0)]);
        }

        [Test]
        public void StartOutsideTheMap_Throws()
        {
            BattleMap map = MapFrom("PPP");

            Assert.Throws<ArgumentOutOfRangeException>(
                () => Walk(map, new Vector2Int(-1, 0), 3));
        }


        [Test]
        public void PathToANeighbor_IsASingleStep()
        {
            BattleMap map = MapFrom("PPP");
            var area = Walk(map, new Vector2Int(0, 0), 5);

            CollectionAssert.AreEqual(
                new[] { new Vector2Int(1, 0) },
                area.GetPathTo(new Vector2Int(1, 0)));
        }

        [Test]
        public void Path_ListsEveryCellFromFirstStepToDestination()
        {
            BattleMap map = MapFrom("PPPP");
            var area = Walk(map, new Vector2Int(0, 0), 5);

            CollectionAssert.AreEqual(
                new[] { new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(3, 0) },
                area.GetPathTo(new Vector2Int(3, 0)));
        }

        [Test]
        public void Path_FollowsTheCheapestRoute()
        {
            BattleMap map = MapFrom("PFFFP", "PPPPP");
            var area = Walk(map, new Vector2Int(0, 1), 10);

            CollectionAssert.AreEqual(
                new[]
                {
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0),
            new Vector2Int(3, 0), new Vector2Int(4, 0), new Vector2Int(4, 1)
                },
                area.GetPathTo(new Vector2Int(4, 1)));
        }

        [Test]
        public void PathToTheStartCell_IsEmpty()
        {
            BattleMap map = MapFrom("PPP");
            var area = Walk(map, new Vector2Int(1, 0), 3);

            Assert.AreEqual(0, area.GetPathTo(new Vector2Int(1, 0)).Count);
        }

        [Test]
        public void PathToAnUnreachableCell_Throws()
        {
            BattleMap map = MapFrom("PWP");
            var area = Walk(map, new Vector2Int(0, 0), 10);

            Assert.Throws<ArgumentException>(() => area.GetPathTo(new Vector2Int(2, 0)));
        }

        [Test]
        public void Flying_CrossesWaterThatBlocksWalking()
        {
            BattleMap map = MapFrom("PWP");
            var origin = new Vector2Int(0, 0);

            var flying = Pathfinder.GetReachableCells(map, origin, 2, MovementType.Flying).Costs;
            var walking = Pathfinder.GetReachableCells(map, origin, 2, MovementType.Walking).Costs;

            Assert.AreEqual(2, flying[new Vector2Int(2, 0)]);
            Assert.IsFalse(walking.ContainsKey(new Vector2Int(2, 0)));
        }

        [Test]
        public void Flying_PaysOnePerCellEvenInForest()
        {
            BattleMap map = MapFrom("PFP");

            var reachable = Pathfinder.GetReachableCells(
                map, new Vector2Int(0, 0), 2, MovementType.Flying).Costs;

            Assert.AreEqual(2, reachable[new Vector2Int(2, 0)]);
        }

    }
}
