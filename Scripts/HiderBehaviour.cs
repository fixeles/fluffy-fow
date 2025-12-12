using UnityEngine;

namespace FPS.FoW
{
    [RequireComponent(typeof(FogHider))]
    public abstract class HiderBehaviour : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<IHider>().VisibilityChangedEvent += OnVisionStatusChanged;
        }

        private void OnDestroy()
        {
            GetComponent<IHider>().VisibilityChangedEvent -= OnVisionStatusChanged;
        }

        public abstract void OnVisionStatusChanged(bool isVisible);
    }
}