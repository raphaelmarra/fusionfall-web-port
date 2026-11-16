using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EffectEmitterController : MonoBehaviour
{
	[Serializable]
	public class EffectKey
	{
		public GameObject particlePrefab;

		public ParticleEmitterController particle;

		public ScriptKey[] scriptKeys;
	}

	[Serializable]
	public class ScriptKey
	{
		public float time;

		public Vector3 translate;

		public int genType;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated28 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated153
		{
			internal float _003C154_003Astart_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated154
		{
			internal ArrayList _003C155_003AkeysToRemove_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated155
		{
			internal int _003C156_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated156
		{
			internal EffectKey _003C157_003Aek_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated157
		{
			internal GameObject _003C158_003Ago_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated158
		{
			internal ParticleRenderer _003C159_003Apr_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated159
		{
			internal ParticleTrailController _003C160_003Apt_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated160
		{
			internal int _003C161_003Aisize_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated161
		{
			internal int _003C162_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated162
		{
			internal int _003C163_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated163
		{
			internal EffectKey _003C164_003Aek_003E;
		}

		internal EffectEmitterController _003C29_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated157 _003C29_003Ascope158_003E;

		internal _003C_003Ec__CompilerGenerated163 _003C29_003Ascope164_003E;

		internal _003C_003Ec__CompilerGenerated154 _003C29_003Ascope155_003E;

		internal _003C_003Ec__CompilerGenerated161 _003C29_003Ascope162_003E;

		internal _003C_003Ec__CompilerGenerated158 _003C29_003Ascope159_003E;

		internal _003C_003Ec__CompilerGenerated159 _003C29_003Ascope160_003E;

		internal _003C_003Ec__CompilerGenerated155 _003C29_003Ascope156_003E;

		internal _003C_003Ec__CompilerGenerated162 _003C29_003Ascope163_003E;

		internal _003C_003Ec__CompilerGenerated156 _003C29_003Ascope157_003E;

		internal _003C_003Ec__CompilerGenerated153 _003C29_003Ascope154_003E;

		internal _003C_003Ec__CompilerGenerated160 _003C29_003Ascope161_003E;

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

		public _003C_003Ec__CompilerGenerated28(int _0024PC, EffectEmitterController parent)
		{
			this._0024PC = _0024PC;
			_003C29_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C29_003A_003C_003ETHIS_003E.enabled = false;
					_003C29_003A_003C_003ETHIS_003E.timer = 0f;
					goto case 1;
				case 1:
					if (!(Combiner.ms_CombineMeshesTime <= Combiner.kMaximumCombinerTimePerFrame))
					{
						_0024current = 0;
						_0024PC = 1;
						break;
					}
					_ = 144;
					_003C29_003Ascope154_003E = new _003C_003Ec__CompilerGenerated153();
					_003C29_003Ascope154_003E._003C154_003Astart_003E = Time.realtimeSinceStartup;
					if (_003C29_003A_003C_003ETHIS_003E.nifObject != null)
					{
						_003C29_003A_003C_003ETHIS_003E.go = UnityEngine.Object.Instantiate((UnityEngine.Object)_003C29_003A_003C_003ETHIS_003E.nifObject, _003C29_003A_003C_003ETHIS_003E.transform.position, _003C29_003A_003C_003ETHIS_003E.transform.rotation) as GameObject;
						_003C29_003A_003C_003ETHIS_003E.go.GetComponent<Animation>().wrapMode = WrapMode.Loop;
						_003C29_003A_003C_003ETHIS_003E.go.transform.parent = _003C29_003A_003C_003ETHIS_003E.transform;
						_003C29_003A_003C_003ETHIS_003E.go.transform.localScale = Vector3.one;
						_003C29_003A_003C_003ETHIS_003E.SetChildLayer(_003C29_003A_003C_003ETHIS_003E.go.transform, _003C29_003A_003C_003ETHIS_003E.gameObject.layer);
					}
					_003C29_003Ascope154_003E._003C154_003Astart_003E = Time.realtimeSinceStartup - _003C29_003Ascope154_003E._003C154_003Astart_003E;
					Combiner.ms_CombineMeshesTime += _003C29_003Ascope154_003E._003C154_003Astart_003E;
					_ = 145;
					_003C29_003Ascope155_003E = new _003C_003Ec__CompilerGenerated154();
					_003C29_003Ascope155_003E._003C155_003AkeysToRemove_003E = new ArrayList();
					_ = 146;
					_003C29_003Ascope156_003E = new _003C_003Ec__CompilerGenerated155();
					_003C29_003Ascope156_003E._003C156_003Ai_003E = 0;
					goto IL_05c3;
				case 2:
					if (!(Combiner.ms_CombineMeshesTime <= Combiner.kMaximumCombinerTimePerFrame))
					{
						_0024current = 0;
						_0024PC = 2;
						break;
					}
					_003C29_003Ascope154_003E._003C154_003Astart_003E = Time.realtimeSinceStartup;
					_ = 147;
					_003C29_003Ascope157_003E = new _003C_003Ec__CompilerGenerated156();
					_003C29_003Ascope157_003E._003C157_003Aek_003E = _003C29_003A_003C_003ETHIS_003E.particles[_003C29_003Ascope156_003E._003C156_003Ai_003E];
					if (_003C29_003Ascope157_003E._003C157_003Aek_003E.particlePrefab != null && EffectController.AllowParticleEffect(_003C29_003A_003C_003ETHIS_003E.priority))
					{
						_ = 148;
						_003C29_003Ascope158_003E = new _003C_003Ec__CompilerGenerated157();
						_003C29_003Ascope158_003E._003C158_003Ago_003E = UnityEngine.Object.Instantiate((UnityEngine.Object)_003C29_003Ascope157_003E._003C157_003Aek_003E.particlePrefab, _003C29_003A_003C_003ETHIS_003E.transform.position, _003C29_003A_003C_003ETHIS_003E.transform.rotation) as GameObject;
						_003C29_003Ascope158_003E._003C158_003Ago_003E.transform.parent = _003C29_003A_003C_003ETHIS_003E.transform;
						_003C29_003Ascope158_003E._003C158_003Ago_003E.transform.localScale = _003C29_003A_003C_003ETHIS_003E.transform.localScale;
						_ = 149;
						_003C29_003Ascope159_003E = new _003C_003Ec__CompilerGenerated158();
						_003C_003Ec__CompilerGenerated158 obj = _003C29_003Ascope159_003E;
						Component component = _003C29_003Ascope158_003E._003C158_003Ago_003E.GetComponent(typeof(ParticleRenderer));
						obj._003C159_003Apr_003E = (ParticleRenderer)(object)((component is ParticleRenderer) ? component : null);
						_003C29_003Ascope157_003E._003C157_003Aek_003E.particle = _003C29_003Ascope158_003E._003C158_003Ago_003E.GetComponent(typeof(ParticleEmitterController)) as ParticleEmitterController;
						if ((bool)_003C29_003Ascope157_003E._003C157_003Aek_003E.particle)
						{
							_003C29_003Ascope157_003E._003C157_003Aek_003E.particle.emit = _003C29_003Ascope157_003E._003C157_003Aek_003E.scriptKeys[0].genType != 0;
							if (_003C29_003A_003C_003ETHIS_003E.maxTimer > 0f && (bool)(UnityEngine.Object)(object)_003C29_003Ascope159_003E._003C159_003Apr_003E && _003C29_003Ascope159_003E._003C159_003Apr_003E.uvAnimationCycles > 100f)
							{
								Debug.LogError("This shouldnt happen. This effect is a static effect type. Meaning the effect is supposed to be constantly emitted in one place withut being moved. This is reserved to effects found inside maps, not effects that gets instantitated runtime by other means. Check particleImporter.cs:L573 for details");
							}
							if (_003C29_003A_003C_003ETHIS_003E.conformToScale)
							{
								_003C29_003Ascope157_003E._003C157_003Aek_003E.particle.ConformToScale(_003C29_003A_003C_003ETHIS_003E.transform.localScale.x);
							}
							_003C29_003Ascope157_003E._003C157_003Aek_003E.particle.SetupUVTiles();
							_ = 150;
							_003C29_003Ascope160_003E = new _003C_003Ec__CompilerGenerated159();
							_003C29_003Ascope160_003E._003C160_003Apt_003E = _003C29_003Ascope158_003E._003C158_003Ago_003E.GetComponent(typeof(ParticleTrailController)) as ParticleTrailController;
							if ((bool)_003C29_003Ascope160_003E._003C160_003Apt_003E)
							{
								_003C29_003Ascope160_003E._003C160_003Apt_003E.fHeight = _003C29_003A_003C_003ETHIS_003E.transform.localScale.x * _003C29_003Ascope157_003E._003C157_003Aek_003E.particle.initialSize;
								_003C29_003Ascope160_003E._003C160_003Apt_003E.trailLength = (int)_003C29_003Ascope157_003E._003C157_003Aek_003E.particle.numberPerGeneration;
								_003C29_003Ascope160_003E._003C160_003Apt_003E.fTimes = _003C29_003A_003C_003ETHIS_003E.TrailTimes;
								_003C29_003Ascope160_003E._003C160_003Apt_003E.Init();
							}
						}
						_003C29_003Ascope158_003E._003C158_003Ago_003E.transform.localPosition = _003C29_003Ascope157_003E._003C157_003Aek_003E.scriptKeys[0].translate;
					}
					else
					{
						_003C29_003Ascope155_003E._003C155_003AkeysToRemove_003E.Add(_003C29_003Ascope157_003E._003C157_003Aek_003E);
					}
					_003C29_003Ascope154_003E._003C154_003Astart_003E = Time.realtimeSinceStartup - _003C29_003Ascope154_003E._003C154_003Astart_003E;
					Combiner.ms_CombineMeshesTime += _003C29_003Ascope154_003E._003C154_003Astart_003E;
					_003C29_003Ascope156_003E._003C156_003Ai_003E++;
					goto IL_05c3;
				default:
					{
						return false;
					}
					IL_05c3:
					if (_003C29_003Ascope156_003E._003C156_003Ai_003E < _003C29_003A_003C_003ETHIS_003E.particles.Length)
					{
						goto case 2;
					}
					_ = 151;
					_003C29_003Ascope161_003E = new _003C_003Ec__CompilerGenerated160();
					_003C29_003Ascope161_003E._003C161_003Aisize_003E = _003C29_003Ascope155_003E._003C155_003AkeysToRemove_003E.Count;
					_ = 152;
					_003C29_003Ascope162_003E = new _003C_003Ec__CompilerGenerated161();
					_003C29_003Ascope162_003E._003C162_003Ai_003E = 0;
					while (_003C29_003Ascope162_003E._003C162_003Ai_003E < _003C29_003Ascope161_003E._003C161_003Aisize_003E)
					{
						_003C29_003A_003C_003ETHIS_003E.RemoveEffectKey((EffectKey)_003C29_003Ascope155_003E._003C155_003AkeysToRemove_003E[_003C29_003Ascope162_003E._003C162_003Ai_003E]);
						_003C29_003Ascope162_003E._003C162_003Ai_003E++;
					}
					_ = 153;
					_003C29_003Ascope163_003E = new _003C_003Ec__CompilerGenerated162();
					_003C29_003Ascope163_003E._003C163_003Ai_003E = 0;
					while (_003C29_003Ascope163_003E._003C163_003Ai_003E < _003C29_003A_003C_003ETHIS_003E.particles.Length)
					{
						_ = 154;
						_003C29_003Ascope164_003E = new _003C_003Ec__CompilerGenerated163();
						_003C29_003Ascope164_003E._003C164_003Aek_003E = _003C29_003A_003C_003ETHIS_003E.particles[_003C29_003Ascope163_003E._003C163_003Ai_003E];
						if ((bool)_003C29_003Ascope164_003E._003C164_003Aek_003E.particle)
						{
							_003C29_003Ascope164_003E._003C164_003Aek_003E.particle.bTimer = true;
						}
						_003C29_003Ascope163_003E._003C163_003Ai_003E++;
					}
					_003C29_003A_003C_003ETHIS_003E.enabled = !_003C29_003A_003C_003ETHIS_003E.disableUpdate;
					_0024PC = -1;
					goto default;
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

	public int priority;

	public string effectName;

	public bool disableUpdate;

	public bool conformToScale;

	public float maxTimer = 1f;

	private float timer;

	public float longestLifeTime;

	public float TrailTimes = 0.25f;

	public GameObject nifObject;

	public EffectKey[] particles;

	public GameObject go;

	private void SetChildLayer(Transform tr, int layer)
	{
		tr.gameObject.layer = layer;
		foreach (Transform item in tr)
		{
			SetChildLayer(item, layer);
		}
	}

	public void SetParticleScale(float fScale)
	{
		transform.localScale = Vector3.one * fScale;
		conformToScale = true;
	}

	private IEnumerator Start()
	{
		_ = 143;
		_003C_003Ec__CompilerGenerated28 obj = new _003C_003Ec__CompilerGenerated28(0, this);
		return obj;
	}

	private void RemoveEffectKey(EffectKey ek)
	{
		int num = 0;
		EffectKey[] array = new EffectKey[particles.Length - 1];
		for (int i = 0; i < particles.Length; i++)
		{
			if (particles[i] != ek)
			{
				array[i - num] = particles[i];
			}
			else
			{
				num++;
			}
		}
		particles = array;
	}

	private void Update()
	{
		timer += Time.deltaTime;
		if (timer > maxTimer && maxTimer > 0f)
		{
			for (int i = 0; i < particles.Length; i++)
			{
				if ((bool)particles[i].particle)
				{
					particles[i].particle.emit = false;
				}
			}
			if (go != null)
			{
				UnityEngine.Object.Destroy(go);
			}
			if (timer > maxTimer + longestLifeTime)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			return;
		}
		float num = maxTimer;
		if (num < 0f)
		{
			num = -1f * maxTimer;
		}
		if (timer > num)
		{
			timer -= num;
		}
		for (int j = 0; j < particles.Length; j++)
		{
			int num2 = 0;
			ScriptKey scriptKey = particles[j].scriptKeys[0];
			for (int k = 0; k < particles[j].scriptKeys.Length - 1; k++)
			{
				if (particles[j].scriptKeys[k].time * num < timer)
				{
					scriptKey = particles[j].scriptKeys[k + 1];
					num2 = k + 1;
				}
			}
			if (num2 != 0)
			{
				ScriptKey scriptKey2 = particles[j].scriptKeys[num2 - 1];
				float time = scriptKey2.time;
				float time2 = scriptKey.time;
				float num3 = (timer / num - time) / (time2 - time);
				if ((bool)particles[j].particle)
				{
					particles[j].particle.emit = scriptKey2.genType != 0;
					particles[j].particle.transform.localPosition = scriptKey2.translate + (scriptKey.translate - scriptKey2.translate) * num3;
				}
			}
			else if (scriptKey != null && (bool)particles[j].particle)
			{
				particles[j].particle.transform.localPosition = scriptKey.translate;
				particles[j].particle.emit = scriptKey.genType != 0;
			}
		}
	}
}
