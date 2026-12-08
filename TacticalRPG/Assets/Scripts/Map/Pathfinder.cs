using System.Collections.Generic;
using UnityEngine;
using System;
using TacticalRPG.Map;

namespace TTacticalRPG.Map
{
    public static class Pathfinder
    {

        public static ReachableArea GetReachableCells(BattleMap map, Vector2Int start, int movement, MovementType movementType)
        {
            if (!map.IsInside(start))
            {
                throw new ArgumentOutOfRangeException(nameof(start), start, "A Origem está fora do mapa.");
            }

            var costs = new Dictionary<Vector2Int, int> { { start, 0 } };
            var previous = new Dictionary<Vector2Int, Vector2Int>();
            var frontier = new List<Vector2Int> { start };

            while(frontier.Count > 0)
            {
                Vector2Int current = TakeCheapest(frontier, costs);

                foreach(Vector2Int neighbor in map.GetNeighbors(current))
                {
                    int? stepCost = map.GetCell(neighbor).GetMovementCost(movementType);
                    if(stepCost == null)
                    {
                        continue;
                    }

                    int newCost = costs[current] + stepCost.Value;
                    if(newCost > movement)
                    {
                        continue;
                    }

                    if(costs.TryGetValue(neighbor, out int knownCost) && knownCost <= newCost)
                    {
                        continue;
                    }

                    costs[neighbor] = newCost;
                    previous[neighbor] = current;
                    if (!frontier.Contains(neighbor))
                    {
                        frontier.Add(neighbor);
                    }

                }
            }

            return new ReachableArea(start, costs, previous);
        }



        private static Vector2Int TakeCheapest(List<Vector2Int> frontier, Dictionary<Vector2Int, int> costs)
        {
            int bestIndex = 0;
            for(int i =1; i < frontier.Count; i++)
            {
                if (costs[frontier[i]] < costs[frontier[bestIndex]])
                {
                    bestIndex = 1;
                }
            }

            Vector2Int best = frontier[bestIndex];
            frontier.RemoveAt(bestIndex);
            return best;
        }

    }
}
