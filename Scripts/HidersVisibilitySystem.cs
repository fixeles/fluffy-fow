using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace FPS.FoW
{
    internal class HidersVisibilitySystem
    {
        private readonly List<IHiderInternal> _hiders;
        private readonly List<IRevealer> _revealers;

        private NativeArray<Vector3> _hiderPositions;
        private NativeArray<Vector3> _revealerPositions;
        private NativeArray<float> _sqrRevealerRanges;
        private JobHandle _jobHandle;
        private NativeArray<bool> _results;

        public HidersVisibilitySystem(List<IHiderInternal> hiders, List<IRevealer> revealers)
        {
            _hiders = hiders;
            _revealers = revealers;
        }

        public void Update()
        {
            ScheduleJob();
        }

        public void LateUpdate()
        {
            CompleteJob();
        }

        private void ScheduleJob()
        {
            if (_hiders.Count == 0 || _revealers.Count == 0)
            {
                foreach (var hider in _hiders)
                    hider.IsVisible = false;
                return;
            }

            _hiderPositions = new NativeArray<Vector3>(_hiders.Count, Allocator.TempJob);
            _results = new NativeArray<bool>(_hiders.Count, Allocator.TempJob);

            for (var i = 0; i < _hiders.Count; i++)
                _hiderPositions[i] = _hiders[i].Position;

            _revealerPositions = new NativeArray<Vector3>(_revealers.Count, Allocator.TempJob);
            _sqrRevealerRanges = new NativeArray<float>(_revealers.Count, Allocator.TempJob);

            for (var i = 0; i < _revealers.Count; i++)
            {
                _revealerPositions[i] = _revealers[i].Position;
                var range = _revealers[i].Radius * _revealers[i].RevealForce;
                _sqrRevealerRanges[i] = range * range;
            }

            var job = new VisibilityCheckJob
            {
                RevealerPositions = _revealerPositions,
                SqrRevealerRanges = _sqrRevealerRanges,
                HiderPositions = _hiderPositions,
                Results = _results
            };

            _jobHandle = job.Schedule(_hiders.Count, 64);
            JobHandle.ScheduleBatchedJobs();
        }

        private void CompleteJob()
        {
            _jobHandle.Complete();

            for (var i = 0; i < _hiders.Count; i++)
                _hiders[i].IsVisible = _results[i];

            _hiderPositions.Dispose();
            _revealerPositions.Dispose();
            _sqrRevealerRanges.Dispose();
            _results.Dispose();
        }

        [BurstCompile]
        private struct VisibilityCheckJob : IJobParallelFor
        {
            [ReadOnly] public NativeArray<Vector3> RevealerPositions;
            [ReadOnly] public NativeArray<float> SqrRevealerRanges;
            [ReadOnly] public NativeArray<Vector3> HiderPositions;

            [NativeDisableParallelForRestriction]
            [WriteOnly] public NativeArray<bool> Results;

            public void Execute(int index)
            {
                var isVisible = false;

                for (var i = 0; i < RevealerPositions.Length; i++)
                {
                    var sqrDistance = (HiderPositions[index] - RevealerPositions[i]).sqrMagnitude;
                    if (sqrDistance < SqrRevealerRanges[i])
                    {
                        isVisible = true;
                        break;
                    }
                }

                Results[index] = isVisible;
            }
        }
    }
}