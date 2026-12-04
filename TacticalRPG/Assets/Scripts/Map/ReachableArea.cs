using System;
using System.Collections.Generic;
using UnityEngine;

namespace TacticalRPG.Map
{
    public class ReachableArea 
    {

        private readonly Vector2Int _start;
        private readonly Dictionary<Vector2Int, int> _costs;
        private readonly Dictionary<Vector2Int, Vector2Int> _previous;

        public ReachableArea(Vector2Int start, Dictionary<Vector2Int,int> cost, Dictionary<Vector2Int, Vector2Int> previous)
        {
            _start = start;
            _costs = cost;
            _previous = previous;
        }

        public IReadOnlyDictionary<Vector2Int, int> Costs => _costs;

        public bool Contains(Vector2Int cell)
        {
            return _costs.ContainsKey(cell);
        }

        public List<Vector2Int> GetPathTo(Vector2Int destination)
        {
            if (!Contains(destination))
            {
                throw new ArgumentException($"{destination} não é alcançável.", nameof(destination));
            }

            var path = new List<Vector2Int>();
            Vector2Int current = destination;

            while (current != _start)
            {
                path.Add(current);
                current = _previous[current];
            }

            path.Reverse();
            return path;
        }
    }
}
