using System;
using System.Runtime.InteropServices;
using UnityEngine;

internal class cnZipline : MonoBehaviour
{
	public enum FuncType
	{
		Init,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private cnAvatarStatus status;

	private cnOwnAvatarStatus ownstatus;

	private cnAvatarAnimation ani;

	private cnAvatarThirdPersonMove thirdmove;

	private Transform tOwn;

	private float fMoveDistance;

	private float fMaxDistance;

	private EpZiplineTrigger trigger;

	private Vector3 Velocity;

	private Vector3 To;

	private Vector3 From;

	private float fSpeed;

	private float fOldTime;

	private float fCurSpped = 1f;

	private bool bOpen;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[1];

	public void Awake()
	{
		Logger.Log("cnZipline Awake ");
		arrayCallFunc[0] = ReceiveZiplineInit;
	}

	private void Start()
	{
	}

	private void Update()
	{
		sP_CL2FE_REQ_PC_ZIPLINE sP_CL2FE_REQ_PC_ZIPLINE2 = default;
		fMoveDistance = (Time.time - fOldTime) * fSpeed * fCurSpped;
		Transform model = status.Model;
		Transform transform = model.Find("Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 L Clavicle/Bip01 L UpperArm/Bip01 L Forearm/Bip01 L Hand");
		Transform transform2 = model.Find("Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 L Thigh/Bip01 L Calf/Bip01 L Foot/Bip01 L Toe0");
		CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iStX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iStY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iStZ, ref From);
		sP_CL2FE_REQ_PC_ZIPLINE2.fMovDistance = fMoveDistance;
		sP_CL2FE_REQ_PC_ZIPLINE2.fMaxDistance = fMaxDistance;
		if (fMaxDistance < fMoveDistance)
		{
			thirdmove.SetMoveType(cnAvatarStatus.MoveType.None);
			fMoveDistance = fMaxDistance;
			Vector3 kVec = new Vector3(To.x, To.y, To.z);
			tOwn.position = kVec;
			ani.AvatarStand();
			sP_CL2FE_REQ_PC_ZIPLINE2.iAngle = (int)((double)(tOwn.rotation.y * 180f) / Math.PI);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iZ, ref kVec);
			sP_CL2FE_REQ_PC_ZIPLINE2.fVX = Velocity.x;
			sP_CL2FE_REQ_PC_ZIPLINE2.fVY = Velocity.y;
			sP_CL2FE_REQ_PC_ZIPLINE2.fVZ = Velocity.z;
			sP_CL2FE_REQ_PC_ZIPLINE2.bDown = 0;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRollMax = 30;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRoll = 0;
			sP_CL2FE_REQ_PC_ZIPLINE2.iSpeed = (int)(fSpeed * 100f);
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ZIPLINE)), 318767167, sP_CL2FE_REQ_PC_ZIPLINE2);
			cnEvent sendevent = new cnEvent(2, 1);
			cnEvent.SendEvent(sendevent);
		}
		else
		{
			thirdmove.SetMoveType(cnAvatarStatus.MoveType.EpZipline);
			Vector3 kVec2 = Velocity * fMoveDistance;
			kVec2 += From;
			tOwn.position = kVec2;
			sP_CL2FE_REQ_PC_ZIPLINE2.iAngle = (int)((double)(tOwn.rotation.y * 180f) / Math.PI);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iZ, ref kVec2);
			sP_CL2FE_REQ_PC_ZIPLINE2.fVX = Velocity.x;
			sP_CL2FE_REQ_PC_ZIPLINE2.fVY = Velocity.y;
			sP_CL2FE_REQ_PC_ZIPLINE2.fVZ = Velocity.z;
			sP_CL2FE_REQ_PC_ZIPLINE2.bDown = 0;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRollMax = 30;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRoll = 0;
			sP_CL2FE_REQ_PC_ZIPLINE2.iSpeed = (int)(fSpeed * fCurSpped * 100f);
			if (Time.fixedTime - fOldTime > 0.3f)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ZIPLINE)), 318767167, sP_CL2FE_REQ_PC_ZIPLINE2);
			}
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump) && !cnSystemMessageManager.IsSysPopUp())
		{
			thirdmove.SetMoveType(cnAvatarStatus.MoveType.None);
			thirdmove.Jump(0f);
			Vector3 kVec3 = new Vector3(tOwn.position.x, tOwn.position.y, tOwn.position.z);
			sP_CL2FE_REQ_PC_ZIPLINE2.iAngle = (int)((double)(tOwn.rotation.y * 180f) / Math.PI);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iZ, ref kVec3);
			sP_CL2FE_REQ_PC_ZIPLINE2.fVX = Velocity.x;
			sP_CL2FE_REQ_PC_ZIPLINE2.fVY = Velocity.y;
			sP_CL2FE_REQ_PC_ZIPLINE2.fVZ = Velocity.z;
			sP_CL2FE_REQ_PC_ZIPLINE2.bDown = 1;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRollMax = 30;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRoll = 0;
			sP_CL2FE_REQ_PC_ZIPLINE2.iSpeed = (int)(fSpeed * 100f);
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ZIPLINE)), 318767167, sP_CL2FE_REQ_PC_ZIPLINE2);
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
		myevent.iReturn = 1;
	}

	public void ReceivePacket(cnEvent myEvent)
	{
	}

	public void ReceiveZiplineInit(cnEvent recEvent)
	{
		Logger.Log("ReceiveZiplineInit");
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		tOwn = (Transform)cnEvent2[0];
		ownstatus = tOwn.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = tOwn.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		ani = tOwn.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		thirdmove = tOwn.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		fMoveDistance = 0f;
		trigger = (EpZiplineTrigger)recEvent[0];
		fOldTime = Time.time;
		if (trigger != null)
		{
			ref Vector3 reference = ref From;
			reference = new Vector3(trigger.from.x, trigger.from.y, trigger.from.z);
			ref Vector3 to = ref To;
			to = new Vector3(trigger.to.x, trigger.to.y, trigger.to.z);
			Logger.Log("OriFrom x " + From.x + " y " + From.y + " z " + From.z);
			From = trigger.transform.TransformPoint(trigger.from);
			To = trigger.transform.TransformPoint(trigger.to);
			Logger.Log("User Location x " + tOwn.position.x + " y " + tOwn.position.y + " z " + tOwn.position.z);
			Logger.Log("From x " + From.x + " y " + From.y + " z " + From.z);
			Logger.Log("Velocity " + trigger.velocity);
			tOwn.position = From;
			fSpeed = trigger.velocity;
			Velocity = To - From;
			fMaxDistance = Velocity.magnitude;
			Logger.Log("MaxDistance " + fMaxDistance);
			fMoveDistance = 0f;
			Velocity.Normalize();
			if (fMaxDistance > 0f)
			{
				float num = Mathf.Atan2(Velocity.x, Velocity.z) + (float)Math.PI;
				while (!(num <= (float)Math.PI * 2f))
				{
					num -= (float)Math.PI * 2f;
				}
				for (; !(num >= 0f); num += (float)Math.PI * 2f)
				{
				}
				tOwn.SendMessage("SetAngle", num);
			}
			ani.AvatarCallAnimation("ropedown");
			sP_CL2FE_REQ_PC_ZIPLINE sP_CL2FE_REQ_PC_ZIPLINE2 = default;
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iStX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iStY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iStZ, ref From);
			sP_CL2FE_REQ_PC_ZIPLINE2.fMovDistance = fMoveDistance;
			sP_CL2FE_REQ_PC_ZIPLINE2.fMaxDistance = fMaxDistance;
			sP_CL2FE_REQ_PC_ZIPLINE2.iAngle = (int)(tOwn.rotation.y * 180f / (float)Math.PI);
			Vector3 kVec = new Vector3(tOwn.position.x, tOwn.position.y, tOwn.position.z);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ZIPLINE2.iX, ref sP_CL2FE_REQ_PC_ZIPLINE2.iY, ref sP_CL2FE_REQ_PC_ZIPLINE2.iZ, ref kVec);
			sP_CL2FE_REQ_PC_ZIPLINE2.fVX = Velocity.x;
			sP_CL2FE_REQ_PC_ZIPLINE2.fVY = Velocity.y;
			sP_CL2FE_REQ_PC_ZIPLINE2.fVZ = Velocity.z;
			sP_CL2FE_REQ_PC_ZIPLINE2.bDown = 0;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRollMax = 30;
			sP_CL2FE_REQ_PC_ZIPLINE2.iRoll = 0;
			sP_CL2FE_REQ_PC_ZIPLINE2.iSpeed = (int)(fSpeed * 100f);
			cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ZIPLINE)), 318767167, sP_CL2FE_REQ_PC_ZIPLINE2);
			fOldTime = 0f;
			thirdmove.SetMoveType(cnAvatarStatus.MoveType.EpZipline);
		}
		recEvent.iReturn = 1;
	}
}
