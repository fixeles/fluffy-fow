using UnityEngine;

namespace FPS.FoW
{
    internal interface IVisibilityListener
    {
        void SetVisibilityInternal(bool visible);
    }

    [RequireComponent(typeof(FogHider))]
    public abstract class HiderBehaviour : MonoBehaviour, IVisibilityListener
    {
        void IVisibilityListener.SetVisibilityInternal(bool isVisible)
        {
            OnVisionStatusChanged(isVisible);
        }

        protected abstract void OnVisionStatusChanged(bool isVisible);
    }
}