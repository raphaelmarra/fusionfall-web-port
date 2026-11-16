using UnityEngine;

public class cnSimpleCharRenderCamera : MonoBehaviour
{
	private Transform Avatar;

	public Vector3 vAngle;

	public float Distance;

	public float fHeight;

	public float fRenderInterval;

	private float fRenderTime;

	public Vector3 direction;

	public cnSimpleCharRenderCamera()
	{
		ref Vector3 reference = ref vAngle;
		reference = new Vector3(-10f, 0f, 0f);
		vAngle = vAngle;
		Distance = 2.3f;
		fHeight = 0.8f;
		fRenderInterval = 0.1f;
		direction = Vector3.forward;
	}

	public void SetAvatar(Transform tr)
	{
		Avatar = tr;
		if (tr != null)
		{
			Vector3 position = Avatar.position + Avatar.rotation * direction * Distance;
			transform.position = position;
			transform.LookAt(Avatar);
			position = transform.position;
			position.y += fHeight;
			transform.position = position;
			Logger.Log("kvec x: " + position.x + " y: " + position.y + " z: " + position.z);
		}
	}

	private void Awake()
	{
		fRenderTime = Time.time;
	}

	private void Start()
	{
		((Component)this).GetComponent<Camera>().fieldOfView = 45f;
	}

	private void Update()
	{
		if (!(Avatar == null))
		{
			Vector3 position = Avatar.position + Quaternion.Euler(vAngle) * direction * Distance;
			transform.position = position;
			transform.LookAt(Avatar);
			position = transform.position;
			position.y += fHeight;
			transform.position = position;
		}
	}
}
