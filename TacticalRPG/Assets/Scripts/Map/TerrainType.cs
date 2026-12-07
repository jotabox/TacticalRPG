using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TacticalRPG.Map
{
    [CreateAssetMenu(fileName = "Terrain_New", menuName = "TacticalRPG/Terrain Type")]
    public class TerrainType : ScriptableObject
    {

        [Serializable]
        private struct MovementCost
        {
            public MovementType movementType;
            [Min(1)] public int cost;
        }

        [SerializeField] private string displayName;
        [SerializeField] private TileBase tile;
        [SerializeField, Range(-100, 100)] private int defenseBonusPercent;
        [SerializeField] private MovementCost[] movementCosts;

        public string DisplayName => displayName;
        public TileBase Tile => tile;
        public int DefenseBonusPercent => defenseBonusPercent;

        public int? GetMovementCost(MovementType movementType)
        {
            foreach (MovementCost entry in movementCosts)
            {
                if(entry.movementType == movementType)
                {
                    return entry.cost;
                }

            }

            return null;
        }

        public static TerrainType Create(string displayName, int defenseBonusercent, params (MovementType type, int cost)[] costs)
        {
            var terrain = CreateInstance<TerrainType>();
            terrain.displayName = displayName;
            terrain.defenseBonusPercent = defenseBonusercent;
            terrain.movementCosts = new MovementCost[costs.Length];

            for (int i = 0; i < costs.Length; i++)
            {
                terrain.movementCosts[i] = new MovementCost
                {
                    movementType = costs[i].type,
                    cost = costs[i].cost
                };
            }

            return terrain;
        }


        private void OnValidate()
        {
            if(movementCosts == null)
            {
                return;
            }

            var seen = new HashSet<MovementType>();
            foreach (MovementCost entry in movementCosts)
            {
                if (!seen.Add(entry.movementType))
                {
                    Debug.LogWarning(
                    $"{name}: tipo de movimento repetido ({entry.movementType}). Vale só o primeiro.",
                        this);
                }

            }
        }
    }
}
