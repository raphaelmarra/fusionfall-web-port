using System;
using UnityEngine;

public class ParticleEmitterController : MonoBehaviour
{
	public enum EmitterType
	{
		GEN_POINT,
		GEN_INVPOINT,
		GEN_PLANE,
		GEN_XPLANEDONUT,
		GEN_ZPLANEDONUT,
		GEN_YPLANEDONUT,
		GEN_INV_XPLANEDONUT,
		GEN_INV_ZPLANEDONUT,
		GEN_INV_YPLANEDONUT,
		GEN_INV_XPLANEDONUT2,
		GEN_INV_ZPLANEDONUT2,
		GEN_INV_YPLANEDONUT2,
		GEN_TRAIL
	}

	public enum BillboardType
	{
		NORMAL_BB,
		YZ_BB,
		XZ_BB,
		XY_BB,
		X_BB,
		Y_BB,
		Z_BB,
		YZ_BB2,
		XZ_BB2,
		XY_BB2,
		X_BB2,
		Y_BB2,
		Z_BB2
	}

	private enum D3DBLENDOP
	{
		ADD = 1,
		SUBTRACT = 2,
		D3DBLENDOP_REVSUBTRACT = 3,
		MIN = 4,
		MAX = 5,
		D3DBLENDOP_FORCE_DWORD = int.MaxValue
	}

	public enum D3DBLEND
	{
		Zero = 1,
		One,
		Srccolor,
		Invsrccolor,
		Srcalpha,
		Invsrcalpha,
		Destalpha,
		Invdestalpha,
		Destcolor,
		Invdestcolor,
		MaxSize
	}

	public int priority;

	public string particleName;

	public bool emit = true;

	[HideInInspector]
	public Vector3 velocity;

	[HideInInspector]
	public Vector3 position;

	public EmitterType m_iGenType;

	public float numberPerGeneration;

	public float generationsPerSecond;

	public float randomPosition;

	public float randomAngle;

	public float randomVelocity;

	public float randomTime;

	public float lifeTime;

	public Vector3 initVelocity;

	public Vector3 plane;

	public float totalParticleCount;

	public float initialSize;

	public Rect[] textureKeys;

	private float timer = 2f;

	public bool bTimer;

	private void OnEnable()
	{
		EffectController.currentParticleCount += totalParticleCount;
	}

	private void OnDisable()
	{
		EffectController.currentParticleCount -= totalParticleCount;
	}

	private void Update()
	{
		if (!bTimer)
		{
			return;
		}
		if (timer + Time.deltaTime * generationsPerSecond < 1f)
		{
			timer += Time.deltaTime * generationsPerSecond;
			return;
		}
		timer = 0f;
		if (emit)
		{
			Component component = GetComponent(typeof(ParticleRenderer));
			if ((bool)((component is ParticleRenderer) ? component : null))
			{
				EmitParticlesHandler();
			}
		}
	}

	private void EmitParticlesHandler()
	{
		for (int i = 0; !((float)i >= numberPerGeneration); i++)
		{
			ConfigureParticleSettings();
			if ((bool)(UnityEngine.Object)(object)((Component)this).GetComponent<ParticleEmitter>())
			{
				((Component)this).GetComponent<ParticleEmitter>().Emit(transform.position + position, transform.TransformDirection(velocity), initialSize, lifeTime, Color.white);
			}
		}
	}

	public void ConformToScale(float scale)
	{
		Component component = GetComponent(typeof(ParticleRenderer));
		if ((bool)((component is ParticleRenderer) ? component : null))
		{
			Component component2 = GetComponent(typeof(ParticleRenderer));
			if (((ParticleRenderer)((component2 is ParticleRenderer) ? component2 : null)).widthCurve.length > 0)
			{
				Component component3 = GetComponent(typeof(ParticleRenderer));
				Keyframe[] keys = ((ParticleRenderer)((component3 is ParticleRenderer) ? component3 : null)).widthCurve.keys;
				for (int i = 0; i < keys.Length; i++)
				{
					keys[i].value *= scale;
				}
				Component component4 = GetComponent(typeof(ParticleRenderer));
				((ParticleRenderer)((component4 is ParticleRenderer) ? component4 : null)).widthCurve = new AnimationCurve(keys);
				Component component5 = GetComponent(typeof(ParticleRenderer));
				keys = ((ParticleRenderer)((component5 is ParticleRenderer) ? component5 : null)).heightCurve.keys;
				for (int j = 0; j < keys.Length; j++)
				{
					keys[j].value *= scale;
				}
				Component component6 = GetComponent(typeof(ParticleRenderer));
				((ParticleRenderer)((component6 is ParticleRenderer) ? component6 : null)).heightCurve = new AnimationCurve(keys);
				return;
			}
		}
		initialSize *= scale;
	}

	private void Start()
	{
		if ((bool)((Component)this).GetComponent<Renderer>())
		{
			((Component)this).GetComponent<Renderer>().enabled = true;
		}
	}

	public void SetupUVTiles()
	{
		if (textureKeys.Length != 0)
		{
			Component component = GetComponent(typeof(ParticleRenderer));
			if ((bool)((component is ParticleRenderer) ? component : null))
			{
				Component component2 = GetComponent(typeof(ParticleRenderer));
				((ParticleRenderer)((component2 is ParticleRenderer) ? component2 : null)).uvTiles = textureKeys;
			}
		}
	}

