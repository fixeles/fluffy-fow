using System;
using UnityEngine;

namespace FPS.FoW
{
    public interface IRevealer
    {
        Vector3 Position { get; }
        float Radius { get; }
        float RevealForce { get; }
    }

    public class FogRevealer : MonoBehaviour, IRevealer
    {
        public static event Action<IRevealer, bool> RevealerActivityEvent;

        [SerializeField] private float _radius = 5;
        [SerializeField, Range(0.01f, 1)] private float _revealForce = 0.5f;

        private Transform _cachedTransform;

        public Vector3 Position => _cachedTransform.position;

        public float Radius
        {
            get => _radius;
            set
            {
                if (value < 0)
                    value = 0;

                _radius = value;
            }
        }

        public float RevealForce
        {
            get => _revealForce;
            set => _revealForce = Mathf.Clamp(value, 0.01f, 1f);
        }

        private void Awake()
        {
            _cachedTransform = transform;
        }

        private void OnEnable()
        {
            RevealerActivityEvent?.Invoke(this, true);
        }

        private void OnDisable()
        {
            RevealerActivityEvent?.Invoke(this, false);
        }
    }
}