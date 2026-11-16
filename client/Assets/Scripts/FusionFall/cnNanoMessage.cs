public class cnNanoMessage : cnSystemMessageElement
{
	public enum NanoComType
	{
		eBtn_None,
		eBtn_TradeDecline,
		eBtn_BuddyDecline,
		eBtn_GroupDecline,
		eBtn_ClubDecline,
		eBtn_BuddyAccept,
		eBtn_RecallPoint,
		eBtn_OK,
		eBtn_Etc,
		eBtn_Npc,
		eBtn_Nano,
		eBtn_YesNo,
		eBtn_Trade,
		eBtn_Buddy,
		eBtn_Group,
		eBtn_Club,
		eBtn_Skill,
		Max
	}

	public string TitleString;

	public string soundName;

	public float fMaxTimer;

	public object InputObject;
}
