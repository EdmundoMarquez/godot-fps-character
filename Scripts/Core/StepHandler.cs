using Godot;
using System;

namespace Tempo.FPCharacter
{
	public partial class StepHandler : Node3D
    {
        [ExportCategory("Step Settings")]
        [Export] private float floorMaxAngle = 45f;

        private CharacterBody3D _characterBody;
        private CollisionShape3D _playerCollision;
        private RayCast3D stairsAheadRaycast;
        private RayCast3D stairsBelowRaycast;

        const float MAX_STEP_HEIGHT = 0.5f;
        private bool _snappedToStairsLastFrame = false;
        private float _lastFrameWasOnFloor = -Mathf.Inf;

        /// <summary>
        /// Sets up references to the character body, collision shape, and stair raycasts.
        /// </summary>
        public void Initialize(CharacterBody3D characterBody, CollisionShape3D collision)
        {
            _characterBody = characterBody;
            _playerCollision = collision;

            stairsAheadRaycast = GetNode<RayCast3D>("StairsAheadRaycast");
            stairsBelowRaycast = GetNode<RayCast3D>("StairsBelowRaycast");
        }

        /// <summary>
        /// Records the physics frame when the character is on the floor for down-step detection.
        /// </summary>
        public void Tick()
        {
            if(_characterBody.IsOnFloor())
            {
                _lastFrameWasOnFloor = Engine.GetPhysicsFrames();
            }
        }

        /// <summary>
        /// Returns true if the surface normal angle exceeds the maximum walkable slope.
        /// </summary>
        private bool IsSurfaceTooSteep(Vector3 normal)
        {
            // GD.Print("Angle raycast " + normal.AngleTo(Vector3.Up).ToString());
            return normal.AngleTo(Vector3.Up) > floorMaxAngle;
        }

        /// <summary>
        /// Runs a physics body test motion to check if movement is blocked.
        /// </summary>
        private bool RunBodyTestMotion(Transform3D from, Vector3 motion, PhysicsTestMotionResult3D result = null)
        {
            if (result == null)
            {
                result = new();
            }

            PhysicsTestMotionParameters3D parameters = new()
            {
                From = from,
                Motion = motion
            };

            return PhysicsServer3D.BodyTestMotion(_characterBody.GetRid(), parameters, result);
        }

        /// <summary>
        /// Detects stairs ahead and teleports the character up onto them if they are climbable.
        /// </summary>
        public bool SnapUpToStairsCheck(float delta)
        {
            if(!_characterBody.IsOnFloor() && !_snappedToStairsLastFrame)
                return false;
            if(_characterBody.Velocity.Y > 0 || (_characterBody.Velocity * new Vector3(1,0,1)).Length() == 0)
                return false;
            Vector3 expectedMoveMotion = _characterBody.Velocity * new Vector3(1,0,1) * delta;
            var stepPositionWithClearance = _characterBody.GlobalTransform.Translated(expectedMoveMotion + new Vector3(0, MAX_STEP_HEIGHT * 2, 0));
            PhysicsTestMotionResult3D downCheckResult = new();

            if(RunBodyTestMotion(stepPositionWithClearance, new Vector3(0, -MAX_STEP_HEIGHT * 2, 0), downCheckResult) &&
            downCheckResult.GetCollider().IsClass("CSGShape3D"))
            {
                float stepHeight = ((stepPositionWithClearance.Origin + downCheckResult.GetTravel()) - _characterBody.GlobalPosition).Y;
                if(stepHeight > MAX_STEP_HEIGHT || stepHeight <= 0.01f || (downCheckResult.GetCollisionPoint() - _characterBody.GlobalPosition).Y > MAX_STEP_HEIGHT)
                {
                    return false;
                }
                stairsAheadRaycast.GlobalPosition = downCheckResult.GetCollisionPoint() + new Vector3(0, MAX_STEP_HEIGHT, 0) 
                + expectedMoveMotion.Normalized() * 0.1f;
                stairsAheadRaycast.ForceRaycastUpdate();
                if(stairsAheadRaycast.IsColliding() && !IsSurfaceTooSteep(stairsAheadRaycast.GetCollisionNormal()))
                {
                    GD.Print("Snapping up to stairs check");
                    _characterBody.GlobalPosition = stepPositionWithClearance.Origin + downCheckResult.GetTravel();
                    _characterBody.ApplyFloorSnap();
                    _snappedToStairsLastFrame = true;
                    return true;
                }
                GD.Print("Snapping up to stairs failed");
            }
            return false;
        }

        /// <summary>
        /// Lowers the character onto stairs below when stepping off a ledge or descending.
        /// </summary>
        public void SnapDownToStairsCheck()
        {
            bool didSnap = false;
            stairsBelowRaycast.ForceRaycastUpdate();
            bool floorBelow = stairsBelowRaycast.IsColliding() && !IsSurfaceTooSteep(stairsBelowRaycast.GetCollisionNormal());
            bool wasOnFloorLastFrame = Engine.GetPhysicsFrames() == _lastFrameWasOnFloor;

            if(!_characterBody.IsOnFloor() && _characterBody.Velocity.Y <= 0 && (wasOnFloorLastFrame || _snappedToStairsLastFrame) && floorBelow)
            {
                PhysicsTestMotionResult3D bodyTestResult = new();
                if(RunBodyTestMotion(_characterBody.GlobalTransform, new Vector3(0, -MAX_STEP_HEIGHT, 0), bodyTestResult))
                {
                    float translateY = bodyTestResult.GetTravel().Y;
                    var position = _characterBody.Position;
                    position.Y += translateY;
                    _characterBody.Position = position;
                    _characterBody.ApplyFloorSnap();
                    didSnap = true;
                }

            }
            _snappedToStairsLastFrame = didSnap;
            if(_snappedToStairsLastFrame)
                GD.Print("Snap to stairs down success");
        }
    }
}
