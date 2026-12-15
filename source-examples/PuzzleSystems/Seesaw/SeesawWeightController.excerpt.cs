// Original Two Tails excerpts from SeesawWeightController.cs. See the companion README.

        private void CountLoad(Object source, RaycastHit contact, float weight)
        {
            float side = Vector3.Dot(contact.point - board.position, board.rotation * leftAxis.normalized);
            if (side > centerDeadZone) { LeftWeight += weight; LeftLoadCount++; }
            else if (side < -centerDeadZone) { RightWeight += weight; RightLoadCount++; }
            float fraction = weightEvaluation == WeightEvaluationMode.SideWeight
                ? Mathf.Abs(side) > centerDeadZone ? Mathf.Sign(side) : 0f
                : Mathf.Clamp(Vector3.Dot(Vector3.Cross(contact.point - board.position, Vector3.down),
                    board.rotation * rotationAxis.normalized) / effectiveLeverArmLength, -1f, 1f);
            float torque = weight * fraction;
            activeLoads[ActiveLoadCount++] = new LoadSample
            {
                Source = source, Surface = contact.collider, Point = contact.point, Normal = contact.normal,
                Weight = weight, Distance = side, NormalizedDistance = fraction, Torque = torque
            };
            if (torque > 0f) LeftTorque += torque;
            else RightTorque -= torque;
        }

        private void FixedUpdate()
        {
            if (!Level1CrateLoop.HasAuthority()) return;
            LeftWeight = RightWeight = 0;
            LeftLoadCount = RightLoadCount = 0;
            LeftTorque = RightTorque = 0;
            ActiveLoadCount = 0;
            var position = board.position;
            var rotation = board.rotation;
            var rotationDelta = rotation * Quaternion.Inverse(previousRotation);
            for (int i = 0; i < players.Length; i++)
            {
                var player = players[i];
                bool wasRiding = riding[i];
                riding[i] = false;
                if (player == null || !player.CanFollowSeesaw ||
                    System.Array.IndexOf(players, player) != i ||
                    !player.TryGetComponent<PrototypeAnimal>(out var animal)) continue;

                var feet = player.transform.position;
                // Validate current support before carrying, so a warp or a step off cannot drag the actor back.
                if (!FindSupport(player, feet, out var hit)) continue;
                if (wasRiding)
                {
                    var expected = position + rotationDelta * (feet - previousPosition);
                    if (FindSupport(player, expected, out var predicted))
                    {
                        var lift = Mathf.Clamp(predicted.point.y + .035f - expected.y, 0f, .20f);
                        var delta = expected + Vector3.up * lift - feet;
                        if (delta.sqrMagnitude > .0000001f) player.Ride(delta);
                    }
                    feet = player.transform.position;
                    if (!FindSupport(player, feet, out hit)) continue;
                }

                if (!player.CanLoadMovingSupport && (!wasRiding || Mathf.Abs(feet.y - hit.point.y) > .085f))
                    continue;
                riding[i] = true;
                CountLoad(player, hit, animal.Weight);
            }
            bool crateOnDeck = false;
            for (int i = 0; i < crates.Length; i++)
            {
                var crate = crates[i];
                var shape = crateColliders[i];
                if (crate == null || crate.isKinematic || shape == null || !shape.enabled ||
                    !crate.gameObject.activeInHierarchy || System.Array.IndexOf(crates, crate) != i) continue;
                bool supported = FindCrateSupport(shape.bounds, out var hit, true);
                if (supported && hit.rigidbody == board)
                {
                    crateOnDeck = true;
                    CountLoad(crate, hit, mediumCrateWeight);
                }
                UpdateCrate(i, supported, hit);
            }

            float drive = SelectAngularDrive();
            float dt = Time.fixedDeltaTime;
            float error = TargetTilt - CurrentTilt;
            float acceleration = Mathf.Clamp(drive - angularDamping * AngularVelocity,
                -maximumAngularAcceleration, maximumAngularAcceleration);
            float speedLimit = crateOnDeck ? Mathf.Min(maximumAngularSpeed, loadedAngularSpeed) : maximumAngularSpeed;
            AngularVelocity = Mathf.Clamp(AngularVelocity + acceleration * dt, -speedLimit, speedLimit);
            float next = CurrentTilt + AngularVelocity * dt;
            // An already tilted board returns smoothly. A board inside the equal-load envelope
            // cannot gain extra height by coasting through its cap.
            if (next > AllowedMaximumTilt && next > CurrentTilt)
                next = Mathf.Max(CurrentTilt, AllowedMaximumTilt);
            else if (next < AllowedMinimumTilt && next < CurrentTilt)
                next = Mathf.Min(CurrentTilt, AllowedMinimumTilt);
            if (next == CurrentTilt && ((AngularVelocity > 0f && next >= AllowedMaximumTilt) ||
                                        (AngularVelocity < 0f && next <= AllowedMinimumTilt)))
                AngularVelocity = 0f;
            CurrentTilt = Mathf.Clamp(next, rightGroundedTilt, leftGroundedTilt);
            if (next != CurrentTilt) AngularVelocity = 0f;
            if ((usesAngleTarget || GroundedSideRetentionActive) &&
                Mathf.Abs(error) <= angleTolerance && Mathf.Abs(AngularVelocity) < .2f)
            {
                CurrentTilt = TargetTilt;
                AngularVelocity = 0f;
            }
            board.MoveRotation(RotationAt(CurrentTilt));
            previousPosition = position;
            previousRotation = rotation;
        }
