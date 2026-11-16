using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnShinyContainer : MonoBehaviour
{
	public enum FuncType
	{
		Add,
		Delete,
		Search,
		RemoveAll,
		GetNearList,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated121 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated577
		{
			internal GameObject _003C458_003AGO_003E;
		}

		internal int _003C122_003AiNum_003E;

		internal AssetBundleRequest _003C122_003Arequest_003E;

		internal Vector3 _003C122_003Apos_003E;

		internal Quaternion _003C122_003AqR_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated577 _003C122_003Ascope458_003E;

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

		public _003C_003Ec__CompilerGenerated121(int _0024PC)
		{
			this._0024PC = _0024PC;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C122_003Arequest_003E = EffectController.PreloadEffect(_003C122_003AiNum_003E);
					if (_003C122_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C122_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 422;
					_003C122_003Ascope458_003E = new _003C_003Ec__CompilerGenerated577();
					_003C122_003Ascope458_003E._003C458_003AGO_003E = EffectController.InstantiateEffect(_003C122_003AiNum_003E, _003C122_003Apos_003E, _003C122_003AqR_003E);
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

	public static string OwnName = "ShinyManager";

	public float fShinyRadius = 0.5f;

	public Transform pShinyPrefab;

	private Hashtable member = new Hashtable();

	private static cnShinyContainer ms_shinyContainer;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[5];

	public Hashtable GetMember()
	{
		return member;
	}

	private void Awake()
	{
		ms_shinyContainer = this;
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveAdd;
		arrayCallFunc[1] = ReceiveDelete;
		arrayCallFunc[2] = ReceiveSearch;
		arrayCallFunc[3] = RemoveAll;
		arrayCallFunc[4] = ReceiveNearListAnyTeam;
	}

	private void Start()
	{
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
		sShinyAppearanceData data = (sShinyAppearanceData)myevent[0];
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

	public static void AddShiny(sShinyAppearanceData data)
	{
		ms_shinyContainer.Add(data);
	}

	public static void DeleteShiny(int ID)
	{
		ms_shinyContainer.Delete(ID);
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

	public void RemoveAll(cnEvent myevent)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		member.Clear();
	}

	public Transform Search(int iID)
	{
		if (member.ContainsKey(iID))
		{
			return (Transform)member[iID];
		}
		return null;
	}

	public void GetNearListAnyTeam(SearchList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Vector3 vector = transform.position - kPt;
			float num = fShinyRadius + fNear;
			if (vector.sqrMagnitude < num * num)
			{
				nearlist.Add(transform);
			}
		}
	}

	public void ShinyEffect(int iNum, Vector3 pos, Quaternion qR)
	{
		StartCoroutine(LoadEffect(iNum, pos, qR));
	}

	public IEnumerator LoadEffect(int iNum, Vector3 pos, Quaternion qR)
	{
		_ = 421;
		_003C_003Ec__CompilerGenerated121 obj = new _003C_003Ec__CompilerGenerated121(0);
		obj._003C122_003AqR_003E = qR;
		obj._003C122_003AiNum_003E = iNum;
		obj._003C122_003Apos_003E = pos;
		return obj;
	}

	public void GetNearListAnyTeam(ref ArrayList nearlist, Vector3 kPt, float fNear)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Vector3 vector = transform.position - kPt;
			float num = fShinyRadius + fNear;
			if (vector.sqrMagnitude < num * num)
			{
				nearlist.Add(transform);
			}
		}
	}

	public void Add(sShinyAppearanceData data)
	{
		Delete(data.iShiny_ID);
		ShinyElement shinyElement = (ShinyElement)TableContainer.GetTableData(11, 0, data.iShinyType);
		MeshNameElement meshNameElement = (MeshNameElement)TableContainer.GetTableData(11, 2, shinyElement.m_iMesh);
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref data.iX, ref data.iY, ref data.iZ, ref kVec);
		Transform transform = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)pShinyPrefab, kVec, Quaternion.identity);
		cnShinyController cnShinyController2 = transform.GetComponent(typeof(cnShinyController)) as cnShinyController;
		if ((bool)cnShinyController2)
		{
			cnShinyController2.iD = data.iShiny_ID;
			cnShinyController2.pTableData = shinyElement;
			cnShinyController2.pMeshName = meshNameElement;
			cnShinyController2.StartCoroutine(cnShinyController2.SetupShiny(meshNameElement));
		}
		member.Add(data.iShiny_ID, transform);
	}
}
