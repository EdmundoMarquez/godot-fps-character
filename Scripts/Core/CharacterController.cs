using Godot;
using System;

namespace Tempo.FPCharacter
{
	public partial class CharacterController : CharacterBody3D
    {
		private CollisionShape3D collision;
		private MovementController movementController;
		private CameraController cameraController;
		private InputController inputController;

        public override void _Ready()
		{
			//Find reference components
			movementController = GetNode<MovementController>("MovementController");
			cameraController = GetNode<CameraController>("CameraController");
			inputController = GetNode<InputController>("InputController");
			collision = GetNode<CollisionShape3D>("Collision");

			//Validate references are not broken
			if(movementController == null)
			{
				GD.PrintErr("No MovementController node inside character controller!");
				return;
			}
			else if(cameraController == null)
			{
				GD.PrintErr("No CameraController node inside character controller!");
				return;
			}
			else if(inputController == null)
			{
				GD.PrintErr("No InputController node inside character controller!");
				return;
			}
			else if(collision == null)
			{
				GD.PrintErr("No CollisionShape3D node inside character controller!");
				return;
			}

			movementController.Initialize(inputController, this, collision);
			cameraController.Initialize(inputController, this);
		}

        public override void _PhysicsProcess(double delta)
        {
            movementController.Tick(delta);
			cameraController.Tick(delta);
        }
    }
}

