using UnityEngine;

public class cnCharRenderCamera : MonoBehaviour
{
	private Transform Avatar;

	public string TargetName = "Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck";

	public Vector3 vAngle;

	private Transform pTarget;

	public float Distance;

	public float fHeight;

	public cnCharRenderCamera()
	{
		ref Vector3 reference = ref vAngle;
		reference = new Vector3(0f, -20f, 0f);
		vAngle = vAngle;
		Distance = 0.5f;
		fHeight = 0.2f;
		base._002Ector();
	}

	public void SetAvatar(Transform tr)
	{
		Avatar = tr;
		cnAvatarStatus cnAvatarStatus2 = Avatar.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		if ((bool)cnAvatarStatus2)
		{
			Transform model = cnAvatarStatus2.Model;
			pTarget = model.Find(TargetName);
		}
	}

	private void OnEnable()
	{
		((Component)this).camera.enabled = false;
	}

	private void Awake()
	{
	}

	private void LateUpdate()
	{
		if (!(Avatar == null))
		{
			Vector3 position = ((!pTarget) ? (Avatar.position + Avatar.rotation * Quaternion.Euler(vAngle) * Vector3.forward * Distance) : (pTarget.position + Avatar.rotation * Quaternion.Euler(vAngle) * Vector3.forward * Distance));
			transform.position = position;
			if ((bool)pTarget)
			{
				transform.LookAt(pTarget);
			}
			else
			{
				transform.LookAt(Avatar);
			}
			position = transform.position;
			position.y += fHeight;
			transform.position = position;
		}
	}
}
