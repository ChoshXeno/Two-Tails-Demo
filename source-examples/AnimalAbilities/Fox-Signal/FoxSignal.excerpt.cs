// Original Two Tails excerpts from FoxSignal.cs. See the companion README.

        internal void Pick(PrototypeFollowCamera follow, Vector2 point)
        {
            if (!selecting || pending || fox == null || follow == null || follow.Target != fox || follow.IsCinematic) return;
            var camera = follow.GetComponent<Camera>();
            if (!camera.pixelRect.Contains(point)) return;
            var ray = camera.ScreenPointToRay(point);
            float nearest = camera.farClipPlane;
            Target chosen = null;
            foreach (var target in targets)
            {
                if (!InRange(target, fox.position)) continue;
                foreach (var renderer in target.renderers)
                {
                    if (!Visible(renderer) || (camera.cullingMask & (1 << renderer.gameObject.layer)) == 0 ||
                        !renderer.bounds.IntersectRay(ray, out float boundsDistance) || boundsDistance >= nearest) continue;
                    if (!TryHit(renderer, ray, nearest, out float distance)) continue;
                    nearest = distance;
                    chosen = target;
                }
            }
            if (chosen == null) return;
            // Selection considers registered targets only, even behind an occluder.
            if (submit != null)
            {
                pending = true;
                pendingUntil = Now + 2;
                submit(chosen.id);
            }
            else if (TryConfirm(fox.GetComponent<PrototypeMotor>(), chosen.id))
                selecting = false;
        }

        private static bool TryHit(Renderer renderer, Ray ray, float limit, out float distance)
        {
            distance = limit;
            var mesh = renderer.GetComponent<MeshFilter>()?.sharedMesh;
            if (mesh != null && mesh.isReadable)
            {
                var origin = renderer.transform.InverseTransformPoint(ray.origin);
                var segment = renderer.transform.InverseTransformVector(ray.direction * limit);
                if (!PrototypeCameraOcclusion.TryHitMesh(mesh, origin, segment, out float fraction)) return false;
                distance = fraction * limit;
                return true;
            }
            if (!renderer.TryGetComponent<Collider>(out var collider) || !collider.Raycast(ray, out var hit, limit)) return false;
            distance = hit.distance;
            return true;
        }

        internal bool TryConfirm(PrototypeMotor actor, string id)
        {
            if (!CanUse(actor) || marked != null) return false;
            var target = Find(id);
            if (target == null || !InRange(target, actor.transform.position)) return false;
            authorityActor = actor;
            authorityTarget = target;
            authorityRecovery = actor.RecoveryRevision;
            Apply(id, Now + signalDuration);
            return true;
        }

        internal void Apply(string id, double end)
        {
            marked = string.IsNullOrEmpty(id) ? null : Find(id);
            endsAt = end;
            selecting = pending = false;
            if (marked != null) marked.preview = 0;
        }
