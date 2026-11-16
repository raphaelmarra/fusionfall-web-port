using UnityEngine;

public class EpDoorTrigger : EpTrigger
{
	public enum OpenType
	{
		Closed,
		SlideLeft,
		SlideRight,
		SlideUp,
		SlideBottom,
		SlideHorizontal,
		SlideVertical,
		TurnFrontOne,
		TurnBackOne,
		TurnFrontDuel,
		TurnBackDuel
	}

	public OpenType openType;

	public int leftOpenObjectIndex;

	public int rightOpenObjectIndex;

	public Transform leftObject;

	public Transform rightObject;

	public Vector3 leftObjectStartPosition = Vector3.zero;

	public Vector3 rightObjectStartPosition = Vector3.zero;

	public Vector3 leftObjectStartRotation = Vector3.zero;

	public Vector3 rightObjectStartRotation = Vector3.zero;

	private void Update()
	{
		if (activated)
		{
			OpenDoor(Time.deltaTime);
		}
		else
		{
			CloseDoor(Time.deltaTime);
		}
	}

	public void OpenDoor(float fTime)
	{
		timer += fTime;
		timer = Mathf.Clamp01(timer);
		UpdateDoor();
		if (timer == 1f)
		{
			firstStep = false;
			enabled = false;
		}
	}

	public void CloseDoor(float fTime)
	{
		timer -= fTime;
		timer = Mathf.Clamp01(timer);
		UpdateDoor();
		if (timer == 0f)
		{
			firstStep = false;
			enabled = false;
		}
	}

	private void Awake()
	{
		if ((bool)transform.parent)
		{
			EpSynchronizer epSynchronizer = transform.parent.GetComponent(typeof(EpSynchronizer)) as EpSynchronizer;
			epSynchronizer.AddEpTrigger(this);
		}
	}

