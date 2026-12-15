// Original Two Tails excerpt from PrototypeMotor.cs. See the companion README.

            bool slidingOffPlayer = Time.time < teammateSlideUntil;
            bool jump=jumpPending && !slidingOffPlayer && (rabbit ? jumpsUsed < 2 : controller.isGrounded); jumpPending=false;
            verticalSpeed = controller.isGrounded && verticalSpeed <= 0f
                ? -2f
                : verticalSpeed - gravity * FallingGravityScale * deltaTime;
            if (jump)
            {
                jumpsUsed++;
                if (rabbit) rabbitTakeoffUntil = Time.time + .16f;
                verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight * (rabbit ? rabbitJumpMultiplier : 1f));
            }
            AnimalMechanicsWorld.Instance?.RequestHeavyPush(this, direction);
            Vector3 planarVelocity = slidingOffPlayer ? teammateSlide * Mathf.Max(3f, speed) : direction * speed + ropeMomentum;
            CollisionFlags collisions = controller.Move((planarVelocity + Vector3.up * verticalSpeed) * deltaTime);
            if ((collisions & CollisionFlags.Above)!=0 && verticalSpeed>0) verticalSpeed=0;
            if (!jump && Time.time >= teammateSlideUntil && verticalSpeed <= 0f && (collisions & CollisionFlags.Below) != 0)
            {
                verticalSpeed = -2f;
                ropeMomentum = Vector3.zero;
                jumpsUsed = 0;
            }
