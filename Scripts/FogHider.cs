using System;
using UnityEngine;

namespace FPS.FoW
{
    public interface IHider
    {
        Vector3 Position { get; }
        bool IsVisible { get; }
        event Action<bool> VisibilityChangedEvent;
    }

    internal interface IHiderInternal : IHider
    {
        new bool IsVisible { get; internal set; }
    }

    public class FogHider : MonoBehaviour, IHiderInternal
    {
        internal static event Action<IHiderInternal> HiderSpawnedEvent;
        internal static event Action<IHiderInternal> HiderDestroyedEvent;
        public event Action<bool> VisibilityChangedEvent;
        private Transform _cachedTransform;
        private bool _isVisible;

        public Vector3 Position => _cachedTransform.position;
        bool IHider.IsVisible => _isVisible;

        bool IHiderInternal.IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible == value)
                    return;

                _isVisible = value;
                VisibilityChangedEvent?.Invoke(value);
            }
        }

        private void Awake()
        {
            HiderSpawnedEvent?.Invoke(this);
            _cachedTransform = transform;
        }

        private void OnDestroy()
        {
            HiderDestroyedEvent?.Invoke(this);
        }
    }
}