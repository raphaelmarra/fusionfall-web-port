using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NanoContainer : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated144 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated714
		{
			internal GameObject _003C595_003AGO_003E;
		}

		internal int _003C145_003AiNum_003E;

		internal AssetBundleRequest _003C145_003Arequest_003E;

		internal Vector3 _003C145_003Apos_003E;

		internal Quaternion _003C145_003AqR_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated714 _003C145_003Ascope595_003E;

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

		public _003C_003Ec__CompilerGenerated144(int _0024PC)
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
					_003C145_003Arequest_003E = EffectController.PreloadEffect(_003C145_003AiNum_003E);
					if (_003C145_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C145_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 584;
					_003C145_003Ascope595_003E = new _003C_003Ec__CompilerGenerated714();
					_003C145_003Ascope595_003E._003C595_003AGO_003E = EffectController.InstantiateEffect(_003C145_003AiNum_003E, _003C145_003Apos_003E, _003C145_003AqR_003E);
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated145 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated715
		{
			internal GameObject _003C596_003AGO_003E;
		}

		internal int _003C146_003AiNum_003E;

		internal AssetBundleRequest _003C146_003Arequest_003E;

		internal Vector3 _003C146_003Apos_003E;

		internal Quaternion _003C146_003AqR_003E;

		internal int _003C146_003AiPriority_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated715 _003C146_003Ascope596_003E;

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

		public _003C_003Ec__CompilerGenerated145(int _0024PC)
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
					_003C146_003Arequest_003E = EffectController.PreloadEffect(_003C146_003AiNum_003E);
					if (_003C146_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C146_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 585;
					_003C146_003Ascope596_003E = new _003C_003Ec__CompilerGenerated715();
					_003C146_003Ascope596_003E._003C596_003AGO_003E = EffectController.InstantiateEffect(_003C146_003AiNum_003E, _003C146_003Apos_003E, _003C146_003AqR_003E, _003C146_003AiPriority_003E);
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated146 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated716
		{
			internal AssetLoader.ResultHolder _003C597_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated717
		{
			internal GameObject _003C598_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated718
		{
			internal SoundShotManager _003C599_003Asm_003E;
		}

		internal NanoContainer _003C147_003A_003C_003ETHIS_003E;

		internal AnimationEventHandler _003C147_003Ahandle_003E;

		internal string _003C147_003Aname_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated718 _003C147_003Ascope599_003E;

		internal _003C_003Ec__CompilerGenerated717 _003C147_003Ascope598_003E;

		internal _003C_003Ec__CompilerGenerated716 _003C147_003Ascope597_003E;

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

		public _003C_003Ec__CompilerGenerated146(int _0024PC, NanoContainer parent)
		{
			this._0024PC = _0024PC;
			_003C147_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C147_003Ahandle_003E = _003C147_003A_003C_003ETHIS_003E.pCurNanoAnimation.pModel.GetComponent(typeof(AnimationEventHandler)) as AnimationEventHandler;
					if ((bool)_003C147_003Ahandle_003E && (bool)_003C147_003Ahandle_003E.currentVO && _003C147_003Ahandle_003E.currentVO.GetComponent<AudioSource>().isPlaying)
					{
						_0024current = new WaitForSeconds(_003C147_003Ahandle_003E.currentVO.GetComponent<AudioSource>().clip.length - _003C147_003Ahandle_003E.currentVO.GetComponent<AudioSource>().time);
						_0024PC = 1;
						break;
					}
					goto case 1;
				case 1:
					_ = 586;
					_003C147_003Ascope597_003E = new _003C_003Ec__CompilerGenerated716();
					_003C147_003Ascope597_003E._003C597_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C147_003Aname_003E, typeof(AudioClip), _003C147_003Ascope597_003E._003C597_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					if (_003C147_003Ascope597_003E._003C597_003Arh_003E.result == null)
					{
						_0024PC = -1;
					}
					else
					{
						_ = 587;
						_003C147_003Ascope598_003E = new _003C_003Ec__CompilerGenerated717();
						_003C147_003Ascope598_003E._003C598_003Ago_003E = new GameObject("VOSound " + _003C147_003Aname_003E);
						_003C147_003Ascope598_003E._003C598_003Ago_003E.AddComponent(typeof(AudioSource));
						_003C147_003Ascope598_003E._003C598_003Ago_003E.tag = "VoiceSound";
						_003C147_003Ascope598_003E._003C598_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
						_003C147_003Ascope598_003E._003C598_003Ago_003E.GetComponent<AudioSource>().loop = false;
						_003C147_003Ascope598_003E._003C598_003Ago_003E.AddComponent(typeof(SoundShotManager));
						_003C147_003Ascope598_003E._003C598_003Ago_003E.transform.position = _003C147_003A_003C_003ETHIS_003E.transform.position;
						_003C147_003Ascope598_003E._003C598_003Ago_003E.GetComponent<AudioSource>().volume = cnOption.soundOption.GetVOVolume();
						Compat25.SetRolloffFactor(_003C147_003Ascope598_003E._003C598_003Ago_003E.GetComponent<AudioSource>(), 0.1f);
						_003C147_003Ascope598_003E._003C598_003Ago_003E.GetComponent<AudioSource>().clip = (AudioClip)_003C147_003Ascope597_003E._003C597_003Arh_003E.result;
						_003C147_003Ascope598_003E._003C598_003Ago_003E.GetComponent<AudioSource>().Play();
						_ = 588;
						_003C147_003Ascope599_003E = new _003C_003Ec__CompilerGenerated718();
						_003C147_003Ascope599_003E._003C599_003Asm_003E = _003C147_003Ascope598_003E._003C598_003Ago_003E.GetComponent(typeof(SoundShotManager)) as SoundShotManager;
						if ((bool)_003C147_003Ascope599_003E._003C599_003Asm_003E)
						{
							_003C147_003Ascope599_003E._003C599_003Asm_003E.bPlay = true;
						}
						SoundUtil.IncSndCount(_003C147_003Ascope598_003E._003C598_003Ago_003E);
						_0024PC = -1;
					}
					goto default;
				default:
					return false;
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

	public Transform m_pNanoPrefab;

	public Transform m_pCurNano;

	private NanoMoveController pCurNanoMove;

	private NanoAnimation pCurNanoAnimation;

	private Status pCurNanoStatus;

	public int m_iNanoSkill;

	public int m_iNanoID;

	public int m_iStamina;

	public string SkillName;

	private void Start()
	{
	}

	public void SetCurrentStamina(int iStamina)
	{
		if ((bool)pCurNanoStatus)
		{
			pCurNanoStatus.iCurHP = iStamina;
			m_iStamina = iStamina;
		}
	}

	public void SetCurrentStamina(int iID, int iStamina)
	{
		if ((bool)pCurNanoStatus && pCurNanoStatus.iID == iID)
		{
			pCurNanoStatus.iCurHP = iStamina;
			m_iStamina = iStamina;
		}
	}

	public int GetStyle()
	{
		if ((bool)pCurNanoStatus)
		{
			return pCurNanoStatus.iStyle;
		}
		return -1;
	}

	public void SkillAnimation()
	{
		if ((bool)pCurNanoAnimation)
		{
			pCurNanoAnimation.Skill();
		}
	}

	public IEnumerator LoadEffect(int iNum, Vector3 pos, Quaternion qR)
	{
		_ = 581;
		_003C_003Ec__CompilerGenerated144 obj = new _003C_003Ec__CompilerGenerated144(0);
		obj._003C145_003AqR_003E = qR;
		obj._003C145_003AiNum_003E = iNum;
		obj._003C145_003Apos_003E = pos;
		return obj;
	}

	public IEnumerator LoadEffectPriority(int iNum, Vector3 pos, Quaternion qR, int iPriority)
	{
		_ = 582;
		_003C_003Ec__CompilerGenerated145 obj = new _003C_003Ec__CompilerGenerated145(0);
		obj._003C146_003AiPriority_003E = iPriority;
		obj._003C146_003Apos_003E = pos;
		obj._003C146_003AqR_003E = qR;
		obj._003C146_003AiNum_003E = iNum;
		return obj;
	}

	private IEnumerator VOLoad(string name)
	{
		_ = 583;
		_003C_003Ec__CompilerGenerated146 obj = new _003C_003Ec__CompilerGenerated146(0, this);
		obj._003C147_003Aname_003E = name;
		return obj;
	}

	public void AddNano(sNanoInfo Info)
	{
		Status status = GetComponent(typeof(Status)) as Status;
		status.iStyle = -1;
		m_iNanoSkill = 0;
		m_iNanoID = Info.iNanoID;
		m_iStamina = 0;
		if (Info.iNanoID == -1)
		{
			if (m_pCurNano == null)
			{
				return;
			}
			if ((bool)pCurNanoMove && pCurNanoMove.m_pStringData != null && SoundUtil.IsPlayable(transform.position))
			{
				int num = UnityEngine.Random.Range(0, 3) + 1;
				cnEvent cnEvent2 = new cnEvent(1, 2);
				cnEvent2[0] = pCurNanoMove.m_pTable.m_iNanoName;
				cnEvent2[1] = null;
				cnEvent.SendEvent(cnEvent2);
				StartCoroutine(VOLoad("sound/" + (string)cnEvent2[0] + "_NanDismiss0" + num + ".wav"));
			}
			if (m_pCurNano != null)
			{
				cnOwnAvatarStatus cnOwnAvatarStatus2 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
				if (cnOwnAvatarStatus2 != null)
				{
					StartCoroutine(LoadEffect(10, m_pCurNano.position, m_pCurNano.rotation));
				}
				else
				{
					StartCoroutine(LoadEffectPriority(10, m_pCurNano.position, m_pCurNano.rotation, 2));
				}
				m_pCurNano.SendMessage("Hide");
			}
			pCurNanoStatus = null;
			pCurNanoAnimation = null;
			pCurNanoMove = null;
		}
		else if (Info.iNanoID == 0)
		{
			if (m_pCurNano != null)
			{
				m_pCurNano.SendMessage("Withdraw");
			}
			pCurNanoStatus = null;
			pCurNanoAnimation = null;
			pCurNanoMove = null;
		}
		else
		{
			if (m_pCurNano != null)
			{
				UnityEngine.Object.Destroy(m_pCurNano.gameObject);
			}
			m_iNanoSkill = Info.iNanoSkillID;
			m_iStamina = Info.iNanoStamina;
			m_pCurNano = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)m_pNanoPrefab, transform.position, transform.rotation);
			pCurNanoMove = m_pCurNano.GetComponent(typeof(NanoMoveController)) as NanoMoveController;
			pCurNanoAnimation = m_pCurNano.GetComponent(typeof(NanoAnimation)) as NanoAnimation;
			pCurNanoStatus = m_pCurNano.GetComponent(typeof(Status)) as Status;
			pCurNanoMove.SetType(Info);
			cnOwnAvatarStatus cnOwnAvatarStatus3 = GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			if (cnOwnAvatarStatus3 != null)
			{
				pCurNanoMove.SetParent(transform, 0);
			}
			else
			{
				pCurNanoMove.SetParent(transform, 2);
			}
			pCurNanoMove.Call();
			if ((bool)status)
			{
				status.iStyle = pCurNanoMove.m_pTable.m_iStyle;
			}
		}
	}

	public void SetEmote(int iAni)
	{
		if ((bool)m_pCurNano)
		{
			pCurNanoAnimation.SetEmote(iAni);
		}
	}

	public void SetPassiveSkill(bool bPassive)
	{
		if (pCurNanoMove == null)
		{
			return;
		}
		NanoTableScript nanoTableScript = (NanoTableScript)TableContainer.GetTable(9);
		if (pCurNanoMove.m_pTable.m_iTune[0] > 0 && pCurNanoMove.m_pTable.m_iTune[0] <= nanoTableScript.m_pNanoTuneStringData.Length)
		{
			NanoTuneElement nanoTuneElement = nanoTableScript.m_pNanoTuneData[pCurNanoMove.m_pTable.m_iTune[0]];
			if (nanoTuneElement.m_iSkillID == m_iNanoSkill)
			{
				SkillName = nanoTableScript.m_pNanoTuneStringData[nanoTuneElement.m_iTuneName].m_strName;
				if (bPassive)
				{
					pCurNanoAnimation.iPassiveSkill = 11;
				}
				pCurNanoAnimation.iSkillAni = 11;
			}
		}
		if (pCurNanoMove.m_pTable.m_iTune[1] > 0 && pCurNanoMove.m_pTable.m_iTune[1] <= nanoTableScript.m_pNanoTuneStringData.Length)
		{
			NanoTuneElement nanoTuneElement2 = nanoTableScript.m_pNanoTuneData[pCurNanoMove.m_pTable.m_iTune[1]];
			if (nanoTuneElement2.m_iSkillID == m_iNanoSkill)
			{
				SkillName = nanoTableScript.m_pNanoTuneStringData[nanoTuneElement2.m_iTuneName].m_strName;
				if (bPassive)
				{
					pCurNanoAnimation.iPassiveSkill = 12;
				}
				pCurNanoAnimation.iSkillAni = 12;
			}
		}
		if (pCurNanoMove.m_pTable.m_iTune[2] <= 0 || pCurNanoMove.m_pTable.m_iTune[2] > nanoTableScript.m_pNanoTuneStringData.Length)
		{
			return;
		}
		NanoTuneElement nanoTuneElement3 = nanoTableScript.m_pNanoTuneData[pCurNanoMove.m_pTable.m_iTune[2]];
		if (nanoTuneElement3.m_iSkillID == m_iNanoSkill)
		{
			SkillName = nanoTableScript.m_pNanoTuneStringData[nanoTuneElement3.m_iTuneName].m_strName;
			if (bPassive)
			{
				pCurNanoAnimation.iPassiveSkill = 13;
			}
			pCurNanoAnimation.iSkillAni = 13;
		}
	}

	public NanoElement GetNanoTable()
	{
		if ((bool)m_pCurNano)
		{
			return pCurNanoMove.m_pTable;
		}
		return null;
	}

	public void RPSDamage(int iType)
	{
		if (!(m_pCurNano == null) && !(pCurNanoAnimation == null))
		{
			switch (iType)
			{
			case 1:
				pCurNanoAnimation.Tie();
				SoundUtil.PlaySoundAtPoint("sound/TieEffect.wav", transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
				break;
			case 2:
				pCurNanoAnimation.Win();
				SoundUtil.PlaySoundAtPoint("sound/WinEffect.wav", transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
				break;
			case 3:
				pCurNanoAnimation.Lose();
				SoundUtil.PlaySoundAtPoint("sound/LoseEffect.wav", transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
				break;
			}
		}
	}

	public void MapLoadComplet()
	{
		if (pCurNanoMove != null)
		{
			pCurNanoMove.RePos();
		}
	}

	private void Update()
	{
	}

	public void ForceUpdate()
	{
		if (pCurNanoMove != null)
		{
			pCurNanoMove.ForceUpdate();
		}
	}
}
