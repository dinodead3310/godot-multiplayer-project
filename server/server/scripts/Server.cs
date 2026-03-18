using Godot;
using System.Collections.Generic;
using System.Net.Sockets;

public partial class Server : Node
{
	public override void _Ready()
	{
		var peer = new ENetMultiplayerPeer();

		// создаем сервер
		peer.CreateServer(7000);

		// подключаем его к Godot multiplayer
		Multiplayer.MultiplayerPeer = peer;

		GD.Print("Сервер активен.");

		Multiplayer.PeerConnected += OnPeerConnected;
		Multiplayer.PeerDisconnected += OnPeerDisconnected;
		if (Multiplayer is SceneMultiplayer sm)
		{
			sm.PeerPacket += OnPeerPacket;
		}
	}
	private void OnPeerConnected(long id)
	{
		GD.Print("Подключился игрок:" + id + ".");
	}
	private void OnPeerDisconnected(long id)
	{
		GD.Print("Игрок " + id + " отключился.");
	}
	private void OnPeerPacket(long id, byte[] packet)
	{
		GD.Print("Пакет получен от игрока: " + id + ".");
		switch(packet[0])
		{
			case 0:
				GD.Print("Пакет это запрос на комнату.");
				break;
		}
	}
}