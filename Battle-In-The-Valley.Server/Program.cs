using Battle_In_The_Valley.Shared;

namespace Battle_In_The_Valley.Server;

internal class Program
{
	private static bool isRunning = false;

	static void Main(string[] args)
	{
		Console.Title = "Valley Battle Server";
		isRunning = true;

		GameLibrary.Initialize();
		ServerHandle.InitializePacketHandlers();
		GameServer.Start(26950);

		Console.WriteLine($"Server started on port 26950. Tickrate: 30");

		DateTime _nextLoop = DateTime.Now;

		while (isRunning)
		{
			while (_nextLoop < DateTime.Now)
			{
				GameServer.Update();

				_nextLoop = _nextLoop.AddMilliseconds(1000f / 30f);

				if (_nextLoop > DateTime.Now)
				{
					Thread.Sleep(_nextLoop - DateTime.Now);
				}
			}
		}
	}
}
