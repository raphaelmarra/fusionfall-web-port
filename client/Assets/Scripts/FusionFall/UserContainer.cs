using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UserContainer : MonoBehaviour
{
	public enum FuncType
	{
		Delete,
		Add,
		Search,
		GetNearList,
		GetConeList,
		GetSkillConeList,
		SetViewName,
		RemoveAll,
		SendToElement,
		SendToPlayer,
		GetPlayer,
		CreatePlayer,
		CreateDummy,
		GetSkinColor,
		GetHairColor,
		GetEmptySlot,
		ReceiveSlot,
		RemoveGroup,
		AddGroup,
		SetShadow,
		RemovePlayer,
		SearchStore,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated147 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated719
		{
			internal Vector3 _003C600_003AmyPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated720
		{
			internal IDictionaryEnumerator _003C601_003A_0024s_315_003E;

			internal DictionaryEntry _003C601_003Ade_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated721
		{
			internal UserMoveController _003C602_003Auser_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated722
		{
			internal Status _003C603_003Auserstatus_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated723
		{
			internal CharacterController _003C604_003Acontroller_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated724
		{
			internal Vector3 _003C605_003AkDist_003E;
		}

		internal UserContainer _003C148_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated721 _003C148_003Ascope602_003E;

		internal _003C_003Ec__CompilerGenerated719 _003C148_003Ascope600_003E;

		internal _003C_003Ec__CompilerGenerated724 _003C148_003Ascope605_003E;

		internal _003C_003Ec__CompilerGenerated723 _003C148_003Ascope604_003E;

		internal _003C_003Ec__CompilerGenerated720 _003C148_003Ascope601_003E;

		internal _003C_003Ec__CompilerGenerated722 _003C148_003Ascope603_003E;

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

		public _003C_003Ec__CompilerGenerated147(int _0024PC, UserContainer parent)
		{
			this._0024PC = _0024PC;
			_003C148_003A_003C_003ETHIS_003E = parent;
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
					if (_003C148_003A_003C_003ETHIS_003E.pOwnUser != null)
					{
						_ = 591;
						_003C148_003Ascope600_003E = new _003C_003Ec__CompilerGenerated719();
						_003C148_003Ascope600_003E._003C600_003AmyPos_003E = _003C148_003A_003C_003ETHIS_003E.pOwnUser.transform.position;
						_ = 592;
						_003C148_003Ascope601_003E = new _003C_003Ec__CompilerGenerated720();
						_003C148_003Ascope601_003E._003C601_003A_0024s_315_003E = _003C148_003A_003C_003ETHIS_003E.member.GetEnumerator();
						try
						{
							while (_003C148_003Ascope601_003E._003C601_003A_0024s_315_003E.MoveNext())
							{
								_003C148_003Ascope601_003E._003C601_003Ade_003E = (DictionaryEntry)_003C148_003Ascope601_003E._003C601_003A_0024s_315_003E.Current;
								_ = 593;
								_003C148_003Ascope602_003E = new _003C_003Ec__CompilerGenerated721();
								_003C148_003Ascope602_003E._003C602_003Auser_003E = (UserMoveController)_003C148_003Ascope601_003E._003C601_003Ade_003E.Value;
								_ = 594;
								_003C148_003Ascope603_003E = new _003C_003Ec__CompilerGenerated722();
								_003C148_003Ascope603_003E._003C603_003Auserstatus_003E = _003C148_003Ascope602_003E._003C602_003Auser_003E.GetComponent(typeof(Status)) as Status;
								if (!(_003C148_003Ascope603_003E._003C603_003Auserstatus_003E == null) && !_003C148_003Ascope603_003E._003C603_003Auserstatus_003E.CheckSpecialState(4) && !_003C148_003Ascope603_003E._003C603_003Auserstatus_003E.CheckSpecialState(2))
								{
									_ = 595;
									_003C148_003Ascope604_003E = new _003C_003Ec__CompilerGenerated723();
									_003C148_003Ascope604_003E._003C604_003Acontroller_003E = _003C148_003Ascope602_003E._003C602_003Auser_003E.GetComponent(typeof(CharacterController)) as CharacterController;
									if (!(_003C148_003Ascope604_003E._003C604_003Acontroller_003E == null))
									{
										_ = 596;
										_003C148_003Ascope605_003E = new _003C_003Ec__CompilerGenerated724();
										_003C148_003Ascope605_003E._003C605_003AkDist_003E = _003C148_003Ascope602_003E._003C602_003Auser_003E.transform.position;
										_003C148_003Ascope605_003E._003C605_003AkDist_003E -= _003C148_003Ascope600_003E._003C600_003AmyPos_003E;
									}
								}
							}
						}
						finally
						{
							(_003C148_003Ascope601_003E._003C601_003A_0024s_315_003E as IDisposable)?.Dispose();
						}
					}
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 1;
					return true;
				default:
					return false;
				}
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated148 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated725
		{
			internal float _003C606_003AfDist2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated726
		{
			internal float _003C607_003AfLoadTime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated727
		{
			internal cnAvatarStatus _003C608_003AfindModel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated728
		{
			internal cnAvatarStatus _003C609_003Aavstatus_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated729
		{
			internal int _003C610_003Ak_003E;

			internal int _003C610_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated730
		{
			internal cnAvatarStatus _003C611_003Atemp_003E;
		}

		internal float _003C149_003AfDist1_003E;

		internal UserContainer _003C149_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated729 _003C149_003Ascope610_003E;

		internal _003C_003Ec__CompilerGenerated727 _003C149_003Ascope608_003E;

		internal _003C_003Ec__CompilerGenerated728 _003C149_003Ascope609_003E;

		internal _003C_003Ec__CompilerGenerated726 _003C149_003Ascope607_003E;

		internal _003C_003Ec__CompilerGenerated725 _003C149_003Ascope606_003E;

		internal _003C_003Ec__CompilerGenerated730 _003C149_003Ascope611_003E;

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

		public _003C_003Ec__CompilerGenerated148(int _0024PC, UserContainer parent)
		{
			this._0024PC = _0024PC;
			_003C149_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C149_003AfDist1_003E = 0f;
					_ = 597;
					_003C149_003Ascope606_003E = new _003C_003Ec__CompilerGenerated725();
					_003C149_003Ascope606_003E._003C606_003AfDist2_003E = 1000000f;
					_ = 598;
					_003C149_003Ascope607_003E = new _003C_003Ec__CompilerGenerated726();
					_003C149_003Ascope607_003E._003C607_003AfLoadTime_003E = 0f;
					_ = 599;
					_003C149_003Ascope608_003E = new _003C_003Ec__CompilerGenerated727();
					_003C149_003Ascope608_003E._003C608_003AfindModel_003E = null;
					goto case 1;
				case 1:
					while (_003C149_003A_003C_003ETHIS_003E.LoadModelList.Count > 0)
					{
						_ = 600;
						_003C149_003Ascope609_003E = new _003C_003Ec__CompilerGenerated728();
						_003C149_003Ascope609_003E._003C609_003Aavstatus_003E = (cnAvatarStatus)_003C149_003A_003C_003ETHIS_003E.LoadModelList[0];
						_003C149_003Ascope608_003E._003C608_003AfindModel_003E = null;
						if ((bool)_003C149_003A_003C_003ETHIS_003E.pOwnUser)
						{
							_ = 601;
							_003C149_003Ascope610_003E = new _003C_003Ec__CompilerGenerated729();
							_003C149_003Ascope610_003E._003C610_003Ak_003E = 0;
							_003C149_003Ascope608_003E._003C608_003AfindModel_003E = null;
							_003C149_003Ascope606_003E._003C606_003AfDist2_003E = 1000000f;
							_ = 602;
							_003C149_003Ascope611_003E = new _003C_003Ec__CompilerGenerated730();
							_003C149_003Ascope611_003E._003C611_003Atemp_003E = null;
							_003C149_003Ascope610_003E._003C610_003Ai_003E = 0;
							while (_003C149_003Ascope610_003E._003C610_003Ai_003E < _003C149_003A_003C_003ETHIS_003E.LoadModelList.Count)
							{
								_003C149_003Ascope611_003E._003C611_003Atemp_003E = (cnAvatarStatus)_003C149_003A_003C_003ETHIS_003E.LoadModelList[_003C149_003Ascope610_003E._003C610_003Ai_003E];
								if (!(_003C149_003Ascope611_003E._003C611_003Atemp_003E == null))
								{
									_003C149_003AfDist1_003E = (_003C149_003Ascope611_003E._003C611_003Atemp_003E.transform.position - _003C149_003A_003C_003ETHIS_003E.pOwnUser.position).magnitude;
									if (_003C149_003AfDist1_003E < _003C149_003Ascope606_003E._003C606_003AfDist2_003E)
									{
										_003C149_003Ascope606_003E._003C606_003AfDist2_003E = _003C149_003AfDist1_003E;
										_003C149_003Ascope608_003E._003C608_003AfindModel_003E = _003C149_003Ascope611_003E._003C611_003Atemp_003E;
										_003C149_003Ascope610_003E._003C610_003Ak_003E = _003C149_003Ascope610_003E._003C610_003Ai_003E;
									}
								}
								_003C149_003Ascope610_003E._003C610_003Ai_003E++;
							}
							if ((bool)_003C149_003Ascope608_003E._003C608_003AfindModel_003E)
							{
								_003C149_003A_003C_003ETHIS_003E.LoadModelList.RemoveAt(_003C149_003Ascope610_003E._003C610_003Ak_003E);
								_003C149_003Ascope609_003E._003C609_003Aavstatus_003E = _003C149_003Ascope608_003E._003C608_003AfindModel_003E;
							}
						}
						if (_003C149_003Ascope608_003E._003C608_003AfindModel_003E == null)
						{
							_003C149_003A_003C_003ETHIS_003E.LoadModelList.RemoveAt(0);
						}
						if (!_003C149_003Ascope609_003E._003C609_003Aavstatus_003E)
						{
							continue;
						}
						goto IL_02ee;
					}
					_0024current = 0;
					_0024PC = 1;
					break;
				case 2:
					if ((bool)_003C149_003Ascope609_003E._003C609_003Aavstatus_003E && (bool)_003C149_003Ascope609_003E._003C609_003Aavstatus_003E.gameObject && !_003C149_003Ascope609_003E._003C609_003Aavstatus_003E.bLoadComplete)
					{
						if (!GameFrame.IsReadyForPlay())
						{
							_003C149_003Ascope607_003E._003C607_003AfLoadTime_003E = Time.time;
						}
						if (!(Time.time - _003C149_003Ascope607_003E._003C607_003AfLoadTime_003E > 15f))
						{
							_0024current = 0;
							_0024PC = 2;
							break;
						}
						Debug.Log("UserModel Load time out time " + Time.time + " fLoadTime " + _003C149_003Ascope607_003E._003C607_003AfLoadTime_003E);
					}
					goto case 1;
				default:
					{
						return false;
					}
					IL_02ee:
					_003C149_003Ascope607_003E._003C607_003AfLoadTime_003E = Time.time;
					_003C149_003Ascope609_003E._003C609_003Aavstatus_003E.StartCoroutine(_003C149_003Ascope609_003E._003C609_003Aavstatus_003E.SetLook());
					goto case 2;
				}
				return true;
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
			case 2:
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

	public static string OwnName = "UserManager";

	public Transform pOtherUserPrefab;

	public Transform pOwnUserPrefab;

	public bsddata bsdManager;

	private Hashtable member = new Hashtable();

	public GameObject userSlot;

	private UserSlot slotscript;

	public Texture m_pMainSpec;

	public Texture m_pSubSpec;

	public Texture m_pNotMainSpec;

	public Texture m_pNotSubSpec;

	private GameObject mKFM;

	private GameObject wKFM;

	private Transform pOwnUser;

	private cnAvatarThirdPersonMove pOwnMove;

	private static UserContainer ms_userContainer;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[22];

	private ArrayList LoadModelList = new ArrayList();

	public static Texture GetMainSpec()
	{
		if (localized.specRamp == eSpecRamp.eUse)
		{
			return ms_userContainer.m_pMainSpec;
		}
		return ms_userContainer.m_pNotMainSpec;
	}

	public static Texture GetSubSpec()
	{
		if (localized.specRamp == eSpecRamp.eUse)
		{
			return ms_userContainer.m_pSubSpec;
		}
		return ms_userContainer.m_pNotSubSpec;
	}

	public void LoadAssets()
	{
		if (bsdManager == null)
		{
			bsdManager = (bsddata)AssetLoader.Load("male.bsd.asset", typeof(bsddata));
		}
	}

	public static Transform GetPlayer()
	{
		return ms_userContainer.pOwnUser;
	}

	public static Color GetHairColor(int idx)
	{
		if (idx >= 20)
		{
			return Color.white;
		}
		return ms_userContainer.bsdManager.cHairColor.hairColor[idx];
	}

	public static Color GetSkinColor(int idx)
	{
		if (idx >= 20)
		{
			return Color.white;
		}
		return ms_userContainer.bsdManager.cSkinColor.skinColor[idx];
	}

	public static void AddPlayer(sPCAppearanceData Data)
	{
		ms_userContainer.Add(Data);
	}

	public static void DeletePlayer(int id)
	{
		ms_userContainer.Delete(id);
	}

	public static void DelayDeletePlayer(int id)
	{
		ms_userContainer.DelayDelete(id);
	}

	public static Transform SearchPlayer(int id)
	{
		return ms_userContainer.Search(id);
	}

	private void Awake()
	{
		ms_userContainer = this;
		transform.name = OwnName;
		GameObject gameObject = GameObject.Find(userSlot.name);
		if (gameObject == null)
		{
			gameObject = UnityEngine.Object.Instantiate((UnityEngine.Object)userSlot) as GameObject;
		}
		userSlot = gameObject;
		slotscript = userSlot.GetComponent(typeof(UserSlot)) as UserSlot;
		arrayCallFunc[0] = ReceiveDelete;
		arrayCallFunc[1] = ReceiveAdd;
		arrayCallFunc[2] = ReceiveSearch;
		arrayCallFunc[3] = ReceiveNearListAnyTeam;
		arrayCallFunc[4] = ReceiveConeList;
		arrayCallFunc[5] = ReceiveSkillConeList;
		arrayCallFunc[8] = SendToElement;
		arrayCallFunc[7] = RemoveAll;
		arrayCallFunc[10] = ReceivePlayer;
		arrayCallFunc[9] = SendToPlayer;
		arrayCallFunc[11] = ReceiveCreatePlayer;
		arrayCallFunc[12] = ReceiveCreateDummy;
		arrayCallFunc[13] = ReceiveGetSkinColor;
		arrayCallFunc[14] = ReceiveGetHairColor;
		arrayCallFunc[15] = ReceiveGetEmptySlot;
		arrayCallFunc[16] = ReceiveSlot;
		arrayCallFunc[17] = ReceiveRemoveGroup;
		arrayCallFunc[18] = ReceiveAddGroup;
		arrayCallFunc[19] = SetShadow;
		arrayCallFunc[20] = ReceiveRemovePlayer;
		arrayCallFunc[21] = ReceiveSearchStore;
		StartCoroutine(CheckUserLod());
	}

	private IEnumerator CheckUserLod()
	{
		_ = 589;
		_003C_003Ec__CompilerGenerated147 obj = new _003C_003Ec__CompilerGenerated147(0, this);
		return obj;
	}

	private void Start()
	{
		StartCoroutine("LoadUserModel");
	}

	public void SetShadow(cnEvent myevent)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			DamageMotion damageMotion = transform.GetComponent(typeof(DamageMotion)) as DamageMotion;
			if (damageMotion != null)
			{
				damageMotion.VisibleShadow(cnOption.graphicOption.GetPlayerShadows());
			}
		}
		if ((bool)pOwnUser)
		{
			pOwnUser.SendMessage("VisibleShadow", cnOption.graphicOption.GetPlayerShadows(), SendMessageOptions.DontRequireReceiver);
		}
	}

	public void ReceiveRemoveGroup(cnEvent myevent)
	{
		if (myevent.GetCount() == 0)
		{
			foreach (object item in member)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
				UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
				PrintName printName = userMoveController.GetComponent(typeof(PrintName)) as PrintName;
				printName.ChangeColor(1);
			}
			return;
		}
		foreach (object value in myevent.ValueList)
		{
			int iID = (int)value;
			Transform transform = Search(iID);
			if ((bool)transform)
			{
				PrintName printName2 = transform.GetComponent(typeof(PrintName)) as PrintName;
				printName2.ChangeColor(1);
			}
		}
	}

	public void ReceiveAddGroup(cnEvent myevent)
	{
		foreach (object value in myevent.ValueList)
		{
			int iID = (int)value;
			UserMoveController userMoveController = SearchController(iID);
			if ((bool)userMoveController)
			{
				PrintName printName = userMoveController.GetComponent(typeof(PrintName)) as PrintName;
				printName.ChangeColor(2);
			}
		}
	}

	public void ReceiveGetEmptySlot(cnEvent myevent)
	{
		slotscript.ReceiveGetEmptySlot(myevent);
	}

	public void ReceiveSlot(cnEvent myevent)
	{
		slotscript.ReceiveEvent(myevent);
	}

	public void ReceiveDelete(cnEvent myevent)
	{
		foreach (object value in myevent.ValueList)
		{
			int iD = (int)value;
			Delete(iD);
		}
	}

	public void ReceiveCreateDummy(cnEvent myevent)
	{
		sPCStyle data = (sPCStyle)myevent[0];
		Transform value = CreateDummy(data, pOtherUserPrefab, 2);
		myevent[0] = value;
		myevent.iReturn = 1;
	}

	public void ReceiveAdd(cnEvent myevent)
	{
		Logger.Log("pc add");
		sPCAppearanceData data = (sPCAppearanceData)myevent[0];
		Delete(data.iID);
		UserMoveController userMoveController = CreateClone(data, pOtherUserPrefab, 2);
		if (userMoveController != null)
		{
			member.Add(data.iID, userMoveController);
		}
	}

	private void Add(sPCAppearanceData Data)
	{
		Delete(Data.iID);
		UserMoveController userMoveController = CreateClone(Data, pOtherUserPrefab, 2);
		if (userMoveController != null)
		{
			member.Add(Data.iID, userMoveController);
		}
	}

	public void ReceiveCreatePlayer(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_ENTER_SUCC sP_FE2CL_REP_PC_ENTER_SUCC2 = (sP_FE2CL_REP_PC_ENTER_SUCC)myevent[0];
		if (pOwnUser != null)
		{
			NanoContainer nanoContainer = pOwnUser.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
			{
				UnityEngine.Object.Destroy(nanoContainer.m_pCurNano.gameObject);
			}
			UnityEngine.Object.Destroy(pOwnUser.gameObject);
		}
		cnEvent cnEvent2 = new cnEvent(12, 25);
		cnEvent2[0] = sP_FE2CL_REP_PC_ENTER_SUCC2;
		cnEvent.SendEvent(cnEvent2);
		pOwnUser = CreateOwnClone(sP_FE2CL_REP_PC_ENTER_SUCC2, pOwnUserPrefab, 1);
		pOwnMove = pOwnUser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		myevent.Clear();
		myevent[0] = pOwnUser;
		cnEvent2 = new cnEvent(2, 14);
		cnEvent2[0] = pOwnUser;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(3, 4);
		cnEvent2[0] = true;
		cnEvent.SendEvent(cnEvent2);
		GameFrame.uiServerTime = sP_FE2CL_REP_PC_ENTER_SUCC2.uiSvrTime;
		cnAvatarAttack cnAvatarAttack2 = pOwnUser.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
		cnAvatarAttack2.ChangeWpn();
	}

	private void ReceiveRemovePlayer(cnEvent myevent)
	{
		if ((bool)pOwnUser)
		{
			NanoContainer nanoContainer = pOwnUser.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
			{
				UnityEngine.Object.Destroy(nanoContainer.m_pCurNano.gameObject);
			}
			UnityEngine.Object.Destroy(pOwnUser.gameObject);
		}
		SoundUtil.StopAllSound();
	}

	public void ReceiveSearch(cnEvent myevent)
	{
		int iID = (int)myevent[0];
		myevent[0] = Search(iID);
	}

	public void ReceiveNearListAnyTeam(cnEvent myevent)
	{
		Vector3 kPt = (Vector3)myevent[0];
		float fNear = (float)myevent[1];
		myevent.Clear();
		GetNearListAnyTeam(ref myevent.ValueList, kPt, fNear);
	}

	public void ReceiveSearchStore(cnEvent myevent)
	{
		Vector3 kPt = (Vector3)myevent[0];
		myevent.Clear();
		GetNearStore(ref myevent.ValueList, kPt);
	}

	public void ReceiveConeList(cnEvent myevent)
	{
		ArrayList n = (ArrayList)myevent[0];
		ArrayList n2 = (ArrayList)myevent[1];
		Transform obj = (Transform)myevent[2];
		GetConeList(ref n, ref n2, obj);
	}

	private void ReceiveSkillConeList(cnEvent myevent)
	{
		ArrayList n = (ArrayList)myevent[0];
		float angle = (float)myevent[1];
		float distance = (float)myevent[2];
		Transform obj = (Transform)myevent[3];
		GetSkillConeList(ref n, angle, distance, obj);
	}

	public void ReceivePlayer(cnEvent myevent)
	{
		myevent.Clear();
		myevent[0] = pOwnUser;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	public void ReceiveGetSkinColor(cnEvent myevent)
	{
		if ((int)myevent[0] >= 20)
		{
			myevent[0] = Color.white;
		}
		else
		{
			myevent[0] = bsdManager.cSkinColor.skinColor[(int)myevent[0]];
		}
		myevent.iReturn = 1;
	}

	public void ReceiveGetHairColor(cnEvent myevent)
	{
		if ((int)myevent[0] >= 20)
		{
			myevent[0] = Color.white;
		}
		else
		{
			myevent[0] = bsdManager.cHairColor.hairColor[(int)myevent[0]];
		}
		myevent.iReturn = 1;
	}

	public void DelayDelete(int ID)
	{
		if (!member.ContainsKey(ID))
		{
			return;
		}
		UserMoveController userMoveController = (UserMoveController)member[ID];
		AppearEffect appearEffect = userMoveController.GetComponent(typeof(AppearEffect)) as AppearEffect;
		if ((bool)appearEffect)
		{
			appearEffect.Delete();
		}
		NanoContainer nanoContainer = userMoveController.GetComponent(typeof(NanoContainer)) as NanoContainer;
		if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
		{
			appearEffect = nanoContainer.m_pCurNano.GetComponent(typeof(AppearEffect)) as AppearEffect;
			if ((bool)appearEffect)
			{
				appearEffect.Delete();
			}
		}
	}

	public void Delete(int ID)
	{
		if (member.ContainsKey(ID))
		{
			UserMoveController userMoveController = (UserMoveController)member[ID];
			member.Remove(ID);
			NanoContainer nanoContainer = userMoveController.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
			{
				UnityEngine.Object.Destroy(nanoContainer.m_pCurNano.gameObject);
			}
			UnityEngine.Object.Destroy(userMoveController.gameObject);
		}
	}

	public void RemoveAll(cnEvent myevent)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			NanoContainer nanoContainer = userMoveController.GetComponent(typeof(NanoContainer)) as NanoContainer;
			if ((bool)nanoContainer && (bool)nanoContainer.m_pCurNano)
			{
				UnityEngine.Object.Destroy(nanoContainer.m_pCurNano.gameObject);
			}
			UnityEngine.Object.Destroy(userMoveController.gameObject);
		}
		member.Clear();
		LoadModelList.Clear();
	}

	public Transform Search(int iID)
	{
		if (pOwnUser != null)
		{
			Status status = pOwnUser.GetComponent(typeof(Status)) as Status;
			if (status != null && status.iID == iID)
			{
				return pOwnUser;
			}
		}
		if (member.ContainsKey(iID))
		{
			UserMoveController userMoveController = (UserMoveController)member[iID];
			return userMoveController.transform;
		}
		return null;
	}

	public UserMoveController SearchController(int iID)
	{
		if (member.ContainsKey(iID))
		{
			return (UserMoveController)member[iID];
		}
		return null;
	}

	public void GetSkillConeList(ref ArrayList n1, float angle, float distance, Transform obj)
	{
		Vector3 position = obj.position;
		CharacterController characterController = obj.GetComponent(typeof(CharacterController)) as CharacterController;
		if (characterController != null)
		{
			position.y += characterController.height * 0.5f;
		}
		else
		{
			NpcMoveController npcMoveController = obj.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				position.y += npcMoveController.fHeight;
			}
			else
			{
				position.y += 0.8f;
			}
		}
		Vector3 vector = new Vector3(0f, 0f, 1f);
		vector = Matrix4x4.TRS(Vector3.zero, obj.rotation, Vector3.one).MultiplyVector(vector);
		vector.z = 0f;
		vector.Normalize();
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			Status status = userMoveController.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			CharacterController characterController2 = userMoveController.GetComponent(typeof(CharacterController)) as CharacterController;
			if (characterController2 == null)
			{
				continue;
			}
			Vector3 vector2 = userMoveController.transform.position - position;
			vector2.y += characterController2.height * 0.5f;
			Vector3 lhs = vector2;
			lhs.Normalize();
			float f = Vector3.Dot(lhs, vector);
			float num = Mathf.Acos(f);
			status.SetDistance(vector2.magnitude);
			if (num <= angle / 180f * 3.14f)
			{
				float num2 = Mathf.Max(characterController2.radius, characterController2.height * 0.5f) + distance;
				if (vector2.sqrMagnitude < num2 * num2)
				{
					n1.Add(userMoveController.transform);
				}
			}
		}
		AvatarUtil.SortAvatar(n1);
	}

	public void GetSkillConeList(SearchList n1, float angle, float distance, Transform obj)
	{
		Vector3 position = obj.position;
		CharacterController characterController = obj.GetComponent(typeof(CharacterController)) as CharacterController;
		if (characterController != null)
		{
			position.y += characterController.height * 0.5f;
		}
		else
		{
			NpcMoveController npcMoveController = obj.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				position.y += npcMoveController.fHeight;
			}
			else
			{
				position.y += 0.8f;
			}
		}
		Vector3 vector = new Vector3(0f, 0f, 1f);
		vector = Matrix4x4.TRS(Vector3.zero, obj.rotation, Vector3.one).MultiplyVector(vector);
		vector.z = 0f;
		vector.Normalize();
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			Status status = userMoveController.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			CharacterController characterController2 = userMoveController.GetComponent(typeof(CharacterController)) as CharacterController;
			if (characterController2 == null)
			{
				continue;
			}
			Vector3 vector2 = userMoveController.transform.position - position;
			vector2.y += characterController2.height * 0.5f;
			Vector3 lhs = vector2;
			lhs.Normalize();
			float f = Vector3.Dot(lhs, vector);
			float num = Mathf.Acos(f);
			status.SetDistance(vector2.magnitude);
			if (num <= angle / 180f * 3.14f)
			{
				float num2 = Mathf.Max(characterController2.radius, characterController2.height * 0.5f) + distance;
				if (vector2.sqrMagnitude < num2 * num2)
				{
					n1.Add(userMoveController.transform);
				}
			}
		}
		n1.Sort();
	}

	public void GetConeList(SearchList n1, SearchList n2, Transform obj)
	{
		Vector3 position = obj.position;
		CharacterController characterController = obj.GetComponent(typeof(CharacterController)) as CharacterController;
		if (characterController != null)
		{
			position.y += characterController.height * 0.5f;
		}
		else
		{
			NpcMoveController npcMoveController = obj.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				position.y += npcMoveController.fHeight;
			}
			else
			{
				position.y += 0.8f;
			}
		}
		Vector3 vector = new Vector3(0f, 0f, 1f);
		vector = Matrix4x4.TRS(Vector3.zero, Camera.main.transform.rotation, Vector3.one).MultiplyVector(vector);
		vector.y = 0f;
		vector.Normalize();
		cnAvatarStatus cnAvatarStatus2 = obj.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (cnAvatarStatus2 == null)
		{
			return;
		}
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			Status status = userMoveController.GetComponent(typeof(Status)) as Status;
			if (status == null)
			{
				continue;
			}
			PrintName printName = userMoveController.GetComponent(typeof(PrintName)) as PrintName;
			printName.SetCombatIcon(-1);
			printName.SetSkillIcon(bFlag: false);
			if (!status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			CharacterController characterController2 = userMoveController.GetComponent(typeof(CharacterController)) as CharacterController;
			if (characterController2 == null)
			{
				continue;
			}
			Vector3 position2 = userMoveController.transform.position;
			if (userMoveController.transform.position.y < position.y && position.y < userMoveController.transform.position.y + characterController2.height)
			{
				position2.y = position.y;
			}
			else if (userMoveController.transform.position.y > position.y)
			{
				position2.y = userMoveController.transform.position.y;
			}
			else if (userMoveController.transform.position.y + characterController2.height < position.y)
			{
				position2.y = userMoveController.transform.position.y + characterController2.height;
			}
			position2 -= position;
			position2.y *= 0.5f;
			Vector3 lhs = position2;
			lhs.Normalize();
			float f = Vector3.Dot(lhs, vector);
			float num = Mathf.Acos(f);
			status.SetDistance(position2.magnitude);
			if (num <= CoordUtil.DegreeToRad(cnAvatarStatus2.iViewAnge))
			{
				float num2 = Mathf.Max(characterController2.radius, characterController2.height * 0.5f) + CoordUtil.Distance_SToC(cnAvatarStatus2.iViewDistance) * 0.5f;
				if (position2.sqrMagnitude < num2 * num2)
				{
					n1.Add(userMoveController.transform);
				}
			}
			if (num < CoordUtil.DegreeToRad(cnAvatarStatus2.CurAttrib.iAttackAngle))
			{
				float num3 = Mathf.Max(characterController2.radius, characterController2.height * 0.5f) + CoordUtil.Distance_SToC(cnAvatarStatus2.CurAttrib.iAttackRange);
				if (position2.sqrMagnitude < num3 * num3)
				{
					n2.Add(userMoveController.transform);
				}
			}
		}
		n1.Sort();
		n2.Sort();
	}

	public void GetConeList(ref ArrayList n1, ref ArrayList n2, Transform obj)
	{
		Vector3 position = obj.position;
		CharacterController characterController = obj.GetComponent(typeof(CharacterController)) as CharacterController;
		if (characterController != null)
		{
			position.y += characterController.height * 0.5f;
		}
		else
		{
			NpcMoveController npcMoveController = obj.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				position.y += npcMoveController.fHeight;
			}
			else
			{
				position.y += 0.8f;
			}
		}
		Vector3 vector = new Vector3(0f, 0f, 1f);
		vector = Matrix4x4.TRS(Vector3.zero, Camera.main.transform.rotation, Vector3.one).MultiplyVector(vector);
		vector.y = 0f;
		vector.Normalize();
		cnAvatarStatus cnAvatarStatus2 = obj.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if (cnAvatarStatus2 == null)
		{
			return;
		}
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			Status status = userMoveController.GetComponent(typeof(Status)) as Status;
			if (status == null)
			{
				continue;
			}
			PrintName printName = userMoveController.GetComponent(typeof(PrintName)) as PrintName;
			printName.SetCombatIcon(-1);
			printName.SetSkillIcon(bFlag: false);
			if (!status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			CharacterController characterController2 = userMoveController.GetComponent(typeof(CharacterController)) as CharacterController;
			if (characterController2 == null)
			{
				continue;
			}
			Vector3 position2 = userMoveController.transform.position;
			if (userMoveController.transform.position.y < position.y && position.y < userMoveController.transform.position.y + characterController2.height)
			{
				position2.y = position.y;
			}
			else if (userMoveController.transform.position.y > position.y)
			{
				position2.y = userMoveController.transform.position.y;
			}
			else if (userMoveController.transform.position.y + characterController2.height < position.y)
			{
				position2.y = userMoveController.transform.position.y + characterController2.height;
			}
			position2 -= position;
			Vector3 lhs = position2;
			lhs.Normalize();
			status.SetDistance(position2.magnitude);
			float f = Vector3.Dot(lhs, vector);
			float num = Mathf.Acos(f);
			if (num <= CoordUtil.DegreeToRad(cnAvatarStatus2.iViewAnge))
			{
				float num2 = Mathf.Max(characterController2.radius, characterController2.height * 0.5f) + CoordUtil.Distance_SToC(cnAvatarStatus2.iViewDistance) * 0.5f;
				if (position2.sqrMagnitude < num2 * num2)
				{
					n1.Add(userMoveController.transform);
				}
			}
			if (num < CoordUtil.DegreeToRad(cnAvatarStatus2.CurAttrib.iAttackAngle))
			{
				float num3 = Mathf.Max(characterController2.radius, characterController2.height * 0.5f) + CoordUtil.Distance_SToC(cnAvatarStatus2.CurAttrib.iAttackRange);
				if (position2.sqrMagnitude < num3 * num3)
				{
					n2.Add(userMoveController.transform);
				}
			}
		}
		AvatarUtil.SortAvatar(n1);
		AvatarUtil.SortAvatar(n2);
	}

	public void GetNearListAnyTeam(ref ArrayList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			Status status = userMoveController.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			CharacterController characterController = userMoveController.GetComponent(typeof(CharacterController)) as CharacterController;
			if (!(characterController == null))
			{
				Vector3 position = userMoveController.transform.position;
				position.y += characterController.height * 0.5f;
				position -= kPt;
				status.SetDistance(position.magnitude);
				float num = Mathf.Max(characterController.radius, characterController.height * 0.5f) + fNear;
				float num2 = num * num;
				if (position.sqrMagnitude < num * num)
				{
					nearlist.Add(userMoveController.transform);
				}
			}
		}
		AvatarUtil.SortAvatar(nearlist);
	}

	public void GetNearStore(ref ArrayList nearlist, Vector3 kPt)
	{
		float num = 100000000f;
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			Status status = userMoveController.GetComponent(typeof(Status)) as Status;
			if (!(status == null) && status.IsLive() && (status.storeState == eStoreState.eStoreReady || status.storeState == eStoreState.eStoreOpen))
			{
				Vector3 position = userMoveController.transform.position;
				position -= kPt;
				if (num < position.sqrMagnitude)
				{
					nearlist.Clear();
					nearlist.Add(userMoveController.transform);
					num = position.sqrMagnitude;
				}
			}
		}
	}

	public void GetNearListAnyTeam(SearchList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			Status status = userMoveController.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			CharacterController characterController = userMoveController.GetComponent(typeof(CharacterController)) as CharacterController;
			if (!(characterController == null))
			{
				Vector3 position = userMoveController.transform.position;
				position.y += characterController.height * 0.5f;
				position -= kPt;
				status.SetDistance(position.magnitude);
				float num = Mathf.Max(characterController.radius, characterController.height * 0.5f) + fNear;
				if (position.sqrMagnitude < num * num)
				{
					nearlist.Add(userMoveController.transform);
				}
			}
		}
		nearlist.Sort();
	}

	public Transform CreateDummy(sPCStyle Data, Transform pPrefab, int iAvatarType)
	{
		Vector3 position = default;
		Transform transform = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)pPrefab, position, Quaternion.Euler(0f, 0f, 0f));
		GameObject gameObject = null;
		if (Data.iGender == 1)
		{
			gameObject = (GameObject)UnityEngine.Object.Instantiate(AssetLoader.Load("Actor/m.kfm", typeof(GameObject)), position, Quaternion.identity);
		}
		else if (Data.iGender == 2)
		{
			gameObject = (GameObject)UnityEngine.Object.Instantiate(AssetLoader.Load("Actor/w.kfm", typeof(GameObject)), position, Quaternion.identity);
		}
		gameObject.transform.parent = transform;
		transform.SendMessage("SetModel", gameObject.transform);
		transform.SendMessage("SetLook", Data);
		return transform;
	}

	private void SetCollision(Collider collider)
	{
		if (collider == null)
		{
			return;
		}
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			CharacterController characterController = userMoveController.GetComponent(typeof(CharacterController)) as CharacterController;
			if (characterController != null && characterController != collider)
			{
				Physics.IgnoreCollision(collider, characterController);
			}
		}
		if (pOwnUser != null)
		{
			CharacterController characterController2 = pOwnUser.GetComponent(typeof(CharacterController)) as CharacterController;
			if (characterController2 != null && characterController2 != collider)
			{
				Physics.IgnoreCollision(collider, characterController2);
			}
		}
	}

	public UserMoveController CreateClone(sPCAppearanceData Data, Transform pPrefab, int iAvatarType)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref Data.iX, ref Data.iY, ref Data.iZ, ref kVec);
		kVec.y++;
		Transform transform = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)pPrefab, kVec, Quaternion.Euler(0f, Data.iAngle, 0f));
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		if (Data.PCStyle.iGender == 1)
		{
			if (mKFM == null)
			{
				mKFM = AssetLoader.Load("Actor/m.kfm", typeof(GameObject)) as GameObject;
			}
			gameObject = mKFM;
		}
		else if (Data.PCStyle.iGender == 2)
		{
			if (wKFM == null)
			{
				wKFM = AssetLoader.Load("Actor/w.kfm", typeof(GameObject)) as GameObject;
			}
			gameObject = wKFM;
		}
		if ((bool)gameObject && (bool)gameObject.GetComponent<Animation>())
		{
			gameObject.GetComponent<Animation>().playAutomatically = false;
		}
		gameObject2 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gameObject, kVec, Quaternion.Euler(0f, Data.iAngle + 180, 0f));
		gameObject2.transform.parent = transform;
		cnAvatarStatus cnAvatarStatus2 = transform.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if ((bool)cnAvatarStatus2)
		{
			cnAvatarStatus2.SetModel(gameObject2.transform);
		}
		cnAvatarAnimation cnAvatarAnimation2 = transform.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if ((bool)cnAvatarAnimation2)
		{
			cnAvatarAnimation2.SetModel(gameObject2.transform);
		}
		UserMoveController userMoveController = transform.GetComponent(typeof(UserMoveController)) as UserMoveController;
		if ((bool)userMoveController)
		{
			userMoveController.SetModel(gameObject2.transform);
		}
		DamageMotion damageMotion = transform.GetComponent(typeof(DamageMotion)) as DamageMotion;
		if ((bool)damageMotion)
		{
			damageMotion.SetModel(gameObject2.transform);
		}
		VisibleNpc visibleNpc = transform.GetComponent(typeof(VisibleNpc)) as VisibleNpc;
		if ((bool)visibleNpc)
		{
			visibleNpc.SetModel(gameObject2.transform);
		}
		Status status = transform.GetComponent(typeof(Status)) as Status;
		if ((bool)status)
		{
			status.SetModel(gameObject2.transform);
		}
		NanoContainer nanocontainer = transform.GetComponent(typeof(NanoContainer)) as NanoContainer;
		Status status2 = transform.GetComponent(typeof(Status)) as Status;
		if (status2 != null)
		{
			status2.iType = iAvatarType;
			status2.iTeam = 1;
			status2.iLevel = Data.iLv;
			status2.iSpecialState = Data.iSpecialState;
			status2.iID = Data.iID;
			status2.iStyle = -1;
			status2.iSkillconditionBitFlag = Data.iConditionBitFlag;
			status2.iUniqueID = Data.PCStyle.iPC_UID;
		}
		cnAvatarStatus2.container = this;
		cnAvatarStatus2.SetAppearanceData(Data);
		userMoveController.nanocontainer = nanocontainer;
		SetViewName(transform);
		UserMoveController userMoveController2 = transform.GetComponent(typeof(UserMoveController)) as UserMoveController;
		if ((bool)userMoveController2)
		{
			userMoveController2.GotoDir(Vector3.zero, 6f);
		}
		SetCollision(transform.GetComponent(typeof(CharacterController)) as CharacterController);
		if ((bool)status2)
		{
			AvatarGrowElement avatarGrowElement = (AvatarGrowElement)TableContainer.GetTableData(1, 1, Data.iLv);
			status2.iMaxHP = avatarGrowElement.m_iMaxHP;
			status2.iCurHP = Data.iHP;
			status2.UpdateSkillBuff();
			status2.SetSpecialState(Data.iSpecialState);
			status2.SetStreetStore(Data.iPCState);
		}
		return userMoveController2;
	}

	public void AddLoadList(cnAvatarStatus status)
	{
		LoadModelList.Add(status);
	}

	private IEnumerator LoadUserModel()
	{
		_ = 590;
		_003C_003Ec__CompilerGenerated148 obj = new _003C_003Ec__CompilerGenerated148(0, this);
		return obj;
	}

	public Transform CreateOwnClone(sP_FE2CL_REP_PC_ENTER_SUCC Data, Transform pPrefab, int iAvatarType)
	{
		if (userSlot != null)
		{
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2[0] = Data.PCLoadData2CL;
			slotscript.ReceiveSetEntityArray(cnEvent2);
		}
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref Data.PCLoadData2CL.iX, ref Data.PCLoadData2CL.iY, ref Data.PCLoadData2CL.iZ, ref kVec);
		cnEvent sendevent = new cnEvent(2, 12);
		cnEvent.SendEvent(sendevent);
		DongLoader.LoadPosition(kVec);
		Transform transform = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)pPrefab, kVec, Quaternion.Euler(0f, Data.PCLoadData2CL.iAngle + 180, 0f));
		cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = transform.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		cnAvatarThirdPersonMove2.fCurAngle = Data.PCLoadData2CL.iAngle + 180;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		if (Data.PCLoadData2CL.PCStyle.iGender == 1)
		{
			if (mKFM == null)
			{
				mKFM = AssetLoader.Load("Actor/m.kfm", typeof(GameObject)) as GameObject;
			}
			gameObject = mKFM;
		}
		else if (Data.PCLoadData2CL.PCStyle.iGender == 2)
		{
			if (wKFM == null)
			{
				wKFM = AssetLoader.Load("Actor/w.kfm", typeof(GameObject)) as GameObject;
			}
			gameObject = wKFM;
		}
		if ((bool)gameObject && (bool)gameObject.GetComponent<Animation>())
		{
			gameObject.GetComponent<Animation>().playAutomatically = false;
		}
		gameObject2 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gameObject, kVec, Quaternion.Euler(0f, Data.PCLoadData2CL.iAngle + 180, 0f));
		gameObject2.transform.parent = transform;
		transform.SendMessage("SetModel", gameObject2.transform, SendMessageOptions.DontRequireReceiver);
		Status status = transform.GetComponent(typeof(Status)) as Status;
		if (status != null)
		{
			status.iType = iAvatarType;
			status.iTeam = 1;
			status.iLevel = Data.PCLoadData2CL.iLevel;
			status.iID = Data.iID;
			status.iStyle = -1;
			status.iSkillconditionBitFlag = Data.PCLoadData2CL.iConditionBitFlag;
			status.iUniqueID = Data.PCLoadData2CL.PCStyle.iPC_UID;
		}
		cnOwnAvatarStatus cnOwnAvatarStatus2 = transform.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnOwnAvatarStatus2.SetLoadData(Data.PCLoadData2CL);
		SetViewName(transform);
		SetCollision(transform.GetComponent(typeof(CharacterController)) as CharacterController);
		if (status != null)
		{
			AvatarGrowElement avatarGrowElement = (AvatarGrowElement)TableContainer.GetTableData(1, 1, Data.PCLoadData2CL.iLevel);
			status.iMaxHP = avatarGrowElement.m_iMaxHP;
			status.iCurHP = Data.PCLoadData2CL.iHP;
			status.UpdateSkillBuff();
			status.SetSpecialState(Data.PCLoadData2CL.iSpecialState);
		}
		cnAvatarAttack cnAvatarAttack2 = transform.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
		if ((bool)cnAvatarAttack2)
		{
			cnAvatarAttack2.SetModel(gameObject2.transform);
		}
		return transform;
	}

	private void SetViewName(Transform clone)
	{
		PrintName printName = clone.GetComponent(typeof(PrintName)) as PrintName;
		if (printName != null)
		{
			printName.bDrawName = true;
		}
	}

	public void SendToElement(cnEvent myevent)
	{
		int iID = (int)myevent[0];
		UserMoveController userMoveController = SearchController(iID);
		if (userMoveController != null)
		{
			userMoveController.ReceiveEvent(myevent);
		}
		else
		{
			myevent.Clear();
		}
	}

	public void SendToPlayer(cnEvent myevent)
	{
		if ((bool)pOwnUser)
		{
			cnOwnAvatarStatus cnOwnAvatarStatus2 = pOwnUser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnOwnAvatarStatus2.ReceiveEvent(myevent);
		}
	}

	public static void OnOwnGUI()
	{
		ms_userContainer.DrawAll();
	}

	private void DrawAll()
	{
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			PrintName printName = userMoveController.GetComponent(typeof(PrintName)) as PrintName;
			printName.DrawAll();
		}
		if ((bool)pOwnUser)
		{
			PrintName printName2 = pOwnUser.GetComponent(typeof(PrintName)) as PrintName;
			printName2.DrawAll();
		}
		foreach (object item2 in member)
		{
			DictionaryEntry dictionaryEntry2 = (DictionaryEntry)item2;
			UserMoveController userMoveController2 = (UserMoveController)dictionaryEntry2.Value;
			PrintName printName3 = userMoveController2.GetComponent(typeof(PrintName)) as PrintName;
			printName3.DrawBarker();
		}
		if ((bool)pOwnUser)
		{
			PrintName printName4 = pOwnUser.GetComponent(typeof(PrintName)) as PrintName;
			printName4.DrawBarker();
		}
	}

	private void LateUpdate()
	{
		cnBusContainer.ForceAllUpdate();
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			UserMoveController userMoveController = (UserMoveController)dictionaryEntry.Value;
			userMoveController.ForceUpdate();
		}
		if ((bool)pOwnUser)
		{
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = pOwnUser.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			cnAvatarThirdPersonMove2.ForceUpdate();
		}
	}
}
