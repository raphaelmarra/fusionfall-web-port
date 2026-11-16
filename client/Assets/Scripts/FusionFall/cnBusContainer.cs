using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnBusContainer : MonoBehaviour
{
	public enum FuncType
	{
		Add,
		Delete,
		Search,
		RemoveAll,
		RemoveAdd,
		SendToElement,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public static string OwnName = "BusManager";

	public Transform pBusPrefab;

	private Hashtable member = new Hashtable();

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[6];

	private static cnBusContainer ms_container;

	public Transform BusModel;

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveAdd;
		arrayCallFunc[1] = ReceiveDelete;
		arrayCallFunc[2] = ReceiveSearch;
		arrayCallFunc[3] = RemoveAll;
		arrayCallFunc[4] = ReceiveRemoveAdd;
		arrayCallFunc[5] = SendToElement;
		ms_container = this;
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
		sTransportationAppearanceData data = (sTransportationAppearanceData)myevent[0];
		Add(data);
	}

	private void ReceiveRemoveAdd(cnEvent myevent)
	{
		sTransportationAppearanceData data = (sTransportationAppearanceData)myevent[0];
		RemoveAdd(data);
	}

	public void ReceiveSearch(cnEvent myevent)
	{
		int iID = (int)myevent[0];
		myevent[0] = Search(iID);
	}

	public static void AddBus(sTransportationAppearanceData Data)
	{
		ms_container.Add(Data);
	}

	public static void RemoveAddBus(sTransportationAppearanceData Data)
	{
		ms_container.RemoveAdd(Data);
	}

	public static void DeleteBus(int id)
	{
		ms_container.Delete(id);
	}

	public static void DelayDeleteBus(int id)
	{
		ms_container.DelayDelete(id);
	}

	public static cnBusMoveController SearchBus(int id)
	{
		return ms_container.SearchContainer(id);
	}

	public void DelayDelete(int ID)
	{
		if (!member.ContainsKey(ID))
		{
			return;
		}
		bool flag = true;
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if ((bool)gameObject)
		{
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = gameObject.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			if (cnAvatarThirdPersonMove2 != null && cnAvatarThirdPersonMove2.enCol != null && cnAvatarThirdPersonMove2.enCol.currentBus != null && cnAvatarThirdPersonMove2.enCol.currentBus.iD == ID)
			{
				Vector3 kVec = cnAvatarThirdPersonMove2.transform.position - cnAvatarThirdPersonMove2.enCol.currentBus.transform.position;
				sP_CL2FE_REQ_PC_TRANSPORT_WARP sP_CL2FE_REQ_PC_TRANSPORT_WARP2 = new sP_CL2FE_REQ_PC_TRANSPORT_WARP
				{
					iTransport_ID = ID
				};
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_TRANSPORT_WARP2.iLcX, ref sP_CL2FE_REQ_PC_TRANSPORT_WARP2.iLcY, ref sP_CL2FE_REQ_PC_TRANSPORT_WARP2.iLcZ, ref kVec);
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRANSPORT_WARP)), 318767239, sP_CL2FE_REQ_PC_TRANSPORT_WARP2);
				cnAvatarThirdPersonMove2.bEnableSendPacket = false;
				flag = false;
			}
		}
		if (flag)
		{
			cnBusMoveController cnBusMoveController2 = (cnBusMoveController)member[ID];
			AppearEffect appearEffect = cnBusMoveController2.GetComponent(typeof(AppearEffect)) as AppearEffect;
			if ((bool)appearEffect)
			{
				appearEffect.Delete();
			}
		}
	}

	public void Delete(int ID)
	{
		if (!member.ContainsKey(ID))
		{
			return;
		}
		bool flag = true;
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if ((bool)gameObject)
		{
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = gameObject.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			if (cnAvatarThirdPersonMove2 != null && cnAvatarThirdPersonMove2.enCol != null && cnAvatarThirdPersonMove2.enCol.currentBus != null && cnAvatarThirdPersonMove2.enCol.currentBus.iD == ID)
			{
				Vector3 kVec = cnAvatarThirdPersonMove2.transform.position - cnAvatarThirdPersonMove2.enCol.currentBus.transform.position;
				sP_CL2FE_REQ_PC_TRANSPORT_WARP sP_CL2FE_REQ_PC_TRANSPORT_WARP2 = new sP_CL2FE_REQ_PC_TRANSPORT_WARP
				{
					iTransport_ID = ID
				};
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_TRANSPORT_WARP2.iLcX, ref sP_CL2FE_REQ_PC_TRANSPORT_WARP2.iLcY, ref sP_CL2FE_REQ_PC_TRANSPORT_WARP2.iLcZ, ref kVec);
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_TRANSPORT_WARP)), 318767239, sP_CL2FE_REQ_PC_TRANSPORT_WARP2);
				cnAvatarThirdPersonMove2.bEnableSendPacket = false;
				flag = false;
			}
		}
		if (flag)
		{
			cnBusMoveController cnBusMoveController2 = (cnBusMoveController)member[ID];
			member.Remove(ID);
			Object.Destroy(cnBusMoveController2.gameObject);
		}
	}

	public void RemoveAll(cnEvent myevent)
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			cnBusMoveController cnBusMoveController2 = (cnBusMoveController)dictionaryEntry.Value;
			Object.Destroy(cnBusMoveController2.gameObject);
		}
		member.Clear();
	}

	public Transform Search(int iID)
	{
		if (member.ContainsKey(iID))
		{
			cnBusMoveController cnBusMoveController2 = (cnBusMoveController)member[iID];
			return cnBusMoveController2.transform;
		}
		return null;
	}

	public cnBusMoveController SearchContainer(int iID)
	{
		if (member.ContainsKey(iID))
		{
			return (cnBusMoveController)member[iID];
		}
		return null;
	}

	private void RemoveAdd(sTransportationAppearanceData data)
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		cnBusMoveController cnBusMoveController2 = null;
		if (!(gameObject != null))
		{
			return;
		}
		cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = gameObject.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			cnBusMoveController cnBusMoveController3 = (cnBusMoveController)dictionaryEntry.Value;
			if (cnAvatarThirdPersonMove2 != null && cnAvatarThirdPersonMove2.enCol != null && cnAvatarThirdPersonMove2.enCol.currentBus != null && cnBusMoveController3.iD == data.iT_ID)
			{
				Vector3 kVec = default;
				CoordUtil.ServerToClient(ref data.iX, ref data.iY, ref data.iZ, ref kVec);
				cnBusMoveController2 = cnAvatarThirdPersonMove2.enCol.currentBus;
				cnBusMoveController2.kTargetPosition = kVec;
				cnBusMoveController2.Goto(kVec, 12f);
			}
			else
			{
				Object.Destroy(cnBusMoveController3.gameObject);
			}
		}
		member.Clear();
		if ((bool)cnBusMoveController2)
		{
			member.Add(data.iT_ID, cnBusMoveController2);
		}
	}

	public void Add(sTransportationAppearanceData data)
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = gameObject.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
			if (cnAvatarThirdPersonMove2 != null && cnAvatarThirdPersonMove2.enCol != null && cnAvatarThirdPersonMove2.enCol.currentBus != null && cnAvatarThirdPersonMove2.enCol.currentBus.iD == data.iT_ID)
			{
				Vector3 kVec = default;
				CoordUtil.ServerToClient(ref data.iX, ref data.iY, ref data.iZ, ref kVec);
				cnBusMoveController currentBus = cnAvatarThirdPersonMove2.enCol.currentBus;
				currentBus.kTargetPosition = kVec;
				currentBus.Goto(kVec, 12f);
				return;
			}
		}
		Delete(data.iT_ID);
		TransportationElement transportationElement = (TransportationElement)TableContainer.GetTableData(14, 0, data.iT_Type);
		MeshNameElement meshNameElement = (MeshNameElement)TableContainer.GetTableData(14, 1, transportationElement.m_iMesh);
		Vector3 kVec2 = default;
		CoordUtil.ServerToClient(ref data.iX, ref data.iY, ref data.iZ, ref kVec2);
		Transform transform = (Transform)Object.Instantiate((Object)pBusPrefab, kVec2, Quaternion.identity);
		cnBusMoveController cnBusMoveController2 = transform.GetComponent(typeof(cnBusMoveController)) as cnBusMoveController;
		if ((bool)cnBusMoveController2)
		{
			cnBusMoveController2.iD = data.iT_ID;
			cnBusMoveController2.pTableData = transportationElement;
			cnBusMoveController2.pMeshName = meshNameElement;
			cnBusMoveController2.kTargetPosition = kVec2;
			cnBusMoveController2.Goto(kVec2, 12f);
			cnBusMoveController2.StartCoroutine(cnBusMoveController2.SetupBus(this, meshNameElement));
		}
		member.Add(data.iT_ID, cnBusMoveController2);
	}

	public static void ForceAllUpdate()
	{
		ms_container.ForceUpdate();
	}

	private void ForceUpdate()
	{
		foreach (object item in member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			cnBusMoveController cnBusMoveController2 = (cnBusMoveController)dictionaryEntry.Value;
			cnBusMoveController2.ForceUpdate();
		}
	}

	public void SendToElement(cnEvent myevent)
	{
		int iID = (int)myevent[0];
		cnBusMoveController cnBusMoveController2 = SearchContainer(iID);
		if (cnBusMoveController2 != null)
		{
			cnBusMoveController2.ReceiveEvent(myevent);
		}
	}
}
