using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class NanoFreeTuningMode : MonoBehaviour
{
	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		ReceiveEvent,
		ReceiveNanoFreeTune,
		ReceiveNanoSkillShow,
		EndMode,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated82 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated416
		{
			internal AssetBundleRequest _003C310_003Arequest_003E;
		}

		internal NanoFreeTuningMode _003C83_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated416 _003C83_003Ascope310_003E;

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

		public _003C_003Ec__CompilerGenerated82(int _0024PC, NanoFreeTuningMode parent)
		{
			this._0024PC = _0024PC;
			_003C83_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C83_003A_003C_003ETHIS_003E.bLoaded = false;
					_ = 235;
					_003C83_003Ascope310_003E = new _003C_003Ec__CompilerGenerated416();
					_003C83_003Ascope310_003E._003C310_003Arequest_003E = EffectController.PreloadEffect(705);
					if (_003C83_003Ascope310_003E._003C310_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_007c;
				case 1:
					{
						if (!((AsynchronousOperation)_003C83_003Ascope310_003E._003C310_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_007c;
					}
					IL_007c:
					_003C83_003A_003C_003ETHIS_003E.bLoaded = true;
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

	private NpcContainer pNpcCon;

	public bool bKilledFusion;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[6];

	public CnGuiNanoFreeTuning ui;

	public int iNanoCreatePhase;

	private float fStartTimer;

	private Transform myuser;

	private Quaternion rot;

	public GameObject pNewNano;

	private Vector3 sFound;

	private bool bFound;

	private cnEvent saveevent;

	private int iNano;

	private bool bCursor;

	private bool bLoaded = true;

	private void Awake()
	{
		arrayCallFunc[2] = ReceiveEvent;
		arrayCallFunc[1] = ReceivePacket;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[3] = ReceiveNanoFreeTune;
		arrayCallFunc[4] = ReceiveNanoSkillShow;
		arrayCallFunc[5] = EndMode;
	}

	private void ReceiveNanoSkillShow(cnEvent ev)
	{
		int num = (int)ev[0];
		if (null != pNewNano)
		{
			NanoAnimation nanoAnimation = pNewNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		Screen.lockCursor = false;
		if (iNanoCreatePhase == 0 && Time.time - fStartTimer > 0.5f && bLoaded)
		{
			SoundUtil.Playsound("Nano_Creation");
			Vector3 position = sFound;
			if (!bFound)
			{
				Vector3 vector = rot * Vector3.forward;
				position += vector * 2f;
			}
			GameObject gameObject = EffectController.InstantiateEffect(705, position, rot);
			cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
			cnPlayerCamera2.RotationX = 0f;
			cnPlayerCamera2.RotationY = myuser.rotation.eulerAngles.y;
			cnPlayerCamera2.Distance = 5f;
			iNanoCreatePhase = 1;
			fStartTimer = Time.time;
		}
		if (iNanoCreatePhase == 1 && Time.time - fStartTimer > 1.2f)
		{
			GameObject manager = GlobalManager.GetManager(8);
			BulletContainer bulletContainer = manager.GetComponent(typeof(BulletContainer)) as BulletContainer;
			Vector3 kTargetPos = sFound;
			if (!bFound)
			{
				Vector3 vector2 = rot * Vector3.forward;
				kTargetPos += vector2 * 3f;
			}
			kTargetPos.y += 3f;
			BulletGenData bulletGenData = new BulletGenData();
			bulletGenData.iBulletType = 76;
			bulletGenData.m_iPriority = 0;
			bulletContainer.AddBullet(bulletGenData.iBulletType, myuser, null, kTargetPos, 0, 0, -1, bDamageNumber: false, 0, 0, bOni: true, 0);
			bulletGenData = new BulletGenData();
			bulletGenData.iBulletType = 77;
			bulletGenData.m_iPriority = 0;
			bulletContainer.AddBullet(bulletGenData.iBulletType, myuser, null, kTargetPos, 0, 0, -1, bDamageNumber: false, 0, 0, bOni: true, 0);
			iNanoCreatePhase = 2;
			fStartTimer = Time.time;
		}
		if (iNanoCreatePhase == 2 && Time.time - fStartTimer > 0.8f)
		{
			NanoAnimation nanoAnimation = pNewNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
			Vector3 position2 = sFound;
			if (!bFound)
			{
				Vector3 vector3 = rot * Vector3.forward;
				position2 += vector3 * 3f;
			}
			position2.y += 3f;
			pNewNano.transform.position = position2;
			pNewNano.transform.rotation = myuser.rotation * Quaternion.Euler(0f, 180f, 0f);
			nanoAnimation.Call();
			iNanoCreatePhase = 3;
			fStartTimer = Time.time;
		}
		if (iNanoCreatePhase == 3)
		{
			float num = Time.time - fStartTimer;
			cnPlayerCamera cnPlayerCamera3 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
			cnPlayerCamera3.RotationX -= 0.7f;
			if (cnPlayerCamera3.Distance > 0.5f)
			{
				cnPlayerCamera3.Distance -= num / 2f;
			}
			if (Time.time - fStartTimer > 0.3f)
			{
				iNanoCreatePhase = 4;
			}
		}
		if (iNanoCreatePhase == 4 && Time.time - fStartTimer > 2f)
		{
			SetCameraAngle();
			NanoAnimation nanoAnimation2 = pNewNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
			nanoAnimation2.SetStandMotion();
			ui.bShow = true;
			bCursor = Screen.lockCursor;
			Screen.lockCursor = false;
			iNanoCreatePhase = 5;
			fStartTimer = Time.time;
			if (iNano == 2)
			{
				cnFirstUseSysManager.CheckCondition(23);
			}
		}
		if (iNanoCreatePhase == 5 && Time.time - fStartTimer > 3f)
		{
			NanoAnimation nanoAnimation3 = pNewNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
			switch (UnityEngine.Random.Range(0, 2))
			{
			case 1:
				nanoAnimation3.Happy();
				break;
			case 2:
				nanoAnimation3.Sad();
				break;
			}
			fStartTimer = Time.time;
		}
		if (iNanoCreatePhase == 6)
		{
			NanoAnimation nanoAnimation4 = pNewNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
			if (Time.time - fStartTimer > ((Component)nanoAnimation4.pModel).GetComponent<Animation>()[nanoAnimation4.strCurName].length)
			{
				fStartTimer = Time.time;
				iNanoCreatePhase = 7;
				nanoAnimation4.Hide();
			}
		}
		if (iNanoCreatePhase == 7 && Time.time - fStartTimer > 1f)
		{
			ui.bGUIEnabled = true;
			ui.bShow = false;
			cnEvent cnEvent2 = new cnEvent(12, 28);
			cnEvent.SendEvent(cnEvent2);
			if (cnEvent2.iReturn == 0)
			{
				EndMode(saveevent);
			}
		}
	}

	private void SetCameraAngle()
	{
		pNewNano.transform.rotation = myuser.rotation * Quaternion.Euler(0f, 180f, 0f);
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = pNewNano.transform;
		cnEvent2[1] = myuser.rotation;
		cnEvent2[2] = 2f;
		cnEvent2[3] = 0.6f;
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		cnPlayerCamera2.SetSubTarget(cnEvent2);
		cnEvent2 = new cnEvent(2, 15);
		cnEvent2[0] = eFadeType.In;
	}

	public void ReceivePacket(cnEvent myevent)
	{
		csSocketData csSocketData2 = (csSocketData)myevent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		switch (csSocketData2.GetPacketType())
		{
		case 822083625u:
		{
			NanoAnimation nanoAnimation = pNewNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
			switch (ui.iSendSkill)
			{
			case 0:
				nanoAnimation.Skill1();
				break;
			case 1:
				nanoAnimation.Skill2();
				break;
			case 2:
				nanoAnimation.Skill3();
				break;
			}
			saveevent = myevent;
			iNanoCreatePhase = 6;
			fStartTimer = Time.time;
			cnEvent cnEvent3 = new cnEvent(2, 4, 29);
			cnEvent3[0] = 5;
			cnEvent.SendEvent(cnEvent3);
			break;
		}
		case 822083622u:
		case 822083667u:
		{
			cnEvent cnEvent2 = new cnEvent(2, 4, 29);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
			break;
		}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private IEnumerator LoadEffect()
	{
		_ = 234;
		_003C_003Ec__CompilerGenerated82 obj = new _003C_003Ec__CompilerGenerated82(0, this);
		return obj;
	}

	public void InitMode(cnEvent myEvent)
	{
		StartCoroutine(LoadEffect());
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		myuser = (Transform)cnEvent2[0];
		GameObject manager = GlobalManager.GetManager(4);
		pNpcCon = manager.GetComponent(typeof(NpcContainer)) as NpcContainer;
		ui = GetComponent(typeof(CnGuiNanoFreeTuning)) as CnGuiNanoFreeTuning;
		iNano = (int)myEvent[0];
		if (iNano == 3)
		{
			cnFirstUseSysManager.CheckCondition(52);
		}
		else if (iNano == 4)
		{
			cnFirstUseSysManager.CheckCondition(39);
		}
		else if (iNano == 5)
		{
			cnFirstUseSysManager.CheckCondition(53);
		}
		else if (iNano == 8)
		{
			cnFirstUseSysManager.CheckCondition(51);
		}
		else if (iNano == 9)
		{
			cnFirstUseSysManager.CheckCondition(49);
		}
		else if (iNano == 11)
		{
			cnFirstUseSysManager.CheckCondition(50);
		}
		ui.SetNanoInfo(iNano);
		bFound = false;
		foreach (object item in pNpcCon.member)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			Transform transform = (Transform)dictionaryEntry.Value;
			Status status = transform.GetComponent(typeof(Status)) as Status;
			if (status.iCurHP <= 0)
			{
				bFound = true;
				sFound = transform.position;
				rot = transform.rotation;
				myuser.SendMessage("SetAngleKey", sFound);
				break;
			}
		}
		if (!bFound)
		{
			sFound = myuser.position;
			rot = myuser.rotation;
		}
		sNanoInfo type = new sNanoInfo
		{
			iNanoID = iNano
		};
		if (pNewNano != null)
		{
			UnityEngine.Object.Destroy(pNewNano);
		}
		pNewNano = null;
		pNewNano = new GameObject("newNano");
		pNewNano.AddComponent(typeof(NanoAnimation));
		pNewNano.AddComponent(typeof(NanoMoveControllerClone));
		pNewNano.AddComponent(typeof(NanoMoveController));
		NanoAnimation nanoAnimation = pNewNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
		NanoMoveControllerClone nanoMoveControllerClone = pNewNano.GetComponent(typeof(NanoMoveControllerClone)) as NanoMoveControllerClone;
		nanoMoveControllerClone.SetType(type);
		NanoMoveController nanoMoveController = pNewNano.GetComponent(typeof(NanoMoveController)) as NanoMoveController;
		nanoMoveController.m_iPriority = 0;
		Transform transform2 = pNewNano.transform;
		Vector3 position = new Vector3(0f, 0f, -3000f);
		transform2.position = position;
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		Vector3 worldPosition = sFound;
		worldPosition.y++;
		cnPlayerCamera2.transform.LookAt(worldPosition);
		if (bKilledFusion)
		{
			iNanoCreatePhase = 0;
		}
		else
		{
			iNanoCreatePhase = 4;
		}
		fStartTimer = Time.time;
		cnUpsell.bUpsellUpdate = false;
	}

	public void ReceiveNanoFreeTune(cnEvent ev)
	{
		SoundUtil.Playsound("Add_Attribute");
		ui.bGUIEnabled = false;
		int num = (int)ev[0];
		sP_CL2FE_REQ_NANO_TUNE sP_CL2FE_REQ_NANO_TUNE2 = new sP_CL2FE_REQ_NANO_TUNE
		{
			iNanoID = (short)ui.curNanoInfo.iID,
			iTuneID = (short)ui.curNanoInfo.arrTuneInfo[num].iTuneNum
		};
		cnEvent cnEvent2 = new cnEvent(3, 2);
		csSocketData csSocketData2 = new csSocketData();
		csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_TUNE)), 318767120);
		csSocketData2.SetStruct(sP_CL2FE_REQ_NANO_TUNE2, 0);
		cnEvent2[0] = csSocketData2;
		cnEvent.SendEvent(cnEvent2);
	}

	public void EndMode(cnEvent ev)
	{
		cnPlayerCamera cnPlayerCamera2 = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
		cnPlayerCamera2.EndSubTarget();
		Screen.lockCursor = bCursor;
		if (pNewNano != null)
		{
			UnityEngine.Object.Destroy(pNewNano);
		}
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		bKilledFusion = false;
	}
}
