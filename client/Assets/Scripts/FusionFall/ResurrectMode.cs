using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class ResurrectMode : MonoBehaviour
{
	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated84 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated418
		{
			internal cnAvatarAnimation _003C312_003Aani_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated419
		{
			internal Status _003C313_003Asta_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated420
		{
			internal sP_CL2FE_REQ_PC_SPECIAL_STATE_SWITCH _003C314_003Astate_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated421
		{
			internal cnPlayerCamera _003C315_003Acam_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated422
		{
			internal IconElement _003C316_003Ael_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated423
		{
			internal IconElement _003C317_003Ael2_003E;
		}

		internal ResurrectMode _003C85_003A_003C_003ETHIS_003E;

		internal cnEvent _003C85_003AmyEvent_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated421 _003C85_003Ascope315_003E;

		internal _003C_003Ec__CompilerGenerated420 _003C85_003Ascope314_003E;

		internal _003C_003Ec__CompilerGenerated423 _003C85_003Ascope317_003E;

		internal _003C_003Ec__CompilerGenerated419 _003C85_003Ascope313_003E;

		internal _003C_003Ec__CompilerGenerated418 _003C85_003Ascope312_003E;

		internal _003C_003Ec__CompilerGenerated422 _003C85_003Ascope316_003E;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated84(int _0024PC, ResurrectMode parent)
		{
			this._0024PC = _0024PC;
			_003C85_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
				case 1:
					if (_003C85_003A_003C_003ETHIS_003E.myuser == null)
					{
						_003C85_003A_003C_003ETHIS_003E.fStartTime = Time.time;
						_003C85_003A_003C_003ETHIS_003E.myuser = UserContainer.GetPlayer();
						_0024current = 0;
						_0024PC = 1;
						return true;
					}
					if (_003C85_003A_003C_003ETHIS_003E.myuser == null)
					{
						Logger.Log("myuser == null");
					}
					else
					{
						Logger.Log("myuser != null");
					}
					_ = 239;
					_003C85_003Ascope312_003E = new _003C_003Ec__CompilerGenerated418();
					_003C85_003Ascope312_003E._003C312_003Aani_003E = _003C85_003A_003C_003ETHIS_003E.myuser.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					if ((bool)_003C85_003Ascope312_003E._003C312_003Aani_003E && _003C85_003Ascope312_003E._003C312_003Aani_003E.bInvenMode)
					{
						_ = 240;
						_003C85_003Ascope313_003E = new _003C_003Ec__CompilerGenerated419();
						_003C85_003Ascope313_003E._003C313_003Asta_003E = _003C85_003A_003C_003ETHIS_003E.myuser.GetComponent(typeof(Status)) as Status;
						_003C85_003Ascope312_003E._003C312_003Aani_003E.SetInvenMode(bFlag: false);
						_ = 241;
						_003C85_003Ascope314_003E = new _003C_003Ec__CompilerGenerated420();
						_003C85_003Ascope314_003E._003C314_003Astate_003E = default;
						_003C85_003Ascope314_003E._003C314_003Astate_003E.iPC_ID = _003C85_003Ascope313_003E._003C313_003Asta_003E.iID;
						_003C85_003Ascope314_003E._003C314_003Astate_003E.iSpecialStateFlag = 16;
						cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_SPECIAL_STATE_SWITCH)), 318767226, _003C85_003Ascope314_003E._003C314_003Astate_003E);
					}
					_003C85_003AmyEvent_003E.iReturn = 1;
					Screen.lockCursor = false;
					_ = 242;
					_003C85_003Ascope315_003E = new _003C_003Ec__CompilerGenerated421();
					_003C85_003Ascope315_003E._003C315_003Acam_003E = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
					_003C85_003Ascope315_003E._003C315_003Acam_003E.EndSubTarget();
					_ = 243;
					_003C85_003Ascope316_003E = new _003C_003Ec__CompilerGenerated422();
					_003C85_003Ascope316_003E._003C316_003Ael_003E = (IconElement)TableContainer.GetTableData(12, 2, _003C85_003A_003C_003ETHIS_003E.iPheonixSelfIconNum);
					_003C85_003A_003C_003ETHIS_003E.PhoenixSelfIcon = AvatarUtil.GetIconTexture(_003C85_003Ascope316_003E._003C316_003Ael_003E);
					_ = 244;
					_003C85_003Ascope317_003E = new _003C_003Ec__CompilerGenerated423();
					_003C85_003Ascope317_003E._003C317_003Ael2_003E = (IconElement)TableContainer.GetTableData(12, 2, _003C85_003A_003C_003ETHIS_003E.iPheonixGroupIconNum);
					_003C85_003A_003C_003ETHIS_003E.PhoenixGroupIcon = AvatarUtil.GetIconTexture(_003C85_003Ascope317_003E._003C317_003Ael2_003E);
					_0024PC = -1;
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public GUISkin pMenuSkin;

	public Rect WindowRect;

	public Rect ResurectButton;

	public Rect PhoenixButton;

	public Rect UseItemButton;

	public Rect TextLabel;

	public Rect GrimPos;

	public Rect PhoenixSkill;

	public Rect PhoenixSkillBack;

	public float fResurrectTime;

	private float fStartTime;

	private bool bSendPacket;

	private bool bPhoenixGroup;

	private bool bPhoenixSelf;

	private ManagerFunc[] arrayCallFunc;

	public Texture GrimTexture;

	public Texture IconTexture;

	public Texture SkillIconBack;

	public Texture blackBack;

	private Texture PhoenixSelfIcon;

	private Texture PhoenixGroupIcon;

	private bool bNanoSelect;

	private Transform myuser;

	public static string OwnName = "Resurrect";

	private int iPheonixSelfIconNum;

	private int iPheonixGroupIconNum;

	private int iResuItemSlot;

	public ResurrectMode()
	{
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 520f, 164f);
		WindowRect = WindowRect;
		ref Rect resurectButton = ref ResurectButton;
		resurectButton = new Rect(374f, 124f, 110f, 25f);
		ResurectButton = ResurectButton;
		ref Rect phoenixButton = ref PhoenixButton;
		phoenixButton = new Rect(44f, 124f, 150f, 25f);
		PhoenixButton = PhoenixButton;
		ref Rect useItemButton = ref UseItemButton;
		useItemButton = new Rect(209f, 124f, 150f, 25f);
		UseItemButton = UseItemButton;
		ref Rect textLabel = ref TextLabel;
		textLabel = new Rect(140f, 20f, 380f, 104f);
		TextLabel = TextLabel;
		ref Rect grimPos = ref GrimPos;
		grimPos = new Rect(132f, -171f, 255f, 196f);
		GrimPos = GrimPos;
		ref Rect phoenixSkill = ref PhoenixSkill;
		phoenixSkill = new Rect(44f, 120f, 32f, 32f);
		PhoenixSkill = PhoenixSkill;
		ref Rect phoenixSkillBack = ref PhoenixSkillBack;
		phoenixSkillBack = new Rect(50f, 127f, 20f, 20f);
		PhoenixSkillBack = PhoenixSkillBack;
		fResurrectTime = 60f;
		arrayCallFunc = new ManagerFunc[2];
		iPheonixSelfIconNum = 23;
		iPheonixGroupIconNum = 24;
		iResuItemSlot = -1;
		base._002Ector();
	}

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[1] = ReceivePacket;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		uint packetType = csSocketData2.GetPacketType();
		if (packetType == 822083607)
		{
			myEvent.iReturn = 1;
			cnEvent sendevent = new cnEvent(2, 1);
			cnEvent.SendEvent(sendevent);
			Screen.lockCursor = true;
			if (bNanoSelect)
			{
				cnEvent sendevent2 = new cnEvent(12, 28);
				cnEvent.SendEvent(sendevent2);
			}
			GrayscaleEffect grayscaleEffect = Camera.main.GetComponent(typeof(GrayscaleEffect)) as GrayscaleEffect;
			grayscaleEffect.enabled = false;
		}
	}

	private void SendRevivalPacket(int iReviveType)
	{
		sP_CL2FE_REQ_PC_REGEN sP_CL2FE_REQ_PC_REGEN2 = new sP_CL2FE_REQ_PC_REGEN
		{
			iRegenType = iReviveType,
			iIndex = GetXCom()
		};
		if (iReviveType == 6)
		{
			sP_CL2FE_REQ_PC_REGEN2.eIL = 1;
			sP_CL2FE_REQ_PC_REGEN2.iIndex = iResuItemSlot;
		}
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_REGEN)), 318767113);
		csSocketData2.SetStruct(sP_CL2FE_REQ_PC_REGEN2, 0);
		cnEvent cnEvent2 = new cnEvent(3, 2);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
		bSendPacket = true;
	}

	private int GetXCom()
	{
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		int result = 0;
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = TableContainer.TableObject.XComTable;
		cnEvent.SendEvent(cnEvent2);
		XComTableScript xComTableScript = (XComTableScript)cnEvent2[0];
		cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		Vector2 vector = default;
		int num3 = 0;
		DongNameData dongNameData = null;
		if (localized.xcomPos == eXcomPos.eInDong)
		{
			Logger.Log("localized.local == eLocal.KOREA");
			cnEvent2 = new cnEvent(9, 9);
			vector.x = myuser.position.x;
			vector.y = myuser.position.z;
			cnEvent2[0] = vector;
			cnEvent.SendEvent(cnEvent2);
			dongNameData = (DongNameData)cnEvent2[0];
			if (dongNameData == null)
			{
				num3 = 0;
			}
			else
			{
				num3 = (int)(dongNameData.Area.xMin / 512f) * 100 + (int)(dongNameData.Area.yMin / 512f);
				if (dongNameData.Area.xMin != (float)(num3 / 100) * 512f && dongNameData.DongName.IndexOf("Camp Kidney") >= 0)
				{
					num3 = 910;
				}
			}
			Logger.Log("iDongName " + num3);
			if (num3 != 0)
			{
				for (int i = 1; i < xComTableScript.m_pXComData.Length; i++)
				{
					XComElement xComElement = xComTableScript.m_pXComData[i];
					Vector3 vector2 = default;
					if (xComElement.m_iXpos == 0)
					{
						continue;
					}
					if (cnOwnAvatarStatus2.bInsMap)
					{
						if (xComElement.m_iZone != 0 && xComElement.m_iZone == cnOwnAvatarStatus2.iInsMapNum && xComElement.m_iZone == cnOwnAvatarStatus2.iInsMapNum)
						{
							return i;
						}
					}
					else if (xComElement.m_iZone == 0 && num3 == xComElement.m_iWarpNumber)
					{
						return i;
					}
				}
			}
		}
		for (int j = 1; j < xComTableScript.m_pXComData.Length; j++)
		{
			XComElement xComElement2 = xComTableScript.m_pXComData[j];
			Vector3 kVec = default;
			if (xComElement2.m_iXpos == 0)
			{
				continue;
			}
			CoordUtil.ServerToClient(ref xComElement2.m_iXpos, ref xComElement2.m_iYpos, ref xComElement2.m_iZpos, ref kVec);
			if (cnOwnAvatarStatus2.bInsMap)
			{
				if (xComElement2.m_iZone == 0 || xComElement2.m_iZone != cnOwnAvatarStatus2.iInsMapNum)
				{
					continue;
				}
			}
			else if (xComElement2.m_iZone != 0)
			{
				continue;
			}
			if (flag)
			{
				num = (kVec - myuser.position).magnitude;
				if (num < num2)
				{
					result = j;
					num2 = num;
				}
			}
			else
			{
				result = j;
				num = (kVec - myuser.position).magnitude;
				num2 = num;
				flag = true;
			}
		}
		return result;
	}

	private IEnumerator Init(cnEvent myEvent)
	{
		_ = 238;
		_003C_003Ec__CompilerGenerated84 obj = new _003C_003Ec__CompilerGenerated84(0, this);
		obj._003C85_003AmyEvent_003E = myEvent;
		return obj;
	}

	private void InitMode(cnEvent myEvent)
	{
		cnSystemMessageManager.SetFocusOUt(focus: false);
		CnGuiChat.ResetWarp();
		int num = (int)myEvent[0];
		if (num == 22)
		{
			bNanoSelect = true;
		}
		else
		{
			bNanoSelect = false;
		}
		fStartTime = Time.time;
		bSendPacket = false;
		GrayscaleEffect grayscaleEffect = Camera.main.GetComponent(typeof(GrayscaleEffect)) as GrayscaleEffect;
		grayscaleEffect.enabled = true;
		StartCoroutine(Init(myEvent));
		OCSlotEntity[] array = null;
		cnEvent cnEvent2 = new cnEvent(5, 16, 1);
		cnEvent.SendEvent(cnEvent2, 1, 0);
		array = (OCSlotEntity[])cnEvent2[0];
		iResuItemSlot = -1;
		OCSlotEntity[] array2 = array;
		int num2 = array2.Length;
		for (int i = 0; i < num2; i++)
		{
			OCSlotEntity oCSlotEntity = array2[i];
			if (oCSlotEntity != null && !oCSlotEntity.Empty && oCSlotEntity.Item.iItemType == 7)
			{
				cnEvent cnEvent3 = new cnEvent(1, 1);
				cnEvent.SendEvent(cnEvent3, 27, 0, oCSlotEntity.Item.iItemTableID);
				GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent3[0];
				if (generalItemElement != null && generalItemElement.m_iItemType == 10)
				{
					iResuItemSlot = oCSlotEntity.Colum;
				}
			}
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		Screen.lockCursor = false;
		if (!GameFrame.IsReadyForPlay())
		{
			fStartTime = Time.time;
		}
		if ((bool)myuser)
		{
			cnOwnAvatarStatus cnOwnAvatarStatus2 = myuser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			bPhoenixGroup = cnOwnAvatarStatus2.bPhoenixSkill;
			Status status = myuser.GetComponent(typeof(Status)) as Status;
			bPhoenixSelf = status.CheckSkillBitFlag(16);
			if (Time.time - fStartTime > fResurrectTime && !bSendPacket)
			{
				SendRevivalPacket(1);
			}
		}
	}

	private void OnGUI()
	{
		Color white = Color.white;
		white.a = 0.5f;
		GUI.color = white;
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position, blackBack);
		GUI.color = Color.white;
		if (cnSystemMessageManager.IsSysPopUp() || bSendPacket)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.skin = pMenuSkin;
		GUI.depth = 7;
		Rect windowRect = WindowRect;
		windowRect.x = ((float)Screen.width - WindowRect.width) / 2f;
		windowRect.y = ((float)Screen.height - WindowRect.height) / 2f;
		GUI.BeginGroup(windowRect);
		GUI.Box(WindowRect, "");
		GUILayout.BeginArea(TextLabel);
		GUILayout.Label(TextManager.GetStr("You have been defeated!"));
		GUILayout.Label(TextManager.GetStr("Would you like to proceed to the nearest Resurrect 'Em?"), GUI.skin.GetStyle("imagewindow"));
		GUILayout.Space(10f);
		GUI.color = Color.red;
		GUILayout.Label(TextManager.GetStr("You will go automatically in") + " : " + Mathf.FloorToInt(fResurrectTime - (Time.time - fStartTime)) + " " + TextManager.GetStr("seconds") + ".", GUI.skin.GetStyle("imagewindow"));
		GUI.color = Color.white;
		GUILayout.EndArea();
		GUI.DrawTexture(GrimPos, GrimTexture);
		Rect position2 = new Rect(60f, 27f, 62f, 62f);
		GUI.DrawTexture(position2, IconTexture, ScaleMode.ScaleToFit);
		if ((bool)myuser && (bool)SkillIconBack && (bool)PhoenixGroupIcon)
		{
			if (GUI.Button(ResurectButton, TextManager.GetStr("GO")))
			{
				SendRevivalPacket(1);
			}
			if (bPhoenixGroup)
			{
				if (GUI.Button(PhoenixButton, TextManager.GetStr("REVIVE")))
				{
					SendRevivalPacket(4);
				}
				GUI.DrawTexture(PhoenixSkillBack, SkillIconBack);
				GUI.DrawTexture(PhoenixSkill, PhoenixGroupIcon);
			}
			else if (bPhoenixSelf)
			{
				if (GUI.Button(PhoenixButton, TextManager.GetStr("REVIVE")))
				{
					SendRevivalPacket(3);
				}
				GUI.DrawTexture(PhoenixSkillBack, SkillIconBack);
				GUI.DrawTexture(PhoenixSkill, PhoenixSelfIcon);
			}
			if (iResuItemSlot >= 0 && GUI.Button(PhoenixButton, TextManager.GetStr("USE ITE")))
			{
				SendRevivalPacket(6);
			}
		}
		GUI.EndGroup();
	}
}
