using Godot;
using System;

namespace Tempo.FPCharacter
{
	public partial class InputController : Node, IPlayerInput
    {
        //IPlayerInput interface components
        public Vector2 Move { get => movementValue; }
        public Vector2 Look { get => lookValue; }
        [Signal] public delegate void JumpPressedEventHandler();
        [Signal] public delegate void CrouchPressedEventHandler();
        public bool SprintHold { get; set; }
        private Vector2 movementValue, lookValue;

        public override void _PhysicsProcess(double delta)
        {
            // Update values for movement
            movementValue = Input.GetVector("MoveLeft", "MoveRight", "MoveForward", "MoveBack");
            // Reset values for look
            lookValue = Vector2.Zero;
        }

        public override void _Input(InputEvent @event)
        {
            // Update vector for look
            if (@event is InputEventMouseMotion mouseMotion)
            {
                lookValue.X = -mouseMotion.ScreenRelative.X;
                lookValue.Y = -mouseMotion.ScreenRelative.Y;
            }

            // Emit signal when crouch is pressed
            if (@event.IsActionPressed("Crouch"))
            {
                EmitSignal(SignalName.CrouchPressed);
            }

            // Emit signal when jump is pressed
            if (@event.IsActionPressed("Jump"))
            {
                EmitSignal(SignalName.JumpPressed);
            }

            // Toggle sprinting
            if (@event.IsActionPressed("Sprint"))
            {
                SprintHold = true;
            }
            else if(@event.IsActionReleased("Sprint"))
            {
                SprintHold = false;
            }
        }
    }
}
