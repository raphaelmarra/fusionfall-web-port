using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated39
		{
			internal GameObject _003C40_003AGO_003E;
		}

		internal int _003C2_003Aid_003E;

		internal AssetBundleRequest _003C2_003Arequest_003E;

		internal Transform _003C2_003ApRoot_003E;

		internal AnimationEventHandler _003C2_003A_003C_003ETHIS_003E;

		internal Quaternion _003C2_003Aq_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated39 _003C2_003Ascope40_003E;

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

		public _003C_003Ec__CompilerGenerated1(int _0024PC, AnimationEventHandler parent)
		{
			this._0024PC = _0024PC;
			_003C2_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C2_003Arequest_003E = EffectController.PreloadEffect(_003C2_003Aid_003E);
					if (_003C2_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C2_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 5;
					_003C2_003Ascope40_003E = new _003C_003Ec__CompilerGenerated39();
					_003C2_003Ascope40_003E._003C40_003AGO_003E = EffectController.InstantiateEffect(_003C2_003Aid_003E, _003C2_003ApRoot_003E.position, _003C2_003ApRoot_003E.rotation);
					if (_003C2_003A_003C_003ETHIS_003E.gameObject == null)
					{
						_0024PC = -1;
						break;
					}
					if (_003C2_003ApRoot_003E == null)
					{
						_0024PC = -1;
						break;
					}
					if ((bool)_003C2_003Ascope40_003E._003C40_003AGO_003E)
					{
						if (_003C2_003A_003C_003ETHIS_003E.currentEffect != null && _003C2_003A_003C_003ETHIS_003E.currentEffect.name == _003C2_003Ascope40_003E._003C40_003AGO_003E.name)
						{
							UnityEngine.Object.Destroy(_003C2_003A_003C_003ETHIS_003E.currentEffect);
						}
						_003C2_003A_003C_003ETHIS_003E.currentEffect = _003C2_003Ascope40_003E._003C40_003AGO_003E;
						_003C2_003A_003C_003ETHIS_003E.currentEffect.transform.parent = _003C2_003ApRoot_003E;
						_003C2_003A_003C_003ETHIS_003E.currentEffect.transform.localRotation = _003C2_003Aq_003E;
						_003C2_003A_003C_003ETHIS_003E.SetChildLayer(_003C2_003A_003C_003ETHIS_003E.currentEffect.transform, _003C2_003A_003C_003ETHIS_003E.gameObject.layer);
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated40
		{
			internal GameObject _003C41_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated41
		{
			internal SoundShotManager _003C42_003Asm_003E;
		}

		internal AssetLoader.ResultHolder _003C3_003Arh_003E;

		internal string _003C3_003Aname_003E;

		internal AnimationEventHandler _003C3_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated41 _003C3_003Ascope42_003E;

		internal _003C_003Ec__CompilerGenerated40 _003C3_003Ascope41_003E;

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

		public _003C_003Ec__CompilerGenerated2(int _0024PC, AnimationEventHandler parent)
		{
			this._0024PC = _0024PC;
			_003C3_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C3_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C3_003Aname_003E, typeof(AudioClip), _003C3_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C3_003Arh_003E.result == null)
					{
						Logger.Log("Load Fail : " + _003C3_003Aname_003E);
						_0024PC = -1;
						break;
					}
					_ = 6;
					_003C3_003Ascope41_003E = new _003C_003Ec__CompilerGenerated40();
					_003C3_003Ascope41_003E._003C41_003Ago_003E = new GameObject("SFXSound " + _003C3_003Aname_003E);
					_003C3_003Ascope41_003E._003C41_003Ago_003E.AddComponent(typeof(AudioSource));
					_003C3_003Ascope41_003E._003C41_003Ago_003E.tag = "SFXSound";
					_003C3_003Ascope41_003E._003C41_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
					_003C3_003Ascope41_003E._003C41_003Ago_003E.GetComponent<AudioSource>().loop = false;
					_ = 7;
					_003C3_003Ascope42_003E = new _003C_003Ec__CompilerGenerated41();
					_003C3_003Ascope42_003E._003C42_003Asm_003E = _003C3_003Ascope41_003E._003C41_003Ago_003E.AddComponent(typeof(SoundShotManager)) as SoundShotManager;
					_003C3_003Ascope41_003E._003C41_003Ago_003E.transform.position = _003C3_003A_003C_003ETHIS_003E.transform.position;
					_003C3_003Ascope41_003E._003C41_003Ago_003E.GetComponent<AudioSource>().volume = cnOption.soundOption.GetSFXVolume();
					Compat25.SetRolloffFactor(_003C3_003Ascope41_003E._003C41_003Ago_003E.GetComponent<AudioSource>(), 0.1f);
					_003C3_003Ascope41_003E._003C41_003Ago_003E.GetComponent<AudioSource>().clip = (AudioClip)_003C3_003Arh_003E.result;
					_003C3_003Ascope41_003E._003C41_003Ago_003E.GetComponent<AudioSource>().Play();
					_003C3_003Ascope42_003E._003C42_003Asm_003E.bPlay = true;
					SoundUtil.IncSndCount(_003C3_003Ascope41_003E._003C41_003Ago_003E);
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
	private class _003C_003Ec__CompilerGenerated3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated42
		{
			internal AssetLoader.ResultHolder _003C43_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated43
		{
			internal GameObject _003C44_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated44
		{
			internal SoundShotManager _003C45_003Asm_003E;
		}

		internal AnimationEventHandler _003C4_003A_003C_003ETHIS_003E;

		internal string _003C4_003Aname_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated44 _003C4_003Ascope45_003E;

		internal _003C_003Ec__CompilerGenerated43 _003C4_003Ascope44_003E;

		internal _003C_003Ec__CompilerGenerated42 _003C4_003Ascope43_003E;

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

		public _003C_003Ec__CompilerGenerated3(int _0024PC, AnimationEventHandler parent)
		{
			this._0024PC = _0024PC;
			_003C4_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					if ((bool)_003C4_003A_003C_003ETHIS_003E.currentVO && _003C4_003A_003C_003ETHIS_003E.currentVO.GetComponent<AudioSource>().isPlaying)
					{
						_0024current = new WaitForSeconds(_003C4_003A_003C_003ETHIS_003E.currentVO.GetComponent<AudioSource>().clip.length - _003C4_003A_003C_003ETHIS_003E.currentVO.GetComponent<AudioSource>().time);
						_0024PC = 1;
						break;
					}
					goto case 1;
				case 1:
					_ = 8;
					_003C4_003Ascope43_003E = new _003C_003Ec__CompilerGenerated42();
					_003C4_003Ascope43_003E._003C43_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C4_003Aname_003E, typeof(AudioClip), _003C4_003Ascope43_003E._003C43_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					if (_003C4_003Ascope43_003E._003C43_003Arh_003E.result == null)
					{
						Logger.Log("Load Fail : " + _003C4_003Aname_003E);
						_0024PC = -1;
					}
					else
					{
						_ = 9;
						_003C4_003Ascope44_003E = new _003C_003Ec__CompilerGenerated43();
						_003C4_003Ascope44_003E._003C44_003Ago_003E = new GameObject("VOSound " + _003C4_003Aname_003E);
						_003C4_003Ascope44_003E._003C44_003Ago_003E.AddComponent(typeof(AudioSource));
						_003C4_003Ascope44_003E._003C44_003Ago_003E.tag = "VoiceSound";
						_003C4_003Ascope44_003E._003C44_003Ago_003E.GetComponent<AudioSource>().playOnAwake = false;
						_003C4_003Ascope44_003E._003C44_003Ago_003E.GetComponent<AudioSource>().loop = false;
						_ = 10;
						_003C4_003Ascope45_003E = new _003C_003Ec__CompilerGenerated44();
						_003C4_003Ascope45_003E._003C45_003Asm_003E = _003C4_003Ascope44_003E._003C44_003Ago_003E.AddComponent(typeof(SoundShotManager)) as SoundShotManager;
						_003C4_003Ascope44_003E._003C44_003Ago_003E.transform.position = _003C4_003A_003C_003ETHIS_003E.transform.position;
						_003C4_003Ascope44_003E._003C44_003Ago_003E.GetComponent<AudioSource>().volume = cnOption.soundOption.GetVOVolume();
						Compat25.SetRolloffFactor(_003C4_003Ascope44_003E._003C44_003Ago_003E.GetComponent<AudioSource>(), 0.1f);
						_003C4_003Ascope44_003E._003C44_003Ago_003E.GetComponent<AudioSource>().clip = (AudioClip)_003C4_003Ascope43_003E._003C43_003Arh_003E.result;
						_003C4_003Ascope44_003E._003C44_003Ago_003E.GetComponent<AudioSource>().Play();
						_003C4_003Ascope45_003E._003C45_003Asm_003E.bPlay = true;
						SoundUtil.IncSndCount(_003C4_003Ascope44_003E._003C44_003Ago_003E);
						_003C4_003A_003C_003ETHIS_003E.currentVO = _003C4_003Ascope44_003E._003C44_003Ago_003E;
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

	public delegate void delEndAnimation(AnimationEvent aniEvent);

	public delegate bool CheckCurrentAnimation();

	public delegate void delPlayCharacterEffectPriority(int id, Transform pRoot, Quaternion q);

	public delEndAnimation pEndAnimation;

	public delEndAnimation pAttackSound;

	public CheckCurrentAnimation pIsStand;

	public CheckCurrentAnimation pIsNano;

	private Texture oldFaceTexture;

	private Material faceMaterial;

	private GameObject currentEffect;

	public GameObject currentVO;

	public delPlayCharacterEffectPriority pPlayCharacterEffectPriority;

	private void SetChildLayer(Transform tr, int layer)
	{
		tr.gameObject.layer = layer;
		foreach (Transform item in tr)
		{
			SetChildLayer(item, layer);
		}
	}

	private Transform FindObjectByName(Transform pRoot, string name)
	{
		if (string.Compare(pRoot.name, name, ignoreCase: true) == 0)
		{
			return pRoot;
		}
		for (int i = 0; i < pRoot.childCount; i++)
		{
			Transform transform = FindObjectByName(pRoot.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public void DeleteCurrentObject()
	{
		if ((bool)currentEffect)
		{
			UnityEngine.Object.Destroy(currentEffect);
		}
	}

	private IEnumerator EffectLoad(int id, Transform pRoot, Quaternion q)
	{
		_ = 2;
		_003C_003Ec__CompilerGenerated1 obj = new _003C_003Ec__CompilerGenerated1(0, this);
		obj._003C2_003ApRoot_003E = pRoot;
		obj._003C2_003Aq_003E = q;
		obj._003C2_003Aid_003E = id;
		return obj;
	}

	private IEnumerator SFXLoad(string name)
	{
		_ = 3;
		_003C_003Ec__CompilerGenerated2 obj = new _003C_003Ec__CompilerGenerated2(0, this);
		obj._003C3_003Aname_003E = name;
		return obj;
	}

	private IEnumerator VOLoad(string name)
	{
		_ = 4;
		_003C_003Ec__CompilerGenerated3 obj = new _003C_003Ec__CompilerGenerated3(0, this);
		obj._003C4_003Aname_003E = name;
		return obj;
	}

	private void PlayCharacterEffect(int id, string fileName, string root)
	{
		Transform transform = null;
		Quaternion q = Quaternion.identity;
		if (root != null)
		{
			transform = FindObjectByName(base.transform, root);
			if (transform != null)
			{
				q = Quaternion.Euler(90f, 0f, 0f);
			}
		}
		if (transform == null)
		{
			transform = base.transform;
		}
		if (pPlayCharacterEffectPriority != null)
		{
			pPlayCharacterEffectPriority(id, transform, q);
		}
		else
		{
			StartCoroutine(EffectLoad(id, transform, q));
		}
	}

	private void PlaySound(string sound)
	{
		if (!SoundUtil.IsPlayable(transform.position) || (pIsStand != null && pIsStand() && !sound.Contains("_SFX_Dance")))
		{
			return;
		}
		while (sound.Contains("(RAND:"))
		{
			int num = sound.IndexOf("(RAND:");
			string text = sound.Substring(0, num);
			string text2 = sound.Substring(num);
			num = text2.IndexOf(")");
			if (num == -1)
			{
				break;
			}
			string text3 = text2.Substring(6, num - 6);
			text2 = text2.Substring(num + 1);
			num = text3.IndexOf("-");
			if (num == -1)
			{
				break;
			}
			int minInclusive = Convert.ToInt32(text3.Substring(0, num));
			int num2 = Convert.ToInt32(text3.Substring(num + 1));
			sound = text + UnityEngine.Random.Range(minInclusive, num2 + 1) + text2;
		}
		if (pIsNano != null && pIsNano() && transform.parent != null)
		{
			if (sound.Contains("_Nan"))
			{
				StartCoroutine(VOLoad("Sound/" + sound));
			}
			else
			{
				StartCoroutine(SFXLoad("Sound/" + sound));
			}
		}
		else
		{
			StartCoroutine(SFXLoad("Sound/" + sound));
		}
	}

	private Material GetFaceMaterial()
	{
		if (faceMaterial != null)
		{
			return faceMaterial;
		}
		if ((bool)((Component)this).GetComponent<Renderer>())
		{
			Material[] materials = ((Component)this).GetComponent<Renderer>().materials;
			int num = materials.Length;
			for (int i = 0; i < num; i++)
			{
				Material material = materials[i];
				if (material.mainTexture != null && material.mainTexture.name.Contains("face") && material.name.Contains("main"))
				{
					faceMaterial = material;
					return material;
				}
			}
		}
		return null;
	}

	private void sound(AnimationEvent evt)
	{
		PlaySound(evt.data);
	}

	private void attacksound(AnimationEvent evt)
	{
		if (pAttackSound != null)
		{
			pAttackSound(evt);
		}
	}

	private void effect(AnimationEvent evt)
	{
	}

	private void particle(AnimationEvent evt)
	{
		int id = Convert.ToInt32(evt.data);
		PlayCharacterEffect(id, null, null);
	}

	private void tag_e(AnimationEvent evt)
	{
	}

	private void tag_p(AnimationEvent evt)
	{
		int num = evt.data.IndexOf(":");
		string value = evt.data.Substring(0, num);
		int id = Convert.ToInt32(value);
		string root = evt.data.Substring(num + 1);
		PlayCharacterEffect(id, null, root);
	}

	private void emote_face_on(AnimationEvent evt)
	{
		Material material = GetFaceMaterial();
		if ((bool)material)
		{
			if (oldFaceTexture == null)
			{
				oldFaceTexture = material.mainTexture;
			}
			material.mainTexture = (Texture)AssetLoader.Load("Texture/" + evt.data, typeof(Texture));
		}
	}

	private void emote_face_off(AnimationEvent evt)
	{
		Material material = GetFaceMaterial();
		if ((bool)material && (bool)oldFaceTexture)
		{
			material.mainTexture = oldFaceTexture;
			oldFaceTexture = null;
		}
	}

	private void end(AnimationEvent evt)
	{
		if (pEndAnimation != null)
		{
			pEndAnimation(evt);
		}
	}
}
