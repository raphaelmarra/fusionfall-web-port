public class TextManager
{
	private static cnEvent myevent = new cnEvent(1, 4);

	private static cnEvent cutSceneEvent = new cnEvent(1, 0);

	public static string GetStr(string str)
	{
		myevent[0] = str;
		myevent[1] = null;
		cnEvent.SendEvent(myevent);
		return (string)myevent[0];
	}

	public static string GetStr(string str, params string[] stringlist)
	{
		myevent[0] = str;
		myevent[1] = stringlist;
		cnEvent.SendEvent(myevent);
		return (string)myevent[0];
	}

	public static string GetSceneText(int eventCode, int lineNum)
	{
		cnEvent.SendEvent(cutSceneEvent, 34);
		CutSceneTableScript cutSceneTableScript = (CutSceneTableScript)cutSceneEvent[0];
		return cutSceneTableScript.GetText(eventCode, lineNum);
	}
}
