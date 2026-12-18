/*
 * Copyright (c) Meta Platforms, Inc. and affiliates.
 * All rights reserved.
 *
 * Licensed under the Oculus SDK License Agreement (the "License");
 * you may not use the Oculus SDK except in compliance with the License,
 * which is provided at the time of installation or download, or which
 * otherwise accompanies this software in either electronic or hard copy form.
 *
 * You may obtain a copy of the License at
 *
 * https://developer.oculus.com/licenses/oculussdk/
 *
 * Unless required by applicable law or agreed to in writing, the Oculus SDK
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using UnityEngine;

namespace Oculus.Interaction.ComprehensiveSample
{
    public class ReturnToDefaultTransform : MonoBehaviour
    {
        [SerializeField]
        private Transform _objectToMove;

        [SerializeField] private float _maxDistance = 0.5f;

        [SerializeField]
        ReferenceActiveState _canTidy = ReferenceActiveState.Optional();

        private Pose _tidyPose;

        private void Start()
        {
            _tidyPose = _objectToMove.GetPose();
        }

        private void Update()
        {
            bool shouldTidy = ShouldTidy();
            bool isTidying = TweenRunner.IsTweening(this);
            if (shouldTidy == isTidying) return;

            if (shouldTidy) TweenRunner.DelayedCall(4f, Tidy).SetID(this);
            else TweenRunner.Kill(this);
        }

        private void Tidy()
        {
            _objectToMove.SetPose(_tidyPose);
            if (_objectToMove.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = rb.angularVelocity = Vector3.zero;
            }
            if (!IsTidy()) enabled = false;
        }

        bool ShouldTidy()
        {
            if (IsTidy()) return false;
            if (IsInViewActiveState.IsInFOV(_tidyPose.position)) return false;
            if (IsInViewActiveState.IsInFOV(_objectToMove.position)) return false;
            if (!_canTidy) return false;
            return true;
        }

        private bool IsTidy() => (_tidyPose.position - _objectToMove.position).IsMagnitudeLessThan(_maxDistance);
    }
}
