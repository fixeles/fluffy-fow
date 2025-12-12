using UnityEngine;

namespace FPS.FoW
{
    public class SwitchGameObjectBehaviour : HiderBehaviour
    {
        [SerializeField] private GameObject _gameObject;

        protected override void OnVisionStatusChanged(bool isVisible)
        {
            _gameObject.SetActive(isVisible);
        }
    }
}