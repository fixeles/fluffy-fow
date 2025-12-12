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

    internal interface IRevealable : IHider
    {
        new bool IsVisible { get; internal set; }
    }

    public class FogHider : MonoBehaviour, IRevealable
    {
        internal static event Action<IRevealable> HiderSpawnedEvent;
        internal static event Action<IRevealable> HiderDestroyedEvent;
        public event Action<bool> VisibilityChangedEvent;
        private Transform _cachedTransform;
        private bool _isVisible;

        public Vector3 Position => _cachedTransform.position;
        bool IHider.IsVisible => _isVisible;

        bool IRevealable.IsVisible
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