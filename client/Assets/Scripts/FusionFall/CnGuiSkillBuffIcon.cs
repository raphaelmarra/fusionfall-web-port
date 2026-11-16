using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CnGuiSkillBuffIcon : MonoBehaviour
{
	public GUISkin curguiskin;

	public Rect rectCenter;

	public Rect rectFirst;

	public Rect rectCashFirst;

	public ArrayList arrIconTexture;

	public ArrayList arrCashIconTexture;

	public ArrayList arrCashIconTime;

	public Transform myuser;

	public Status myuserstatus;

	public cnOwnAvatarStatus myuserownstatus;

	public List<uint> arrBuffFlag;

	public List<uint> arrDebuffFlag;

	public List<eCharStatusTimeBuffID> arrBuffID;

	public List<eCharStatusTimeBuffID> arrDebuffID;

	public ArrayList arrIconTextureForNPC;

	public Rect rectCenterForNPC;

	public Rect rectFirstForNPC;

	public Texture texBackPicture;

	private float fStartTime;

	private Rect RenderRect;

	public int dd;

	public int ff;

	public int gg;

	public int hh;

	public CnGuiSkillBuffIcon()
	{
		ref Rect reference = ref rectCenter;
		reference = new Rect(117f, 72f, 26f, 26f);
		rectCenter = rectCenter;
		ref Rect reference2 = ref rectFirst;
		reference2 = new Rect(0f, 72f, 26f, 26f);
		rectFirst = rectFirst;
		ref Rect reference3 = ref rectCashFirst;
		reference3 = new Rect(630f, 40f, 26f, 26f);
		rectCashFirst = rectCashFirst;
		arrIconTexture = new ArrayList();
		arrCashIconTexture = new ArrayList();
		arrCashIconTime = new ArrayList();
		arrBuffFlag = new List<uint>();
		arrDebuffFlag = new List<uint>();
		arrBuffID = new List<eCharStatusTimeBuffID>();
		arrDebuffID = new List<eCharStatusTimeBuffID>();
		arrIconTextureForNPC = new ArrayList();
		ref Rect reference4 = ref rectCenterForNPC;
		reference4 = new Rect(0f, 38f, 26f, 26f);
		rectCenterForNPC = rectCenterForNPC;
		ref Rect reference5 = ref rectFirstForNPC;
		reference5 = new Rect(0f, 38f, 26f, 26f);
		rectFirstForNPC = rectFirstForNPC;
		ref Rect renderRect = ref RenderRect;
		renderRect = new Rect(0f, 0f, 26f, 26f);
		RenderRect = RenderRect;
		base._002Ector();
	}

	private void Start()
	{
		arrBuffFlag.Add(1u);
		arrBuffFlag.Add(4u);
		arrBuffFlag.Add(8u);
		arrBuffFlag.Add(16u);
		arrBuffFlag.Add(32u);
		arrBuffFlag.Add(64u);
		arrBuffFlag.Add(4096u);
		arrBuffFlag.Add(8192u);
		arrBuffFlag.Add(16384u);
		arrBuffFlag.Add(32768u);
		arrBuffFlag.Add(131072u);
		arrBuffFlag.Add(524288u);
		arrBuffFlag.Add(8388608u);
		arrBuffFlag.Add(1048576u);
		arrBuffFlag.Add(2097152u);
		arrBuffFlag.Add(4194304u);
		arrDebuffFlag.Add(128u);
		arrDebuffFlag.Add(256u);
		arrDebuffFlag.Add(512u);
		arrDebuffFlag.Add(1024u);
		arrDebuffFlag.Add(65536u);
		arrDebuffFlag.Add(262144u);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_UpMoveSpeed);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_UpJumpHeight);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_UpStealth);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_Phoenix);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_ProtectBattery);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_ProtectInfection);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_MiniMapEnemy);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_MiniMapTresure);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_RewardBlob);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_RewardCash);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_Freedom);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_Invulnerable);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_Heal);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_StimPakSlot1);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_StimPakSlot2);
		arrBuffID.Add(eCharStatusTimeBuffID.eCSTB_StimPakSlot3);
		arrDebuffID.Add(eCharStatusTimeBuffID.eCSTB_DnMoveSpeed);
		arrDebuffID.Add(eCharStatusTimeBuffID.eCSTB_DnAttackSpeed);
		arrDebuffID.Add(eCharStatusTimeBuffID.eCSTB_Stun);
		arrDebuffID.Add(eCharStatusTimeBuffID.eCSTB_Sleep);
		arrDebuffID.Add(eCharStatusTimeBuffID.eCSTB_Infection);
		arrDebuffID.Add(eCharStatusTimeBuffID.eCSTB_BoundingBall);
	}

	public void UpdateCashIconList()
	{
		int iCashSkillconditionBitFlag = myuserstatus.iCashSkillconditionBitFlag;
		arrCashIconTexture.Clear();
		arrCashIconTime.Clear();
		for (int i = 0; i < arrBuffFlag.Count; i++)
		{
			if (((uint)iCashSkillconditionBitFlag & arrBuffFlag[i]) != 0)
			{
				int num = (int)arrBuffID[i];
				if (num != 0)
				{
					SkillBuffElement skillBuffElement = (SkillBuffElement)TableContainer.GetTableData(12, 1, num);
					IconElement pIconTable = (IconElement)TableContainer.GetTableData(12, 2, skillBuffElement.m_iBuffCashIcon);
					Texture iconTexture = AvatarUtil.GetIconTexture(pIconTable);
					arrCashIconTexture.Add(iconTexture);
					ulong iTimeLimit = myuserstatus.arrCashTimeBuff[num].Buff.iTimeLimit;
					arrCashIconTime.Add(iTimeLimit);
					fStartTime = Time.time;
				}
			}
		}
	}

	public void UpdateIconList()
	{
		int iSkillconditionBitFlag = myuserstatus.iSkillconditionBitFlag;
		arrIconTexture.Clear();
		cnEvent cnEvent2 = new cnEvent(2, 4, 28);
		cnEvent2[0] = 5;
		cnEvent2[1] = -1;
		cnEvent.SendEvent(cnEvent2);
		for (int i = 0; i < arrDebuffFlag.Count; i++)
		{
			if (((uint)iSkillconditionBitFlag & arrDebuffFlag[i]) != 0)
			{
				SkillBuffElement skillBuffElement = (SkillBuffElement)TableContainer.GetTableData(12, 1, (int)arrDebuffID[i]);
				IconElement pIconTable = (IconElement)TableContainer.GetTableData(12, 2, skillBuffElement.m_iBuffIcon);
				Texture iconTexture = AvatarUtil.GetIconTexture(pIconTable);
				arrIconTexture.Add(iconTexture);
			}
		}
		for (int j = 0; j < arrBuffFlag.Count; j++)
		{
			if (((uint)iSkillconditionBitFlag & arrBuffFlag[j]) != 0)
			{
				int num = 0;
				if (arrBuffFlag[j] == 1048576)
				{
					cnEvent2 = new cnEvent(2, 4, 28);
					cnEvent2[0] = 5;
					cnEvent2[1] = 0;
					cnEvent.SendEvent(cnEvent2);
				}
				else if (arrBuffFlag[j] == 2097152)
				{
					cnEvent2 = new cnEvent(2, 4, 28);
					cnEvent2[0] = 5;
					cnEvent2[1] = 1;
					cnEvent.SendEvent(cnEvent2);
				}
				else if (arrBuffFlag[j] == 4194304)
				{
					cnEvent2 = new cnEvent(2, 4, 28);
					cnEvent2[0] = 5;
					cnEvent2[1] = 2;
					cnEvent.SendEvent(cnEvent2);
				}
				else
				{
					num = (int)arrBuffID[j];
				}
				if (num != 0)
				{
					SkillBuffElement skillBuffElement2 = (SkillBuffElement)TableContainer.GetTableData(12, 1, num);
					IconElement pIconTable2 = (IconElement)TableContainer.GetTableData(12, 2, skillBuffElement2.m_iBuffIcon);
					Texture iconTexture2 = AvatarUtil.GetIconTexture(pIconTable2);
					arrIconTexture.Add(iconTexture2);
				}
			}
		}
		int num2 = arrIconTexture.Count / 2;
		rectFirst.xMin = rectCenter.xMin - (float)(num2 * 26);
	}

	public void UpdateIconListForNPC(Transform tr)
	{
		if (tr == null)
		{
			arrIconTextureForNPC.Clear();
			return;
		}
		Status status = tr.GetComponent(typeof(Status)) as Status;
		int iSkillconditionBitFlag = status.iSkillconditionBitFlag;
		arrIconTextureForNPC.Clear();
		for (int i = 0; i < arrDebuffFlag.Count; i++)
		{
			if (((uint)iSkillconditionBitFlag & arrDebuffFlag[i]) != 0)
			{
				SkillBuffElement skillBuffElement = (SkillBuffElement)TableContainer.GetTableData(12, 1, (int)arrDebuffID[i]);
				IconElement pIconTable = (IconElement)TableContainer.GetTableData(12, 2, skillBuffElement.m_iBuffIcon);
				Texture iconTexture = AvatarUtil.GetIconTexture(pIconTable);
				arrIconTextureForNPC.Add(iconTexture);
			}
		}
		for (int j = 0; j < arrBuffFlag.Count; j++)
		{
			if (((uint)iSkillconditionBitFlag & arrBuffFlag[j]) != 0)
			{
				int num = 0;
				if (arrBuffFlag[j] == 1048576)
				{
					int elementidx = myuserownstatus.iNanoSlot[0];
					NanoElement nanoElement = (NanoElement)TableContainer.GetTableData(9, 0, elementidx);
					num = 21 + nanoElement.m_iStyle;
				}
				else if (arrBuffFlag[j] == 2097152)
				{
					int elementidx2 = myuserownstatus.iNanoSlot[1];
					NanoElement nanoElement2 = (NanoElement)TableContainer.GetTableData(9, 0, elementidx2);
					num = 21 + nanoElement2.m_iStyle;
				}
				else if (arrBuffFlag[j] == 4194304)
				{
					int elementidx3 = myuserownstatus.iNanoSlot[2];
					NanoElement nanoElement3 = (NanoElement)TableContainer.GetTableData(9, 0, elementidx3);
					num = 21 + nanoElement3.m_iStyle;
				}
				else
				{
					num = (int)arrBuffID[j];
				}
				SkillBuffElement skillBuffElement2 = (SkillBuffElement)TableContainer.GetTableData(12, 1, num);
				IconElement pIconTable2 = (IconElement)TableContainer.GetTableData(12, 2, skillBuffElement2.m_iBuffIcon);
				Texture iconTexture2 = AvatarUtil.GetIconTexture(pIconTable2);
				arrIconTextureForNPC.Add(iconTexture2);
			}
		}
	}

	private void SetAvatar(Transform tr)
	{
		myuser = tr;
		myuserstatus = myuser.GetComponent(typeof(Status)) as Status;
		myuserownstatus = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		arrIconTexture.Clear();
		arrIconTextureForNPC.Clear();
		UpdateIconList();
	}

	private void Update()
	{
		rectCenterForNPC.x = Screen.width / 2 + 65;
		rectFirstForNPC.x = rectCenterForNPC.x - 10.5f * (float)arrIconTextureForNPC.Count;
		if (Time.time - fStartTime >= 1f)
		{
			for (int i = 0; i < arrCashIconTime.Count; i++)
			{
				ulong num = (ulong)arrCashIconTime[i];
				num -= 1000;
				arrCashIconTime[i] = num;
			}
			fStartTime = Time.time;
		}
	}

	public void OnOwnGUI()
	{
		GUI.skin = curguiskin;
		GUI.depth = 10;
		for (int i = 0; i < arrIconTexture.Count; i++)
		{
			RenderRect.x = rectFirst.xMin + (float)(i * 26);
			RenderRect.y = rectFirst.yMin;
			GUI.Label(RenderRect, texBackPicture);
			GUI.Label(RenderRect, (Texture)arrIconTexture[i]);
		}
		for (int j = 0; j < arrCashIconTexture.Count; j++)
		{
			RenderRect.x = rectCashFirst.xMin + (float)(j * 26);
			RenderRect.y = rectCashFirst.yMin;
			GUI.Label(RenderRect, texBackPicture);
			GUI.Label(RenderRect, (Texture)arrCashIconTexture[j]);
			ulong num = (ulong)arrCashIconTime[j];
			string text = "s";
			num /= 1000;
			if (num >= 60)
			{
				num /= 60;
				text = "m";
			}
			if (text == "m" && num >= 60)
			{
				num /= 60;
				text = "h";
			}
			if (text == "h" && num >= 24)
			{
				num /= 60;
				text = "d";
			}
			Rect position = new Rect(RenderRect.x + 2f, RenderRect.y + 19f, RenderRect.width, RenderRect.height);
			GUI.Label(position, num + text);
		}
		for (int k = 0; k < arrIconTextureForNPC.Count; k++)
		{
			RenderRect.x = rectFirstForNPC.xMin + (float)(k * 26);
			RenderRect.y = rectFirstForNPC.yMin + 2f;
			GUI.Label(RenderRect, texBackPicture);
			GUI.Label(RenderRect, (Texture)arrIconTextureForNPC[k]);
		}
	}
}
