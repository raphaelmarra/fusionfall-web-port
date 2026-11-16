using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class cnWarHead : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated156 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated765
		{
			internal GameObject _003C644_003AGO_003E;
		}

		internal int _003C157_003AiNum_003E;

		internal AssetBundleRequest _003C157_003Arequest_003E;

		internal cnWarHead _003C157_003A_003C_003ETHIS_003E;

		internal float _003C157_003Ascale_003E;

		internal bool _003C157_003AbRoot_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated765 _003C157_003Ascope644_003E;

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

		public _003C_003Ec__CompilerGenerated156(int _0024PC, cnWarHead parent)
		{
			this._0024PC = _0024PC;
			_003C157_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C157_003Arequest_003E = EffectController.PreloadEffect(_003C157_003AiNum_003E);
					if (_003C157_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C157_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 643;
					_003C157_003Ascope644_003E = new _003C_003Ec__CompilerGenerated765();
					_003C157_003Ascope644_003E._003C644_003AGO_003E = EffectController.InstantiateEffect(_003C157_003AiNum_003E, _003C157_003A_003C_003ETHIS_003E.transform.position, _003C157_003A_003C_003ETHIS_003E.transform.rotation);
					if ((bool)_003C157_003Ascope644_003E._003C644_003AGO_003E)
					{
						(_003C157_003Ascope644_003E._003C644_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C157_003Ascale_003E);
						if (_003C157_003AbRoot_003E)
						{
							_003C157_003Ascope644_003E._003C644_003AGO_003E.transform.parent = _003C157_003A_003C_003ETHIS_003E.transform;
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

	private const int iLayerMask = 268434687;

	public float fheadradius = 0.2f;

	private int iBulletID;

	private float fDurationTime;

	private int iTargetMode;

	private float fSpeed;

	private int iID;

	private Vector3 kVelocity;

	private float fStartTime;

	private float fVelZ;

	private ItemElement itemdata;

	private SkillElement skilldata;

	private int iCrashType;

	private bool bOther;

	private bool bCrashFlag;

	public cnWarHeadContainer pParent;

	public void InitInfo(sWarheadInfo info)
	{
		fStartTime = Time.time;
		bOther = info.bOther;
		bCrashFlag = false;
		if (info.iSkillID == 0)
		{
			itemdata = (ItemElement)TableContainer.GetTableData(25, 0, info.iType);
			fDurationTime = 0.1f * (float)itemdata.m_iDurationTime;
			Logger.Log("Max Time is :" + fDurationTime);
			iTargetMode = itemdata.m_iTargetMode;
			if (info.bWpnBoost)
			{
				iBulletID = itemdata.m_iEffect2;
			}
			else
			{
				iBulletID = itemdata.m_iEffect1;
			}
			fSpeed = CoordUtil.Distance_SToC(itemdata.m_iAtkRange);
			if (iTargetMode == 6)
			{
				fVelZ = 0.1f * ((float)itemdata.m_iDeliverTime * 5f);
			}
			iCrashType = 0;
		}
		else
		{
			skilldata = (SkillElement)TableContainer.GetTableData(12, 0, info.iSkillID);
			fDurationTime = 3f;
			if (skilldata.m_iEffectType == 2)
			{
				iTargetMode = 5;
				fSpeed = 10f;
				fDurationTime = 2f;
			}
			else if (skilldata.m_iEffectType == 3)
			{
				iTargetMode = 6;
				fSpeed = 8f;
				fDurationTime = 3f;
				fVelZ = 7f;
			}
			if (skilldata.m_iTargetType == 1)
			{
				iCrashType = 0;
			}
			else if (skilldata.m_iTargetType == 2)
			{
				iCrashType = 1;
			}
		}
		iID = info.iID;
		transform.position = info.kStartPos;
		kVelocity = info.kToPos - info.kStartPos;
		kVelocity.Normalize();
		BulletElement tableData = BulletContainer.GetTableData(iBulletID);
		StartCoroutine(LoadEffect(tableData.m_iParticleScript, tableData.m_fBulletModelScale, bRoot: true));
		float y = (Mathf.Atan2(kVelocity.x, kVelocity.z) + 3.14f) * 180f / 3.14f;
		transform.rotation = Quaternion.Euler(0f, y, 0f);
	}

	private IEnumerator LoadEffect(int iNum, float scale, bool bRoot)
	{
		_ = 642;
		_003C_003Ec__CompilerGenerated156 obj = new _003C_003Ec__CompilerGenerated156(0, this);
		obj._003C157_003Ascale_003E = scale;
		obj._003C157_003AbRoot_003E = bRoot;
		obj._003C157_003AiNum_003E = iNum;
		return obj;
	}

	private void Start()
	{
		fStartTime = Time.time;
	}

	private void CrashEffect(Transform tr)
	{
		if (bCrashFlag)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		bCrashFlag = true;
		BulletElement tableData = BulletContainer.GetTableData(iBulletID);
		if ((bool)pParent)
		{
			pParent.StartCoroutine(pParent.LoadEffect(tableData.m_iSuccScript, base.transform.position, tableData.m_fSuccModelScale));
			if (tableData.m_strSuccSound.Length > 0 && tableData.m_strSuccSound.IndexOf("...") == -1 && tableData.m_strSuccSound.IndexOf("\"") == -1)
			{
				SoundUtil.PlaySoundAtPoint("sound/" + tableData.m_strSuccSound + ".wav", base.transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
			}
		}
		if (!bOther)
		{
			float num = 0f;
			if (skilldata != null)
			{
				sP_CL2FE_REQ_NANO_SKILL_USE sP_CL2FE_REQ_NANO_SKILL_USE2 = new sP_CL2FE_REQ_NANO_SKILL_USE
				{
					iBulletID = (sbyte)iID
				};
				ArrayList arrayList = new ArrayList();
				Vector3 kVec = base.transform.position;
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1, ref sP_CL2FE_REQ_NANO_SKILL_USE2.iArg2, ref sP_CL2FE_REQ_NANO_SKILL_USE2.iArg3, ref kVec);
				if (skilldata.m_iEffectTarget == 1)
				{
					Status status = tr.GetComponent(typeof(Status)) as Status;
					if ((bool)status)
					{
						if (skilldata.m_iTargetType == 1 && status.iType == 3 && status.iTeam > 1)
						{
							sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt = 1;
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status.iID;
							arrayList.Add(status.iID);
						}
						else if (skilldata.m_iTargetType == 2 && status.iType == 2 && status.iTeam == 1)
						{
							sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt = 1;
							sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1 = status.iID;
							arrayList.Add(status.iID);
						}
						else if (skilldata.m_iTargetType == 3 && status.iType == 2 && status.iTeam != 1)
						{
						}
					}
				}
				else if (skilldata.m_iEffectTarget != 2 && skilldata.m_iEffectTarget != 5)
				{
					if (skilldata.m_iEffectTarget == 3)
					{
						ArrayList arrayList2 = new ArrayList();
						if (skilldata.m_iTargetType == 1)
						{
							cnEvent cnEvent2 = new cnEvent(4, 8);
							cnEvent2[0] = arrayList2;
							cnEvent2[1] = (float)skilldata.m_iEffectAngle;
							cnEvent2[2] = CoordUtil.Distance_SToC(skilldata.m_iEffectRange);
							cnEvent2[3] = base.transform;
							cnEvent.SendEvent(cnEvent2);
							foreach (Transform item in arrayList2)
							{
								Status status2 = item.GetComponent(typeof(Status)) as Status;
								if ((bool)status2 && status2.iTeam > 1)
								{
									arrayList.Add(status2.iID);
								}
							}
						}
						else if (skilldata.m_iTargetType == 2)
						{
							cnEvent cnEvent3 = new cnEvent(5, 5);
							cnEvent3[0] = arrayList2;
							cnEvent3[1] = (float)skilldata.m_iEffectAngle;
							cnEvent3[2] = CoordUtil.Distance_SToC(skilldata.m_iEffectRange);
							cnEvent3[3] = transform;
							cnEvent.SendEvent(cnEvent3);
							foreach (Transform item2 in arrayList2)
							{
								Status status3 = item2.GetComponent(typeof(Status)) as Status;
								if ((bool)status3 && status3.iTeam == 1)
								{
									arrayList.Add(status3.iID);
								}
							}
						}
						else if (skilldata.m_iTargetType == 3)
						{
							cnEvent cnEvent4 = new cnEvent(5, 5);
							cnEvent4[0] = arrayList2;
							cnEvent4[1] = (float)skilldata.m_iEffectAngle;
							cnEvent4[2] = CoordUtil.Distance_SToC(skilldata.m_iEffectRange);
							cnEvent4[3] = transform;
							cnEvent.SendEvent(cnEvent4);
							foreach (Transform item3 in arrayList2)
							{
								Status status4 = item3.GetComponent(typeof(Status)) as Status;
								if ((bool)status4 && status4.iTeam == 1)
								{
									arrayList.Add(status4.iID);
								}
							}
						}
					}
					else if (skilldata.m_iEffectTarget == 4)
					{
						num = CoordUtil.Distance_SToC(skilldata.m_iEffectRange);
						if (skilldata.m_iTargetType == 1)
						{
							cnEvent cnEvent5 = new cnEvent(4, 4);
							cnEvent5[0] = transform.position;
							cnEvent5[1] = num;
							cnEvent.SendEvent(cnEvent5);
							foreach (Transform value in cnEvent5.ValueList)
							{
								Status status5 = value.GetComponent(typeof(Status)) as Status;
								if ((bool)status5 && status5.iTeam > 1)
								{
									arrayList.Add(status5.iID);
								}
							}
						}
						else if (skilldata.m_iTargetType == 2)
						{
							cnEvent cnEvent6 = new cnEvent(5, 3);
							cnEvent6[0] = transform.position;
							cnEvent6[1] = num;
							cnEvent.SendEvent(cnEvent6);
							foreach (Transform value2 in cnEvent6.ValueList)
							{
								Status status6 = value2.GetComponent(typeof(Status)) as Status;
								if ((bool)status6 && status6.iTeam == 1)
								{
									arrayList.Add(status6.iID);
								}
							}
						}
						else if (skilldata.m_iTargetType == 3)
						{
							cnEvent cnEvent7 = new cnEvent(5, 3);
							cnEvent7[0] = transform.position;
							cnEvent7[1] = num;
							cnEvent.SendEvent(cnEvent7);
							foreach (Transform value3 in cnEvent7.ValueList)
							{
								Status status7 = value3.GetComponent(typeof(Status)) as Status;
								if ((bool)status7 && status7.iTeam == 1)
								{
									arrayList.Add(status7.iID);
								}
							}
						}
						Vector3 kVec2 = transform.position;
						CoordUtil.ClientToServer(ref sP_CL2FE_REQ_NANO_SKILL_USE2.iArg1, ref sP_CL2FE_REQ_NANO_SKILL_USE2.iArg2, ref sP_CL2FE_REQ_NANO_SKILL_USE2.iArg3, ref kVec2);
					}
				}
				if (arrayList.Count > 0)
				{
					sP_CL2FE_REQ_NANO_SKILL_USE2.iTargetCnt = arrayList.Count;
					csSocketData csSocketData2 = new csSocketData();
					csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_SKILL_USE)) + 4 * arrayList.Count, 318767121);
					csSocketData2.SetStruct(sP_CL2FE_REQ_NANO_SKILL_USE2, 0);
					for (int i = 0; i < arrayList.Count; i++)
					{
						int num2 = (int)arrayList[i];
						csSocketData2.SetStruct(num2, Marshal.SizeOf(typeof(sP_CL2FE_REQ_NANO_SKILL_USE)) + 4 * i);
					}
					cnEvent cnEvent8 = new cnEvent(3, 2);
					cnEvent8[0] = csSocketData2;
					cnEvent.SendEvent(cnEvent8);
				}
			}
			else if (itemdata != null)
			{
				sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2 = new sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT
				{
					iBulletID = (sbyte)iID
				};
				Vector3 kVec3 = transform.position;
				CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2.iX, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2.iY, ref sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2.iZ, ref kVec3);
				bool flag = false;
				cnEvent cnEvent9 = new cnEvent(5, 10);
				cnEvent.SendEvent(cnEvent9);
				Transform transform7 = (Transform)cnEvent9[0];
				if ((bool)transform7)
				{
					cnAvatarAttack cnAvatarAttack2 = transform7.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
					if ((bool)cnAvatarAttack2)
					{
						flag = cnAvatarAttack2.bEnableAttackPC;
					}
				}
				csSocketData csSocketData3 = new csSocketData();
				cnEvent cnEvent10 = new cnEvent(4, 5);
				cnEvent10[0] = kVec3;
				cnEvent10[1] = CoordUtil.Distance_SToC(itemdata.m_iEffectArea);
				cnEvent.SendEvent(cnEvent10);
				cnEvent cnEvent11 = new cnEvent();
				if (flag)
				{
					cnEvent11 = new cnEvent(5, 3);
					cnEvent11[0] = kVec3;
					cnEvent11[1] = CoordUtil.Distance_SToC(itemdata.m_iEffectArea);
					cnEvent.SendEvent(cnEvent11);
					sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2.iTargetCnt = cnEvent10.GetCount() + cnEvent11.GetCount();
				}
				else
				{
					sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2.iTargetCnt = cnEvent10.GetCount();
				}
				csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT)) + sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2.iTargetCnt * 4 * 2, 318767133);
				csSocketData3.SetStruct(sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2, 0);
				for (int j = 0; j < cnEvent10.GetCount(); j++)
				{
					Transform transform8 = (Transform)cnEvent10[j];
					if (!(transform8 == null))
					{
						pParent.StartCoroutine(pParent.LoadEffect(tableData.m_iSuccScript, transform8.position + Vector3.up, tableData.m_fSuccModelScale * 0.5f));
						Status status8 = transform8.GetComponent(typeof(Status)) as Status;
						csSocketData3.SetStruct(status8.iID, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT)) + 4 * j * 2);
						int num3 = 4;
						csSocketData3.SetStruct(num3, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT)) + 4 * (j * 2 + 1));
					}
				}
				if (flag)
				{
					for (int k = cnEvent10.GetCount(); k < sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT2.iTargetCnt; k++)
					{
						Transform transform9 = (Transform)cnEvent11[k - cnEvent10.GetCount()];
						if (!(transform9 == null))
						{
							pParent.StartCoroutine(pParent.LoadEffect(tableData.m_iSuccScript, transform9.position + Vector3.up, tableData.m_fSuccModelScale * 0.5f));
							Status status9 = transform9.GetComponent(typeof(Status)) as Status;
							csSocketData3.SetStruct(status9.iID, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT)) + 4 * k * 2);
							int num4 = 1;
							csSocketData3.SetStruct(num4, Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ROCKET_STYLE_HIT)) + 4 * (k * 2 + 1));
						}
					}
				}
				cnEvent cnEvent12 = new cnEvent(3, 2);
				cnEvent12[0] = csSocketData3;
				cnEvent.SendEvent(cnEvent12);
			}
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	private void Update()
	{
		if (Time.time - fStartTime > fDurationTime)
		{
			Logger.Log("Auto Crash");
			CrashEffect(null);
			return;
		}
		RaycastHit hitInfo;
		if (iTargetMode == 5 && !bOther)
		{
			if (Physics.Raycast(base.transform.position, kVelocity, out hitInfo, fSpeed * Time.deltaTime + fheadradius, 268434687))
			{
				CrashEffect(null);
			}
		}
		else if (iTargetMode == 6)
		{
			Vector3 direction = kVelocity * fSpeed;
			direction.y = fVelZ;
			float magnitude = direction.magnitude;
			direction.Normalize();
			if (Physics.Raycast(base.transform.position, direction, out hitInfo, magnitude * Time.deltaTime + fheadradius, 268434687))
			{
				kVelocity.x += hitInfo.normal.x;
				kVelocity.z += hitInfo.normal.z;
				kVelocity.Normalize();
				fVelZ = hitInfo.normal.y * Mathf.Abs(fVelZ) * 0.8f;
			}
		}
		if (iTargetMode == 5)
		{
			base.transform.position += kVelocity * fSpeed * Time.deltaTime;
			if (bOther)
			{
				return;
			}
			if (skilldata != null)
			{
				Transform tr = null;
				int num = 0;
				if (iCrashType == 0)
				{
					cnEvent cnEvent2 = new cnEvent(4, 5);
					cnEvent2[0] = base.transform.position;
					cnEvent2[1] = fheadradius;
					cnEvent.SendEvent(cnEvent2);
					num = cnEvent2.GetCount();
					if (num > 0)
					{
						tr = (Transform)cnEvent2[0];
					}
				}
				else if (iCrashType == 1)
				{
					cnEvent cnEvent3 = new cnEvent(5, 3);
					cnEvent3[0] = base.transform.position;
					cnEvent3[1] = fheadradius;
					cnEvent.SendEvent(cnEvent3);
					num = cnEvent3.GetCount();
					if (num > 0)
					{
						tr = (Transform)cnEvent3[0];
					}
				}
				if (num > 0)
				{
					CrashEffect(tr);
				}
			}
			else
			{
				if (itemdata == null)
				{
					return;
				}
				if (iCrashType == 0)
				{
					cnEvent cnEvent4 = new cnEvent(4, 5);
					cnEvent4[0] = base.transform.position;
					cnEvent4[1] = fheadradius;
					cnEvent.SendEvent(cnEvent4);
					if (cnEvent4.GetCount() > 0)
					{
						CrashEffect((Transform)cnEvent4[0]);
						return;
					}
				}
				bool flag = false;
				cnEvent cnEvent5 = new cnEvent(5, 10);
				cnEvent.SendEvent(cnEvent5);
				Transform transform = (Transform)cnEvent5[0];
				if ((bool)transform)
				{
					cnAvatarAttack cnAvatarAttack2 = transform.GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
					if ((bool)cnAvatarAttack2)
					{
						flag = cnAvatarAttack2.bEnableAttackPC;
					}
				}
				if (flag)
				{
					cnEvent cnEvent6 = new cnEvent(5, 3);
					cnEvent6[0] = base.transform.position;
					cnEvent6[1] = fheadradius;
					cnEvent.SendEvent(cnEvent6);
					if (cnEvent6.GetCount() > 0)
					{
						CrashEffect((Transform)cnEvent6[0]);
					}
				}
			}
		}
		else
		{
			fVelZ -= Time.deltaTime * 9.8f;
			Vector3 vector = kVelocity * fSpeed;
			vector.y = fVelZ;
			base.transform.position += vector * Time.deltaTime;
			if (!bOther && skilldata == null && itemdata == null)
			{
			}
		}
	}
}
