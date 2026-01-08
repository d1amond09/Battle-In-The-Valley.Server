using System;
using Battle_In_The_Valley.Shared;
using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Server;

public class ServerSend
{
	private static void BuildLobbyPacket(Packet packet)
	{
		var connectedClients = GameServer.Clients.Values.Where(c => c.Socket != null).ToList();
		packet.Write(connectedClients.Count);
		foreach (var client in connectedClients)
		{
			packet.Write(client.Id);
			packet.Write(client.Username);
			packet.Write((int)client.Team);
			packet.Write(client.IsReady);
		}
	}

	private static void SendTCPData(int toClient, Packet packet)
	{
		packet.Wrap();
		Console.WriteLine($"--> Sending packet (ID: {(PacketType)packet.ReadInt(false)}) to client {toClient}. Size: {packet.Length()} bytes.");
		GameServer.Clients[toClient].SendData(packet);
	}

	private static void SendTCPDataToAll(Packet packet)
	{
		packet.WriteLength();
		Console.WriteLine($"--> Sending packet (ID: {(PacketType)packet.ReadInt(false)}) to ALL clients. Size: {packet.Length()} bytes.");
		foreach (var client in GameServer.Clients.Values)
		{
			if (client.Socket != null) client.SendData(packet);
		}
	}

	public static void Welcome(int toClient, string msg)
	{
		using Packet packet = new Packet((int)PacketType.Welcome);
		packet.Write(msg);
		packet.Write(toClient);
		SendTCPData(toClient, packet);
	}

	public static void SendLobbyState()
	{
		using Packet packet = new Packet((int)PacketType.LobbyStateUpdate);
		BuildLobbyPacket(packet);
		SendTCPDataToAll(packet);
	}

	public static void SendLobbyState(int toClient)
	{
		using Packet packet = new Packet((int)PacketType.LobbyStateUpdate);
		BuildLobbyPacket(packet);
		SendTCPData(toClient, packet);
	}

	public static void SendGameStart()
	{
		using Packet packet = new Packet((int)PacketType.GameStart);
		SendTCPDataToAll(packet);
	}

	public static void SendShopData()
	{
		using Packet packet = new Packet((int)PacketType.ShopData);
		packet.Write(1000);

		packet.Write(GameLibrary.Items.Count);
		foreach (var item in GameLibrary.Items.Values)
		{
			packet.Write(item.Id);
			packet.Write(item.Cost);
		}

		packet.Write(GameLibrary.Abilities.Count);
		foreach (var ability in GameLibrary.Abilities.Values)
		{
			packet.Write(ability.Id);
			packet.Write(ability.Cost);
		}

		SendTCPDataToAll(packet);
	}

	public static void SendGameState()
	{
		using Packet packet = new((int)PacketType.GameStateUpdate);
		var playersInGame = GameServer.Clients.Values.Where(c => c.Player != null).ToList();
		packet.Write(playersInGame.Count);
		foreach (var c in playersInGame)
		{
			packet.Write(c.Player.Id);
			packet.Write(c.Username);
			packet.Write((int)c.Player.Team);
			packet.Write(c.Player.Position);
			packet.Write(c.Player.CurrentHp);
			packet.Write(c.Player.MaxHp);
			packet.Write(c.Player.IsDead);
		}

		packet.Write(GameServer.Projectiles.Count);
		foreach (var projectile in GameServer.Projectiles)
		{
			packet.Write(projectile.Id);
			packet.Write((int)projectile.Type);
			packet.Write(projectile.Position);
		}

		packet.Write(GameServer.RedBoss.CurrentHp);
		packet.Write(GameServer.BlueBoss.CurrentHp);
		packet.Write(GameServer.RedBoss.Position);
		packet.Write(GameServer.BlueBoss.Position);

		SendTCPDataToAll(packet);
	}

	public static void SendGameEnd(Team winner)
	{
		using Packet packet = new Packet((int)PacketType.GameEnd);
		packet.Write((int)winner);
		SendTCPDataToAll(packet);
	}

	public static void SendAbilityUsedVFX(int casterId, int abilityId, NetVector3 targetPosition)
	{
		using Packet packet = new Packet((int)PacketType.AbilityUsedVFX);
		packet.Write(casterId);
		packet.Write(abilityId);
		packet.Write(targetPosition);
		SendTCPDataToAll(packet);
	}
}