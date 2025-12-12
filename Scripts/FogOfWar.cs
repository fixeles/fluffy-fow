using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;

namespace FPS.FoW
{
    internal class FogOfWar : MonoBehaviour
    {
        private readonly List<IRevealer> _revealers = new();
        private readonly HashSet<IRevealable> _hiders = new();
        private readonly HashSet<FogCell> _visibleCells = new();

        [SerializeField] private float _edgeSharpness = 1;
        [SerializeField] private FogGridBuilder _fogGridBuilder;

        private float _fogHeight;


        private bool IsHiderVisible(IHider hider)
        {
            foreach (var revealer in _revealers)
            {
                if ((hider.Position - revealer.Position).sqrMagnitude <
                    revealer.Radius * revealer.Radius * revealer.RevealForce * revealer.RevealForce)
                {
                    return true;
                }
            }

            return false;
        }

        private void Awake()
        {
            _fogHeight = transform.position.y;
            var mainCamera = Camera.main;
            Assert.IsNotNull(mainCamera, "Mark main camera by tag 'MainCamera'");
            var fowCamera = mainCamera.transform.GetChild(0).GetComponent<Camera>();
            Debug.LogError(fowCamera.name);
            Assert.IsNotNull(mainCamera, "Place FoWCamera prefab on MainCamera");

            fowCamera.depth = mainCamera.depth + 1;
            fowCamera.farClipPlane = mainCamera.farClipPlane;
            fowCamera.nearClipPlane = mainCamera.nearClipPlane;


            if (_fogGridBuilder.CreatedCells.Length == 0)
                BuildFogGrid();

            foreach (var cell in _fogGridBuilder.CreatedCells)
                cell.Init(_fogGridBuilder.Color);

            _fogGridBuilder = null;
            FogCell.VisionStatusChangedEvent += UpdateVisibleCells;
            FogHider.HiderSpawnedEvent += OnHiderSpawned;
            FogHider.HiderDestroyedEvent += OnHiderDestroyed;
            FogRevealer.RevealerActivityEvent += OnRevealerActivityChanged;
        }

        private void OnHiderDestroyed(IRevealable hider)
        {
            _hiders.Remove(hider);
        }

        private void OnHiderSpawned(IRevealable hider)
        {
            _hiders.Add(hider);
        }

        private void OnDestroy()
        {
            FogRevealer.RevealerActivityEvent -= OnRevealerActivityChanged;
            FogHider.HiderSpawnedEvent -= OnHiderSpawned;
        }

        private void OnRevealerActivityChanged(IRevealer revealer, bool isActive)
        {
            if (isActive)
                _revealers.Add(revealer);
            else
                _revealers.Remove(revealer);
        }

        private void UpdateVisibleCells(FogCell cell)
        {
            if (!_visibleCells.Add(cell))
                _visibleCells.Remove(cell);
        }

        [ContextMenu(nameof(BuildFogGrid))]
        private void BuildFogGrid()
        {
            _fogGridBuilder.Build(transform);
        }

        private void Update()
        {
            //todo: job?
            foreach (var hider in _hiders)
                hider.IsVisible = IsHiderVisible(hider);

            foreach (var cell in _visibleCells)
                cell.StartJob(_revealers, _fogHeight, _edgeSharpness);
        }

        private void LateUpdate()
        {
            foreach (var cell in _visibleCells)
                cell.FinishJob();
        }

        [Serializable]
        private class FogGridBuilder
        {
            private const float CellSize = 6;

            [SerializeField] private Color _color = Color.black;
            [SerializeField] private Vector2Int _size = new(10, 10);
            [SerializeField] private FogCell _fogCellPrefab;
            [SerializeField] private FogCell[] _createdCells;

            public FogCell[] CreatedCells => _createdCells;
            public Color Color => _color;

            public void Build(Transform parent)
            {
                foreach (var cell in _createdCells)
                {
#if UNITY_EDITOR
                    if (!Application.isPlaying)
                    {
                        DestroyImmediate(cell.gameObject);
                        continue;
                    }
#endif
                    Destroy(cell.gameObject);
                }

                if (_fogCellPrefab == null)
                    return;

                _createdCells = new FogCell[_size.x * _size.y];
                float zDefault = -((_size.y - 1) * CellSize / 2);
                Vector3 nextLocalPos = new() { x = -((_size.x - 1) * CellSize / 2), z = zDefault };

                for (int x = 0; x < _size.x; x++)
                {
                    for (int y = 0; y < _size.y; y++)
                    {
                        _createdCells[x * _size.y + y] = Instantiate(_fogCellPrefab, parent.position + nextLocalPos, parent.rotation, parent);
                        nextLocalPos.z += CellSize;
                    }

                    nextLocalPos.x += CellSize;
                    nextLocalPos.z = zDefault;
                }

                int tintColor = Shader.PropertyToID("_TintColor");
                CreatedCells.First().GetComponent<Renderer>().sharedMaterial.SetColor(tintColor, _color);
            }
        }
    }
}