	private void UpdateDoor()
	{
		if (!firstStep)
		{
			return;
		}
		if (openType == OpenType.SlideLeft)
		{
			if ((bool)leftObject)
			{
				Transform transform = leftObject;
				Vector3 vector = leftObjectStartPosition;
				Vector3 vector2 = new Vector3(-4f, 0f, 0f);
				transform.localPosition = vector + vector2 * timer;
			}
			if ((bool)rightObject)
			{
				Transform transform2 = rightObject;
				Vector3 vector3 = rightObjectStartPosition;
				Vector3 vector4 = new Vector3(-4f, 0f, 0f);
				transform2.localPosition = vector3 + vector4 * timer;
			}
		}
		if (openType == OpenType.SlideRight)
		{
			if ((bool)leftObject)
			{
				Transform transform3 = leftObject;
				Vector3 vector5 = leftObjectStartPosition;
				Vector3 vector6 = new Vector3(4f, 0f, 0f);
				transform3.localPosition = vector5 + vector6 * timer;
			}
			if ((bool)rightObject)
			{
				Transform transform4 = rightObject;
				Vector3 vector7 = rightObjectStartPosition;
				Vector3 vector8 = new Vector3(4f, 0f, 0f);
				transform4.localPosition = vector7 + vector8 * timer;
			}
		}
		if (openType == OpenType.SlideUp)
		{
			if ((bool)leftObject)
			{
				Transform transform5 = leftObject;
				Vector3 vector9 = leftObjectStartPosition;
				Vector3 vector10 = new Vector3(0f, 4f, 0f);
				transform5.localPosition = vector9 + vector10 * timer;
			}
			if ((bool)rightObject)
			{
				Transform transform6 = rightObject;
				Vector3 vector11 = rightObjectStartPosition;
				Vector3 vector12 = new Vector3(0f, 4f, 0f);
				transform6.localPosition = vector11 + vector12 * timer;
			}
		}
		if (openType == OpenType.SlideBottom)
		{
			if ((bool)leftObject)
			{
				Transform transform7 = leftObject;
				Vector3 vector13 = leftObjectStartPosition;
				Vector3 vector14 = new Vector3(0f, -4f, 0f);
				transform7.localPosition = vector13 + vector14 * timer;
			}
			if ((bool)rightObject)
			{
				Transform transform8 = rightObject;
				Vector3 vector15 = rightObjectStartPosition;
				Vector3 vector16 = new Vector3(0f, -4f, 0f);
				transform8.localPosition = vector15 + vector16 * timer;
			}
		}
		if (openType == OpenType.SlideHorizontal)
		{
			if ((bool)leftObject)
			{
				Transform transform9 = leftObject;
				Vector3 vector17 = leftObjectStartPosition;
				Vector3 vector18 = new Vector3(-4f, 0f, 0f);
				transform9.localPosition = vector17 + vector18 * timer;
			}
			if ((bool)rightObject)
			{
				Transform transform10 = rightObject;
				Vector3 vector19 = rightObjectStartPosition;
				Vector3 vector20 = new Vector3(4f, 0f, 0f);
				transform10.localPosition = vector19 + vector20 * timer;
			}
		}
		if (openType == OpenType.SlideVertical)
		{
			if ((bool)leftObject)
			{
				Transform transform11 = leftObject;
				Vector3 vector21 = leftObjectStartPosition;
				Vector3 vector22 = new Vector3(0f, 4f, 0f);
				transform11.localPosition = vector21 + vector22 * timer;
			}
			if ((bool)rightObject)
			{
				Transform transform12 = rightObject;
				Vector3 vector23 = rightObjectStartPosition;
				Vector3 vector24 = new Vector3(0f, -4f, 0f);
				transform12.localPosition = vector23 + vector24 * timer;
			}
		}
		if (openType == OpenType.TurnFrontOne)
		{
			if ((bool)leftObject)
			{
				Transform transform13 = leftObject;
				Vector3 vector25 = leftObjectStartRotation;
				Vector3 vector26 = new Vector3(0f, 90f * timer, 0f);
				transform13.localRotation = Quaternion.Euler(vector25 + vector26);
			}
			if ((bool)rightObject)
			{
				Transform transform14 = rightObject;
				Vector3 vector27 = rightObjectStartRotation;
				Vector3 vector28 = new Vector3(0f, 90f * timer, 0f);
				transform14.localRotation = Quaternion.Euler(vector27 + vector28);
			}
		}
		if (openType == OpenType.TurnBackOne)
		{
			if ((bool)leftObject)
			{
				Transform transform15 = leftObject;
				Vector3 vector29 = leftObjectStartRotation;
				Vector3 vector30 = new Vector3(0f, -90f * timer, 0f);
				transform15.localRotation = Quaternion.Euler(vector29 + vector30);
			}
			if ((bool)rightObject)
			{
				Transform transform16 = rightObject;
				Vector3 vector31 = rightObjectStartRotation;
				Vector3 vector32 = new Vector3(0f, -90f * timer, 0f);
				transform16.localRotation = Quaternion.Euler(vector31 + vector32);
			}
		}
		if (openType == OpenType.TurnFrontDuel)
		{
			if ((bool)leftObject)
			{
				Transform transform17 = leftObject;
				Vector3 vector33 = leftObjectStartRotation;
				Vector3 vector34 = new Vector3(0f, 90f * timer, 0f);
				transform17.localRotation = Quaternion.Euler(vector33 + vector34);
			}
			if ((bool)rightObject)
			{
				Transform transform18 = rightObject;
				Vector3 vector35 = rightObjectStartRotation;
				Vector3 vector36 = new Vector3(0f, -90f * timer, 0f);
				transform18.localRotation = Quaternion.Euler(vector35 + vector36);
			}
		}
		if (openType == OpenType.TurnBackDuel)
		{
			if ((bool)leftObject)
			{
				Transform transform19 = leftObject;
				Vector3 vector37 = leftObjectStartRotation;
				Vector3 vector38 = new Vector3(0f, -90f * timer, 0f);
				transform19.localRotation = Quaternion.Euler(vector37 + vector38);
			}
			if ((bool)rightObject)
			{
				Transform transform20 = rightObject;
				Vector3 vector39 = rightObjectStartRotation;
				Vector3 vector40 = new Vector3(0f, 90f * timer, 0f);
				transform20.localRotation = Quaternion.Euler(vector39 + vector40);
			}
		}
	}
}
