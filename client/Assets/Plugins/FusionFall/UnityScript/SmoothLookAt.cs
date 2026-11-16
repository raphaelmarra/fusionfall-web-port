using System;
using UnityEngine;

[Serializable]
[AddComponentMenu("Camera-Control/Smooth Look At")]
public class SmoothLookAt : MonoBehaviour
{
	public Transform target;

	public float damping;

	public bool smooth;

	public SmoothLookAt()
	{
		damping = 6f;
		smooth = true;
	}

	public void LateUpdate()
	{
		if ((bool)target)
		{
			if (smooth)
			{
				Quaternion b = Quaternion.LookRotation(target.position - transform.position);
				transform.rotation = Quaternion.Slerp(transform.rotation, b, Time.deltaTime * damping);
			}
			else
			{
				transform.LookAt(target);
			}
		}
	}

	public void Start()
	{
		if ((bool)((Component)this).GetComponent<Rigidbody>())
		{
			((Component)this).GetComponent<Rigidbody>().freezeRotation = true;
		}
	}

	public void Main()
	{
	}
}
