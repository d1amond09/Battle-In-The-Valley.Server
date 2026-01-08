using Battle_In_The_Valley.Server.Entities;
using Battle_In_The_Valley.Shared;
using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Server;

public class ServerHandle
{
	private static Dictionary<int, Action<int, Packet>> _packetHandlers;

	public static void InitializePacketHandlers()
	{
		_packetHandlers = new Dictionary<int, Action<int, Packet>>
			{
				{ (int)PacketType.WelcomeReceived, HandleWelcomeReceived },
				{ (int)PacketType.TeamChangeRequest, HandleTeamChange },
				{ (int)PacketType.PlayerReady, HandlePlayerReady },
				{ (int)PacketType.JoinRequest, HandleJoinRequest },
				{ (int)PacketType.PlayerInput, HandlePlayerInput },
				{ (int)PacketType.PlayerAttackRequest, HandlePlayerAttack },
				{ (int)PacketType.PlayerDisconnect, HandlePlayerDisconnect },
				{ (int)PacketType.AbilityCast, HandleAbilityCast } 
            };
		Console.WriteLine("Initialized packet handlers.");
	}

	public static void HandleData(int fromClient, byte[] data)
	{
		using (Packet packet = new Packet(data))
		{
			int packetLength = packet.ReadInt();
			if (packet.UnreadLength() >= 4)
			{
				int packetId = packet.ReadInt();
				if (_packetHandlers.ContainsKey(packetId))
				{
					_packetHandlers[packetId](fromClient, packet);
				}
				else
				{
					Console.WriteLine($"Received unknown packet ID: {packetId}");
				}
			}
		}
	}

	private static void HandleWelcomeReceived(int fromClient, Packet packet)
	{
		string username = packet.ReadString();

		Console.WriteLine($"Client {fromClient} set username to '{username}'.");
		GameServer.Clients[fromClient].Username = username;

		ServerSend.SendLobbyState();
	}

	public static void HandlePacket(int fromClient, Packet packet)
	{
		int packetId = packet.ReadInt();
		if (_packetHandlers.TryGetValue(packetId, out Action<int, Packet>? value))
		{
			value(fromClient, packet);
		}
		else
		{
			Console.WriteLine($"Received unknown packet ID: {packetId}");
		}
	}
	private static void HandleTeamChange(int fromClient, Packet packet)
	{
		Team team = (Team)packet.ReadInt();
		if (GameServer.CurrentState != GameState.Lobby) return;
		int teamCount = GameServer.Clients.Values.Count(c => c.Team == team);
		if (teamCount >= 3) return;

		GameServer.Clients[fromClient].Team = team;
		GameServer.Clients[fromClient].IsReady = false;
		ServerSend.SendLobbyState();
	}

	private static void HandlePlayerReady(int fromClient, Packet packet)
	{
		bool isReady = packet.ReadBool();
		if (GameServer.CurrentState != GameState.Lobby) return;
		var client = GameServer.Clients[fromClient];
		if (client.Team == Team.None) return;

		client.IsReady = isReady;
		ServerSend.SendLobbyState();
		GameServer.CheckReadyState();
	}

	private static void HandleJoinRequest(int fromClient, Packet packet)
	{
		int itemCount = packet.ReadInt();
		Console.ForegroundColor = ConsoleColor.Magenta;
		Console.WriteLine($"--- Received Join Request from client {fromClient} ---");
		Console.WriteLine($"Packet reports {itemCount} items/abilities.");
		var purchasedItems = new List<int>();
		for (int i = 0; i < itemCount; i++)
		{
			purchasedItems.Add(packet.ReadInt());
		}

		Console.WriteLine($"Successfully read IDs: [{string.Join(", ", purchasedItems)}]");
		Console.ResetColor();

		int totalCost = 0;
		foreach (int id in purchasedItems)
		{
			var item = GameLibrary.GetItem(id);
			if (item != null)
			{
				totalCost += item.Cost;
				continue;
			}
			var ability = GameLibrary.GetAbility(id);
			if (ability != null)
			{
				totalCost += ability.Cost;
			}
		}

		if (totalCost > 1000)
		{
			Console.WriteLine($"Client {fromClient} tried to cheat! Cost: {totalCost}, Money: 1000. Kicking.");
			GameServer.Clients[fromClient].Disconnect();
			return;
		}

		ServerClient client = GameServer.Clients[fromClient];
		if (client.Player != null) return;

		NetVector3 spawnPos = (client.Team == Team.Red) ? new NetVector3(-30, 5, 0) : new NetVector3(30, 5, 0);

		client.Player = new Player(fromClient, client.Team, spawnPos);
		foreach (int purchaseId in purchasedItems)
		{
			client.Player.AddPurchasedItem(purchaseId);
		}
		client.Player.FinalizeSetup();

		Console.WriteLine($"Player {fromClient} spawned for Team {client.Team}.");
	}

	private static void HandlePlayerInput(int fromClient, Packet packet)
	{
		var client = GameServer.Clients[fromClient];
		if (client.Player == null) return;

		NetVector3 moveDir = packet.ReadVector3();
		NetVector3 forwardDir = packet.ReadVector3();

		client.Player.SetInput(moveDir, forwardDir);
	}

	private static void HandlePlayerAttack(int fromClient, Packet packet)
	{
		var client = GameServer.Clients[fromClient];
		client.Player?.PerformBasicAttack();
	}

	private static void HandleAbilityCast(int fromClient, Packet packet)
	{
		int abilityId = packet.ReadInt();
		NetVector3 targetPos = packet.ReadVector3();

		Console.WriteLine($"Received AbilityCastRequest from client {fromClient} for ability {abilityId}.");

		var client = GameServer.Clients[fromClient];
		client.Player?.UseAbility(abilityId, targetPos);
	}

	private static void HandlePlayerDisconnect(int fromClient, Packet packet)
	{
		Console.WriteLine($"Client {fromClient} has announced disconnection.");
		GameServer.Clients[fromClient].Disconnect();
	}
}