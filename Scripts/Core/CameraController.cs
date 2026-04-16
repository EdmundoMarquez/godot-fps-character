using Godot;
using System;

namespace Tempo.FPCharacter
{
	public partial class CameraController : Node3D
    {

		[Export] private Node3D playerController = null;
		[Export] private Marker3D cameraControllerAnchor = null;
		[Export] private InputController playerInput = null;
		[ExportCategory("Look Settings")]
		[Export] private float mouseSensitivity = 0.005f;
		[Export] private float lookXLimit = 80f;
		private Vector3 inputRotation;
		private Vector2 mouseInput;
		private bool canTick = false;

        public override void _Ready()
		{
			DisplayServer.MouseSetMode(DisplayServer.MouseMode.Captured);
			inputRotation.Y = playerController.Rotation.Y;
		}

        public override void _PhysicsProcess(double delta)
        {
			HandleRotation();
        }

        /// <summary>
		/// Updates player controller's and marker's basis transform and adjusts this node's global transform using the cameraControllerAnchor as reference.
		/// </summary>
		/// <param name="delta">Delta is the time between frames in seconds.</param>
		private void HandleRotation()
		{
			// GD.Print($"Look Input : {lookInput}");
			mouseInput += playerInput.Look * mouseSensitivity;

			inputRotation.X = Mathf.Clamp(inputRotation.X + mouseInput.Y, Mathf.DegToRad(-lookXLimit), Mathf.DegToRad(lookXLimit));
			inputRotation.Y += mouseInput.X;

			//Rotate camera up / down
			cameraControllerAnchor.Basis =  Basis.FromEuler(new Vector3(inputRotation.X, 0,0));

			//Rotate character left / right (parent node)
			playerController.GlobalBasis = Basis.FromEuler(new Vector3(0, inputRotation.Y,0));

			GlobalTransform = cameraControllerAnchor.GetGlobalTransformInterpolated();

			//Reset input to wait for mouse movement
			mouseInput = Vector2.Zero;
		}
    }
}