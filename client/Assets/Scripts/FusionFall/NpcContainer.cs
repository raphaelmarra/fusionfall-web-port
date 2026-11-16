using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NpcContainer : MonoBehaviour
{
	public enum FuncType
	{
		Delete,
		Add,
		Search,
		SearchTableID,
		GetNearList,
		GetNearMob,
		GetNearListAniType,
		GetConeList,
		GetSkillConeList,
		RemoveAll,
		SendToElement,
		SetShadow,
		MakeIconType,
		DelIconType,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated93 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated461
		{
			internal float _003C355_003AfDist2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated462
		{
			internal NpcMoveController _003C356_003AfindModel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated463
		{
			internal float _003C357_003AfLoadTime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated464
		{
			internal bool _003C358_003AbLoad_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated465
		{
			internal Transform _003C359_003Amyuser_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated466
		{
			internal NpcMoveController _003C360_003Anc_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated467
		{
			internal int _003C361_003Ak_003E;

			internal int _003C361_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated468
		{
			internal NpcMoveController _003C362_003Atemp_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated469
		{
			internal HNpcTableElement _003C363_003Ahnpc_003E;
		}

		internal float _003C94_003AfDist1_003E;

		internal NpcContainer _003C94_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated468 _003C94_003Ascope362_003E;

		internal _003C_003Ec__CompilerGenerated465 _003C94_003Ascope359_003E;

		internal _003C_003Ec__CompilerGenerated462 _003C94_003Ascope356_003E;

		internal _003C_003Ec__CompilerGenerated469 _003C94_003Ascope363_003E;

		internal _003C_003Ec__CompilerGenerated466 _003C94_003Ascope360_003E;

		internal _003C_003Ec__CompilerGenerated464 _003C94_003Ascope358_003E;

		internal _003C_003Ec__CompilerGenerated463 _003C94_003Ascope357_003E;

		internal _003C_003Ec__CompilerGenerated467 _003C94_003Ascope361_003E;

		internal _003C_003Ec__CompilerGenerated461 _003C94_003Ascope355_003E;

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

		public _003C_003Ec__CompilerGenerated93(int _0024PC, NpcContainer parent)
		{
			this._0024PC = _0024PC;
			_003C94_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C94_003AfDist1_003E = 0f;
					_ = 291;
					_003C94_003Ascope355_003E = new _003C_003Ec__CompilerGenerated461();
					_003C94_003Ascope355_003E._003C355_003AfDist2_003E = 1000000f;
					_ = 292;
					_003C94_003Ascope356_003E = new _003C_003Ec__CompilerGenerated462();
					_003C94_003Ascope356_003E._003C356_003AfindModel_003E = null;
					_ = 293;
					_003C94_003Ascope357_003E = new _003C_003Ec__CompilerGenerated463();
					_003C94_003Ascope357_003E._003C357_003AfLoadTime_003E = 0f;
					_ = 294;
					_003C94_003Ascope358_003E = new _003C_003Ec__CompilerGenerated464();
					_003C94_003Ascope358_003E._003C358_003AbLoad_003E = true;
					goto case 1;
				case 1:
					while (_003C94_003A_003C_003ETHIS_003E.LoadNpcList.Count > 0)
					{
						_ = 295;
						_003C94_003Ascope359_003E = new _003C_003Ec__CompilerGenerated465();
						_003C94_003Ascope359_003E._003C359_003Amyuser_003E = UserContainer.GetPlayer();
						_ = 296;
						_003C94_003Ascope360_003E = new _003C_003Ec__CompilerGenerated466();
						_003C94_003Ascope360_003E._003C360_003Anc_003E = (NpcMoveController)_003C94_003A_003C_003ETHIS_003E.LoadNpcList[0];
						_003C94_003Ascope356_003E._003C356_003AfindModel_003E = null;
						if ((bool)_003C94_003Ascope359_003E._003C359_003Amyuser_003E)
						{
							_ = 297;
							_003C94_003Ascope361_003E = new _003C_003Ec__CompilerGenerated467();
							_003C94_003Ascope361_003E._003C361_003Ak_003E = 0;
							_003C94_003Ascope356_003E._003C356_003AfindModel_003E = null;
							_003C94_003Ascope355_003E._003C355_003AfDist2_003E = 1000000f;
							_ = 298;
							_003C94_003Ascope362_003E = new _003C_003Ec__CompilerGenerated468();
							_003C94_003Ascope362_003E._003C362_003Atemp_003E = null;
							_003C94_003Ascope361_003E._003C361_003Ai_003E = 0;
							while (_003C94_003Ascope361_003E._003C361_003Ai_003E < _003C94_003A_003C_003ETHIS_003E.LoadNpcList.Count)
							{
								_003C94_003Ascope362_003E._003C362_003Atemp_003E = (NpcMoveController)_003C94_003A_003C_003ETHIS_003E.LoadNpcList[_003C94_003Ascope361_003E._003C361_003Ai_003E];
								if (!(_003C94_003Ascope362_003E._003C362_003Atemp_003E == null))
								{
									_003C94_003AfDist1_003E = (_003C94_003Ascope362_003E._003C362_003Atemp_003E.transform.position - _003C94_003Ascope359_003E._003C359_003Amyuser_003E.position).magnitude;
									if (_003C94_003AfDist1_003E < _003C94_003Ascope355_003E._003C355_003AfDist2_003E)
									{
										_003C94_003Ascope355_003E._003C355_003AfDist2_003E = _003C94_003AfDist1_003E;
										_003C94_003Ascope356_003E._003C356_003AfindModel_003E = _003C94_003Ascope362_003E._003C362_003Atemp_003E;
										_003C94_003Ascope361_003E._003C361_003Ak_003E = _003C94_003Ascope361_003E._003C361_003Ai_003E;
									}
								}
								_003C94_003Ascope361_003E._003C361_003Ai_003E++;
							}
							if ((bool)_003C94_003Ascope356_003E._003C356_003AfindModel_003E)
							{
								_003C94_003A_003C_003ETHIS_003E.LoadNpcList.RemoveAt(_003C94_003Ascope361_003E._003C361_003Ak_003E);
								_003C94_003Ascope360_003E._003C360_003Anc_003E = _003C94_003Ascope356_003E._003C356_003AfindModel_003E;
							}
						}
						if (_003C94_003Ascope356_003E._003C356_003AfindModel_003E == null)
						{
							_003C94_003A_003C_003ETHIS_003E.LoadNpcList.RemoveAt(0);
						}
						if (!_003C94_003Ascope360_003E._003C360_003Anc_003E)
						{
							continue;
						}
						goto IL_0330;
					}
					_0024current = 0;
					_0024PC = 1;
					break;
				case 2:
					if ((bool)_003C94_003Ascope360_003E._003C360_003Anc_003E && (bool)_003C94_003Ascope360_003E._003C360_003Anc_003E.gameObject && !_003C94_003Ascope360_003E._003C360_003Anc_003E.bLoadComplete && _003C94_003Ascope358_003E._003C358_003AbLoad_003E)
					{
						if (!GameFrame.IsReadyForPlay())
						{
							_003C94_003Ascope357_003E._003C357_003AfLoadTime_003E = Time.time;
						}
						if (Time.time - _003C94_003Ascope357_003E._003C357_003AfLoadTime_003E > 15f)
						{
							Debug.Log("NpcModel Load time out " + _003C94_003Ascope360_003E._003C360_003Anc_003E.pTable.m_iMesh + "time " + Time.time + " fLoadTime " + _003C94_003Ascope357_003E._003C357_003AfLoadTime_003E);
							_003C94_003Ascope358_003E._003C358_003AbLoad_003E = false;
						}
						_0024current = 0;
						_0024PC = 2;
						break;
					}
					goto case 1;
				case 3:
					if ((bool)_003C94_003Ascope360_003E._003C360_003Anc_003E && (bool)_003C94_003Ascope360_003E._003C360_003Anc_003E.gameObject && !_003C94_003Ascope360_003E._003C360_003Anc_003E.bLoadComplete && _003C94_003Ascope358_003E._003C358_003AbLoad_003E)
					{
						if (!GameFrame.IsReadyForPlay())
						{
							_003C94_003Ascope357_003E._003C357_003AfLoadTime_003E = Time.time;
						}
						if (Time.time - _003C94_003Ascope357_003E._003C357_003AfLoadTime_003E > 15f)
						{
							Debug.Log("HNpcModel Load time out " + _003C94_003Ascope360_003E._003C360_003Anc_003E.pTable.m_iHNpcNum + "time " + Time.time + " fLoadTime " + _003C94_003Ascope357_003E._003C357_003AfLoadTime_003E);
							_003C94_003Ascope358_003E._003C358_003AbLoad_003E = false;
						}
						_0024current = 0;
						_0024PC = 3;
						break;
					}
					goto case 1;
				default:
					{
						return false;
					}
					IL_0330:
					_003C94_003Ascope357_003E._003C357_003AfLoadTime_003E = Time.time;
					if (_003C94_003Ascope360_003E._003C360_003Anc_003E.pTable.m_iHNpc == 0)
					{
						_003C94_003Ascope360_003E._003C360_003Anc_003E.StartCoroutine(_003C94_003Ascope360_003E._003C360_003Anc_003E.SetupNPC(_003C94_003Ascope360_003E._003C360_003Anc_003E.pMeshTable, _003C94_003Ascope360_003E._003C360_003Anc_003E.pTable));
						_003C94_003Ascope358_003E._003C358_003AbLoad_003E = true;
						goto case 2;
					}
					Logger.Log("nc.pTable.m_iHNpcNum " + _003C94_003Ascope360_003E._003C360_003Anc_003E.pTable.m_iHNpcNum);
					_ = 299;
					_003C94_003Ascope363_003E = new _003C_003Ec__CompilerGenerated469();
					_003C94_003Ascope363_003E._003C363_003Ahnpc_003E = _003C94_003A_003C_003ETHIS_003E.pHNpcTables.TableElement[_003C94_003Ascope360_003E._003C360_003Anc_003E.pTable.m_iHNpcNum];
					_003C94_003Ascope360_003E._003C360_003Anc_003E.StartCoroutine(_003C94_003Ascope360_003E._003C360_003Anc_003E.WearItems(_003C94_003Ascope363_003E._003C363_003Ahnpc_003E));
					_003C94_003Ascope358_003E._003C358_003AbLoad_003E = true;
					goto case 3;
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
			case 3:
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

	public Transform pNpcPrefab;

	public Transform pUnkownNpcPrefab;

	public Transform pHNpcPrefab;

	private HNpcTableScript pHNpcTables;

	public Hashtable member = new Hashtable();

	private NpcTableScript npcscripts;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[14];

	public static string OwnName = "NpcManager";

	public static bool bLog;

	private static NpcContainer ms_npcContainer;

	public static bool bViewMOBId;

	private int hitMask;

	private ArrayList LoadNpcList = new ArrayList();

	public static void AddNpc(sNPCAppearanceData Data)
	{
		ms_npcContainer.Add(Data);
	}

	public static Transform SearchNpc(int id)
	{
		return ms_npcContainer.Search(id);
	}

	public static void DeleteNpc(int id)
	{
		ms_npcContainer.Delete(id);
	}

	public static void DelayDeleteNpc(int id)
	{
		ms_npcContainer.DelayDelete(id);
	}

	public Hashtable GetMember()
	{
		return member;
	}

	public void LoadAssets()
	{
		if (pHNpcTables == null)
		{
			pHNpcTables = (HNpcTableScript)AssetLoader.Load("all_hnpc.asset", typeof(HNpcTableScript));
		}
	}

	private void Awake()
	{
		ms_npcContainer = this;
		hitMask = 18176;
		hitMask = ~hitMask;
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveDelete;
		arrayCallFunc[1] = ReceiveAdd;
		arrayCallFunc[2] = ReceiveSearch;
		arrayCallFunc[3] = ReceiveSearchTableID;
		arrayCallFunc[4] = ReceiveNearListAnyTeam;
		arrayCallFunc[5] = ReceiveNearListMobTeam;
		arrayCallFunc[6] = ReceiveNearListAnyTeamAnyType;
		arrayCallFunc[7] = ReceiveConeList;
		arrayCallFunc[8] = ReceiveSkillConeList;
		arrayCallFunc[10] = SendToElement;
		arrayCallFunc[9] = RemoveAll;
		arrayCallFunc[11] = SetShadow;
		arrayCallFunc[12] = ReceiveMarkIconType;
		arrayCallFunc[13] = ReceiveDelIconType;
	}

	private void Start()
	{
		StartCoroutine("LoadNpcModel");
	}

	public void SetShadow(cnEvent myevent)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			DamageMotion damageMotion = transform.GetComponent(typeof(DamageMotion)) as DamageMotion;
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (damageMotion != null && npcMoveController != null && npcMoveController.pTable.m_iNpcType < 100)
			{
				damageMotion.VisibleShadow(cnOption.graphicOption.GetNpcShadows());
			}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	public void ReceiveDelete(cnEvent myevent)
	{
		foreach (object value in myevent.ValueList)
		{
			int iD = (int)value;
			Delete(iD);
		}
	}

	public void ReceiveAdd(cnEvent myevent)
	{
		sNPCAppearanceData data = (sNPCAppearanceData)myevent[0];
		Add(data);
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

	public void ReceiveNearListMobTeam(cnEvent myevent)
	{
		Vector3 kPt = (Vector3)myevent[0];
		float fNear = (float)myevent[1];
		myevent.Clear();
		GetNearListMobTeam(ref myevent.ValueList, kPt, fNear);
	}

	public void ReceiveNearListAnyTeamAnyType(cnEvent myevent)
	{
		Vector3 kPt = (Vector3)myevent[0];
		float fNear = (float)myevent[1];
		myevent.Clear();
		GetNearListAnyTeamAnyType(ref myevent.ValueList, kPt, fNear);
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

	private void ReceiveSearchTableID(cnEvent myevent)
	{
		int iTableID = (int)myevent[0];
		myevent[0] = SearchTableID(iTableID);
	}

	public Transform SearchTableID(int iTableID)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null || status.iTableID != iTableID)
			{
				continue;
			}
			return transform;
		}
		return null;
	}

	private void ReceiveMarkIconType(cnEvent myevent)
	{
		int num = (int)myevent[0];
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController.pTable.m_iNpcType == num)
			{
				npcMoveController.MakeGameIcon(npcMoveController.pTable.m_iEffect);
			}
		}
	}

	private void ReceiveDelIconType(cnEvent myevent)
	{
		int num = (int)myevent[0];
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController.pTable.m_iNpcType == num)
			{
				UnityEngine.Object.Destroy(npcMoveController.pEffectGameIcon);
			}
		}
	}

	public void Delete(int ID)
	{
		if (member.ContainsKey(ID))
		{
			Transform transform = (Transform)member[ID];
			member.Remove(ID);
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	public void DelayDelete(int ID)
	{
		if (member.ContainsKey(ID))
		{
			Transform transform = (Transform)member[ID];
			AppearEffect appearEffect = transform.GetComponent(typeof(AppearEffect)) as AppearEffect;
			if ((bool)appearEffect)
			{
				appearEffect.Delete();
			}
		}
	}

	public void RemoveAll(cnEvent myevent)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		member.Clear();
		LoadNpcList.Clear();
	}

	public Transform Search(int iID)
	{
		if (member.ContainsKey(iID))
		{
			return (Transform)member[iID];
		}
		return null;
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
				position.y += npcMoveController.fHeight * 0.5f;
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
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null)
			{
				continue;
			}
			PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
			printName.SetCombatIcon(-1);
			printName.SetSkillIcon(bFlag: false);
			if (!status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			NpcMoveController npcMoveController2 = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController2 == null || npcMoveController2.pTable.m_iNpcType > 110 || npcMoveController2.pTable.m_iNpcType == 25)
			{
				continue;
			}
			Vector3 position2 = transform.position;
			if (transform.position.y < position.y && position.y < transform.position.y + npcMoveController2.fHeight)
			{
				position2.y = position.y;
			}
			else if (transform.position.y > position.y)
			{
				position2.y = transform.position.y;
			}
			else if (transform.position.y + npcMoveController2.fHeight < position.y)
			{
				position2.y = transform.position.y + npcMoveController2.fHeight;
			}
			position2 -= position;
			Vector3 vector2 = position2;
			vector2.Normalize();
			float f = Vector3.Dot(vector2, vector);
			float num = Mathf.Acos(f);
			status.SetDistance(position2.magnitude);
			if (position2.sqrMagnitude < npcMoveController2.fRadius * npcMoveController2.fRadius)
			{
				n1.Add(transform);
			}
			else if (num <= CoordUtil.DegreeToRad(cnAvatarStatus2.iViewAnge))
			{
				float num2 = Mathf.Max(npcMoveController2.fRadius, npcMoveController2.fHeight * 0.5f) + CoordUtil.Distance_SToC(cnAvatarStatus2.iViewDistance);
				if (position2.sqrMagnitude < num2 * num2)
				{
					if (Physics.Raycast(position, vector2, position2.magnitude - npcMoveController2.fRadius, hitMask))
					{
						continue;
					}
					n1.Add(transform);
				}
			}
			if (position2.sqrMagnitude < npcMoveController2.fRadius * npcMoveController2.fRadius)
			{
				n2.Add(transform);
			}
			else if (num <= CoordUtil.DegreeToRad(cnAvatarStatus2.CurAttrib.iAttackAngle))
			{
				float num3 = Mathf.Max(npcMoveController2.fRadius, npcMoveController2.fHeight * 0.5f) + CoordUtil.Distance_SToC(cnAvatarStatus2.CurAttrib.iAttackRange);
				if (position2.sqrMagnitude < num3 * num3 && !Physics.Raycast(position, vector2, position2.magnitude - npcMoveController2.fRadius, hitMask))
				{
					n2.Add(transform);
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
				position.y += npcMoveController.fHeight * 0.5f;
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
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null)
			{
				continue;
			}
			PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
			printName.SetCombatIcon(-1);
			printName.SetSkillIcon(bFlag: false);
			if (!status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			NpcMoveController npcMoveController2 = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController2 == null || npcMoveController2.pTable.m_iNpcType > 110 || npcMoveController2.pTable.m_iNpcType == 25)
			{
				continue;
			}
			Vector3 position2 = transform.position;
			if (transform.position.y < position.y && position.y < transform.position.y + npcMoveController2.fHeight)
			{
				position2.y = position.y;
			}
			else if (transform.position.y > position.y)
			{
				position2.y = transform.position.y;
			}
			else if (transform.position.y + npcMoveController2.fHeight < position.y)
			{
				position2.y = transform.position.y + npcMoveController2.fHeight;
			}
			position2 -= position;
			Vector3 vector2 = position2;
			vector2.Normalize();
			float f = Vector3.Dot(vector2, vector);
			float num = Mathf.Acos(f) * 1.1f;
			status.SetDistance(position2.magnitude);
			if (position2.sqrMagnitude < npcMoveController2.fRadius * npcMoveController2.fRadius)
			{
				n1.Add(transform);
			}
			else if (num <= CoordUtil.DegreeToRad(cnAvatarStatus2.iViewAnge))
			{
				float num2 = Mathf.Max(npcMoveController2.fRadius, npcMoveController2.fHeight * 0.5f) + CoordUtil.Distance_SToC(cnAvatarStatus2.iViewDistance);
				if (position2.sqrMagnitude < num2 * num2)
				{
					if (Physics.Raycast(position, vector2, position2.magnitude - npcMoveController2.fRadius, hitMask))
					{
						continue;
					}
					n1.Add(transform);
				}
			}
			if (position2.sqrMagnitude < npcMoveController2.fRadius * npcMoveController2.fRadius)
			{
				n2.Add(transform);
			}
			else if (num <= CoordUtil.DegreeToRad(cnAvatarStatus2.CurAttrib.iAttackAngle))
			{
				float num3 = Mathf.Max(npcMoveController2.fRadius, npcMoveController2.fHeight * 0.5f) + CoordUtil.Distance_SToC(cnAvatarStatus2.CurAttrib.iAttackRange);
				if (position2.sqrMagnitude < num3 * num3 && !Physics.Raycast(position, vector2, position2.magnitude - npcMoveController2.fRadius, hitMask))
				{
					n2.Add(transform);
				}
			}
		}
		AvatarUtil.SortAvatar(n1);
		AvatarUtil.SortAvatar(n2);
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
				position.y += npcMoveController.fHeight * 0.5f;
			}
			else
			{
				position.y += 0.8f;
			}
		}
		Vector3 vector = new Vector3(0f, 0f, 1f);
		vector = Matrix4x4.TRS(Vector3.zero, obj.rotation, Vector3.one).MultiplyVector(vector);
		vector.y = 0f;
		vector.Normalize();
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			NpcMoveController npcMoveController2 = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController2 == null || npcMoveController2.pTable.m_iNpcType > 110 || npcMoveController2.pTable.m_iNpcType == 25 || npcMoveController2.pTable.m_iTeam == 1)
			{
				continue;
			}
			Vector3 position2 = transform.position;
			if (transform.position.y < position.y && position.y < transform.position.y + npcMoveController2.fHeight)
			{
				position2.y = position.y;
			}
			else if (transform.position.y > position.y)
			{
				position2.y = transform.position.y;
			}
			else if (transform.position.y + npcMoveController2.fHeight < position.y)
			{
				position2.y = transform.position.y + npcMoveController2.fHeight;
			}
			position2 -= position;
			Vector3 lhs = position2;
			lhs.Normalize();
			float f = Vector3.Dot(lhs, vector);
			float num = Mathf.Acos(f);
			status.SetDistance(position2.magnitude);
			if (num <= angle / 180f * 3.14f)
			{
				float num2 = Mathf.Max(npcMoveController2.fRadius, npcMoveController2.fHeight * 0.5f) + distance;
				if (position2.sqrMagnitude < num2 * num2)
				{
					n1.Add(transform);
				}
			}
		}
		n1.Sort();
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
				position.y += npcMoveController.fHeight * 0.5f;
			}
			else
			{
				position.y += 0.8f;
			}
		}
		Vector3 vector = new Vector3(0f, 0f, 1f);
		vector = Matrix4x4.TRS(Vector3.zero, obj.rotation, Vector3.one).MultiplyVector(vector);
		vector.y = 0f;
		vector.Normalize();
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			NpcMoveController npcMoveController2 = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (npcMoveController2 == null || npcMoveController2.pTable.m_iNpcType > 110 || npcMoveController2.pTable.m_iNpcType == 25 || npcMoveController2.pTable.m_iTeam == 1)
			{
				continue;
			}
			Vector3 position2 = transform.position;
			if (transform.position.y < position.y && position.y < transform.position.y + npcMoveController2.fHeight)
			{
				position2.y = position.y;
			}
			else if (transform.position.y > position.y)
			{
				position2.y = transform.position.y;
			}
			else if (transform.position.y + npcMoveController2.fHeight < position.y)
			{
				position2.y = transform.position.y + npcMoveController2.fHeight;
			}
			position2 -= position;
			Vector3 lhs = position2;
			lhs.Normalize();
			float f = Vector3.Dot(lhs, vector);
			float num = Mathf.Acos(f);
			status.SetDistance(position2.magnitude);
			if (num <= angle / 180f * 3.14f)
			{
				float num2 = Mathf.Max(npcMoveController2.fRadius, npcMoveController2.fHeight * 0.5f) + distance;
				if (position2.sqrMagnitude < num2 * num2)
				{
					n1.Add(transform);
				}
			}
		}
		AvatarUtil.SortAvatar(n1);
	}

	public void GetNearListAnyTeam(ref ArrayList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (!(npcMoveController == null) && npcMoveController.pTable.m_iNpcType <= 110 && npcMoveController.pTable.m_iNpcType != 25)
			{
				Vector3 vector = transform.position - kPt;
				float num = Mathf.Max(npcMoveController.fRadius, npcMoveController.fHeight * 0.5f) + fNear;
				status.SetDistance(vector.magnitude);
				if (vector.sqrMagnitude < num * num)
				{
					nearlist.Add(transform);
				}
			}
		}
		AvatarUtil.SortAvatar(nearlist);
	}

	public void GetNearListAnyTeam(SearchList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (!(npcMoveController == null) && npcMoveController.pTable.m_iNpcType <= 110 && npcMoveController.pTable.m_iNpcType != 25)
			{
				Vector3 vector = transform.position - kPt;
				float num = Mathf.Max(npcMoveController.fRadius, npcMoveController.fHeight * 0.5f) + fNear;
				status.SetDistance(vector.magnitude);
				if (vector.sqrMagnitude < num * num)
				{
					nearlist.Add(transform);
				}
			}
		}
		nearlist.Sort();
	}

	public void GetNearListMobTeam(ref ArrayList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (!(npcMoveController == null) && npcMoveController.pTable.m_iNpcType <= 110 && npcMoveController.pTable.m_iNpcType != 25 && npcMoveController.pTable.m_iTeam != 1)
			{
				Vector3 vector = transform.position - kPt;
				vector.y += npcMoveController.fHeight * 0.5f;
				float num = Mathf.Max(npcMoveController.fRadius, npcMoveController.fHeight * 0.5f) + fNear;
				status.SetDistance(vector.magnitude);
				if (vector.magnitude < num)
				{
					nearlist.Add(transform);
				}
			}
		}
		AvatarUtil.SortAvatar(nearlist);
	}

	public void GetNearListMobTeam(SearchList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status == null || !status.IsLive() || status.CheckSpecialState(4) || status.CheckSpecialState(2))
			{
				continue;
			}
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if (!(npcMoveController == null) && npcMoveController.pTable.m_iNpcType <= 110 && npcMoveController.pTable.m_iNpcType != 25 && npcMoveController.pTable.m_iTeam != 1)
			{
				Vector3 vector = transform.position - kPt;
				vector.y += npcMoveController.fHeight * 0.5f;
				float num = Mathf.Max(npcMoveController.fRadius, npcMoveController.fHeight * 0.5f) + fNear;
				status.SetDistance(vector.magnitude);
				if (vector.magnitude < num)
				{
					nearlist.Add(transform);
				}
			}
		}
		nearlist.Sort();
	}

	public void GetNearListAnyTeamAnyType(SearchList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (!(status == null) && !status.CheckSpecialState(4) && !status.CheckSpecialState(2))
			{
				Vector3 vector = transform.position - kPt;
				NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				float num = Mathf.Max(npcMoveController.fRadius, npcMoveController.fHeight * 0.5f) + fNear;
				status.SetDistance(vector.magnitude);
				if (vector.sqrMagnitude < num * num)
				{
					nearlist.Add(transform);
				}
			}
		}
	}

	public void GetNearListAnyTeamAnyType(ref ArrayList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (!(status == null) && !status.CheckSpecialState(4) && !status.CheckSpecialState(2))
			{
				Vector3 vector = transform.position - kPt;
				NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				float num = Mathf.Max(npcMoveController.fRadius, npcMoveController.fHeight * 0.5f) + fNear;
				status.SetDistance(vector.magnitude);
				if (vector.sqrMagnitude < num * num)
				{
					nearlist.Add(transform);
				}
			}
		}
	}

	private IEnumerator LoadNpcModel()
	{
		_ = 290;
		_003C_003Ec__CompilerGenerated93 obj = new _003C_003Ec__CompilerGenerated93(0, this);
		return obj;
	}

	public void Add(sNPCAppearanceData Data)
	{
		Delete(Data.iNPC_ID);
		if (Data.iHP <= 0)
		{
			return;
		}
		if (npcscripts == null)
		{
			npcscripts = (NpcTableScript)TableContainer.GetTable(10);
		}
		NpcTableElement npcTableElement = (NpcTableElement)npcscripts.GetAt(0, Data.iNPCType);
		if (npcTableElement == null)
		{
			Logger.Log("npc table load error :" + Data.iNPCType);
			return;
		}
		MeshNameElement meshNameElement = null;
		meshNameElement = (MeshNameElement)npcscripts.GetAt(2, npcTableElement.m_iMesh);
		StringTableElement stringTableElement = (StringTableElement)npcscripts.GetAt(1, npcTableElement.m_iNpcName);
		StringTableElement pBarkerTable = null;
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref Data.iX, ref Data.iY, ref Data.iZ, ref kVec);
		if (npcTableElement.m_iBarkerNumber > 0)
		{
			pBarkerTable = (StringTableElement)npcscripts.GetAt(4, npcTableElement.m_iBarkerNumber);
		}
		if (npcTableElement.m_iNpcType < 100)
		{
			kVec.y++;
		}
		Transform transform = ((npcTableElement.m_iHNpc != 0) ? ((Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)pHNpcPrefab, kVec, Quaternion.Euler(0f, Data.iAngle + 180, 0f))) : ((Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)pNpcPrefab, kVec, Quaternion.Euler(0f, Data.iAngle + 180, 0f))));
		NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		npcMoveController.ServerStartPos = kVec;
		if (npcMoveController != null)
		{
			npcMoveController.Goto(kVec, 4f);
			npcMoveController.pTable = npcTableElement;
			npcMoveController.pStringTable = stringTableElement;
			npcMoveController.pIconTable = (IconElement)npcscripts.GetAt(3, npcTableElement.m_iIcon1);
			npcMoveController.pBarkerTable = pBarkerTable;
			npcMoveController.pMeshTable = meshNameElement;
			npcMoveController.SetForceAngle(Data.iAngle + 180);
			npcMoveController.fRadius = (float)npcTableElement.m_iRadius * 0.01f;
			npcMoveController.fHeight = (float)npcTableElement.m_iHeight * 0.01f;
			npcMoveController.SetStartAngle();
		}
		Status status = transform.GetComponent(typeof(Status)) as Status;
		if (status != null)
		{
			status.iType = 3;
			status.iTableID = Data.iNPCType;
			status.iTeam = npcTableElement.m_iTeam;
			status.iCurHP = Data.iHP;
			status.iMaxHP = npcTableElement.m_iHP;
			status.iStyle = npcTableElement.m_iNpcStyle;
			status.iLevel = npcTableElement.m_iNpcLevel;
			status.iID = Data.iNPC_ID;
			status.iBarkerType = Data.iBarkerType;
		}
		(transform.GetComponent(typeof(DamageMotion)) as DamageMotion).SetShadow();
		PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
		if (printName != null)
		{
			if (Application.isEditor || bViewMOBId)
			{
				if (npcTableElement.m_iTeam != 1)
				{
					printName.SetName(stringTableElement.m_strName + " : " + status.iID, 4);
				}
				else
				{
					printName.SetName(stringTableElement.m_strName + " : " + status.iID, 3);
				}
			}
			else if (npcTableElement.m_iTeam != 1)
			{
				printName.SetName(stringTableElement.m_strName, 4);
			}
			else
			{
				printName.SetName(stringTableElement.m_strName, 3);
			}
			if (npcTableElement.m_iNpcType >= 100 || npcTableElement.m_iNpcType == 17 || npcTableElement.m_iNpcType == 7 || npcTableElement.m_iNpcType == 9 || npcTableElement.m_iNpcType == 8 || npcTableElement.m_iNpcType == 25)
			{
				printName.bDrawName = false;
			}
			else
			{
				printName.bDrawName = true;
			}
		}
		LoadNpcList.Add(npcMoveController);
		member.Add(Data.iNPC_ID, transform);
	}

	public void SendToElement(cnEvent myevent)
	{
		int iID = (int)myevent[0];
		Transform transform = Search(iID);
		if (transform != null)
		{
			NpcMoveController npcMoveController = transform.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			if ((bool)npcMoveController)
			{
				npcMoveController.ReceiveEvent(myevent);
			}
		}
		else
		{
			myevent.Clear();
		}
	}

	public static void OnOwnGUI()
	{
		ms_npcContainer.DrawAll();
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
			Transform transform = (Transform)dictionaryEntry.Value;
			PrintName printName = transform.GetComponent(typeof(PrintName)) as PrintName;
			printName.DrawAll();
		}
		foreach (object item2 in member)
		{
			DictionaryEntry dictionaryEntry2 = (DictionaryEntry)item2;
			Transform transform2 = (Transform)dictionaryEntry2.Value;
			PrintName printName2 = transform2.GetComponent(typeof(PrintName)) as PrintName;
			printName2.DrawBarker();
		}
	}
}
