using System.Net;
using System.Net.Sockets;
using Battle_In_The_Valley.Server.Entities;
using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Server;

public class GameServer
{
	public static int MaxPlayers { get; private set; }
	public static int Port { get; private set; }

	public static GameState CurrentState = GameState.Lobby;
	public static Dictionary<int, ServerClient> Clients = [];
	public static List<IDamageable> Damageables = [];

	public static Boss RedBoss;
	public static Boss BlueBoss;

	private static TcpListener _tcpListener;
	public static bool IsGameOver = false;

	public static List<Projectile> Projectiles = new List<Projectile>();
	private static int _nextProjectileId = 1;

	public static void Start(int port)
	{
		Port = port;
		MaxPlayers = 6;

		for (int i = 1; i <= MaxPlayers; i++)
		{
			Clients.Add(i, new ServerClient(i));
		}

		ResetGame();

		_tcpListener = new TcpListener(IPAddress.Any, Port);
		_tcpListener.Start();
		_tcpListener.BeginAcceptTcpClient(new AsyncCallback(TCPConnectCallback), null);
	}

	private static void TCPConnectCallback(IAsyncResult ar)
	{
		TcpClient client = _tcpListener.EndAcceptTcpClient(ar);
		_tcpListener.BeginAcceptTcpClient(new AsyncCallback(TCPConnectCallback), null);

		Console.WriteLine($"Incoming connection from {client.Client.RemoteEndPoint}...");

		for (int i = 1; i <= MaxPlayers; i++)
		{
			if (Clients[i].Socket == null)
			{
				Clients[i].Connect(client);
				return;
			}
		}
		Console.WriteLine($"{client.Client.RemoteEndPoint} failed to connect: Server Full!");
	}

	public static void Update()
	{
		ThreadManager.UpdateMain();

		Damageables.Clear();
		if (RedBoss != null) Damageables.Add(RedBoss);
		if (BlueBoss != null) Damageables.Add(BlueBoss);
		foreach (var client in Clients.Values)
		{
			if (client.Player != null)
			{
				Damageables.Add(client.Player);
			}
		}

		foreach (var projectile in Projectiles)
		{
			projectile.Update();
		}
		Projectiles.RemoveAll(p => p.IsDestroyed);

		if (GetActivePlayerCount() == 0 && CurrentState != GameState.Lobby)
		{
			Console.WriteLine("All players disconnected. Resetting game to Lobby.");
			ResetGame();
			return;
		}

		if (CurrentState == GameState.InGame && !IsGameOver)
		{
			foreach (var client in Clients.Values)
			{
				client.Player?.Update();
			}

			RedBoss.Update();
			BlueBoss.Update();

			if (RedBoss.CurrentHp <= 0) EndGame(Team.Blue);
			else if (BlueBoss.CurrentHp <= 0) EndGame(Team.Red);

			ServerSend.SendGameState();
		}
	}

	private static void EndGame(Team winner)
	{
		IsGameOver = true;
		CurrentState = GameState.PostGame;
		Console.WriteLine($"Game Over! Winner: {winner}");
		ServerSend.SendGameEnd(winner);
	}

	public static void SpawnProjectile(int ownerId, NetVector3 startPos, NetVector3 direction, Team team, float damage, float speed, float lifetime, bool isAreaEffect, float collisionRadius)
	{
		var projectile = new Projectile(_nextProjectileId, ownerId, startPos, direction, team, damage, speed, lifetime, isAreaEffect, collisionRadius);
		Projectiles.Add(projectile);
		_nextProjectileId++;
	}

	public static void CheckReadyState()
	{
		int activePlayers = GetActivePlayerCount();
		if (activePlayers == 0 || CurrentState != GameState.Lobby) return;

		bool allReady = true;
		foreach (var client in Clients.Values)
		{
			if (client.Socket != null && !client.IsReady)
			{
				allReady = false;
				break;
			}
		}

		if (allReady)
		{
			CurrentState = GameState.InGame;
			Console.WriteLine("All players ready! Starting game.");
			ServerSend.SendShopData();
			ServerSend.SendGameStart();
		}
	}

	public static void ResetGame()
	{
		CurrentState = GameState.Lobby;
		IsGameOver = false;

		Projectiles.Clear();
		Damageables.Clear();

		foreach (var client in Clients.Values)
		{
			client.Player = null;
			client.IsReady = false;
			client.Team = Team.None;
		}

		RedBoss = new Boss(Team.Red, new NetVector3(-40, 5, 0));
		BlueBoss = new Boss(Team.Blue, new NetVector3(40, 5, 0));

		Console.WriteLine("Game state has been reset to Lobby.");

		ServerSend.SendLobbyState();
	}

	public static int GetActivePlayerCount()
	{
		int count = 0;
		foreach (var c in Clients.Values) if (c.Socket != null) count++;
		return count;
	}

	public static void OnClientDisconnected(int clientId)
	{
		var client = Clients[clientId];
		if (client == null) return;

		Team teamBeforeDisconnect = client.Team;

		client.Player = null;
		client.IsReady = false;
		client.Team = Team.None;

		if (CurrentState == GameState.Lobby && teamBeforeDisconnect != Team.None)
		{
			ServerSend.SendLobbyState();
		}

		CheckForGameReset();
	}

	public static void CheckForGameReset()
	{
		if (CurrentState != GameState.Lobby && GetActivePlayerCount() == 0)
		{
			Console.WriteLine("All players disconnected. Resetting game to Lobby.");
			ResetGame();
		}
	}
}