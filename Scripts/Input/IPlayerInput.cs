using Godot;
using System;

namespace Tempo.FPCharacter
{
    public interface IPlayerInput
    {
        Vector2 Move { get; }
        Vector2 Look { get; }
        [Signal] delegate void JumpPressedEventHandler();
        [Signal] delegate void CrouchPressedEventHandler();
        bool SprintHold { get; }
    }
}
