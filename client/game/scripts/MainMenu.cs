using Godot;
using Godot.Collections;
using System.ComponentModel;
using System.Text;

public partial class MainMenu : Control
{
	public void OnStartBtn_Pressed()
	{
		GD.Print("Нажата кнопка начать игру.");
		var nm = GetNode<NetworkManager>("/root/NetworkManager");
		nm.StartGameRequest();
	}
}