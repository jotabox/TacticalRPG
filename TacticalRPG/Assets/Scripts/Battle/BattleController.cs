using UnityEngine;
using System.Collections.Generic;
using TacticalRPG.Map;
using TacticalRPG.View;
using TTacticalRPG.Map;
using UnityEngine.InputSystem;
using System.Collections;


namespace TacticalRPG.Battle
{

    public class BattleController : MonoBehaviour
    {
        [SerializeField] private MapLoader mapLoader;
        [SerializeField] private MapView mapView;
        [SerializeField] private Transform unit;
        [SerializeField] private Vector2Int unitStartCell;
        [SerializeField] private int unitMovement = 4;
        [SerializeField] private float secondsPerCell = 0.12f;
        [SerializeField] private MovementType unitMovementType = MovementType.Walking;

        private BattleMap _map;
        private Camera _camera;
        private Vector2Int _unitCell;
        private ReachableArea _reachable;
        private bool _isMoving;

        private void Start()
        {
            _map = mapLoader.Map;
            _camera = Camera.main;
            _unitCell = unitStartCell;

            if(_map.GetCell(_unitCell).GetMovemetCost(unitMovementType) == null)
            {
                Debug.LogError($"A unidade começa em {_unitCell}, que é um terreno bloqueado para ela.");
            }

            unit.position = mapView.CellToWorldCenter(_unitCell);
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

            if (!_map.IsInside(clicked))
            {
                Deselect();
            }
            else if (clicked == _unitCell)
            {
                Select();
            }
            else if (_reachable != null && _reachable.Contains(clicked))
            {
                MoveUnitTo(clicked);
            }
            else
            {
                Deselect();
            }
        }

        private void Select()
        {
            _reachable = Pathfinder.GetReachableCells(_map, _unitCell, unitMovement, unitMovementType);
            mapView.ShowReachable(_reachable.Costs.Keys);
        }

        private void MoveUnitTo(Vector2Int destination)
        {
            List<Vector2Int> path = _reachable.GetPathTo(destination);
            Deselect();
            StartCoroutine(WalkAlong(path));
        }

        private void Deselect()
        {
            _reachable = null;
            mapView.ClearHighlight();
        }

        private IEnumerator WalkAlong(List<Vector2Int> path)
        {
            _isMoving = true;
            foreach (Vector2Int cell in path)
            {
                Vector3 from = unit.position;
                Vector3 to = mapView.CellToWorldCenter(cell);

                for(float t = 0f; t < 1f; t += Time.deltaTime/ secondsPerCell)
                {
                    unit.position = Vector3.Lerp(from, to, t);
                    yield return null;
                }

                unit.position = to;
                _unitCell = cell;
            }

            _isMoving = false;
        }
       
    }
}
