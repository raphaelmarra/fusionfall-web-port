using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnAvatarThirdPersonMove : MonoBehaviour
{
	private Quaternion kRotation;

	private float fGravity;

	private float fVelocityZ;

	private int DashSpeed;

	public bool bGround;

	public bool bMoveFlag;

	private bool bInputEnable;

	public bool bZipline;

	public int iMoveDirNum;

	private int iLastMoveDirNum;

	private Vector3 LastMovePos;

	private float fLastSendTime;

	private Vector3 kMovement;

	private bool bJumpFlag;

	private bool bWater;

	public float fPacketSendInterval;

	public float fPacketMinInterval;

	public float fMinAngleInterval;

	public float fCurAngle;

	private float fLastSendAngle;

	private Status status;

	private cnAvatarStatus avstatus;

	private CharacterController controller;

	private cnAvatarAnimation ani;

	private cnOwnAvatarStatus ownStatus;

	private cnOwnAvatarSkill Skill;

	public bool bEnableSendPacket;

	private float fDashTime;

	private Vector3 vBroomTo;

	private float fBroomSpeed;

	private Vector3 kBroomDir;

	public ActorShadowCaster shadow;

	private cnAvatarStatus.MoveType moveType;

	public ArrayList triggers;

	public float slopeInputFactor;

	public float slopeSurfaceTiltFactor;

	public float driftCoefficient;

	private Waypoint currentSlopeWaypoint;

	private float currentJumppadPower;

	private bool bInsideJumppadRadiusFlag;

	private bool bStandingOnJumppadFlag;

	public float slideSpeedModifier;

	private Vector3 slopeMoveVector;

	private float fOldY;

	private cnPlayerCamera PlayerCamera;

	private Vector3 zipFrom;

	private Vector3 zipTo;

	private Vector3 zipvectorTo;

	private float fMaxDistance;

	private float fMoveLength;

	private float fZipSpeed;

	private float fZipHeight;

	private float fZipOldHeight;

	private Transform hand;

	private Transform Toe;

	private PrintName pPrintName;

	private Texture[] dashEff;

	private bool bAutoRun;

	private Quaternion kTargetAngle;

	private float fLastRopeDir;

	private bool bEnableSideJump;

	private Vector3 dJumpVector;

	private bool bDJumpFlag;

	public EnvironmentCollision enCol;

	private sP_CL2FE_REQ_PC_JUMPPAD jump_pad;

	private sP_CL2FE_REQ_PC_JUMP jump;

	private sP_CL2FE_REQ_PC_MOVETRANSPORTATION move_transport;

	private sP_CL2FE_REQ_PC_MOVEPLATFORM move_platform;

	private sP_CL2FE_REQ_PC_STOP stop;

	private sP_CL2FE_REQ_PC_MOVE move;

	private sP_CL2FE_REQ_PC_BELT move_belt;

	private int iJumpDir;

	public bool JumpFlag => bJumpFlag;

	public float JumpVelocity => fVelocityZ;

	public cnAvatarStatus.MoveType MoveTYPE
	{
		get
		{
			return moveType;
		}
		set
		{
			moveType = value;
			Logger.Log("moveType " + moveType);
		}
	}

	public cnAvatarThirdPersonMove()
	{
		fGravity = 10f;
		DashSpeed = 20;
		bInputEnable = true;
		fPacketSendInterval = 0.3f;
		fPacketMinInterval = 0.3f;
		fMinAngleInterval = 0.2f;
		bEnableSendPacket = true;
		fDashTime = 0.5f;
		triggers = new ArrayList();
		slopeInputFactor = 0.3f;
		slopeSurfaceTiltFactor = 0.135f;
		driftCoefficient = 0.065f;
		slideSpeedModifier = 2f;
		slopeMoveVector = Vector3.zero;
		dashEff = new Texture[3];
		dJumpVector = Vector3.zero;
		enCol = new EnvironmentCollision();
		jump_pad = default;
		jump_pad = jump_pad;
		jump = default;
		jump = jump;
		move_transport = default;
		move_transport = move_transport;
		move_platform = default;
		move_platform = move_platform;
		stop = default;
		stop = stop;
		move = default;
		move = move;
		move_belt = default;
		move_belt = move_belt;
	}

	public void SetAutoRun(bool bRun)
	{
		bAutoRun = bRun;
	}

	public void SetMoveType(cnAvatarStatus.MoveType type)
	{
		if (moveType != type)
		{
			Logger.Log("SetMoveType " + type);
		}
		moveType = type;
	}

	private void Awake()
	{
		status = GetComponent(typeof(Status)) as Status;
		avstatus = GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		controller = GetComponent(typeof(CharacterController)) as CharacterController;
		ownStatus = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		ani = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		pPrintName = GetComponent(typeof(PrintName)) as PrintName;
		Skill = GetComponent(typeof(cnOwnAvatarSkill)) as cnOwnAvatarSkill;
	}

	public void RegisterForUserInteraction(EpTrigger et)
	{
		AttachEpTrigger(et);
	}

	public void UnregisterForUserInteraction(EpTrigger et)
	{
		DetachEpTrigger(et);
	}

	private void AttachEpTrigger(EpTrigger et)
	{
		triggers.Add(et);
	}

	private void DetachEpTrigger(EpTrigger et)
	{
		triggers.Remove(et);
	}

	private void SetInputEnable(cnEvent myevent)
	{
		bInputEnable = (bool)myevent[0];
		if (!bInputEnable && (!GameFrame.myGameFrame.IsGameMode(eGameMode.MainGame) || !bAutoRun))
		{
			ani.AvatarMove(0);
		}
	}

	private void Start()
	{
		if ((bool)((Component)this).GetComponent<Rigidbody>())
		{
			((Component)this).GetComponent<Rigidbody>().freezeRotation = true;
		}
		kRotation = transform.rotation;
		fLastSendTime = Time.time;
		bJumpFlag = false;
		fCurAngle = 0f;
		fLastSendAngle = 0f;
		dashEff[0] = AssetLoader.Load("TutorialAssets/Launcher_00.png", typeof(Texture)) as Texture;
		dashEff[1] = AssetLoader.Load("TutorialAssets/Launcher_01.png", typeof(Texture)) as Texture;
		dashEff[2] = AssetLoader.Load("TutorialAssets/Launcher_02.png", typeof(Texture)) as Texture;
	}

	public void SetAngle(float fYaw)
	{
		kRotation = Quaternion.Euler(0f, fYaw, 0f);
		if (bMoveFlag)
		{
			fCurAngle = fYaw;
			transform.rotation = kRotation;
		}
	}

	public void SetAngleKey(float fYaw)
	{
		kRotation = Quaternion.Euler(0f, fYaw, 0f);
		fCurAngle = fYaw;
		transform.rotation = kRotation;
	}

	private void SetAngleKey(Vector3 kPos)
	{
		transform.LookAt(kPos);
		fCurAngle = transform.rotation.eulerAngles.y;
		kRotation = Quaternion.Euler(0f, fCurAngle, 0f);
		transform.rotation = kRotation;
	}

	private void TutorialSceneAngle(float fYaw)
	{
		kTargetAngle = Quaternion.Euler(0f, fYaw, 0f);
	}

	private void TutorialSceneAngle(Vector3 kPos)
	{
		Quaternion rotation = transform.rotation;
		transform.LookAt(kPos);
		kTargetAngle = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);
		transform.rotation = rotation;
	}

	public void SetBroomStick(bool bFlag, Vector3 vTo, float speed)
	{
		if (bFlag)
		{
			if (moveType != cnAvatarStatus.MoveType.BroomStick)
			{
				vBroomTo = transform.position;
				ani.AvatarBroomStick(bFlag: true);
			}
			SetMoveType(cnAvatarStatus.MoveType.BroomStick);
			if ((vBroomTo - transform.position).magnitude > 5f)
			{
				transform.position = vBroomTo;
			}
			vBroomTo = vTo;
			vTo = vBroomTo - transform.position;
			fBroomSpeed = vTo.magnitude;
			if (fBroomSpeed > 0.0001f)
			{
				kBroomDir = vTo;
				kBroomDir.y = 0f;
			}
		}
		else
		{
			if ((transform.position - vBroomTo).magnitude > 5f)
			{
				transform.position = vBroomTo;
			}
			SetMoveType(cnAvatarStatus.MoveType.None);
			ani.AvatarBroomStick(bFlag: false);
		}
	}

	public void EnteredSlopeHeadWaypoint()
	{
		if ((bool)enCol.currentSlope)
		{
			currentSlopeWaypoint = enCol.currentSlope.head;
		}
	}

	private bool SkillUpdate()
	{
		if (Skill == null)
		{
			Skill = GetComponent(typeof(cnOwnAvatarSkill)) as cnOwnAvatarSkill;
		}
		if (MoveTYPE == cnAvatarStatus.MoveType.Skill)
		{
			if (localized.UserSkill == eUserSkill.eUse)
			{
				Logger.Log("Skill.ForceUpdate");
				Skill.ForceUpdate();
			}
			bool bSend = false;
			if (Time.time - fLastSendTime > fPacketSendInterval && Time.time - fLastSendTime > fPacketMinInterval && bEnableSendPacket)
			{
				bSend = true;
				fLastSendTime = Time.time;
			}
			Skill.MoveSkill(bSend, controller);
			return true;
		}
		return false;
	}

	private bool EpUpdate()
	{
		slopeMoveVector.y = 0f;
		if (moveType == cnAvatarStatus.MoveType.EpSlope && (bool)enCol.currentSlope)
		{
			float num = ConfigurableInput.GetAxis(ConfigurableInput.Axis.Horizontal);
			if (cnSystemMessageManager.IsSysPopUp() || !bInputEnable)
			{
				num = 0f;
			}
			float speed = enCol.currentSlope.speed;
			Vector3 vector = ((!(currentSlopeWaypoint.prev == null)) ? currentSlopeWaypoint.prev.transform.position : transform.position);
			Vector3 position = currentSlopeWaypoint.transform.position;
			if ((currentSlopeWaypoint.transform.position - transform.position).magnitude < 0.3f * speed)
			{
				if ((bool)currentSlopeWaypoint.next)
				{
					currentSlopeWaypoint = currentSlopeWaypoint.next;
				}
				vector = ((!(currentSlopeWaypoint.prev == null)) ? currentSlopeWaypoint.prev.transform.position : transform.position);
				position = currentSlopeWaypoint.transform.position;
			}
			float num2 = (2f - Vector3.Dot(Vector3.up, enCol.contactPointNormal)) * speed * slopeSurfaceTiltFactor;
			slopeMoveVector *= 1f - driftCoefficient * Time.deltaTime * 30f;
			if (controller.collisionFlags != CollisionFlags.None)
			{
				slopeMoveVector += (position - vector).normalized * driftCoefficient * Time.deltaTime * 30f;
			}
			float num3 = ConfigurableInput.GetAxis(ConfigurableInput.Axis.Vertical);
			if (cnSystemMessageManager.IsSysPopUp())
			{
				num3 = 0f;
			}
			Vector3 vector2 = slopeMoveVector * num2 * (2f + num3) * speed * slopeInputFactor;
			float y = transform.eulerAngles.y;
			Quaternion quaternion = Quaternion.LookRotation(position - vector, Vector3.up);
			kRotation = Quaternion.Euler(0f, Mathf.LerpAngle(y, quaternion.eulerAngles.y + num * 35f, 1.8f * Time.deltaTime), 0f);
			transform.rotation = kRotation;
			Vector3 vector3 = transform.right * num * slopeInputFactor * 10f;
			if ((iLastMoveDirNum != iMoveDirNum || !(Time.time - fLastSendTime <= fPacketSendInterval) || Mathf.Abs(fCurAngle - fLastSendAngle) >= fMinAngleInterval) && Time.time - fLastSendTime > fPacketMinInterval && bEnableSendPacket)
			{
				fLastSendAngle = fCurAngle;
				fLastSendTime = Time.time;
				iLastMoveDirNum = iMoveDirNum;
				LastMovePos = transform.position;
				sP_CL2FE_REQ_PC_SLOPE sP_CL2FE_REQ_PC_SLOPE2 = new sP_CL2FE_REQ_PC_SLOPE
				{
					iSlopeID = enCol.currentSlope.objectId
				};
				Vector3 kVec = transform.position;
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_SLOPE2.iX, ref sP_CL2FE_REQ_PC_SLOPE2.iY, ref sP_CL2FE_REQ_PC_SLOPE2.iZ, ref kVec);
				sP_CL2FE_REQ_PC_SLOPE2.cKeyValue = (byte)iMoveDirNum;
				sP_CL2FE_REQ_PC_SLOPE2.iAngle = (int)(quaternion.eulerAngles.y - 180f);
				sP_CL2FE_REQ_PC_SLOPE2.iSpeed = (int)(num2 * 100f);
				sP_CL2FE_REQ_PC_SLOPE2.fVX = slopeMoveVector.x;
				sP_CL2FE_REQ_PC_SLOPE2.fVZ = slopeMoveVector.y;
				sP_CL2FE_REQ_PC_SLOPE2.fVY = slopeMoveVector.z;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_SLOPE)), 318767169, sP_CL2FE_REQ_PC_SLOPE2);
			}
			Vector3 vector4 = vector2 + vector3;
			vector4.y -= fGravity;
			controller.Move(vector4 * Time.deltaTime);
			float axis = ConfigurableInput.GetAxis(ConfigurableInput.Axis.Horizontal);
			float axis2 = ConfigurableInput.GetAxis(ConfigurableInput.Axis.Vertical);
			iMoveDirNum = AvatarUtil.GetDirNum((int)(axis * 100f), (int)(axis2 * 100f));
			if (cnSystemMessageManager.IsSysPopUp() || !bInputEnable)
			{
				iMoveDirNum = 0;
			}
			if (controller.collisionFlags == CollisionFlags.None)
			{
				ani.AvatarSlope(0);
				Jump(0f);
			}
			else
			{
				ani.AvatarSlope(1);
			}
			if (bInputEnable && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump) && !cntutorialscript.IsLock(cntutorialscript.eLock.Jump) && !cnSystemMessageManager.IsSysPopUp())
			{
				ResetCollisionVariables();
				Jump(CoordUtil.Distance_SToC(avstatus.CurAttrib.iJumpHeight));
			}
			return true;
		}
		if (moveType == cnAvatarStatus.MoveType.EpRope && (bool)enCol.currentRope)
		{
			float num4 = ConfigurableInput.GetAxis(ConfigurableInput.Axis.Horizontal);
			float num5 = ConfigurableInput.GetAxis(ConfigurableInput.Axis.Vertical);
			float num6 = 0f;
			if (cnSystemMessageManager.IsSysPopUp() || !bInputEnable)
			{
				num4 = 0f;
				num5 = 0f;
			}
			int num7 = 0;
			if (enCol.currentRope.moveType == 2)
			{
				if (num5 < 0f)
				{
					num6 = -1f;
					num7 = 2;
				}
				else if (num5 > 0f)
				{
					num6 = 1f;
					num7 = 1;
				}
				else
				{
					num6 = 0f;
					num7 = 0;
				}
			}
			else if (enCol.currentRope.moveType == 0)
			{
				if (num4 > 0f)
				{
					num6 = -1f;
					num7 = 1;
				}
				else if (num4 < 0f)
				{
					num6 = 1f;
					num7 = 2;
				}
				else
				{
					num6 = 0f;
					num7 = 0;
				}
			}
			else if (num4 < 0f)
			{
				num6 = -1f;
				num7 = 1;
			}
			else if (num4 > 0f)
			{
				num6 = 1f;
				num7 = 2;
			}
			else
			{
				num6 = 0f;
				num7 = 0;
			}
			Vector3 vAngle = default;
			fMoveLength += enCol.currentRope.speed * num6 * Time.deltaTime;
			if (fMoveLength < 0f)
			{
				fMoveLength = 0f;
			}
			if (fMoveLength > fMaxDistance)
			{
				fMoveLength = fMaxDistance;
			}
			Vector3 vRet = default;
			Vector3 vector5 = Vector3.zero;
			if (enCol.currentRope.GetLengthPosition(fMoveLength, fMaxDistance, ref vRet, ref vAngle))
			{
				Logger.Log("Find current Rope Position :" + vRet);
				vector5 = ((enCol.currentRope.moveType != 2) ? (vRet - transform.position - Vector3.up * controller.height * 1.1f) : (vRet - transform.position - transform.forward * controller.radius * 1.2f - Vector3.up * controller.height * 1f));
			}
			Vector3 up = Vector3.up;
			bool flag = false;
			if (enCol.currentRope.moveType != 2)
			{
				Vector3 vector6 = Vector3.Cross(vAngle, up);
				if (enCol.currentRope.moveType == 0)
				{
					transform.LookAt(-vector6 + transform.position);
				}
				else
				{
					transform.LookAt(vector6 + transform.position);
				}
				fCurAngle = transform.rotation.ToEulerAngles().y;
			}
			else
			{
				fCurAngle -= num4 * Time.deltaTime * 90f;
				transform.rotation = Quaternion.Euler(0f, fCurAngle, 0f);
				if (num4 != 0f)
				{
					flag = true;
					Logger.Log("Rotation : " + fCurAngle);
				}
			}
			if (flag)
			{
				ani.AvatarRope(enCol.currentRope.moveType, 3);
			}
			else
			{
				ani.AvatarRope(enCol.currentRope.moveType, num7);
			}
			controller.Move(vector5 - Vector3.one * 1E-06f);
			if (!(Time.time - fLastSendTime <= fPacketSendInterval) || ((fLastRopeDir != num6 || Mathf.Abs(fCurAngle - fLastSendAngle) >= fMinAngleInterval) && bEnableSendPacket && Time.time - fLastSendTime < fPacketMinInterval))
			{
				fLastSendTime = Time.time;
				fLastRopeDir = num6;
				fLastSendAngle = fCurAngle;
				sP_CL2FE_REQ_PC_ROPE sP_CL2FE_REQ_PC_ROPE2 = new sP_CL2FE_REQ_PC_ROPE
				{
					iCliTime = GameFrame.uiServerTime
				};
				Vector3 kVec2 = transform.position;
				vAngle = vector5.normalized;
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ROPE2.iX, ref sP_CL2FE_REQ_PC_ROPE2.iY, ref sP_CL2FE_REQ_PC_ROPE2.iZ, ref kVec2);
				CoordUtil.ClientToServerF(ref sP_CL2FE_REQ_PC_ROPE2.fVX, ref sP_CL2FE_REQ_PC_ROPE2.fVY, ref sP_CL2FE_REQ_PC_ROPE2.fVZ, ref vAngle);
				sP_CL2FE_REQ_PC_ROPE2.iAngle = (int)transform.rotation.y;
				sP_CL2FE_REQ_PC_ROPE2.iSpeed = (int)(enCol.currentRope.speed * Mathf.Abs(num6) * 100f);
				sP_CL2FE_REQ_PC_ROPE2.cKeyValue = (byte)num7;
				sP_CL2FE_REQ_PC_ROPE2.iRopeID = enCol.currentRope.objectId;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ROPE)), 318767261, sP_CL2FE_REQ_PC_ROPE2);
			}
			if (bInputEnable && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump) && !cntutorialscript.IsLock(cntutorialscript.eLock.Jump) && !cnSystemMessageManager.IsSysPopUp())
			{
				if ((bool)ani)
				{
					ani.AvatarRope(-1, 0);
					ani.ShowPistol();
				}
				SetMoveType(cnAvatarStatus.MoveType.None);
				ResetCollisionVariables();
				if (ConfigurableInput.GetAxis(ConfigurableInput.Axis.Vertical) < 0f)
				{
					Jump(0f);
				}
				else
				{
					Jump(CoordUtil.Distance_SToC(avstatus.CurAttrib.iJumpHeight));
				}
			}
			return true;
		}
		if (moveType == cnAvatarStatus.MoveType.EpZipline)
		{
			avstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: true);
			if (hand == null)
			{
				hand = AvatarUtil.FindObjectByName(avstatus.Model, "Bip01 L Hand");
			}
			if (Toe == null)
			{
				Toe = AvatarUtil.FindObjectByName(avstatus.Model, "Bip01 L Toe0");
			}
			fZipHeight = (hand.position - Toe.position).y;
			Vector3 vector7 = default;
			fMoveLength += fZipSpeed * Time.deltaTime;
			Vector3 vector8 = (zipTo - zipFrom) * fMoveLength / fMaxDistance + zipFrom;
			controller.Move(vector8 - transform.position - Vector3.one * 1E-06f);
			vector7 = transform.position;
			vector7.y -= fZipHeight;
			transform.position = vector7;
			sP_CL2FE_REQ_PC_ZIPLINE sP_CL2FE_REQ_PC_ZIPLINE2 = default;
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iStX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iStY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iStZ, ref zipFrom);
			sP_CL2FE_REQ_PC_ZIPLINE2.fMovDistance = fMoveLength;
			sP_CL2FE_REQ_PC_ZIPLINE2.fMaxDistance = fMaxDistance;
			CoordUtil.ClientToServerF(ref sP_CL2FE_REQ_PC_ZIPLINE2.fVX, ref sP_CL2FE_REQ_PC_ZIPLINE2.fVY, ref sP_CL2FE_REQ_PC_ZIPLINE2.fVZ, ref zipvectorTo);
			sP_CL2FE_REQ_PC_ZIPLINE2.iAngle = (int)transform.rotation.y;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRollMax = 30;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRoll = 0;
			sP_CL2FE_REQ_PC_ZIPLINE2.iSpeed = (int)(fZipSpeed * 100f);
			sP_CL2FE_REQ_PC_ZIPLINE2.bDown = 0;
			vector7 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iZ, ref vector7);
			bool flag2 = false;
			ani.AvatarZipline(1);
			if (fMaxDistance < fMoveLength)
			{
				fMoveLength = fMaxDistance;
				sP_CL2FE_REQ_PC_ZIPLINE2.fMovDistance = fMoveLength;
				if ((bool)ani)
				{
					ani.ShowPistol();
				}
				ani.AvatarZipline(0);
				Jump(0f);
				SetMoveType(cnAvatarStatus.MoveType.None);
				avstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: false);
			}
			if (bInputEnable && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump) && !cntutorialscript.IsLock(cntutorialscript.eLock.Jump) && !cnSystemMessageManager.IsSysPopUp())
			{
				SetMoveType(cnAvatarStatus.MoveType.None);
				avstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: false);
				if ((bool)ani)
				{
					ani.ShowPistol();
				}
				ani.AvatarZipline(0);
				Jump(0f);
				sP_CL2FE_REQ_PC_ZIPLINE2.bDown = 1;
			}
			if (!(Time.time - fLastSendTime <= fPacketMinInterval) || (flag2 && bEnableSendPacket))
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ZIPLINE)), 318767167, sP_CL2FE_REQ_PC_ZIPLINE2);
				fLastSendTime = Time.time;
			}
			kMovement = zipvectorTo * fZipSpeed;
			if (kMovement.magnitude > 0.1f)
			{
				kMovement.y = 0f;
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(kMovement, Vector3.up), Time.deltaTime * 4f);
			}
			return true;
		}
		if (moveType == cnAvatarStatus.MoveType.BroomStick)
		{
			kMovement = vBroomTo - transform.position;
			float magnitude = kMovement.magnitude;
			kMovement.Normalize();
			kMovement *= Mathf.Min(fBroomSpeed * Time.deltaTime, magnitude);
			controller.Move(kMovement - Vector3.one * 1E-06f);
			if (fBroomSpeed > 0.0001f)
			{
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(kBroomDir, Vector3.up), Time.deltaTime * 4f);
			}
			return true;
		}
		if (moveType == cnAvatarStatus.MoveType.EpLauncher)
		{
			kMovement = Vector3.forward;
			kMovement = transform.TransformDirection(kMovement);
			kMovement.Normalize();
			kMovement.x *= fMaxDistance;
			kMovement.z *= fMaxDistance;
			fVelocityZ -= fGravity * Time.deltaTime;
			if (fVelocityZ < 0f - fGravity)
			{
				fVelocityZ = 0f - fGravity;
			}
			kMovement.y = fVelocityZ;
			CollisionFlags collisionFlags = controller.Move(kMovement * Time.deltaTime - Vector3.one * 1E-06f);
			sP_CL2FE_REQ_PC_LAUNCHER sP_CL2FE_REQ_PC_LAUNCHER2 = new sP_CL2FE_REQ_PC_LAUNCHER
			{
				iSpeed = (int)(fVelocityZ * 100f),
				iAngle = (int)fCurAngle
			};
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER2.iVX, ref sP_CL2FE_REQ_PC_LAUNCHER2.iVY, ref sP_CL2FE_REQ_PC_LAUNCHER2.iVZ, ref zipvectorTo);
			if ((collisionFlags & CollisionFlags.Below) != 0 || (collisionFlags & CollisionFlags.Sides) != 0)
			{
				Logger.Log("CollideBelow");
				SetMoveType(cnAvatarStatus.MoveType.None);
				Vector3 kVec3 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
				ref Vector3 reference = ref zipvectorTo;
				reference = new Vector3(0f, 0f, 0f);
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER2.iVX, ref sP_CL2FE_REQ_PC_LAUNCHER2.iVY, ref sP_CL2FE_REQ_PC_LAUNCHER2.iVZ, ref zipvectorTo);
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER2.iX, ref sP_CL2FE_REQ_PC_LAUNCHER2.iY, ref sP_CL2FE_REQ_PC_LAUNCHER2.iZ, ref kVec3);
				if (fVelocityZ > 0f)
				{
					fVelocityZ = 0f;
				}
				sP_CL2FE_REQ_PC_LAUNCHER2.iSpeed = (int)(fVelocityZ * 100f);
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_LAUNCHER)), 318767166, sP_CL2FE_REQ_PC_LAUNCHER2);
				if ((bool)ani)
				{
					ani.ShowPistol();
				}
				Logger.Log("End Eplauncher");
				fLastSendTime = Time.time;
				Jump(0f);
			}
			else if (Time.time - fLastSendTime > fPacketMinInterval && bEnableSendPacket)
			{
				Vector3 kVec4 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER2.iX, ref sP_CL2FE_REQ_PC_LAUNCHER2.iY, ref sP_CL2FE_REQ_PC_LAUNCHER2.iZ, ref kVec4);
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_LAUNCHER)), 318767166, sP_CL2FE_REQ_PC_LAUNCHER2);
				if ((bool)ani)
				{
					ani.HidePistol();
				}
				fLastSendTime = Time.time;
				Logger.Log("Run Eplauncher " + Time.time + " " + fLastSendTime + " " + fPacketMinInterval + " " + (Time.time - fLastSendTime));
			}
			return true;
		}
		if (moveType == cnAvatarStatus.MoveType.Dash)
		{
			fDashTime -= Time.deltaTime;
			Logger.Log("moveType == cnAvatarStatus.MoveType.Dash fDashTime " + fDashTime);
			Vector3 zero = Vector3.zero;
			if (iMoveDirNum == 1 || iMoveDirNum == 8 || iMoveDirNum == 2)
			{
				zero.z = 1f;
			}
			else
			{
				zero.z = -1f;
			}
			kMovement = transform.TransformDirection(zero);
			kMovement.Normalize();
			kMovement *= (float)DashSpeed;
			if (fDashTime > 0f && Time.time - fLastSendTime > fPacketSendInterval && Time.time - fLastSendTime > fPacketMinInterval && bEnableSendPacket)
			{
				sP_CL2FE_REQ_PC_LAUNCHER sP_CL2FE_REQ_PC_LAUNCHER3 = new sP_CL2FE_REQ_PC_LAUNCHER
				{
					iSpeed = (int)((float)DashSpeed * 100f),
					iAngle = (int)fCurAngle - 180
				};
				Vector3 kVec5 = transform.position + kMovement * ((float)sP_CL2FE_REQ_PC_LAUNCHER3.iSpeed / 100f);
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER3.iVX, ref sP_CL2FE_REQ_PC_LAUNCHER3.iVY, ref sP_CL2FE_REQ_PC_LAUNCHER3.iVZ, ref kVec5);
				Vector3 kVec6 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
				ref Vector3 reference2 = ref zipvectorTo;
				reference2 = new Vector3(0f, 0f, 0f);
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER3.iX, ref sP_CL2FE_REQ_PC_LAUNCHER3.iY, ref sP_CL2FE_REQ_PC_LAUNCHER3.iZ, ref kVec6);
				sP_CL2FE_REQ_PC_LAUNCHER3.iCliTime = (ulong)(1 + (int)(fDashTime * 1000f));
				fLastSendTime = Time.time;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_LAUNCHER)), 318767166, sP_CL2FE_REQ_PC_LAUNCHER3);
				if (iMoveDirNum == 1 || iMoveDirNum == 8 || iMoveDirNum == 2)
				{
					ani.AvatarDash(1);
				}
				else
				{
					ani.AvatarDash(2);
				}
			}
			if (fDashTime < 0f)
			{
				SetMoveType(cnAvatarStatus.MoveType.None);
				ani.AvatarDash(0);
				return false;
			}
			controller.Move(kMovement * Time.deltaTime - Vector3.one * 1E-06f);
			return true;
		}
		return false;
	}

	public void ForceUpdate()
	{
		bool flag = bWater;
		bMoveFlag = false;
		bWater = false;
		bool flag2 = ani.bWater;
		if (!GameFrame.IsReadyForPlay())
		{
			fVelocityZ = 0f;
			return;
		}
		if (cntutorialscript.IsEvent())
		{
			kRotation = Quaternion.Slerp(kRotation, kTargetAngle, Time.deltaTime * 4f);
			transform.rotation = kRotation;
		}
		else
		{
			kTargetAngle = transform.rotation;
		}
		if (EpUpdate() || SkillUpdate())
		{
			if (PlayerCamera == null)
			{
				PlayerCamera = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
			}
			if ((bool)PlayerCamera)
			{
				PlayerCamera.PositionUpdate();
			}
			if ((bool)shadow)
			{
				shadow.OnUpdate();
			}
			pPrintName.PositionUpdate();
			if (ownStatus.container != null)
			{
				ownStatus.container.ForceUpdate();
			}
			return;
		}
		kMovement = Vector3.zero;
		float num = CoordUtil.Distance_SToC(avstatus.CurAttrib.iRunSpeed);
		iMoveDirNum = 0;
		if (bInputEnable && !cnSystemMessageManager.IsSysPopUp() && status.iCurHP > 0 && status.iTimeBuffCondition != 6 && status.iTimeBuffCondition != 5 && bEnableSendPacket && moveType == cnAvatarStatus.MoveType.None)
		{
			Vector3 KeyMove = new Vector3(ConfigurableInput.GetAxis(ConfigurableInput.Axis.Horizontal), 0f, ConfigurableInput.GetAxis(ConfigurableInput.Axis.Vertical));
			cntutorialscript.FilterInput(ref KeyMove);
			if (!cntutorialscript.bTutorial)
			{
				if (KeyMove.magnitude == 0f)
				{
					if (bAutoRun)
					{
						KeyMove.z = 1f;
					}
				}
				else if (bAutoRun)
				{
					bAutoRun = false;
				}
			}
			if (KeyMove.z < 0f)
			{
				num *= 0.5f;
			}
			kMovement = transform.TransformDirection(KeyMove);
			if (bDJumpFlag)
			{
				kMovement = dJumpVector;
				num = CoordUtil.Distance_SToC(avstatus.CurAttrib.iRunSpeed);
			}
			if (kMovement.magnitude > 0f)
			{
				transform.rotation = kRotation;
				bMoveFlag = true;
				iMoveDirNum = AvatarUtil.GetDirNum((int)(KeyMove.x * 100f), (int)(KeyMove.z * 100f));
				ani.AvatarMove(iMoveDirNum);
			}
			else
			{
				iMoveDirNum = 0;
				if (status.iCurHP > 0)
				{
					ani.AvatarStand();
				}
			}
			kMovement.Normalize();
			if (!bJumpFlag && !ani.bWater)
			{
				if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump) && !GameCondition.IsCoolTime(3) && !cntutorialscript.IsLock(cntutorialscript.eLock.Jump))
				{
					GameCondition.SetUpdateCoolTime(3);
					GameCondition.SetUpdateCoolTime(4);
					float force = CoordUtil.Distance_SToC(avstatus.CurAttrib.iJumpHeight);
					dJumpVector = Vector3.zero;
					bDJumpFlag = false;
					Jump(force);
				}
				else if (localized.UserSkill == eUserSkill.eUse)
				{
					Skill.ForceUpdate();
				}
			}
			else if (bJumpFlag && !ani.bWater && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump) && !GameCondition.IsCoolTime(4) && !cntutorialscript.IsLock(cntutorialscript.eLock.Jump) && bEnableSideJump && localized.sidejump == eSideJump.eUse)
			{
				float num2 = Vector3.Dot(transform.forward, enCol.contactPointNormal);
				if (Vector3.Dot(enCol.contactPointNormal, kMovement) < 0f && num2 > -0.5f && num2 < 0.5f)
				{
					GameCondition.SetUpdateCoolTime(4);
					float num3 = CoordUtil.Distance_SToC(avstatus.CurAttrib.iJumpHeight);
					Vector3 kUpVector = Vector3.Cross(transform.forward, enCol.contactPointNormal);
					dJumpVector = enCol.contactPointNormal;
					dJumpVector.y = 0f;
					DoubleJump(num3 + 2f, kUpVector);
				}
			}
		}
		else if (bAutoRun && !cnSystemMessageManager.IsSysPopUp() && status.iCurHP > 0 && status.iTimeBuffCondition != 6 && status.iTimeBuffCondition != 5 && bEnableSendPacket)
		{
			if (GameFrame.myGameFrame.IsGameMode(eGameMode.MainGame))
			{
				Vector3 zero = Vector3.zero;
				zero.z = 1f;
				kMovement = transform.TransformDirection(zero);
				if (kMovement.magnitude > 0f)
				{
					transform.rotation = kRotation;
					bMoveFlag = true;
					iMoveDirNum = AvatarUtil.GetDirNum((int)(zero.x * 100f), (int)(zero.z * 100f));
					ani.AvatarMove(iMoveDirNum);
				}
				else
				{
					iMoveDirNum = 0;
					if (status.iCurHP > 0)
					{
						ani.AvatarStand();
					}
				}
				kMovement.Normalize();
			}
			else
			{
				bAutoRun = false;
			}
		}
		kMovement.x *= num;
		kMovement.z *= num;
		if (!bGround)
		{
			fVelocityZ -= fGravity * Time.deltaTime;
		}
		if (fVelocityZ < 0f - fGravity)
		{
			fVelocityZ = 0f - fGravity;
		}
		kMovement.y = fVelocityZ;
		enCol.CalculatePlatformVectors(transform);
		if (enCol.HandleSurfaceSliding(controller, controller.slopeLimit, slideSpeedModifier, ref kMovement))
		{
			ani.AvatarStand();
		}
		if (fVelocityZ < (0f - fGravity) / 2f && !bJumpFlag && !bGround && enCol.currentPlatform == null)
		{
			Logger.Log("Jump ");
			Jump(fVelocityZ);
		}
		else if (fVelocityZ > fGravity / 8f && !bJumpFlag && !bGround && enCol.currentPlatform == null)
		{
			Logger.Log("Jump fVelocityZ " + fVelocityZ);
			Jump(fVelocityZ);
		}
		else if (bJumpFlag && enCol.currentPlatform != null)
		{
			fVelocityZ = 0f;
			bGround = true;
			if (bJumpFlag && status.iCurHP > 0)
			{
				if (bMoveFlag && !bDJumpFlag)
				{
					if ((bool)ani)
					{
						ani.LandRun();
					}
				}
				else
				{
					iLastMoveDirNum = -1;
					if ((bool)ani)
					{
						ani.Landing();
					}
				}
				fLastSendTime = 0f;
			}
			bJumpFlag = false;
			bDJumpFlag = false;
			dJumpVector = Vector3.zero;
		}
		if (bStandingOnJumppadFlag && bInsideJumppadRadiusFlag)
		{
			Jump(currentJumppadPower);
			JumpPadPacket();
			bInsideJumppadRadiusFlag = false;
			bStandingOnJumppadFlag = false;
		}
		transform.position += enCol.platformMoveDelta + enCol.busMoveDelta + enCol.beltMoveDelta + enCol.rotatingPlatformOffset + enCol.terrainCorrection;
		if ((bool)enCol.currentBus && enCol.busMoveDelta.magnitude > 1f)
		{
			kMovement.y = 0f;
			fVelocityZ = 0f;
		}
		controller.Move(kMovement * Time.deltaTime - Vector3.one * 1E-06f);
		enCol.ResetVariables();
		if (status.iCurHP > 0 && bEnableSendPacket)
		{
			MovePacket(num);
		}
		bGround = false;
		if ((controller.collisionFlags & CollisionFlags.Below) != 0 && !enCol.sliding)
		{
			fVelocityZ = 0f;
			bGround = true;
			if (bJumpFlag && status.iCurHP > 0)
			{
				if (bMoveFlag && !bDJumpFlag)
				{
					if ((bool)ani)
					{
						ani.LandRun();
					}
				}
				else
				{
					iLastMoveDirNum = -1;
					if ((bool)ani)
					{
						ani.Landing();
					}
				}
				fLastSendTime = 0f;
			}
			bJumpFlag = false;
			bDJumpFlag = false;
			dJumpVector = Vector3.zero;
		}
		bEnableSideJump = false;
		if ((controller.collisionFlags & CollisionFlags.Sides) != 0)
		{
			bEnableSideJump = true;
		}
		if (!bGround && !bWater && flag)
		{
			int layerMask = -18177;
			float num4 = 2f;
			Vector3 origin = transform.position + Vector3.up * num4;
			if (Physics.Raycast(origin, Vector3.down, out var hitInfo, num4 + 2f, layerMask) && (bool)hitInfo.collider && hitInfo.collider.CompareTag("Water") && hitInfo.distance < 2.5f)
			{
				Logger.Log("Force set water!!!!");
				bWater = true;
			}
		}
		if ((bool)ani)
		{
			ani.AvatarWater(bWater & (ani.iVehicle == 0));
		}
		if (flag2 != bWater && status.iCurHP > 0 && ani.iVehicle == 0)
		{
			if (bWater)
			{
				SoundUtil.PlaySoundAtPoint("Sound/SFX_Landing_Water.wav", transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
			}
			else
			{
				SoundUtil.PlaySoundAtPoint("Sound/SFX_EmergeWater.wav", transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
			}
		}
		if (bInputEnable && !cntutorialscript.bTutorial && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.AutoRun))
		{
			Logger.Log("autorun ");
			bAutoRun = !bAutoRun;
		}
		if (bJumpFlag && fVelocityZ <= 0f - fGravity)
		{
			if (fOldY == transform.position.y)
			{
				fVelocityZ = 0f;
				bGround = true;
				if (bJumpFlag && status.iCurHP > 0)
				{
					if (bMoveFlag)
					{
						if ((bool)ani)
						{
							ani.LandRun();
						}
					}
					else
					{
						iLastMoveDirNum = -1;
						if ((bool)ani)
						{
							ani.Landing();
						}
					}
					fLastSendTime = 0f;
				}
				bJumpFlag = false;
				enCol.sliding = false;
			}
			fOldY = transform.position.y;
		}
		if (PlayerCamera == null)
		{
			PlayerCamera = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		}
		if ((bool)PlayerCamera)
		{
			PlayerCamera.PositionUpdate();
		}
		pPrintName.PositionUpdate();
		if ((bool)shadow)
		{
			shadow.OnUpdate();
		}
		if (ownStatus.container != null)
		{
			ownStatus.container.ForceUpdate();
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (!hit.collider.isTrigger)
		{
			enCol.GetTerrainCorrection(transform.position, hit);
			enCol.contactPointNormal = hit.normal;
			HandleControllerCollision(hit.transform, hit.gameObject, hit);
		}
	}

	private void HandleControllerCollision(Transform t, GameObject go, ControllerColliderHit hit)
	{
		if (go.CompareTag("EpPlatformTrigger"))
		{
			enCol.HandlePlatformCollision(t);
		}
		else if (go.CompareTag("EpSlopeTrigger") && hit.point.y < transform.position.y + 0.5f)
		{
			if (enCol.HandleSlopeCollision(t))
			{
				StartEP(enCol.currentSlope);
			}
		}
		else if (go.CompareTag("EpBeltTrigger") && hit.point.y < transform.position.y + 0.5f)
		{
			enCol.HandleBeltCollision(t);
		}
		else if (go.CompareTag("EpRopeTrigger") && hit.point.y > transform.position.y + 0.3f)
		{
			if (enCol.HandleRopeCollision(t))
			{
				StartEP(enCol.currentRope);
			}
		}
		else if (go.CompareTag("EpJumppadTrigger"))
		{
			if (bInsideJumppadRadiusFlag)
			{
				bStandingOnJumppadFlag = true;
				Logger.Log("EpJumppadTrigger ");
			}
			else
			{
				Logger.Log("EpJumppadTrigger faile");
			}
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

	public void ResetCollisionVariables()
	{
		if (moveType != cnAvatarStatus.MoveType.EpRope)
		{
			if (moveType != cnAvatarStatus.MoveType.EpZipline && moveType != cnAvatarStatus.MoveType.BroomStick && moveType != cnAvatarStatus.MoveType.Dash && moveType != cnAvatarStatus.MoveType.Skill)
			{
				SetMoveType(cnAvatarStatus.MoveType.None);
			}
			enCol.currentSurface = null;
			enCol.currentBusSurface = null;
			enCol.currentPlatform = null;
			enCol.currentSlope = null;
			enCol.currentBus = null;
			enCol.currentRope = null;
			enCol.currentRopeSurface = null;
			enCol.currentBelt = null;
			enCol.currentBeltSurface = null;
			enCol.nonPriorityCollision = true;
			slopeMoveVector = Vector3.zero;
		}
	}

	public void InsideJumppadRange(float power)
	{
		bInsideJumppadRadiusFlag = true;
		currentJumppadPower = power;
		Logger.Log("InsideJumppadRange " + transform.position);
	}

	public void JumpPadPacket()
	{
		if (bEnableSendPacket)
		{
			SoundUtil.Playsound(transform, "sfx_bouncetech");
			Vector3 kVec = transform.position;
			kMovement.y = fVelocityZ;
			jump_pad.iAngle = (int)fCurAngle - 180;
			jump_pad.cKeyValue = (byte)iMoveDirNum;
			CoordUtil.ClientToServer(ref jump_pad.iX, ref jump_pad.iY, ref jump_pad.iZ, ref kVec);
			CoordUtil.ClientToServer(ref jump_pad.iVX, ref jump_pad.iVY, ref jump_pad.iVZ, ref kMovement);
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_JUMPPAD)), 318767165, jump_pad);
			fLastSendAngle = fCurAngle;
			fLastSendTime = Time.time;
			iLastMoveDirNum = iMoveDirNum;
			LastMovePos = transform.position;
		}
	}

	private void MovePacket(float speed)
	{
		if ((iLastMoveDirNum == iMoveDirNum && Time.time - fLastSendTime <= fPacketSendInterval && !(Mathf.Abs(fCurAngle - fLastSendAngle) >= fMinAngleInterval)) || !(Time.time - fLastSendTime > fPacketMinInterval))
		{
			return;
		}
		if (bJumpFlag)
		{
			Vector3 kVec = transform.position;
			CoordUtil.ClientToServer(ref jump.iX, ref jump.iY, ref jump.iZ, ref kVec);
			CoordUtil.ClientToServer(ref jump.iVX, ref jump.iVY, ref jump.iVZ, ref kMovement);
			jump.cKeyValue = (byte)iMoveDirNum;
			jump.iAngle = (int)fCurAngle - 180;
			jump.iCliTime = 0uL;
			jump.iSpeed = (int)(speed * 100f);
			if (bDJumpFlag)
			{
				jump.cKeyValue += (byte)(50 * iJumpDir);
			}
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_JUMP)), 318767109, jump);
		}
		else if (iMoveDirNum == 0)
		{
			if (enCol.currentBus != null)
			{
				Vector3 kVec2 = transform.position - enCol.currentBus.transform.position;
				Vector3 vector = transform.position - LastMovePos;
				move_transport.iCliTime = GameFrame.uiServerTime;
				CoordUtil.ClientToServer(ref move_transport.iLcX, ref move_transport.iLcY, ref move_transport.iLcZ, ref kVec2);
				Vector3 kVec3 = transform.position;
				CoordUtil.ClientToServer(ref move_transport.iX, ref move_transport.iY, ref move_transport.iZ, ref kVec3);
				move_transport.cKeyValue = (byte)iMoveDirNum;
				move_transport.iAngle = (int)fCurAngle - 180;
				move_transport.iT_ID = enCol.currentBus.iD;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_MOVETRANSPORTATION)), 318767202, move_transport);
				Logger.Log("Bus Stop : " + kVec2);
			}
			else if (enCol.currentPlatform != null)
			{
				Vector3 kVec4 = transform.position - enCol.currentPlatform.transform.position;
				move_platform.iCliTime = GameFrame.uiServerTime;
				CoordUtil.ClientToServer(ref move_platform.iLcX, ref move_platform.iLcY, ref move_platform.iLcZ, ref kVec4);
				kVec4 = transform.position;
				CoordUtil.ClientToServer(ref move_platform.iX, ref move_platform.iY, ref move_platform.iZ, ref kVec4);
				move_platform.cKeyValue = (byte)iMoveDirNum;
				move_platform.iAngle = (int)fCurAngle - 180;
				move_platform.iPlatformID = enCol.currentPlatform.objectId;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_MOVEPLATFORM)), 318767168, move_platform);
			}
			else if (enCol.currentBelt != null)
			{
				Vector3 kVec5 = transform.position - enCol.currentBelt.transform.position;
				move_belt.iCliTime = GameFrame.uiServerTime;
				CoordUtil.ClientToServer(ref move_belt.iLcX, ref move_belt.iLcY, ref move_belt.iLcZ, ref kVec5);
				kVec5 = transform.position;
				CoordUtil.ClientToServer(ref move_belt.iX, ref move_belt.iY, ref move_belt.iZ, ref kVec5);
				move_belt.cKeyValue = (byte)iMoveDirNum;
				move_belt.iAngle = (int)fCurAngle - 180;
				move_belt.iBeltID = enCol.currentBelt.objectId;
				move_belt.iSpeed = (int)(enCol.currentBelt.speed * 100f);
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_BELT)), 318767262, move_belt);
			}
			else
			{
				Vector3 position = transform.position;
				if (iLastMoveDirNum != iMoveDirNum || Mathf.Abs(position.y - LastMovePos.y) > 1f)
				{
					Vector3 kVec6 = transform.position;
					CoordUtil.ClientToServer(ref stop.iX, ref stop.iY, ref stop.iZ, ref kVec6);
					stop.iCliTime = 0uL;
					cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_STOP)), 318767108, stop);
				}
			}
		}
		else if (enCol.currentBus != null)
		{
			Vector3 kVec7 = transform.position - enCol.currentBus.transform.position;
			move_transport.iCliTime = GameFrame.uiServerTime;
			CoordUtil.ClientToServer(ref move_transport.iLcX, ref move_transport.iLcY, ref move_transport.iLcZ, ref kVec7);
			Vector3 kVec8 = transform.position;
			CoordUtil.ClientToServer(ref move_transport.iX, ref move_transport.iY, ref move_transport.iZ, ref kVec8);
			move_transport.cKeyValue = (byte)iMoveDirNum;
			move_transport.iAngle = (int)fCurAngle - 180;
			move_transport.fVX = kMovement.x;
			move_transport.fVY = kMovement.z;
			move_transport.fVZ = kMovement.y;
			move_transport.iSpeed = (int)(speed * 100f);
			move_transport.iT_ID = enCol.currentBus.iD;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_MOVETRANSPORTATION)), 318767202, move_transport);
		}
		else if (enCol.currentPlatform != null)
		{
			Vector3 kVec9 = transform.position - enCol.currentPlatform.transform.position;
			move_platform.iCliTime = GameFrame.uiServerTime;
			CoordUtil.ClientToServer(ref move_platform.iLcX, ref move_platform.iLcY, ref move_platform.iLcZ, ref kVec9);
			kVec9 = transform.position;
			CoordUtil.ClientToServer(ref move_platform.iX, ref move_platform.iY, ref move_platform.iZ, ref kVec9);
			move_platform.cKeyValue = (byte)iMoveDirNum;
			move_platform.iAngle = (int)fCurAngle - 180;
			move_platform.fVX = kMovement.x;
			move_platform.fVY = kMovement.z;
			move_platform.fVZ = kMovement.y;
			move_platform.iSpeed = (int)(speed * 100f);
			move_platform.iPlatformID = enCol.currentPlatform.objectId;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_MOVEPLATFORM)), 318767168, move_platform);
		}
		else if (enCol.currentBelt != null)
		{
			Vector3 kVec10 = transform.position - enCol.currentBelt.transform.position;
			move_belt.iCliTime = GameFrame.uiServerTime;
			CoordUtil.ClientToServer(ref move_belt.iLcX, ref move_belt.iLcY, ref move_belt.iLcZ, ref kVec10);
			kVec10 = transform.position;
			CoordUtil.ClientToServer(ref move_belt.iX, ref move_belt.iY, ref move_belt.iZ, ref kVec10);
			move_belt.cKeyValue = (byte)iMoveDirNum;
			move_belt.iAngle = (int)fCurAngle - 180;
			move_belt.fVX = kMovement.x;
			move_belt.fVY = kMovement.z;
			move_belt.fVZ = kMovement.y;
			move_belt.iBeltID = enCol.currentBelt.objectId;
			move_belt.iSpeed = (int)(enCol.currentBelt.speed * 100f);
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_BELT)), 318767262, move_belt);
		}
		else
		{
			Vector3 kVec11 = transform.position;
			CoordUtil.ClientToServer(ref move.iX, ref move.iY, ref move.iZ, ref kVec11);
			move.fVX = kMovement.x;
			move.fVY = kMovement.z;
			move.fVZ = kMovement.y;
			move.iAngle = (int)fCurAngle - 180;
			move.iSpeed = (int)(speed * 100f);
			move.iCliTime = 0uL;
			move.cKeyValue = (byte)iMoveDirNum;
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_MOVE)), 318767107, move);
		}
		fLastSendAngle = fCurAngle;
		fLastSendTime = Time.time;
		iLastMoveDirNum = iMoveDirNum;
		LastMovePos = transform.position;
	}

	private void DoubleJump(float force, Vector3 kUpVector)
	{
		enCol.currentSurface = null;
		enCol.currentBusSurface = null;
		enCol.currentPlatform = null;
		enCol.currentSlope = null;
		enCol.currentBus = null;
		enCol.currentRope = null;
		enCol.currentRopeSurface = null;
		enCol.currentBelt = null;
		enCol.currentBeltSurface = null;
		enCol.nonPriorityCollision = true;
		slopeMoveVector = Vector3.zero;
		bMoveFlag = true;
		fVelocityZ = force;
		bJumpFlag = true;
		bDJumpFlag = true;
		if (kUpVector.y < 0f)
		{
			ani.Avatar_DJumpL();
			iJumpDir = 1;
		}
		else
		{
			ani.Avatar_DJumpR();
			iJumpDir = 2;
		}
	}

	public void Jump(float force)
	{
		enCol.currentSurface = null;
		enCol.currentBusSurface = null;
		enCol.currentPlatform = null;
		enCol.currentSlope = null;
		enCol.currentBus = null;
		enCol.currentRope = null;
		enCol.currentRopeSurface = null;
		enCol.currentBelt = null;
		enCol.currentBeltSurface = null;
		enCol.nonPriorityCollision = true;
		slopeMoveVector = Vector3.zero;
		bMoveFlag = true;
		fVelocityZ = force;
		bJumpFlag = true;
		ani.AvatarJump();
	}

	public void StartLauncher(Vector3 pos, Vector3 dir, float rotate, float fPower)
	{
		SetMoveType(cnAvatarStatus.MoveType.EpLauncher);
		sP_CL2FE_REQ_PC_LAUNCHER sP_CL2FE_REQ_PC_LAUNCHER2 = default;
		transform.position = pos;
		bMoveFlag = true;
		SetAngle(rotate);
		sP_CL2FE_REQ_PC_LAUNCHER2.iAngle = (int)fCurAngle - 180;
		CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER2.iX, ref sP_CL2FE_REQ_PC_LAUNCHER2.iY, ref sP_CL2FE_REQ_PC_LAUNCHER2.iZ, ref pos);
		CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER2.iVX, ref sP_CL2FE_REQ_PC_LAUNCHER2.iVY, ref sP_CL2FE_REQ_PC_LAUNCHER2.iVZ, ref dir);
		sP_CL2FE_REQ_PC_LAUNCHER2.iSpeed = (int)(dir.y * 100f);
		fVelocityZ = dir.y;
		zipvectorTo = dir;
		zipvectorTo.y = 0f;
		fMaxDistance = zipvectorTo.magnitude;
		transform.rotation = Quaternion.Euler(0f, rotate, 0f);
		ani.AvatarLauncher(fVelocityZ > 0f);
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_LAUNCHER)), 318767166, sP_CL2FE_REQ_PC_LAUNCHER2);
	}

	private void StartZipline(EpZiplineTrigger zip)
	{
		fMoveLength = 0f;
		if (!(zip != null))
		{
			return;
		}
		SetMoveType(cnAvatarStatus.MoveType.EpZipline);
		fZipOldHeight = 0f;
		fZipHeight = 0f;
		Vector3 vector = zip.transform.TransformPoint(zip.from);
		ref Vector3 reference = ref zipFrom;
		reference = new Vector3(vector.x, vector.y, vector.z);
		vector = zip.transform.TransformPoint(zip.to);
		ref Vector3 reference2 = ref zipTo;
		reference2 = new Vector3(vector.x, vector.y, vector.z);
		Logger.Log("ZipLine start " + zipFrom);
		Logger.Log("User pos " + transform.position);
		Logger.Log(string.Concat("zipline Scale ", zip.transform.localScale, " ", zip.transform.lossyScale));
		transform.position = zipFrom;
		Vector3 vector2 = default;
		if (hand == null)
		{
			hand = AvatarUtil.FindObjectByName(avstatus.Model, "Bip01 L Hand");
		}
		if (Toe == null)
		{
			Toe = AvatarUtil.FindObjectByName(avstatus.Model, "Bip01 L Toe0");
		}
		fZipHeight = (hand.position - Toe.position).y;
		vector2 = transform.position;
		transform.position = vector2;
		fZipOldHeight = fZipHeight;
		fZipSpeed = zip.velocity;
		zipvectorTo = zipTo - zipFrom;
		fMaxDistance = zipvectorTo.magnitude;
		fMoveLength = 0f;
		zipvectorTo.Normalize();
		float num = 0f;
		if (fMaxDistance > 0f)
		{
			num = Mathf.Atan2(zipvectorTo.x, zipvectorTo.z) + (float)Math.PI;
			while (!(num <= (float)Math.PI * 2f))
			{
				num -= (float)Math.PI * 2f;
			}
			for (; !(num >= 0f); num += (float)Math.PI * 2f)
			{
			}
			fCurAngle = num * 180f / (float)Math.PI + 180f;
			kRotation = Quaternion.Euler(0f, fCurAngle, 0f);
			transform.rotation = kRotation;
		}
		ani.AvatarZipline(1);
		sP_CL2FE_REQ_PC_ZIPLINE sP_CL2FE_REQ_PC_ZIPLINE2 = default;
		CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iStX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iStY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iStZ, ref zipFrom);
		sP_CL2FE_REQ_PC_ZIPLINE2.fMovDistance = fMoveLength;
		sP_CL2FE_REQ_PC_ZIPLINE2.fMaxDistance = fMaxDistance;
		sP_CL2FE_REQ_PC_ZIPLINE2.iAngle = (int)(fCurAngle - 180f);
		vector2 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
		CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iZ, ref vector2);
		CoordUtil.ClientToServerF(ref sP_CL2FE_REQ_PC_ZIPLINE2.fVX, ref sP_CL2FE_REQ_PC_ZIPLINE2.fVY, ref sP_CL2FE_REQ_PC_ZIPLINE2.fVZ, ref zipvectorTo);
		sP_CL2FE_REQ_PC_ZIPLINE2.bDown = 0;
		sP_CL2FE_REQ_PC_ZIPLINE2.iRollMax = 30;
		sP_CL2FE_REQ_PC_ZIPLINE2.iRoll = 0;
		sP_CL2FE_REQ_PC_ZIPLINE2.iSpeed = (int)(fZipSpeed * 100f);
		cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ZIPLINE)), 318767167, sP_CL2FE_REQ_PC_ZIPLINE2);
		avstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
		avstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.Zipline, bActive: true);
	}

	private void StartSlope(EpSlopeTrigger slope)
	{
		if (!(slope != null))
		{
			return;
		}
		slopeMoveVector = Vector3.zero;
		Waypoint waypoint = slope.head;
		Waypoint next = slope.head.next;
		while (next != null)
		{
			if (Vector3.Distance(next.transform.position, transform.position) < Vector3.Distance(waypoint.transform.position, transform.position))
			{
				waypoint = next;
			}
			next = next.next;
		}
		if (waypoint.next != null && Vector3.Dot(waypoint.transform.position - transform.position, waypoint.next.transform.position - transform.position) < 0f)
		{
			waypoint = waypoint.next;
		}
		fLastSendTime = 0f;
		currentSlopeWaypoint = waypoint;
		SetMoveType(cnAvatarStatus.MoveType.EpSlope);
	}

	private void StartRope(EpRopeTrigger slope)
	{
		if (!(slope != null) || moveType == cnAvatarStatus.MoveType.EpRope)
		{
			return;
		}
		Logger.Log("@@@Start Rope");
		Vector3 vDirect = default;
		Vector3 vOutPos = default;
		float fLength = 0f;
		if (slope.moveType == 2)
		{
			Vector3 vPos = transform.position + transform.forward * controller.radius * 1.2f + Vector3.up * controller.height * 1f;
			if (slope.GetNearPosition(vPos, ref vDirect, ref vOutPos, ref fLength))
			{
				transform.position = vOutPos - transform.forward * controller.radius * 1.2f - Vector3.up * controller.height * 1f;
			}
		}
		else
		{
			Vector3 vPos2 = transform.position + Vector3.up * controller.height * 1.1f;
			if (slope.GetNearPosition(vPos2, ref vDirect, ref vOutPos, ref fLength))
			{
				transform.position = vOutPos - Vector3.up * controller.height * 1.1f;
			}
		}
		avstatus.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
		SetMoveType(cnAvatarStatus.MoveType.EpRope);
		fMaxDistance = slope.GetTotalLength();
		fMoveLength = fLength;
	}

	public void StartEP(EpTrigger trigger)
	{
		switch (trigger.triggerType)
		{
		case EpTrigger.TriggerType.Zipline:
			StartZipline((EpZiplineTrigger)trigger);
			break;
		case EpTrigger.TriggerType.Slope:
			StartSlope((EpSlopeTrigger)trigger);
			break;
		case EpTrigger.TriggerType.Rope:
			StartRope((EpRopeTrigger)trigger);
			break;
		}
	}

	public void OnGUI()
	{
		if (MoveTYPE != cnAvatarStatus.MoveType.Skill)
		{
		}
	}
}
