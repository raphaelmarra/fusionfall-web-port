using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletContainer : MonoBehaviour
{
	public enum FuncType
	{
		GetTableData,
		SetBulletDamage,
		Add,
		AddFloatingPt,
		LoadBulletParticle,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private static BulletContainer ms_bulletContainer;

	public GUISkin pFontSkin;

	public BulletTableScript table;

	public Transform pBulletPrefab;

	private List<FloatingPoint> FPointList = new List<FloatingPoint>();

	public static string OwnName = "BulletManager";

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[5];

	private ArrayList BulletList = new ArrayList();

	private void LoadAssets()
	{
		if (table == null)
		{
			table = (BulletTableScript)AssetLoader.Load("bullettable.asset", typeof(BulletTableScript));
		}
	}

	private void Awake()
	{
		ms_bulletContainer = this;
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveBulletTableData;
		arrayCallFunc[1] = ReceiveBulletDamage;
		arrayCallFunc[2] = ReceiveAdd;
		arrayCallFunc[3] = ReceiveFloatingPoint;
		arrayCallFunc[4] = LoadParticle;
	}

	private void LoadParticle(cnEvent myevent)
	{
		int num = (int)myevent[0];
		BulletElement bulletElement = table.m_pBulletData[num];
		EffectController.PreloadEffect(bulletElement.m_iFireScript);
		EffectController.PreloadEffect(bulletElement.m_iParticleScript);
		EffectController.PreloadEffect(bulletElement.m_iSuccScript);
	}

	private void Update()
	{
	}

	public static BulletElement GetTableData(int index)
	{
		return ms_bulletContainer.table.m_pBulletData[index];
	}

	public static void SetDamage(BulletGenData data)
	{
		ms_bulletContainer.SetBulletDamage(data);
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	private void ReceiveBulletTableData(cnEvent myevent)
	{
		int num = (int)myevent[0];
		myevent[0] = table.m_pBulletData[num];
	}

	public void ReceiveBulletDamage(cnEvent myevent)
	{
		BulletGenData bulletDamage = (BulletGenData)myevent[0];
		SetBulletDamage(bulletDamage);
	}

	public void ReceiveAdd(cnEvent myevent)
	{
		BulletGenData data = (BulletGenData)myevent[0];
		AddBullet(data);
	}

	private void ReceiveFloatingPoint(cnEvent myevent)
	{
		if (cnOption.displayOption.bFloatNumber)
		{
			Transform tOwner = (Transform)myevent[0];
			int iType = (int)myevent[1];
			int iValue = (int)myevent[2];
			FloatingPoint floatingPoint = ScriptableObject.CreateInstance<FloatingPoint>();
			if (floatingPoint.Create(tOwner, iType, iValue))
			{
				FPointList.Add(floatingPoint);
			}
		}
	}

	public void SetBulletDamage(BulletGenData Data)
	{
		if ((bool)Data.pDstObject)
		{
			NpcMoveController npcMoveController = Data.pDstObject.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
			Status status = Data.pDstObject.GetComponent(typeof(Status)) as Status;
			if ((bool)npcMoveController && (bool)status)
			{
				if (status.iCurHP <= 0)
				{
					CnGuiChat.AddEventString(7, TextManager.GetStr("You have defeated %s.", npcMoveController.pStringTable.m_strName));
				}
				else
				{
					CnGuiChat.AddEventString(7, TextManager.GetStr("You wound the %s for %s points of damage.", npcMoveController.pStringTable.m_strName, Data.m_iDamageValue.ToString()));
				}
			}
		}
		for (int i = 0; i < BulletList.Count; i++)
		{
			if (BulletList[i] == null)
			{
				BulletList.RemoveAt(i);
				i--;
				continue;
			}
			BulletMoveScript bulletMoveScript = ((GameObject)BulletList[i]).GetComponent(typeof(BulletMoveScript)) as BulletMoveScript;
			if (bulletMoveScript != null && bulletMoveScript.enabled && bulletMoveScript.pSrcObject == Data.pSrcObject && bulletMoveScript.pTargetObject == Data.pDstObject)
			{
				BulletDamageData bulletDamageData = ((GameObject)BulletList[i]).GetComponent(typeof(BulletDamageData)) as BulletDamageData;
				bulletDamageData.enabled = true;
				bulletDamageData.m_iDamageType = Data.m_iDamageType;
				bulletDamageData.m_iDamageValue = Data.m_iDamageValue;
				bulletMoveScript.m_iDamageType = Data.m_iDamageType;
				bulletMoveScript.m_iDamageValue = Data.m_iDamageValue;
				bulletMoveScript.m_iPriority = Data.m_iPriority;
				return;
			}
		}
		if (cnOption.displayOption.bFloatNumber)
		{
			FloatingPoint floatingPoint = ScriptableObject.CreateInstance<FloatingPoint>();
			floatingPoint.Create(Data.pDstObject, Data.m_iDamageType, Data.m_iDamageValue);
			FPointList.Add(floatingPoint);
		}
		if (!(Data.pDstObject != null))
		{
			return;
		}
		Status status2 = Data.pDstObject.GetComponent(typeof(Status)) as Status;
		if (status2.iType == 3 && status2.iCurHP <= 0)
		{
			DeadMotion deadMotion = Data.pDstObject.GetComponent(typeof(DeadMotion)) as DeadMotion;
			if ((bool)deadMotion)
			{
				deadMotion.Dead(Data.pSrcObject);
			}
		}
	}

	public Transform AddBullet(int iBulletType, Transform pSrcObject, Transform pDstObject, Vector3 kTargetPos, int iDamageEvent, int iSrcStyle, int iTargetStyle, bool bDamageNumber, int iDamageType, int iDamageValue, bool bOni, int priority)
	{
		BulletGenData bulletGenData = new BulletGenData();
		bulletGenData.iBulletType = iBulletType;
		bulletGenData.pSrcObject = pSrcObject;
		bulletGenData.pDstObject = pDstObject;
		bulletGenData.kTargetPos = kTargetPos;
		bulletGenData.m_iDamageEvent = iDamageEvent;
		bulletGenData.m_iSrcStyle = iSrcStyle;
		bulletGenData.m_iTargetStyle = iTargetStyle;
		bulletGenData.m_bDamageNumber = bDamageNumber;
		bulletGenData.m_iDamageType = iDamageType;
		bulletGenData.m_iDamageValue = iDamageValue;
		bulletGenData.m_bOniFlag = bOni;
		bulletGenData.m_iPriority = priority;
		return AddBullet(bulletGenData);
	}

	public static void Add(BulletGenData Data)
	{
		ms_bulletContainer.AddBullet(Data);
	}

	public static void Remove(GameObject go)
	{
		ms_bulletContainer.BulletList.Remove(go);
	}

	public Transform AddBullet(BulletGenData Data)
	{
		BulletElement bulletElement = table.m_pBulletData[Data.iBulletType];
		Transform transform = AvatarUtil.FindObjectByName(Data.pSrcObject, bulletElement.m_strFireLink);
		Vector3 vector = default;
		if (transform == null)
		{
			if (!Data.pSrcObject)
			{
				return null;
			}
			vector = Data.pSrcObject.position;
			CharacterController characterController = Data.pSrcObject.GetComponent(typeof(CharacterController)) as CharacterController;
			if (characterController != null)
			{
				vector += characterController.center;
			}
			else
			{
				NpcMoveController npcMoveController = Data.pSrcObject.GetComponent(typeof(NpcMoveController)) as NpcMoveController;
				if ((bool)npcMoveController)
				{
					vector.y += npcMoveController.fHeight * 0.5f;
				}
			}
		}
		else
		{
			vector = transform.position;
		}
		Transform transform2 = (Transform)Object.Instantiate((Object)pBulletPrefab, vector, Quaternion.identity);
		BulletMoveScript bulletMoveScript = transform2.GetComponent(typeof(BulletMoveScript)) as BulletMoveScript;
		bulletMoveScript.m_iPriority = Data.m_iPriority;
		OniMoveScript oniMoveScript = transform2.GetComponent(typeof(OniMoveScript)) as OniMoveScript;
		if (Data.m_bOniFlag)
		{
			if (bulletMoveScript != null)
			{
				bulletMoveScript.enabled = false;
			}
			if (oniMoveScript != null)
			{
				if (Data.m_iSrcStyle >= 0)
				{
					oniMoveScript.bReverse = true;
					oniMoveScript.fSpeed = 4f;
				}
				oniMoveScript.enabled = true;
				oniMoveScript.pTargetObject = Data.pDstObject;
				oniMoveScript.vTargetPos = Data.kTargetPos;
				oniMoveScript.pTable = bulletElement;
				oniMoveScript.InitVelocity();
			}
		}
		else
		{
			if (bulletMoveScript != null)
			{
				bulletMoveScript.enabled = true;
				bulletMoveScript.m_iSrcStyle = Data.m_iSrcStyle;
				bulletMoveScript.m_iTargetStyle = Data.m_iTargetStyle;
				bulletMoveScript.pSrcObject = Data.pSrcObject;
				bulletMoveScript.pTable = bulletElement;
				if (Data.pDstObject != null)
				{
					bulletMoveScript.pTargetObject = Data.pDstObject;
				}
				bulletMoveScript.vTargetPos = Data.kTargetPos;
				bulletMoveScript.m_iDamageType = Data.m_iDamageType;
				bulletMoveScript.m_iDamageValue = Data.m_iDamageValue;
			}
			if (oniMoveScript != null)
			{
				oniMoveScript.enabled = false;
			}
			if (Data.m_bDamageNumber)
			{
				BulletDamageData bulletDamageData = transform2.GetComponent(typeof(BulletDamageData)) as BulletDamageData;
				bulletDamageData.enabled = true;
				bulletDamageData.m_iDamageType = Data.m_iDamageType;
				bulletDamageData.m_iDamageValue = Data.m_iDamageValue;
			}
			if (Data.m_iDamageEvent != 0 && Data.pSrcObject != null && Data.pDstObject != null)
			{
				BulletRPSData bulletRPSData = transform2.GetComponent(typeof(BulletRPSData)) as BulletRPSData;
				bulletRPSData.enabled = true;
				bulletRPSData.m_iDamageEvent = Data.m_iDamageEvent;
				Status status = Data.pSrcObject.GetComponent(typeof(Status)) as Status;
				bulletRPSData.m_iSrcStyle = status.iStyle;
				Status status2 = Data.pDstObject.GetComponent(typeof(Status)) as Status;
				bulletRPSData.m_iTargetStyle = status2.iStyle;
			}
			if (Data.pDstObject != null)
			{
				BulletList.Add(transform2.gameObject);
			}
		}
		return transform2;
	}

	private void LateUpdate()
	{
		for (int i = 0; i < FPointList.Count; i++)
		{
			if (!FPointList[i].Update())
			{
				FPointList.RemoveAt(i);
				i--;
			}
		}
	}

	private void OnGUI()
	{
		GUI.enabled = true;
		GUI.depth = 12;
		GUI.color = Color.white;
		if (Event.current.type == EventType.Repaint)
		{
			GUI.skin = pFontSkin;
			for (int i = 0; i < FPointList.Count; i++)
			{
				FPointList[i].Draw();
			}
		}
		GUI.enabled = true;
		GUI.color = Color.white;
		NpcContainer.OnOwnGUI();
		GUI.enabled = true;
		GUI.color = Color.white;
		UserContainer.OnOwnGUI();
	}
}
