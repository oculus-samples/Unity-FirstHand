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

using Oculus.Interaction.HandGrab;
using System.Collections.Generic;
using UnityEngine;

namespace Oculus.Interaction.ComprehensiveSample
{
    /// <summary>
    /// Automatically sets up Interactables to reduce drag dropping
    /// </summary>
    public class AutoInteractableSetup : MonoBehaviour
    {
        static List<HandGrabInteractable> _interactables = new List<HandGrabInteractable>();

        void Awake()
        {
            var physicsGrabbable = GetComponentInParent();
            if (physicsGrabbable == null)
            {
                Debug.LogWarning($"{nameof(AutoInteractableSetup)} expects to be a child of a {nameof(Grabbable)}");
                return;
            }

            physicsGrabbable.GetComponentsInChildren(true, _interactables);
            _interactables.ForEach(x => x.InjectOptionalPointableElement(physicsGrabbable));
        }


        private Grabbable GetComponentInParent()
        {
            for (var t = transform.parent; t; t = t.parent)
            {
                if (t.TryGetComponent<Grabbable>(out var result))
                {
                    return result;
                }
            }
            return null;
        }
    }
}
