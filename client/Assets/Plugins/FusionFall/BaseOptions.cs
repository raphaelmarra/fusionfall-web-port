internal class BaseOptions
{
	public static bool IsBuild => true;

	public static bool IsRuntime => !IsBuild;

	public static bool IsDebug => true;
}
