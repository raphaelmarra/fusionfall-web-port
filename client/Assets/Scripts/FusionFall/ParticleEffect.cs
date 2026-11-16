using UnityEngine;

public class ParticleEffect : MonoBehaviour
{
	private float fStartTime;

	public float m_fMaxTime;

	private void Start()
	{
		fStartTime = Time.time;
	}

	public void Create(Transform pRoot, int iParticle, float fScale, float fMaxTime)
	{
		Transform transform = (Transform)Resources.Load("Effects/Effect" + iParticle, typeof(Transform));
		if (transform == null)
		{
			transform = (Transform)Resources.Load("Effects/succSampleEffect", typeof(Transform));
		}
		base.transform.position = pRoot.position;
		base.transform.rotation = pRoot.rotation;
		Transform transform2 = base.transform;
		Vector3 localScale = new Vector3(fScale, fScale, fScale);
		transform2.localScale = localScale;
		Transform transform3 = (Transform)Object.Instantiate((Object)transform, pRoot.position, pRoot.rotation);
		transform3.parent = base.transform;
		base.transform.parent = pRoot;
		m_fMaxTime = fMaxTime;
	}

	public void Create(Vector3 pos, int iParticle, float fScale, float fMaxTime)
	{
		Transform transform = (Transform)Resources.Load("Effects/Effect" + iParticle, typeof(Transform));
		if (transform == null)
		{
			transform = (Transform)Resources.Load("Effects/SuccSampleEffect", typeof(Transform));
		}
		base.transform.position = pos;
		Transform transform2 = base.transform;
		Vector3 localScale = new Vector3(fScale, fScale, fScale);
		transform2.localScale = localScale;
		Transform transform3 = (Transform)Object.Instantiate((Object)transform, pos, Quaternion.identity);
		transform3.parent = base.transform;
		m_fMaxTime = fMaxTime;
	}

	public void Create(Transform pRoot, Vector3 pos, int iParticle, float fScale, float fMaxTime)
	{
		Transform transform = (Transform)Resources.Load("Effects/Effect" + iParticle, typeof(Transform));
		if (transform == null)
		{
			transform = (Transform)Resources.Load("Effects/SuccSampleEffect", typeof(Transform));
		}
		base.transform.position = pRoot.position + pos;
		base.transform.rotation = pRoot.rotation;
		Transform transform2 = base.transform;
		Vector3 localScale = new Vector3(fScale, fScale, fScale);
		transform2.localScale = localScale;
		Transform transform3 = (Transform)Object.Instantiate((Object)transform, pRoot.position + pos, pRoot.rotation);
		transform3.parent = base.transform;
		base.transform.parent = pRoot;
		m_fMaxTime = fMaxTime;
	}

	private void Update()
	{
		if (!(Time.time - fStartTime > m_fMaxTime))
		{
			return;
		}
		Component componentInChildren = gameObject.GetComponentInChildren(typeof(ParticleEmitter));
		ParticleEmitter val = (ParticleEmitter)(object)((componentInChildren is ParticleEmitter) ? componentInChildren : null);
		if ((Object)(object)val != null)
		{
			val.emit = false;
			if (val.particleCount == 0)
			{
				Object.Destroy(gameObject);
			}
		}
	}
}
