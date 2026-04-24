using Godot;
using System;

namespace Tempo.FPCharacter
{
	public partial class CameraController : Node3D
    {

		[Export] private Marker3D cameraControllerAnchor = null;
		[ExportCategory("Look Settings")]
		[Export] private float mouseSensitivity = 0.005f;
		[Export] private float lookXLimit = 80f;
		private CharacterBody3D _characterBody = null;
		private InputController _playerInput = null;
		private Vector3 inputRotation;
		private Vector2 mouseInput;
		private bool canTick = false;

        public void Initialize(InputController inputController, CharacterBody3D characterBody)
		{
			//Set mouse mode to captured (ideal for first person camera)
			DisplayServer.MouseSetMode(DisplayServer.MouseMode.Captured);

			//Set this node to move independently from the characterController
			TopLevel = true;

			//Setup components
			_characterBody = characterBody;
			_playerInput = inputController;

			inputRotation.Y = _characterBody.Rotation.Y;
			canTick = true;
		}

        public void Tick(double delta)
        {
			if(!canTick) return;
			HandleRotation();
        }

        /// <summary>
		/// Updates player controller's and marker's basis transform and adjusts this node's global transform using the cameraControllerAnchor as reference.
		/// </summary>
		/// <param name="delta">Delta is the time between frames in seconds.</param>
		private void HandleRotation()
		{
			// GD.Print($"Look Input : {lookInput}");
			mouseInput += _playerInput.Look * mouseSensitivity;

			inputRotation.X = Mathf.Clamp(inputRotation.X + mouseInput.Y, Mathf.DegToRad(-lookXLimit), Mathf.DegToRad(lookXLimit));
			inputRotation.Y += mouseInput.X;

			//Rotate camera up / down
			cameraControllerAnchor.Basis =  Basis.FromEuler(new Vector3(inputRotation.X, 0,0));

			//Rotate character left / right (parent node)
			_characterBody.GlobalBasis = Basis.FromEuler(new Vector3(0, inputRotation.Y,0));

			GlobalTransform = cameraControllerAnchor.GetGlobalTransformInterpolated();

			//Reset input to wait for mouse movement
			mouseInput = Vector2.Zero;
		}
    }
}