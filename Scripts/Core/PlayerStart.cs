using Godot;
using System.Collections;

namespace Tempo.FPCharacter
{
	public partial class PlayerStart : Node3D
    {
        private Node3D sceneParent;
        private Node3D player;
        PackedScene playerCharacter = GD.Load<PackedScene>("res://Scenes/Player/player_character.tscn");

        public override void _Ready()
        {
            sceneParent = GetOwner<Node3D>();
            player = playerCharacter.Instantiate() as Node3D;

            sceneParent.CallDeferred(Node.MethodName.AddChild, player);
            GetTree().CreateTimer(0.2f).Timeout += SetupPlayer;
        }

        private void SetupPlayer()
        {
            player.GlobalPosition = GlobalPosition;
            player.GlobalRotation = GlobalRotation;
        }
    }
}