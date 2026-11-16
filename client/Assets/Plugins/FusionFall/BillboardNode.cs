using UnityEngine;

public class BillboardNode : MonoBehaviour
{
	public enum BillboardMode
	{
		Camera,
		Up,
		RigidCamera,
		Center,
		RigidCenter
	}

	private static Quaternion cameraRotation;

	private static Quaternion upRotation;

	private static int lastFrameCount = -1;

	public BillboardMode mode;

	private void Start()
	{
		if (Camera.main == null)
		{
			enabled = false;
		}
	}

	private void UpdateRotations()
	{
		if ((bool)Camera.main)
		{
			cameraRotation = Camera.main.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
			Vector3 forward = Camera.main.transform.forward;
			forward.y = 0f;
			if (forward.sqrMagnitude > float.Epsilon)
			{
				upRotation = Quaternion.LookRotation(forward) * Quaternion.Euler(0f, 180f, 0f);
			}
		}
		lastFrameCount = Time.frameCount;
	}

	private void LateUpdate()
	{
		if (lastFrameCount != Time.frameCount)
		{
			UpdateRotations();
		}
		switch (mode)
		{
		case BillboardMode.Camera:
			transform.rotation = cameraRotation;
			break;
		case BillboardMode.Up:
			transform.rotation = upRotation;
			break;
		}
	}
}
