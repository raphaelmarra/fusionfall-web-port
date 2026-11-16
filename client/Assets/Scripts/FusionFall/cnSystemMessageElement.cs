using UnityEngine;

public class cnSystemMessageElement
{
	public enum Type
	{
		eMsg_None,
		eMsg_Ok,
		eMsg_OkCancel,
		eMsg_YesNo,
		eMsg_CurposRsrrt,
		eMsg_YesNoCancel,
		eMsg_ExitCharacterCreation,
		eMsg_DeleteMission,
		eMsg_TutSkip,
		eMsg_LeaveGroup,
		eMsg_FaileOk,
		eMsg_FaileOkCancel,
		eMsg_DeleteItem,
		eMsg_CancelWarp,
		eMsg_CombiFail,
		eMsg_CombiConfirm,
		Max
	}

	public int IconIndex;

	public int iDeleteNums;

	public Texture IconTexture;

	public Texture IconTexture2;

	public Texture IconTexture3;

	public bool bIconCombi2;

	public bool bIconCombi3;

	public string OutString;

	public GameObject pTargetGame;

	public string[] CallFuncName = new string[2];

	public int ButtonType;

	public bool bShowCursor;
}
