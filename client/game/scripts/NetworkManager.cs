using Godot;
using System;

public partial class NetworkManager : Node
{
	public override void _Ready()
	{
		var peer = new ENetMultiplayerPeer();
		peer.CreateClient("127.0.0.1", 7000);

		Multiplayer.MultiplayerPeer = peer;
		Multiplayer.ConnectedToServer += OnConnect;
		Multiplayer.ConnectionFailed += ConnectionFailed;
		Multiplayer.ServerDisconnected += ServerDisconect;
	}
	public void OnConnect()
	{
		GD.Print("Успешное подключение.");
	}
	public void ConnectionFailed()
	{
		GD.Print("Подключение провалено.");
	}
	public void ServerDisconect()
	{
		GD.Print("Подключение разорвано.");
	}
	public void StartGameRequest()
	{
		byte[] packet = new byte[] { 0 };
		if (Multiplayer is SceneMultiplayer sceneMp)
		{			
			sceneMp.SendBytes(packet, (int)1, MultiplayerPeer.TransferModeEnum.Reliable, 0);
			GD.Print("Пакет отправлен.");
		}
	}
}
