using Godot;
using System;

namespace Tempo.FPCharacter
{
	public partial class MovementController : Node3D
	{
		[ExportCategory("Movement Settings")]
		[Export] private float walkSpeed = 5f;
		[Export] private float sprintSpeed = 10f;
		[Export] private float crouchSpeed = 2.5f;
		[Export] private float jumpHeight = 2f;

		[ExportCategory("Crouch Settings")]
		[Export] private float standingHeight = 2f;
		[Export] private float crouchingHeight = 1f;
		[Export] private float crouchSpeedSmooth = 10f;

		private InputController _playerInput = null;
		private CharacterBody3D _characterBody;
		private CollisionShape3D _collision;
		private Marker3D _cameraMarker;
		private StepHandler _stepHandler;
		private Vector3 playerVelocity;
		private bool isCrouching = false;
		private bool isSprinting = false;
		private float currentHeight;
		private bool canTick = false;

		private float gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity") * -1f;

		public override void _EnterTree()
		{
			// Initialize height
			currentHeight = standingHeight;
		}

		public void Initialize(InputController inputController, CharacterBody3D characterBody, CollisionShape3D collision)
		{
			//Setup components
			_playerInput = inputController;
			_characterBody = characterBody;
			_collision = collision;
			_cameraMarker = GetParent().GetNode<Marker3D>("Marker3D");

			_stepHandler = GetNode<StepHandler>("StepHandler");
			_stepHandler.Initialize(characterBody, collision);

			//Subscribe to input events
			_playerInput.CrouchPressed += OnCrouch;
			_playerInput.JumpPressed += OnJump;
			
			canTick = true;
		}

		public override void _ExitTree()
		{
			//Unsuscribe input events
			if(_playerInput == null) return;
			_playerInput.CrouchPressed -= OnCrouch;
			_playerInput.JumpPressed -= OnJump;
		}

		public void Tick(double delta)
		{
			if(!canTick) return;
			HandleGroundCheck((float) delta);
			HandleSprint();
			HandleMovement((float) delta);
			HandleCrouch((float)delta);
		}


		/// <summary>
		/// Calculates target direction and move direction of body and exectutes movement through time using delta.
		/// </summary>
		/// <param name="delta">Delta is the time between frames in seconds.</param>
		private void HandleMovement(float delta)
		{
			_stepHandler.Tick();
			// Calculate movement direction
			Vector3 moveDirection = _characterBody.Velocity;
			Vector2 input = _playerInput.Move;
			Vector3 direction = (_characterBody.Transform.Basis * new Vector3(input.X, 0, input.Y)).Normalized();

			//Determine speed based on input
			float currentSpeed = walkSpeed;
			if(isSprinting && _characterBody.IsOnFloor() && input.Length() > 0.1f)
			{
				currentSpeed = sprintSpeed;
			}
			else if(isCrouching)
			{
				currentSpeed = crouchSpeed;
			}

			//Apply ground check calculations
			moveDirection.Y = playerVelocity.Y;

			//Calculate movement direction
			//Apply movement
			if(direction != Vector3.Zero)
			{
				moveDirection.X = direction.X * currentSpeed;
				moveDirection.Z = direction.Z * currentSpeed;
			}
			else
			{
				// Smoothly stop when no input
				moveDirection.X = Mathf.MoveToward(_characterBody.Velocity.X, 0, currentSpeed);
				moveDirection.Z = Mathf.MoveToward(_characterBody.Velocity.Z, 0, currentSpeed);
			}


			//Apply movement to character body
			_characterBody.Velocity = moveDirection;
			
			// GD.Print($"Move Input: {input} \n Move Direction: {moveDirection} \n --------------------------");
			
			if(!_stepHandler.SnapUpToStairsCheck(delta))
			{
				_characterBody.MoveAndSlide();
                _stepHandler.SnapDownToStairsCheck();
			}
		}

		/// <summary>
		/// Calculates if body is grounded and modifies moveDirection's Y to handle gravity.
		/// </summary>
		/// <param name="delta">Delta is the time between frames in seconds.</param>
		private void HandleGroundCheck(float delta)
		{
			//Check if the character is grounded
			var spaceState = _characterBody.GetWorld3D().DirectSpaceState;
			// Define where the raycast starts and ends from the center of the capsule
			Vector3 from = GlobalPosition + Vector3.Down * (currentHeight / 2);
			Vector3 to = GlobalPosition - Vector3.Down * (currentHeight / 2);
	
			// Perform a raycast in the world space, checking for collisions with objects tagged as floors or platforms
			var query = PhysicsRayQueryParameters3D.Create(from, to, _characterBody.CollisionMask, [_characterBody.GetRid()]);
			var result = spaceState.IntersectRay(query);
			if (result.Count < 1)
			{
				// Apply gravity when not grounded
				playerVelocity.Y += gravity * delta;
				return;
			}
		}

        /// <summary>
		/// Adjusts stored character's collision shape when crouching is enabled using Lerp interpolation.
		/// </summary>
		/// <param name="delta">Delta is the time between frames in seconds.</param>
		private void HandleCrouch(float delta)
		{
			// Smoothly interpolate height
			float targetHeight = isCrouching ? crouchingHeight : standingHeight;
			currentHeight = Mathf.Lerp(currentHeight, targetHeight, delta * crouchSpeedSmooth);

            // Update shape only when height is interpolating
			if(Mathf.Abs(targetHeight - currentHeight) < 0.01f)
			{
				return;
			}

			// Update collider height
			CylinderShape3D shape = new()
			{
				Radius = 0.5f,
				Height = currentHeight 
			};

			_collision.Shape = shape;
			_collision.Position = new Vector3(_collision.Position.X, currentHeight / 2, _collision.Position.Z);
			_cameraMarker.Position = new Vector3(_cameraMarker.Position.X, currentHeight, _cameraMarker.Position.Z);

			// GD.Print($"Current shape height: {currentHeight}. Crouch {isCrouching}");
		}


        /// <summary>
		/// Called through player input to give impulse to player's Velocity in Y.
		/// </summary>
		private void OnJump()
		{
			if(!_characterBody.IsOnFloor()) return;
			// Calculate the upward velocity needed to reach the desired jump height
			// Formula: Mathf.Sqrt(jumpHeight * -2f * gravity)
			playerVelocity.Y = Mathf.Sqrt(jumpHeight * -2f * gravity);
		}

        /// <summary>
		/// Called through player input to toggle crouching.
		/// </summary>
		private void OnCrouch()
		{
			if(isSprinting) return;
			isCrouching = !isCrouching;
		}

        /// <summary>
		/// Enables sprinting when input press is on.
		/// </summary>
		private void HandleSprint()
		{
			if(isCrouching) return;
			isSprinting = _playerInput.SprintHold;
		}
	}	
}
