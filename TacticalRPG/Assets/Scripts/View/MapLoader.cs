using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using TacticalRPG.Map;

namespace TacticalRPG.View
{
    public class MapLoader : MonoBehaviour
    {
        [SerializeField] private Tilemap terrainTilemap;
        [SerializeField] private TerrainType[] terrainTypes;

        public BattleMap Map { get; private set; }

        private void Awake()
        {
            Map = Load();
            Debug.Log($"Mapa carregado: {Map.Width}x{Map.Height}. "
                + $"Célula (0,0): {Map.GetCell(Vector2Int.zero).BaseTerrain.DisplayName}");
        }

        private Dictionary<TileBase, TerrainType> BuildTileLookup()
        {
            var lookup = new Dictionary<TileBase, TerrainType>();

            foreach (TerrainType terrain in terrainTypes)
            {
                if (terrain == null)
                {
                    throw new InvalidOperationException("A lista de terrenos tem um item vazio.");
                }

                if (terrain.Tile == null)
                {
                    throw new InvalidOperationException($"O terreno {terrain.name} não tem tile.");
                }

                if (!lookup.TryAdd(terrain.Tile, terrain))
                {
                    throw new InvalidOperationException(
                        $"O tile {terrain.Tile.name} está ligado a mais de um terreno.");
                }
            }

            return lookup;
        }

        private BattleMap Load()
        {
            Dictionary<TileBase, TerrainType> tileToTerrain = BuildTileLookup();

            terrainTilemap.CompressBounds();
            BoundsInt bounds = terrainTilemap.cellBounds;

            if (bounds.xMin != 0 || bounds.yMin != 0)
            {
                Debug.LogWarning("O mapa deveria começar na célula (0,0).");
            }

            int width = bounds.size.x;
            int height = bounds.size.y;
            var terrains = new TerrainType[width, height];
            int invalidCells = 0;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    TileBase tile = terrainTilemap.GetTile(new Vector3Int(x, y, 0));

                    if (tile == null)
                    {
                        Debug.LogError($"Célula ({x},{y}) está vazia.");
                        invalidCells++;
                        continue;
                    }

                    if (!tileToTerrain.TryGetValue(tile, out TerrainType terrain))
                    {
                        Debug.LogError($"Célula ({x},{y}) tem um tile sem terreno: {tile.name}");
                        invalidCells++;
                        continue;
                    }

                    terrains[x, y] = terrain;
                }
            }

            if (invalidCells > 0)
            {
                throw new InvalidOperationException(
                    $"O mapa tem {invalidCells} célula(s) inválida(s).");
            }

            return new BattleMap(terrains);
        }
    }
}