	private void ConfigureParticleSettings()
	{
		if ((UnityEngine.Object)(object)((Component)this).GetComponent<ParticleEmitter>() != null)
		{
			((Component)this).GetComponent<ParticleEmitter>().minEnergy = lifeTime;
			((Component)this).GetComponent<ParticleEmitter>().maxEnergy = lifeTime;
		}
		position = Vector3.zero;
		if (m_iGenType == EmitterType.GEN_PLANE)
		{
			position.x = (UnityEngine.Random.value - 0.5f) * plane.x;
			position.y = (UnityEngine.Random.value - 0.5f) * plane.y;
			position.z = (UnityEngine.Random.value - 0.5f) * plane.z;
		}
		else if (m_iGenType == EmitterType.GEN_POINT || m_iGenType == EmitterType.GEN_TRAIL)
		{
			position = UnityEngine.Random.onUnitSphere;
			float num = UnityEngine.Random.value * randomPosition;
			position *= num;
		}
		else if (m_iGenType == EmitterType.GEN_INVPOINT)
		{
			position = UnityEngine.Random.onUnitSphere;
			position *= randomPosition;
		}
		else if (m_iGenType == EmitterType.GEN_XPLANEDONUT || m_iGenType == EmitterType.GEN_INV_XPLANEDONUT || m_iGenType == EmitterType.GEN_INV_XPLANEDONUT2)
		{
			float num2 = (plane.z - plane.x) * UnityEngine.Random.value;
			Vector3 normalized = ((Vector3)UnityEngine.Random.insideUnitCircle).normalized;
			Vector3 vector = new Vector3(0f, normalized.x, normalized.y);
			position = vector * plane.x + vector * num2;
		}
		else if (m_iGenType == EmitterType.GEN_YPLANEDONUT || m_iGenType == EmitterType.GEN_INV_YPLANEDONUT || m_iGenType == EmitterType.GEN_INV_YPLANEDONUT2)
		{
			Vector3 normalized2 = ((Vector3)UnityEngine.Random.insideUnitCircle).normalized;
			float num3 = (plane.z - plane.x) * UnityEngine.Random.value;
			Vector3 vector2 = new Vector3(normalized2.x, 0f, normalized2.y);
			position = vector2 * plane.x + vector2 * num3;
		}
		else if (m_iGenType == EmitterType.GEN_ZPLANEDONUT || m_iGenType == EmitterType.GEN_INV_ZPLANEDONUT || m_iGenType == EmitterType.GEN_INV_ZPLANEDONUT2)
		{
			float num4 = (plane.z - plane.x) * UnityEngine.Random.value;
			Vector3 normalized3 = ((Vector3)UnityEngine.Random.insideUnitCircle).normalized;
			Vector3 vector3 = new Vector3(normalized3.x, normalized3.y, 0f);
			position = vector3 * plane.x + vector3 * num4;
		}
		if (m_iGenType == EmitterType.GEN_INVPOINT || m_iGenType == EmitterType.GEN_INV_XPLANEDONUT || m_iGenType == EmitterType.GEN_INV_YPLANEDONUT || m_iGenType == EmitterType.GEN_INV_ZPLANEDONUT)
		{
			velocity = (-position).normalized;
		}
		else if (m_iGenType == EmitterType.GEN_INV_XPLANEDONUT2 || m_iGenType == EmitterType.GEN_INV_YPLANEDONUT2 || m_iGenType == EmitterType.GEN_INV_ZPLANEDONUT2)
		{
			velocity = position.normalized;
		}
		else
		{
			velocity = Vector3.zero;
		}
		Vector3 one = Vector3.one;
		one.x = (UnityEngine.Random.value * 2f - 1f) * randomAngle * (float)Math.PI;
		one.y = (UnityEngine.Random.value * 2f - 1f) * randomAngle * (float)Math.PI;
		one.z = (UnityEngine.Random.value * 2f - 1f) * randomAngle * (float)Math.PI;
		Quaternion quaternion = Quaternion.Euler(one.x * 57.29578f, one.y * 57.29578f, one.z * 57.29578f);
		one = quaternion * initVelocity;
		if (Mathf.Abs(initVelocity.x) < 0.01f)
		{
			ref Vector3 reference = ref velocity;
			reference = new Vector3(velocity.x + one.x * initVelocity.x, velocity.y, velocity.z);
		}
		else
		{
			ref Vector3 reference2 = ref velocity;
			reference2 = new Vector3(velocity.x + one.x, velocity.y, velocity.z);
		}
		if (Mathf.Abs(initVelocity.y) < 0.01f)
		{
			ref Vector3 reference3 = ref velocity;
			reference3 = new Vector3(velocity.x, velocity.y + one.y * initVelocity.y, velocity.z);
		}
		else
		{
			ref Vector3 reference4 = ref velocity;
			reference4 = new Vector3(velocity.x, velocity.y + one.y, velocity.z);
		}
		if (Mathf.Abs(initVelocity.z) < 0.01f)
		{
			ref Vector3 reference5 = ref velocity;
			reference5 = new Vector3(velocity.x, velocity.y, velocity.z + one.z * initVelocity.z);
		}
		else
		{
			ref Vector3 reference6 = ref velocity;
			reference6 = new Vector3(velocity.x, velocity.y, velocity.z + one.z);
		}
		velocity *= UnityEngine.Random.value * 2f * (1f - randomVelocity);
	}
}
