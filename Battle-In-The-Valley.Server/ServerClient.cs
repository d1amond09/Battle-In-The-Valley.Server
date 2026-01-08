using System.Net.Sockets;
using Battle_In_The_Valley.Server.Entities;
using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Server;

public class ServerClient
{
	public int Id;
	public TcpClient Socket;
	public Player Player;

	public Team Team = Team.None;
	public bool IsReady = false;
	public string Username = "Player";

	private NetworkStream _stream;
	private byte[] _receiveBuffer;
	private Packet _receivedData;

	public ServerClient(int id)
	{
		Id = id;
		_receivedData = new Packet();
		Reset();
	}

	public void Reset()
	{
		Socket = null;
		_stream = null;
		Player = null;
		Team = Team.None;
		IsReady = false;
		Username = ""; 
		_receivedData?.Reset();
	}

	public void Connect(TcpClient socket)
	{
		Reset();
		Socket = socket;
		Socket.ReceiveBufferSize = 4096;
		Socket.SendBufferSize = 4096;

		_stream = Socket.GetStream();
		_receiveBuffer = new byte[4096];
		_receivedData.Reset();

		_stream.BeginRead(_receiveBuffer, 0, 4096, ReceiveCallback, null);

		Username = $"Connecting...";
		Console.WriteLine($"Client {Id} ({Username}) connected.");

		ServerSend.Welcome(Id, "Welcome to the Valley!");
		ServerSend.SendLobbyState();
	}

	private void ReceiveCallback(IAsyncResult ar)
	{
		try
		{
			int byteLength = _stream.EndRead(ar);
			if (byteLength <= 0)
			{
				GameServer.Clients[Id].Disconnect();
				return;
			}

			byte[] data = new byte[byteLength];
			Array.Copy(_receiveBuffer, data, byteLength);

			HandleReceivedData(data);

			_stream.BeginRead(_receiveBuffer, 0, 4096, ReceiveCallback, null);
		}
		catch (Exception)
		{
			Disconnect();
		}
	}

	private void HandleReceivedData(byte[] data)
	{
		try
		{
			_receivedData.Write(data);

			while (_receivedData.UnreadLength() >= 4)
			{
				int packetLength = _receivedData.ReadInt(false);

				if (packetLength <= 0)
				{
					_receivedData.Reset();
					return;
				}

				if (_receivedData.UnreadLength() >= 4 + packetLength)
				{
					_receivedData.ReadInt();

					byte[] packetBytes = _receivedData.ReadBytes(packetLength);

					ThreadManager.ExecuteOnMainThread(() =>
					{
						using (Packet packet = new Packet(packetBytes))
						{
							ServerHandle.HandlePacket(Id, packet);
						}
					});
				}
				else
				{
					break;
				}
			}

			_receivedData.Trim();
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error handling received TCP data: {ex}");
			Disconnect();
		}
	}

	public void SendData(Packet packet)
	{
		try
		{
			if (Socket != null && Socket.Connected)
			{
				byte[] buffer = packet.ToArray();
				_stream.Write(buffer, 0, buffer.Length);
			}
		}
		catch (Exception e)
		{
			Console.WriteLine($"Error sending data to player {Id}: {e}");
			Disconnect();
		}
	}

	public void Disconnect() 
	{
		if (Socket == null) return;

		Console.WriteLine($"Client {Id} ({Username}) has disconnected.");

		Socket?.Close();

		ThreadManager.ExecuteOnMainThread(() =>
		{
			GameServer.OnClientDisconnected(Id);
		});

		Reset();
	}
}