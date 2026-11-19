using System;
using UnityEngine;

public class Logger : MonoBehaviour
{
	public enum Mode
	{
		Off,
		Console,
		Debug
	}

	private static Mode mode;

	private static bool inited;

	private static void InitMode()
	{
		mode = (Mode)PlayerPrefs.GetInt("DebugLogging", 0);
		inited = true;
	}

	public static void Log(object message)
	{
		if (!inited)
		{
			InitMode();
		}
		switch (mode)
		{
		case Mode.Debug:
			Debug.Log(message);
			break;
		case Mode.Console:
			Console.Write(message.ToString());
			break;
		}
	}

	public static void LogWarning(object message)
	{
		if (!inited)
		{
			InitMode();
		}
		switch (mode)
		{
		case Mode.Debug:
			Debug.LogWarning(message);
			break;
		case Mode.Console:
			Console.Write(message.ToString());
			break;
		}
	}

	public static void LogError(object message)
	{
		if (!inited)
		{
			InitMode();
		}
		Debug.LogError(message);
	}

	public static void Log(object message, UnityEngine.Object context)
	{
		if (!inited)
		{
			InitMode();
		}
		switch (mode)
		{
		case Mode.Debug:
			Debug.Log(message, context);
			break;
		case Mode.Console:
			Console.Write(message.ToString() + "@" + context.ToString());
			break;
		}
	}

	public static void LogError(object message, UnityEngine.Object context)
	{
		if (!inited)
		{
			InitMode();
		}
		switch (mode)
		{
		case Mode.Debug:
			Debug.LogError(message, context);
			break;
		case Mode.Console:
			Console.Write("ERROR: " + message.ToString() + "@" + context.ToString());
			break;
		}
	}

	public static void SetMode(Mode m)
	{
		mode = m;
		Compat25.PrefsSetInt("DebugLogging", (int)mode);
		inited = true;
	}

	public static Mode GetMode()
	{
		if (!inited)
		{
			InitMode();
		}
		return mode;
	}
}
