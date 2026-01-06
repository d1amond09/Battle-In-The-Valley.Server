namespace Battle_In_The_Valley.Server;

public class ThreadManager
{
	private static readonly List<Action> _executeOnMainThread = [];
	private static readonly List<Action> _executeCopiedOnMainThread = [];
	private static bool _actionToExecute = false;

	public static void ExecuteOnMainThread(Action action)
	{
		if (action == null) return;

		lock (_executeOnMainThread)
		{
			_executeOnMainThread.Add(action);
			_actionToExecute = true;
		}
	}

	public static void UpdateMain()
	{
		if (!_actionToExecute) return;

		_executeCopiedOnMainThread.Clear();
		lock (_executeOnMainThread)
		{
			_executeCopiedOnMainThread.AddRange(_executeOnMainThread);
			_executeOnMainThread.Clear();
			_actionToExecute = false;
		}

		for (int i = 0; i < _executeCopiedOnMainThread.Count; i++)
		{
			_executeCopiedOnMainThread[i]();
		}
	}
}
