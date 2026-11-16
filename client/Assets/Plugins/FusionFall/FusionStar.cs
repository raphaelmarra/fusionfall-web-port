using UnityEngine;

public class FusionStar : MonoBehaviour
{
	private Vector3 axis = Vector3.up + Vector3.right * 0.5f;

	private float speed = 0.2f;

	private bool bPayZone;

	private void Start()
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = (Renderer)componentsInChildren[i];
			if (renderer != ((Component)this).GetComponent<Renderer>())
			{
				renderer.enabled = false;
				Transform transform = renderer.transform;
				Vector3 localPosition = new Vector3(0f, 8f, 12f);
				transform.localPosition = localPosition;
			}
		}
	}

	private void TurnOn()
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = (Renderer)componentsInChildren[i];
			if (renderer != ((Component)this).GetComponent<Renderer>())
			{
				renderer.enabled = true;
			}
		}
	}

	private void TurnOff()
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = (Renderer)componentsInChildren[i];
			if (renderer != ((Component)this).GetComponent<Renderer>())
			{
				renderer.enabled = false;
			}
		}
	}

	private void SetPayZoneFlag(bool bFlag)
	{
		bPayZone = bFlag;
	}

	private void LateUpdate()
	{
		transform.rotation = Quaternion.AngleAxis(0f, axis);
		if (bPayZone)
		{
			float num = transform.GetChild(0).localScale.x * (1f - Time.deltaTime) + 0.5f * Time.deltaTime;
			transform.GetChild(0).localScale = Vector3.one * num;
		}
		else
		{
			float num2 = transform.GetChild(0).localScale.x * (1f - Time.deltaTime) + 1f * Time.deltaTime;
			transform.GetChild(0).localScale = Vector3.one * num2;
		}
	}
}
