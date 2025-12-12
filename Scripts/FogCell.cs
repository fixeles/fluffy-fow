using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace FPS.FoW
{
    internal class FogCell : MonoBehaviour
    {
        public static event Action<FogCell, bool> VisionStatusChangedEvent;
        private Mesh _fogPlaneMesh;
        private NativeArray<Vector3> _fogPlaneVertices;
        private Color[] _fogPlaneColors;
        private JobHandle _jobHandle;

        private NativeArray<float> _fogPlaneAlphaResult;
        private NativeArray<Vector3> _revealersPositions;
        private NativeArray<float> _revealersRadius;
        private NativeArray<float> _revealForces;


        private void OnBecameVisible()
        {
            VisionStatusChangedEvent?.Invoke(this, true);
        }

        private void OnBecameInvisible()
        {
            VisionStatusChangedEvent?.Invoke(this, false);
        }

        public void Init(Color color)
        {
            _fogPlaneMesh = GetComponent<MeshFilter>().mesh;

            _fogPlaneVertices = new(_fogPlaneMesh.vertices.Length, Allocator.Persistent);
            _fogPlaneMesh.colors = new Color[_fogPlaneMesh.vertices.Length];
            for (int i = 0; i < _fogPlaneVertices.Length; i++)
            {
                _fogPlaneVertices[i] = _fogPlaneMesh.vertices[i] + transform.position;
                _fogPlaneMesh.colors[i] = color;
            }

            _fogPlaneColors = new Color[_fogPlaneVertices.Length];
            for (int i = 0; i < _fogPlaneColors.Length; i++)
            {
                _fogPlaneColors[i] = color;
            }

            _fogPlaneAlphaResult = new NativeArray<float>(_fogPlaneVertices.Length, Allocator.Persistent);
        }

        public void StartJob(
            List<IRevealer> revealers,
            float fogPlaneHeight,
            float edgeSharpness)
        {
            _revealersPositions = new(revealers.Count, Allocator.TempJob);
            _revealersRadius = new(revealers.Count, Allocator.TempJob);
            _revealForces = new(revealers.Count, Allocator.TempJob);

            for (int i = 0; i < revealers.Count; i++)
            {
                _revealersPositions[i] = revealers[i].Position;
                _revealersRadius[i] = revealers[i].Radius;
                _revealForces[i] = revealers[i].RevealForce;
            }

            var job = new FogPlaneJob(_fogPlaneAlphaResult,
                _fogPlaneVertices,
                fogPlaneHeight,
                _revealersPositions,
                _revealersRadius,
                _revealForces,
                edgeSharpness);
            _jobHandle = job.Schedule();
        }

        public void FinishJob()
        {
            _jobHandle.Complete();
            for (int i = 0; i < _fogPlaneColors.Length; i++)
                _fogPlaneColors[i].a = _fogPlaneAlphaResult[i];

            _fogPlaneMesh.colors = _fogPlaneColors;
            _revealersPositions.Dispose();
            _revealersRadius.Dispose();
            _revealForces.Dispose();
        }

        private void OnDestroy()
        {
            _fogPlaneAlphaResult.Dispose();
            _fogPlaneVertices.Dispose();
        }
    }
}