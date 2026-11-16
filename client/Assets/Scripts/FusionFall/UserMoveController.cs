using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UserMoveController : MonoBehaviour
{
	public enum FuncType
	{
		Move,
		MovePlatform,
		MoveTransport,
		MoveSlope,
		Stop,
		Jump,
		JumpPad,
		NanoActive,
		Attack,
		AttackResult,
		RocketFire,
		GrenadeFire,
		WarHeadHit,
		EquipChange,
		Emote,
		MoveZipline,
		BroomStickMove,
		MoveLauncher,
		Regen,
		PcEvent,
		MoveRope,
		MoveBelt,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated149 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated731
		{
			internal GameObject _003C612_003AGO_003E;
		}

		internal int _003C150_003AiNum_003E;

		internal AssetBundleRequest _003C150_003Arequest_003E;

		internal Vector3 _003C150_003Apos_003E;

		internal Quaternion _003C150_003AqR_003E;

		internal float _003C150_003Ascale_003E;

		internal Transform _003C150_003ApRoot_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated731 _003C150_003Ascope612_003E;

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

		public _003C_003Ec__CompilerGenerated149(int _0024PC)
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
					_003C150_003Arequest_003E = EffectController.PreloadEffect(_003C150_003AiNum_003E);
					if (_003C150_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C150_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 604;
					_003C150_003Ascope612_003E = new _003C_003Ec__CompilerGenerated731();
					_003C150_003Ascope612_003E._003C612_003AGO_003E = EffectController.InstantiateEffectPriority(_003C150_003AiNum_003E, _003C150_003Apos_003E, _003C150_003AqR_003E, 2);
					if ((bool)_003C150_003Ascope612_003E._003C612_003AGO_003E)
					{
						(_003C150_003Ascope612_003E._003C612_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C150_003Ascale_003E);
						if ((bool)_003C150_003ApRoot_003E)
						{
							_003C150_003Ascope612_003E._003C612_003AGO_003E.transform.parent = _003C150_003ApRoot_003E;
						}
					}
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

	private PrintName pPrintName;

	private float fVelocityZ;

	private float fGravity = 10f;

	private Vector3 kMoveDir;

	private float fMoveSpeed = 6f;

	private byte MoveDirNum;

	private float fOldZipHeight;

	public NanoContainer nanocontainer;

	private Vector3 vBroomTo;

	private float fBroomSpeed;

	private Vector3 vBroomDir;

	private bool bWater;

	public ActorShadowCaster shadow;

	private cnAvatarStatus.MoveType moveType;

	private CharacterController controller;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[22];

	private cnAvatarAnimation ani;

	private cnAvatarStatus avatarstatus;

	private Vector3 zipFrom;

	private Vector3 zipvectorTo;

	private float fMoveLength;

	private float fZipSpeed;

	private float fSlopSpeed;

	private bool bLagMove;

	private float fMoveTime;

	public float MoveTimeDelta = 0.7f;

	public float slideSpeedModifier = 2f;

	private float slideAngleLimit = 0.55f;

	private Vector3 slopeMoveVector = Vector3.zero;

	private float fDashTime;

	private Transform hand;

	private Transform Toe;

	private int iRopeDir;

	private Vector3 RopeVector;

	private float RopeSpeed;

	public float slopeInputFactor = 0.3f;

	public float slopeSurfaceTiltFactor = 0.135f;

	public float driftCoefficient = 0.065f;

	private EnvironmentCollision enCol = new EnvironmentCollision();

	private cnAvatarStatus.MoveType MoveType
	{
		get
		{
			return moveType;
		}
		set
		{
			moveType = value;
		}
	}

	private void Awake()
	{
		arrayCallFunc[0] = ReceiveMove;
		arrayCallFunc[3] = ReceiveMoveSlope;
		arrayCallFunc[5] = ReceiveJump;
		arrayCallFunc[4] = ReceiveStop;
		arrayCallFunc[7] = ReceiveNanoActive;
		arrayCallFunc[8] = ReceiveAttack;
		arrayCallFunc[9] = ReceiveAttackResult;
		arrayCallFunc[10] = ReceiveRocketFire;
		arrayCallFunc[11] = ReceiveGrenadeFire;
		arrayCallFunc[12] = ReceiveWarHeadHit;
		arrayCallFunc[13] = ReceiveEquipChage;
		arrayCallFunc[1] = ReceiveMovePlatform;
		arrayCallFunc[2] = ReceiveMoveTransportation;
		arrayCallFunc[6] = ReceiveJumpPad;
		arrayCallFunc[15] = ReceiveMoveZipline;
		arrayCallFunc[16] = ReceiveBroomStick;
		arrayCallFunc[17] = ReceiveMoveLauncher;
		arrayCallFunc[18] = ReceiveRegen;
		arrayCallFunc[14] = ReceiveEmote;
		arrayCallFunc[19] = ReceivePcEvent;
		arrayCallFunc[21] = ReceiveMoveBelt;
		arrayCallFunc[20] = ReceiveMoveRope;
		controller = GetComponent(typeof(CharacterController)) as CharacterController;
		slideAngleLimit = 1f - controller.slopeLimit / 90f;
		ani = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		pPrintName = GetComponent(typeof(PrintName)) as PrintName;
		avatarstatus = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
	}

	public void SetModel(Transform tr)
	{
		tr.localRotation = Quaternion.Euler(0f, 180f, 0f);
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void Start()
	{
		if ((bool)((Component)this).GetComponent<Rigidbody>())
		{
			((Component)this).GetComponent<Rigidbody>().freezeRotation = true;
		}
	}

	private void ReceiveRegen(cnEvent myevent)
	{
		sP_FE2CL_PC_REGEN sP_FE2CL_PC_REGEN2 = (sP_FE2CL_PC_REGEN)myevent[0];
		Status status = GetComponent(typeof(Status)) as Status;
		status.iCurHP = sP_FE2CL_PC_REGEN2.PCRegenDataForOtherPC.iHP;
		status.iSkillconditionBitFlag = sP_FE2CL_PC_REGEN2.PCRegenDataForOtherPC.iConditionBitFlag;
		status.iSpecialState = sP_FE2CL_PC_REGEN2.PCRegenDataForOtherPC.iSpecialState;
		status.UpdateSkillBuff();
		Vector3 kVec = Vector3.zero;
		CoordUtil.ServerToClient(ref sP_FE2CL_PC_REGEN2.PCRegenDataForOtherPC.iX, ref sP_FE2CL_PC_REGEN2.PCRegenDataForOtherPC.iY, ref sP_FE2CL_PC_REGEN2.PCRegenDataForOtherPC.iZ, ref kVec);
		transform.position = kVec;
		GotoDir(Vector3.zero, 0f);
		ani.AvatarJump();
	}

	private void ReceiveEquipChage(cnEvent myevent)
	{
		sP_FE2CL_PC_EQUIP_CHANGE sP_FE2CL_PC_EQUIP_CHANGE2 = (sP_FE2CL_PC_EQUIP_CHANGE)myevent[1];
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		Logger.Log("ReceiveEquipChage " + sP_FE2CL_PC_EQUIP_CHANGE2.iEquipSlotNum);
		Logger.Log("ReceiveEquipChage ID " + sP_FE2CL_PC_EQUIP_CHANGE2.EquipSlotItem.iID + " " + cnAvatarStatus2.iEquipSlot[sP_FE2CL_PC_EQUIP_CHANGE2.iEquipSlotNum]);
		if (cnAvatarStatus2.iEquipSlot[sP_FE2CL_PC_EQUIP_CHANGE2.iEquipSlotNum] != sP_FE2CL_PC_EQUIP_CHANGE2.EquipSlotItem.iID)
		{
			if (sP_FE2CL_PC_EQUIP_CHANGE2.iEquipSlotNum == 7)
			{
				sP_FE2CL_PC_EQUIP_CHANGE2.iEquipSlotNum = 0;
				sP_FE2CL_PC_EQUIP_CHANGE2.EquipSlotItem.iID = 0;
			}
			cnAvatarStatus2.EquipItem(sP_FE2CL_PC_EQUIP_CHANGE2.iEquipSlotNum, sP_FE2CL_PC_EQUIP_CHANGE2.EquipSlotItem);
			if (sP_FE2CL_PC_EQUIP_CHANGE2.iEquipSlotNum == 0L)
			{
				ani.ChangeWpn(0);
			}
		}
	}

	private void ReceiveEmote(cnEvent myevent)
	{
		sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT2 = (sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT)myevent[1];
		int iEmoteCode = sP_FE2CL_REP_PC_AVATAR_EMOTES_CHAT2.iEmoteCode;
		ani.AvatarEmote(iEmoteCode);
	}

	private void ReceiveAttack(cnEvent myevent)
	{
		sAttackResult result = (sAttackResult)myevent[3];
		int type = (int)myevent[2];
		myevent[0] = transform;
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		myevent[1] = Attack(result, type);
		ani.AvatarAttack(bUpdate: true);
	}

	public int Attack(sAttackResult result, int type)
	{
		Transform transform = ((type != 2) ? NpcContainer.SearchNpc(result.iID) : UserContainer.SearchPlayer(result.iID));
		if ((bool)transform)
		{
			Vector3 position = transform.position;
			position.y = base.transform.position.y;
			base.transform.LookAt(position);
			base.transform.Rotate(0f, 180f, 0f);
		}
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		ani.AvatarAttack(bUpdate: true);
		return cnAvatarStatus2.iBulletNum;
	}

	private void ReceiveAttackResult(cnEvent myevent)
	{
		sAttackResult sAttackResult2 = (sAttackResult)myevent[1];
		Status status = GetComponent(typeof(Status)) as Status;
		status.iCurHP = sAttackResult2.iHP;
		if (status.iCurHP <= 0)
		{
			ani.AvatarDead();
		}
		myevent[0] = transform;
	}

	public void AttackResult(sAttackResult result)
	{
		Status status = GetComponent(typeof(Status)) as Status;
		status.iCurHP = result.iHP;
		if (status.iCurHP <= 0)
		{
			ani.AvatarDead();
		}
	}

	private void ReceiveRocketFire(cnEvent myevent)
	{
		sP_FE2CL_PC_ROCKET_STYLE_FIRE sP_FE2CL_PC_ROCKET_STYLE_FIRE2 = (sP_FE2CL_PC_ROCKET_STYLE_FIRE)myevent[1];
		if (sP_FE2CL_PC_ROCKET_STYLE_FIRE2.bNanoDeactive != 0)
		{
			cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnAvatarStatus2.iCurActiveNanoSlot = -1;
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = -1
			};
			NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
			nanoContainer.AddNano(info);
		}
		sWarheadInfo sWarheadInfo2 = new sWarheadInfo();
		if (sP_FE2CL_PC_ROCKET_STYLE_FIRE2.Bullet.eAT == 2)
		{
			sWarheadInfo2.iSkillID = sP_FE2CL_PC_ROCKET_STYLE_FIRE2.Bullet.iID;
		}
		else
		{
			sWarheadInfo2.iSkillID = 0;
		}
		sWarheadInfo2.iType = sP_FE2CL_PC_ROCKET_STYLE_FIRE2.Bullet.iID;
		sWarheadInfo2.iID = sP_FE2CL_PC_ROCKET_STYLE_FIRE2.iBulletID;
		sWarheadInfo2.bUpdate = true;
		CoordUtil.ServerToClient(ref sP_FE2CL_PC_ROCKET_STYLE_FIRE2.iX, ref sP_FE2CL_PC_ROCKET_STYLE_FIRE2.iY, ref sP_FE2CL_PC_ROCKET_STYLE_FIRE2.iZ, ref sWarheadInfo2.kStartPos);
		CoordUtil.ServerToClient(ref sP_FE2CL_PC_ROCKET_STYLE_FIRE2.iToX, ref sP_FE2CL_PC_ROCKET_STYLE_FIRE2.iToY, ref sP_FE2CL_PC_ROCKET_STYLE_FIRE2.iToZ, ref sWarheadInfo2.kToPos);
		sWarheadInfo2.bOther = true;
		cnWarHeadContainer cnWarHeadContainer2 = GetComponent(typeof(cnWarHeadContainer)) as cnWarHeadContainer;
		if (sWarheadInfo2.iSkillID == 0)
		{
			Transform transform = AvatarUtil.FindObjectByName(base.transform, "Gtag01");
			if ((bool)transform)
			{
				sWarheadInfo2.kStartPos = transform.position;
				sWarheadInfo2.kToPos.y = sWarheadInfo2.kStartPos.y;
			}
		}
		else
		{
			sWarheadInfo2.kStartPos.y += 0.8f;
		}
		cnWarHeadContainer2.AddWarHead(sWarheadInfo2);
		sWarheadInfo2.kToPos.y = base.transform.position.y;
		Vector3 kToPos = sWarheadInfo2.kToPos;
		base.transform.LookAt(kToPos);
		Quaternion rotation = Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y + 180f, 0f);
		base.transform.rotation = rotation;
		ani.AvatarAttack(bUpdate: true);
	}

	private void ReceiveGrenadeFire(cnEvent myevent)
	{
		sP_FE2CL_PC_GRENADE_STYLE_FIRE sP_FE2CL_PC_GRENADE_STYLE_FIRE2 = (sP_FE2CL_PC_GRENADE_STYLE_FIRE)myevent[1];
		if (sP_FE2CL_PC_GRENADE_STYLE_FIRE2.bNanoDeactive != 0)
		{
			cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			cnAvatarStatus2.iCurActiveNanoSlot = -1;
			sNanoInfo info = new sNanoInfo
			{
				iNanoID = -1
			};
			NanoContainer nanoContainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
			nanoContainer.AddNano(info);
		}
		sWarheadInfo sWarheadInfo2 = new sWarheadInfo();
		if (sP_FE2CL_PC_GRENADE_STYLE_FIRE2.Bullet.eAT == 2)
		{
			sWarheadInfo2.iSkillID = sP_FE2CL_PC_GRENADE_STYLE_FIRE2.Bullet.iID;
		}
		else
		{
			sWarheadInfo2.iSkillID = 0;
		}
		sWarheadInfo2.iType = sP_FE2CL_PC_GRENADE_STYLE_FIRE2.Bullet.iID;
		sWarheadInfo2.iID = sP_FE2CL_PC_GRENADE_STYLE_FIRE2.iBulletID;
		sWarheadInfo2.bUpdate = true;
		sWarheadInfo2.kStartPos = transform.position;
		sWarheadInfo2.kStartPos.y += 0.8f;
		CoordUtil.ServerToClient(ref sP_FE2CL_PC_GRENADE_STYLE_FIRE2.iToX, ref sP_FE2CL_PC_GRENADE_STYLE_FIRE2.iToY, ref sP_FE2CL_PC_GRENADE_STYLE_FIRE2.iToZ, ref sWarheadInfo2.kToPos);
		sWarheadInfo2.bOther = true;
		cnWarHeadContainer cnWarHeadContainer2 = GetComponent(typeof(cnWarHeadContainer)) as cnWarHeadContainer;
		cnWarHeadContainer2.AddWarHead(sWarheadInfo2);
		sWarheadInfo2.kToPos.y = transform.position.y;
		Vector3 kToPos = sWarheadInfo2.kToPos;
		transform.LookAt(sWarheadInfo2.kToPos);
		Quaternion rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y + 180f, 0f);
		transform.rotation = rotation;
		ani.AvatarAttack(bUpdate: true);
	}

	private IEnumerator LoadEffect(int iNum, Vector3 pos, Quaternion qR, float scale, Transform pRoot)
	{
		_ = 603;
		_003C_003Ec__CompilerGenerated149 obj = new _003C_003Ec__CompilerGenerated149(0);
		obj._003C150_003AiNum_003E = iNum;
		obj._003C150_003Ascale_003E = scale;
		obj._003C150_003Apos_003E = pos;
		obj._003C150_003ApRoot_003E = pRoot;
		obj._003C150_003AqR_003E = qR;
		return obj;
	}

	private void ReceiveWarHeadHit(cnEvent myevent)
	{
		int num = (int)myevent[1];
		cnWarHeadContainer cnWarHeadContainer2 = GetComponent(typeof(cnWarHeadContainer)) as cnWarHeadContainer;
		sPCBullet sPCBullet2 = (sPCBullet)myevent[2];
		int index;
		if (sPCBullet2.eAT == 2)
		{
			SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, sPCBullet2.iID);
			index = skillElement.m_iTargetEffect;
		}
		else
		{
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(25, 0, sPCBullet2.iID);
			index = itemElement.m_iEffect1;
		}
		BulletElement tableData = BulletContainer.GetTableData(index);
		if (cnWarHeadContainer2.pWarHead[num] != null)
		{
			Transform transform = cnWarHeadContainer2.pWarHead[num].transform;
			if (tableData != null)
			{
				StartCoroutine(LoadEffect(tableData.m_iSuccScript, transform.position, transform.rotation, tableData.m_fSuccModelScale, base.transform));
			}
			UnityEngine.Object.Destroy(cnWarHeadContainer2.pWarHead[num]);
		}
		if (tableData == null)
		{
			return;
		}
		for (int i = 3; i < myevent.GetCount(); i++)
		{
			Transform transform2 = (Transform)myevent[i];
			if (!(transform2 == null))
			{
				cnEvent cnEvent2 = new cnEvent();
				cnEvent2[0] = 0;
				cnEvent2[1] = 0;
				cnEvent2[2] = base.transform;
				transform2.SendMessage("Damage", cnEvent2, SendMessageOptions.DontRequireReceiver);
				int iSuccScript = tableData.m_iSuccScript;
				Vector3 position = transform2.position;
				Vector3 vector = new Vector3(0f, 1f, 0f);
				StartCoroutine(LoadEffect(iSuccScript, position + vector, transform2.rotation, tableData.m_fSuccModelScale * 0.5f, transform2));
			}
		}
	}

	private void ReceiveMove(cnEvent myevent)
	{
		sP_FE2CL_PC_MOVE move = (sP_FE2CL_PC_MOVE)myevent[1];
		Move(move);
	}

	private void ReceiveMovePlatform(cnEvent myevent)
	{
		sP_FE2CL_PC_MOVEPLATFORM move = (sP_FE2CL_PC_MOVEPLATFORM)myevent[1];
		MovePlatform(move);
	}

	private void ReceiveMoveBelt(cnEvent myevent)
	{
		sP_FE2CL_PC_BELT move = (sP_FE2CL_PC_BELT)myevent[1];
		MoveBelt(move);
	}

	private void ReceiveMoveRope(cnEvent myevent)
	{
		sP_FE2CL_PC_ROPE move = (sP_FE2CL_PC_ROPE)myevent[1];
		MoveRope(move);
	}

	private void ReceiveMoveSlope(cnEvent myevent)
	{
		sP_FE2CL_PC_SLOPE move = (sP_FE2CL_PC_SLOPE)myevent[1];
		MoveSlope(move);
	}

	private void ReceiveMoveTransportation(cnEvent myevent)
	{
		sP_FE2CL_PC_MOVETRANSPORTATION move = (sP_FE2CL_PC_MOVETRANSPORTATION)myevent[1];
		MoveTransportation(move);
	}

	private void ReceiveStop(cnEvent myevent)
	{
		sP_FE2CL_PC_STOP stop = (sP_FE2CL_PC_STOP)myevent[1];
		Stop(stop);
	}

	private void ReceiveJump(cnEvent myevent)
	{
		sP_FE2CL_PC_JUMP jump = (sP_FE2CL_PC_JUMP)myevent[1];
		Jump(jump);
	}

	private void ReceiveJumpPad(cnEvent myevent)
	{
		sP_FE2CL_PC_JUMPPAD jump = (sP_FE2CL_PC_JUMPPAD)myevent[1];
		JumpPad(jump);
	}

	public void Move(sP_FE2CL_PC_MOVE move)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref move.iX, ref move.iY, ref move.iZ, ref kVec);
		transform.position = kVec;
		float fSpeed = CoordUtil.Distance_SToC(move.iSpeed);
		Vector3 zero = Vector3.zero;
		zero.x = move.fVX;
		zero.y = move.fVZ;
		zero.z = move.fVY;
		fVelocityZ = move.fVZ;
		if (zero.magnitude > 0f)
		{
			SetAngle(move.iAngle);
		}
		GotoDir(zero, fSpeed);
		fMoveTime = 0f;
		MoveDirNum = move.cKeyValue;
		ani.AvatarMoveForce(MoveDirNum);
	}

	public void MovePlatform(sP_FE2CL_PC_MOVEPLATFORM move)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref move.iX, ref move.iY, ref move.iZ, ref kVec);
		Vector3 kVec2 = default;
		CoordUtil.ServerToClient(ref move.iLcX, ref move.iLcY, ref move.iLcZ, ref kVec2);
		transform.position = kVec;
		GameObject[] array = GameObject.FindGameObjectsWithTag("EpPlatformTrigger");
		GameObject[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = array2[i];
			EpPlatformTrigger epPlatformTrigger = gameObject.GetComponent(typeof(EpPlatformTrigger)) as EpPlatformTrigger;
			if (epPlatformTrigger != null && epPlatformTrigger.objectId == move.iPlatformID)
			{
				transform.position = kVec2 + epPlatformTrigger.transform.position;
				enCol.currentPlatform = epPlatformTrigger;
				enCol.platformPosition = epPlatformTrigger.transform.position;
				break;
			}
		}
		float fSpeed = CoordUtil.Distance_SToC(move.iSpeed);
		Vector3 zero = Vector3.zero;
		zero.x = move.fVX;
		zero.y = move.fVZ;
		zero.z = move.fVY;
		fVelocityZ = move.fVZ;
		SetAngle(move.iAngle);
		GotoDir(zero, fSpeed);
		fMoveTime = 0f;
		MoveDirNum = move.cKeyValue;
		ani.AvatarMoveForce(MoveDirNum);
	}

	public void MoveBelt(sP_FE2CL_PC_BELT move)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref move.iX, ref move.iY, ref move.iZ, ref kVec);
		Vector3 kVec2 = default;
		CoordUtil.ServerToClient(ref move.iLcX, ref move.iLcY, ref move.iLcZ, ref kVec2);
		transform.position = kVec;
		GameObject[] array = GameObject.FindGameObjectsWithTag("EpBeltTrigger");
		GameObject[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = array2[i];
			EpBeltTrigger epBeltTrigger = gameObject.GetComponent(typeof(EpBeltTrigger)) as EpBeltTrigger;
			if (epBeltTrigger != null && epBeltTrigger.objectId == move.iBeltID)
			{
				transform.position = kVec2 + epBeltTrigger.transform.position;
				enCol.currentBelt = epBeltTrigger;
				break;
			}
		}
		float fSpeed = CoordUtil.Distance_SToC(move.iSpeed);
		Vector3 zero = Vector3.zero;
		zero.x = move.fVX;
		zero.y = move.fVZ;
		zero.z = move.fVY;
		fVelocityZ = move.fVZ;
		SetAngle(move.iAngle);
		GotoDir(zero, fSpeed);
		fMoveTime = 0f;
		MoveDirNum = move.cKeyValue;
		ani.AvatarMoveForce(MoveDirNum);
	}

	public void MoveRope(sP_FE2CL_PC_ROPE move)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref move.iX, ref move.iY, ref move.iZ, ref kVec);
		transform.position = kVec;
		RopeVector.x = move.fVX;
		RopeVector.y = move.fVZ;
		RopeVector.z = move.fVY;
		RopeSpeed = CoordUtil.Distance_SToC(move.iSpeed);
		iRopeDir = move.cKeyValue;
		GameObject[] array = GameObject.FindGameObjectsWithTag("EpRopeTrigger");
		GameObject[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = array2[i];
			EpRopeTrigger epRopeTrigger = gameObject.GetComponent(typeof(EpRopeTrigger)) as EpRopeTrigger;
			if (epRopeTrigger != null && epRopeTrigger.objectId == move.iRopeID)
			{
				enCol.currentRope = epRopeTrigger;
				break;
			}
		}
		SetAngle(move.iAngle);
		fMoveTime = 0f;
		MoveType = cnAvatarStatus.MoveType.EpRope;
		if ((bool)enCol.currentRope)
		{
			ani.AvatarRope(enCol.currentRope.moveType, iRopeDir);
		}
	}

	public void MoveSlope(sP_FE2CL_PC_SLOPE move)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref move.iX, ref move.iY, ref move.iZ, ref kVec);
		enCol.currentSlope = null;
		transform.position = kVec;
		fSlopSpeed = CoordUtil.Distance_SToC(move.iSpeed);
		fMoveTime = 0f;
		MoveDirNum = move.cKeyValue;
		slopeMoveVector.x = move.fVX;
		slopeMoveVector.y = move.fVZ;
		slopeMoveVector.z = move.fVY;
		GameObject[] array = GameObject.FindGameObjectsWithTag("EpSlopeTrigger");
		GameObject[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = array2[i];
			EpSlopeTrigger epSlopeTrigger = gameObject.GetComponent(typeof(EpSlopeTrigger)) as EpSlopeTrigger;
			if (epSlopeTrigger != null && epSlopeTrigger.objectId == move.iSlopeID)
			{
				enCol.currentSlope = epSlopeTrigger;
				break;
			}
		}
		SetAngle(move.iAngle);
		ani.AvatarSlope(2);
	}

	public void MoveTransportation(sP_FE2CL_PC_MOVETRANSPORTATION move)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref move.iX, ref move.iY, ref move.iZ, ref kVec);
		Vector3 kVec2 = default;
		CoordUtil.ServerToClient(ref move.iLcX, ref move.iLcY, ref move.iLcZ, ref kVec2);
		cnBusMoveController cnBusMoveController2 = cnBusContainer.SearchBus(move.iT_ID);
		if ((bool)cnBusMoveController2)
		{
			transform.position = cnBusMoveController2.transform.position + kVec2;
			enCol.currentBus = cnBusMoveController2;
			enCol.busPosition = cnBusMoveController2.transform.position;
		}
		else
		{
			transform.position = kVec;
		}
		float fSpeed = CoordUtil.Distance_SToC(move.iSpeed);
		Vector3 zero = Vector3.zero;
		zero.x = move.fVX;
		zero.y = move.fVZ;
		zero.z = move.fVY;
		SetAngle(move.iAngle);
		GotoDir(zero, fSpeed);
		fMoveTime = 0f;
		MoveDirNum = move.cKeyValue;
		ani.AvatarMoveForce(MoveDirNum);
	}

	public void Stop(sP_FE2CL_PC_STOP stop)
	{
		Vector3 kVec = Vector3.zero;
		CoordUtil.ServerToClient(ref stop.iX, ref stop.iY, ref stop.iZ, ref kVec);
		transform.position = kVec;
		MoveDirNum = 0;
		GotoDir(Vector3.zero, 0f);
		ani.AvatarStandForce();
	}

	public void Jump(sP_FE2CL_PC_JUMP jump)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref jump.iX, ref jump.iY, ref jump.iZ, ref kVec);
		transform.position = kVec;
		float fSpeed = CoordUtil.Distance_SToC(jump.iSpeed);
		Vector3 zero = Vector3.zero;
		zero.x = CoordUtil.Distance_SToC(jump.iVX);
		zero.y = CoordUtil.Distance_SToC(jump.iVZ);
		zero.z = CoordUtil.Distance_SToC(jump.iVY);
		SetAngle(jump.iAngle);
		GotoDir(zero, fSpeed);
		fMoveTime = 0f;
		MoveDirNum = jump.cKeyValue;
		if (MoveDirNum >= 50)
		{
			int num = MoveDirNum / 50;
			MoveDirNum -= (byte)(num * 50);
			DJump(num);
		}
		else
		{
			Jump();
		}
	}

	public void JumpPad(sP_FE2CL_PC_JUMPPAD jump)
	{
		Vector3 kVec = default;
		CoordUtil.ServerToClient(ref jump.iX, ref jump.iY, ref jump.iZ, ref kVec);
		transform.position = kVec;
		Vector3 zero = Vector3.zero;
		zero.x = CoordUtil.Distance_SToC(jump.iVX);
		zero.y = CoordUtil.Distance_SToC(jump.iVZ);
		zero.z = CoordUtil.Distance_SToC(jump.iVY);
		Vector3 vector = zero;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		SetAngle(jump.iAngle);
		GotoDir(zero, magnitude);
		fMoveTime = 0f;
		MoveDirNum = jump.cKeyValue;
		Jump();
		ani.AvatarJumpPad();
	}

	private void Jump()
	{
		MoveType = cnAvatarStatus.MoveType.None;
		enCol.currentSlope = null;
		enCol.currentPlatform = null;
		enCol.currentBus = null;
		ani.AvatarJump();
		avatarstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: false);
	}

	private void DJump(int i)
	{
		MoveType = cnAvatarStatus.MoveType.None;
		enCol.currentSlope = null;
		enCol.currentPlatform = null;
		enCol.currentBus = null;
		if (i == 1)
		{
			ani.Avatar_DJumpL();
		}
		else
		{
			ani.Avatar_DJumpR();
		}
	}

	private void ReceiveMoveZipline(cnEvent myevent)
	{
		sP_FE2CL_PC_ZIPLINE sP_FE2CL_PC_ZIPLINE2 = (sP_FE2CL_PC_ZIPLINE)myevent[1];
		Vector3 kVec = default;
		zipFrom = default;
		CoordUtil.ServerToClient(ref sP_FE2CL_PC_ZIPLINE2.iX, ref sP_FE2CL_PC_ZIPLINE2.iY, ref sP_FE2CL_PC_ZIPLINE2.iZ, ref kVec);
		CoordUtil.ServerToClient(ref sP_FE2CL_PC_ZIPLINE2.iStX, ref sP_FE2CL_PC_ZIPLINE2.iStY, ref sP_FE2CL_PC_ZIPLINE2.iStZ, ref zipFrom);
		CoordUtil.ServerToClientF(ref sP_FE2CL_PC_ZIPLINE2.fVX, ref sP_FE2CL_PC_ZIPLINE2.fVY, ref sP_FE2CL_PC_ZIPLINE2.fVZ, ref zipvectorTo);
		transform.position = kVec;
		fOldZipHeight = 0f;
		if (sP_FE2CL_PC_ZIPLINE2.fMaxDistance == sP_FE2CL_PC_ZIPLINE2.fMovDistance || sP_FE2CL_PC_ZIPLINE2.bDown == 1)
		{
			transform.position = kVec;
			MoveType = cnAvatarStatus.MoveType.None;
			ani.AvatarZipline(0);
			ani.ShowPistol();
			ani.AvatarJump();
			avatarstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: false);
			fOldZipHeight = 0f;
		}
		else
		{
			fMoveLength = sP_FE2CL_PC_ZIPLINE2.fMovDistance;
			fZipSpeed = CoordUtil.Distance_SToC(sP_FE2CL_PC_ZIPLINE2.iSpeed);
			GotoDir(zipvectorTo, fMoveSpeed);
			MoveType = cnAvatarStatus.MoveType.EpZipline;
			ani.AvatarZipline(2);
			avatarstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: false);
		}
	}

	private void ReceiveMoveLauncher(cnEvent myevent)
	{
		sP_FE2CL_PC_LAUNCHER sP_FE2CL_PC_LAUNCHER2 = (sP_FE2CL_PC_LAUNCHER)myevent[1];
		Vector3 kVec = default;
		zipFrom = default;
		CoordUtil.ServerToClient(ref sP_FE2CL_PC_LAUNCHER2.iX, ref sP_FE2CL_PC_LAUNCHER2.iY, ref sP_FE2CL_PC_LAUNCHER2.iZ, ref kVec);
		CoordUtil.ServerToClient(ref sP_FE2CL_PC_LAUNCHER2.iVX, ref sP_FE2CL_PC_LAUNCHER2.iVY, ref sP_FE2CL_PC_LAUNCHER2.iVZ, ref zipvectorTo);
		if (localized.local == eLocal.KOREA && sP_FE2CL_PC_LAUNCHER2.iCliTime % 1000 == 1)
		{
			fVelocityZ = CoordUtil.Distance_SToC(sP_FE2CL_PC_LAUNCHER2.iSpeed);
			transform.position = kVec;
			SetAngle(sP_FE2CL_PC_LAUNCHER2.iAngle);
			MoveType = cnAvatarStatus.MoveType.Dash;
			fDashTime = (float)sP_FE2CL_PC_LAUNCHER2.iCliTime * 1E-06f;
		}
		fVelocityZ = CoordUtil.Distance_SToC(sP_FE2CL_PC_LAUNCHER2.iSpeed);
		transform.position = kVec;
		SetAngle(sP_FE2CL_PC_LAUNCHER2.iAngle);
		if (zipvectorTo.magnitude == 0f)
		{
			MoveType = cnAvatarStatus.MoveType.None;
			ani.ShowPistol();
			ani.AvatarJump();
		}
		else
		{
			ani.HidePistol();
			MoveType = cnAvatarStatus.MoveType.EpLauncher;
			ani.AvatarLauncher(fVelocityZ > 0f);
		}
	}

	private void ReceiveNanoActive(cnEvent myevent)
	{
		sP_FE2CL_NANO_ACTIVE sP_FE2CL_NANO_ACTIVE2 = (sP_FE2CL_NANO_ACTIVE)myevent[1];
		nanocontainer = GetComponent(typeof(NanoContainer)) as NanoContainer;
		sNanoInfo info = default;
		if (sP_FE2CL_NANO_ACTIVE2.Nano.iID == -1)
		{
			info.iNanoID = 0;
		}
		else if (sP_FE2CL_NANO_ACTIVE2.Nano.iID == 0)
		{
			info.iNanoID = -1;
		}
		else
		{
			info.iNanoID = sP_FE2CL_NANO_ACTIVE2.Nano.iID;
		}
		info.iNanoSkillID = sP_FE2CL_NANO_ACTIVE2.Nano.iSkillID;
		info.iNanoStamina = sP_FE2CL_NANO_ACTIVE2.Nano.iStamina;
		nanocontainer.AddNano(info);
		nanocontainer.SetPassiveSkill(sP_FE2CL_NANO_ACTIVE2.eCSTB___Add != 0);
		cnAvatarStatus cnAvatarStatus2 = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnAvatarStatus2.iCurActiveNanoSlot = sP_FE2CL_NANO_ACTIVE2.Nano.iID;
		Status status = GetComponent(typeof(Status)) as Status;
		status.iSkillconditionBitFlag = sP_FE2CL_NANO_ACTIVE2.iConditionBitFlag;
		status.UpdateSkillBuff();
		if ((bool)ani && ani.bEmote)
		{
			ani.EndEmote();
			ani.AvatarStand();
		}
		CnGuiMonster_info cnGuiMonster_info = UnityEngine.Object.FindObjectOfType(typeof(CnGuiMonster_info)) as CnGuiMonster_info;
		if ((bool)cnGuiMonster_info)
		{
			cnGuiMonster_info.RenderNano = false;
		}
	}

	public void SetAngle(float fYaw)
	{
		transform.rotation = Quaternion.Euler(0f, fYaw, 0f);
	}

	public void GotoDir(Vector3 vDir, float fSpeed)
	{
		if (moveType == cnAvatarStatus.MoveType.EpZipline)
		{
			ani.ShowPistol();
			avatarstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
		}
		MoveType = cnAvatarStatus.MoveType.None;
		enCol.currentSlope = null;
		fMoveSpeed = fSpeed;
		kMoveDir = vDir;
		fVelocityZ = kMoveDir.y;
		kMoveDir.y = 0f;
		kMoveDir.Normalize();
	}

	private void ReceiveBroomStick(cnEvent myevent)
	{
		SetBroomStick((bool)myevent[1], (Vector3)myevent[2], (float)myevent[3]);
	}

	public void SetBroomStick(bool bFlag, Vector3 vTo, float speed)
	{
		if (bFlag)
		{
			if (moveType != cnAvatarStatus.MoveType.BroomStick)
			{
				vTo = transform.position;
				vBroomTo = vTo;
				ani.AvatarBroomStick(bFlag: true);
			}
			MoveType = cnAvatarStatus.MoveType.BroomStick;
		}
		else
		{
			transform.position = vBroomTo;
			MoveType = cnAvatarStatus.MoveType.None;
			ani.AvatarBroomStick(bFlag: false);
		}
		if ((vBroomTo - transform.position).magnitude > 5f)
		{
			transform.position = vBroomTo;
		}
		vBroomTo = vTo;
		fBroomSpeed = speed;
		vTo = vBroomTo - transform.position;
		fBroomSpeed = vTo.magnitude;
		if (fBroomSpeed > 0.0001f)
		{
			vBroomDir = vTo;
			vBroomDir.y = 0f;
		}
	}

	private bool EpUpdate()
	{
		if (moveType == cnAvatarStatus.MoveType.EpSlope)
		{
			float num = 2f;
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			if ((bool)enCol.currentSlope)
			{
				Waypoint waypoint = enCol.currentSlope.head;
				num = enCol.currentSlope.speed;
				float num2 = float.MaxValue;
				while (waypoint != null)
				{
					Vector3 lhs = waypoint.transform.position - transform.position;
					float magnitude = lhs.magnitude;
					if (num2 > magnitude && waypoint.next != null)
					{
						Vector3 position = waypoint.transform.position;
						Vector3 position2 = waypoint.next.transform.position;
						Vector3 rhs = position2 - position;
						lhs.Normalize();
						rhs.Normalize();
						if (Vector3.Dot(lhs, rhs) < 0f)
						{
							num2 = magnitude;
							vector = position;
							vector2 = position2;
						}
					}
					waypoint = waypoint.next;
				}
			}
			else
			{
				vector = transform.position;
				vector2 = transform.position + transform.rotation * Vector3.forward * 2f;
			}
			Vector3 dirToVector = AvatarUtil.GetDirToVector(MoveDirNum);
			slopeMoveVector *= 1f - driftCoefficient * Time.deltaTime * 30f;
			if (controller.collisionFlags != CollisionFlags.None)
			{
				slopeMoveVector += (vector2 - vector).normalized * driftCoefficient * Time.deltaTime * 30f;
			}
			Vector3 vector3 = slopeMoveVector * fSlopSpeed * (2f + dirToVector.z) * num * slopeInputFactor;
			float y = transform.eulerAngles.y;
			transform.LookAt(vector2 + (vector2 - vector).normalized * 10f);
			transform.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(y, transform.eulerAngles.y + dirToVector.x * 35f, 1.8f * Time.deltaTime), 0f);
			Vector3 vector4 = transform.right * dirToVector.x * slopeInputFactor * 10f;
			Vector3 vector5 = vector3 + vector4;
			vector5.y -= fGravity;
			controller.Move(vector5 * Time.deltaTime);
			return true;
		}
		if (moveType == cnAvatarStatus.MoveType.EpZipline)
		{
			avatarstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: true);
			if (hand == null)
			{
				hand = AvatarUtil.FindObjectByName(avatarstatus.Model, "Bip01 L Hand");
			}
			if (Toe == null)
			{
				Toe = AvatarUtil.FindObjectByName(avatarstatus.Model, "Bip01 L Toe0");
			}
			float y2 = (hand.position - Toe.position).y;
			float num3 = 0f;
			if (fOldZipHeight < y2)
			{
				num3 = y2 - fOldZipHeight;
				fOldZipHeight = y2;
			}
			Vector3 vector6 = zipvectorTo * fZipSpeed;
			controller.Move(vector6 * Time.deltaTime - Vector3.one * 1E-06f);
			if (vector6.magnitude > 0.1f)
			{
				vector6.y = 0f;
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(-vector6, Vector3.up), Time.deltaTime * 4f);
			}
			return true;
		}
		if (moveType == cnAvatarStatus.MoveType.EpRope)
		{
			Vector3 vDirect = default;
			Vector3 vOutPos = default;
			float fLength = 0f;
			if (enCol.currentRope.moveType == 2)
			{
				Vector3 vPos = transform.position + transform.forward * controller.radius * 1.1f + Vector3.up * controller.height * 1f;
				if (enCol.currentRope.GetNearPosition(vPos, ref vDirect, ref vOutPos, ref fLength))
				{
					transform.position = vOutPos - transform.forward * controller.radius * 1.1f - Vector3.up * controller.height * 1f;
				}
			}
			else
			{
				Vector3 vPos2 = transform.position + Vector3.up * controller.height * 1.1f;
				if (enCol.currentRope.GetNearPosition(vPos2, ref vDirect, ref vOutPos, ref fLength))
				{
					transform.position = vOutPos - Vector3.up * controller.height * 1.1f;
				}
			}
			Vector3 up = Vector3.up;
			if (enCol.currentRope.moveType != 2)
			{
				Vector3 vector7 = Vector3.Cross(vDirect, up);
				if (enCol.currentRope.moveType == 0)
				{
					transform.LookAt(-vector7 + transform.position);
				}
				else
				{
					transform.LookAt(vector7 + transform.position);
				}
			}
			ani.AvatarRope(enCol.currentRope.moveType, iRopeDir);
			Vector3 motion = RopeVector * RopeSpeed * Time.deltaTime;
			controller.Move(motion);
		}
		else
		{
			if (moveType == cnAvatarStatus.MoveType.BroomStick)
			{
				Vector3 vector8 = vBroomTo - transform.position;
				float magnitude2 = vector8.magnitude;
				vector8.Normalize();
				vector8 *= Mathf.Min(fBroomSpeed * Time.deltaTime, magnitude2);
				controller.Move(vector8 - Vector3.one * 1E-06f);
				if (fBroomSpeed > 0.0001f)
				{
					vector8.y = 0f;
					transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(-vBroomDir, Vector3.up), Time.deltaTime * 4f);
				}
				return true;
			}
			if (moveType == cnAvatarStatus.MoveType.EpLauncher)
			{
				Vector3 vector9 = zipvectorTo;
				fVelocityZ -= fGravity * Time.deltaTime;
				if (fVelocityZ < 0f - fGravity)
				{
					fVelocityZ = 0f - fGravity;
				}
				vector9.y = fVelocityZ;
				CollisionFlags collisionFlags = controller.Move(vector9 * Time.deltaTime - Vector3.one * 1E-06f);
				if (vector9.magnitude > 0.1f)
				{
					vector9.y = 0f;
					transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(vector9, Vector3.up), Time.deltaTime * 4f);
				}
				if ((collisionFlags & CollisionFlags.Below) != 0 || (collisionFlags & CollisionFlags.Above) != 0 || (collisionFlags & CollisionFlags.Sides) != 0)
				{
					MoveType = cnAvatarStatus.MoveType.None;
					ani.AvatarJump();
				}
			}
			else if (moveType == cnAvatarStatus.MoveType.Dash)
			{
				fDashTime -= Time.deltaTime;
				Vector3 zero = Vector3.zero;
				zero.z = 1f;
				Vector3 vector10 = transform.TransformDirection(zero);
				vector10.Normalize();
				vector10 *= fVelocityZ;
				controller.Move(vector10 * Time.deltaTime - Vector3.one * 1E-06f);
				if (fDashTime < 0f)
				{
					MoveType = cnAvatarStatus.MoveType.None;
				}
				return true;
			}
		}
		return false;
	}

	private void LagMoveStop()
	{
		MoveDirNum = 0;
		ani.LagMoveStop();
	}

	public void ForceUpdate()
	{
		bWater = false;
		Vector3 kMovement = kMoveDir;
		if (MoveDirNum != 0)
		{
			fMoveTime += Time.deltaTime;
		}
		if (fMoveTime > MoveTimeDelta && !bLagMove)
		{
			bLagMove = true;
			LagMoveStop();
		}
		else if (fMoveTime < MoveTimeDelta)
		{
			bLagMove = false;
		}
		if (MoveDirNum == 0)
		{
			kMoveDir = Vector3.zero;
		}
		if (EpUpdate())
		{
			if ((bool)shadow)
			{
				shadow.OnUpdate();
			}
			pPrintName.PositionUpdate();
			if (nanocontainer != null)
			{
				nanocontainer.ForceUpdate();
			}
			return;
		}
		kMovement.x *= fMoveSpeed;
		kMovement.z *= fMoveSpeed;
		if (GameFrame.IsReadyForPlay())
		{
			fVelocityZ -= fGravity * Time.deltaTime;
			if (fVelocityZ < 0f - fGravity)
			{
				fVelocityZ = 0f - fGravity;
			}
			kMovement.y = fVelocityZ;
		}
		enCol.CalculatePlatformVectors(transform);
		if (enCol.HandleSurfaceSliding(controller, controller.slopeLimit, slideSpeedModifier, ref kMovement))
		{
			ani.AvatarStand();
		}
		transform.position += enCol.platformMoveDelta + enCol.busMoveDelta + enCol.rotatingPlatformOffset + enCol.terrainCorrection;
		controller.Move(kMovement * Time.deltaTime - Vector3.one * 1E-06f);
		enCol.ResetVariables();
		if ((controller.collisionFlags & CollisionFlags.Below) != 0)
		{
			fVelocityZ = 0f;
		}
		if ((bool)ani)
		{
			ani.AvatarWater(bWater & (ani.iVehicle == 0));
		}
		pPrintName.PositionUpdate();
		if ((bool)shadow)
		{
			shadow.OnUpdate();
		}
		if (nanocontainer != null)
		{
			nanocontainer.ForceUpdate();
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		enCol.GetTerrainCorrection(transform.position, hit);
		enCol.contactPointNormal = hit.normal;
		HandleControllerCollision(hit.transform, hit.gameObject);
	}

	private void HandleControllerCollision(Transform t, GameObject go)
	{
		if (go.CompareTag("EpPlatformTrigger"))
		{
			enCol.HandlePlatformCollision(t);
		}
		else if (go.CompareTag("Bus"))
		{
			enCol.HandleBusCollision(t);
		}
		else if (enCol.lastPriorityHitFrame < Time.time)
		{
			ResetCollisionVariables();
		}
		if (go.CompareTag("Water"))
		{
			bWater = true;
		}
	}

	private void ResetCollisionVariables()
	{
		if (moveType != cnAvatarStatus.MoveType.EpZipline && moveType != cnAvatarStatus.MoveType.BroomStick)
		{
			MoveType = cnAvatarStatus.MoveType.None;
		}
		enCol.currentSurface = null;
		enCol.currentBusSurface = null;
		enCol.currentPlatform = null;
		enCol.currentSlope = null;
		enCol.currentBus = null;
		enCol.nonPriorityCollision = true;
		slopeMoveVector = Vector3.zero;
	}

	private void ReceivePcEvent(cnEvent revent)
	{
		sP_FE2CL_PC_EVENT sP_FE2CL_PC_EVENT2 = (sP_FE2CL_PC_EVENT)revent[1];
		if ((long)sP_FE2CL_PC_EVENT2.iEventID == 1)
		{
			StartCoroutine(LoadEffect(710, transform.position, transform.rotation, 1f, transform));
		}
		else if ((long)sP_FE2CL_PC_EVENT2.iEventID == 2)
		{
			StartCoroutine(LoadEffect(705, transform.position, transform.rotation, 1f, transform));
		}
	}
}
