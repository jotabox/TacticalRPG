using System.Collections;
using System.Collections.Generic;
using TacticalRPG.Map;
using TacticalRPG.View;
using TTacticalRPG.Map;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TacticalRPG.Battle
{
    public class BattleController : MonoBehaviour
    {
        [SerializeField] private MapLoader mapLoader;
        [SerializeField] private MapView mapView;
        [SerializeField] private PlaceholderUnit[] units;
        [SerializeField] private float secondsPerCell = 0.12f;

        private BattleMap _map;
        private Camera _camera;
        private PlaceholderUnit _selected;   // null = nada selecionado
        private ReachableArea _reachable;
        private bool _isMoving;

        private void Start()
        {
            _map = mapLoader.Map;
            _camera = Camera.main;

            var taken = new HashSet<Vector2Int>();

            foreach (PlaceholderUnit unit in units)
            {
                Vector2Int cell = unit.StartCell;

                if (!_map.IsInside(cell) || _map.GetCell(cell).GetMovementCost(unit.MoveType) == null)
                {
                    Debug.LogError($"{unit.name} começa em {cell}, uma célula inválida para ela.", unit);
                }
                else if (!taken.Add(cell))
                {
                    Debug.LogError($"{unit.name} começa em {cell}, que já está ocupada.", unit);
                }

                unit.Place(cell, mapView.CellToWorldCenter(cell));
            }
        }

        private void Update()
        {
            if (_isMoving)
            {
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            {
                return;
            }

            Vector3 world = _camera.ScreenToWorldPoint(mouse.position.ReadValue());
            Vector2Int clicked = mapView.WorldToCell(world);

            PlaceholderUnit unitHere = FindUnitAt(clicked);

            if (unitHere != null)
            {
                Select(unitHere);
            }
            else if (_reachable != null && _reachable.Contains(clicked))
            {
                MoveSelectedTo(clicked);
            }
            else
            {
                Deselect();
            }
        }

        private PlaceholderUnit FindUnitAt(Vector2Int cell)
        {
            foreach (PlaceholderUnit unit in units)
            {
                if (unit.CellPosition == cell)
                {
                    return unit;
                }
            }

            return null;
        }

        private void Select(PlaceholderUnit unit)
        {
            _selected = unit;
            _reachable = Pathfinder.GetReachableCells(
                _map, unit.CellPosition, unit.MovementPoints, unit.MoveType);
            mapView.ShowReachable(GetFreeDestinations());
        }

        private List<Vector2Int> GetFreeDestinations()
        {
            var free = new List<Vector2Int>();

            foreach (Vector2Int cell in _reachable.Costs.Keys)
            {
                if (FindUnitAt(cell) == null)
                {
                    free.Add(cell);
                }
            }

            return free;
        }

        private void MoveSelectedTo(Vector2Int destination)
        {
            PlaceholderUnit unit = _selected;
            List<Vector2Int> path = _reachable.GetPathTo(destination);
            Deselect();
            StartCoroutine(WalkAlong(unit, path));
        }

        private void Deselect()
        {
            _selected = null;
            _reachable = null;
            mapView.ClearHighlight();
        }

        private IEnumerator WalkAlong(PlaceholderUnit unit, List<Vector2Int> path)
        {
            _isMoving = true;

            foreach (Vector2Int cell in path)
            {
                Vector3 from = unit.transform.position;
                Vector3 to = mapView.CellToWorldCenter(cell);

                for (float t = 0f; t < 1f; t += Time.deltaTime / secondsPerCell)
                {
                    unit.transform.position = Vector3.Lerp(from, to, t);
                    yield return null;
                }

                unit.Place(cell, to);
            }

            _isMoving = false;
        }
    }
}