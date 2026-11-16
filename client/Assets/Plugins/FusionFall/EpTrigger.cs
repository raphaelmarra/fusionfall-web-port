using System;
using UnityEngine;

[Serializable]
public class EpTrigger : MonoBehaviour
{
	public enum TriggerType
	{
		None,
		Slope,
		Zipline,
		Launcher,
		Platform,
		Jumppad,
		Door,
		Trap,
		Switch,
		Ecom,
		Xcom,
		Ring,
		Rope,
		Belt,
		MaxEpType
	}

	public TriggerType triggerType;

	public Vector3 startPosition;

	public float radius;

	public int objectId = -1;

	public int serverId = -1;

	public int cneId = -1;

	protected bool updateTransformPosition = true;

	protected bool firstStep = true;

	protected float timer;

	protected bool switchedOn;

	protected bool activated = true;

	protected void UseTriggerEnter(Collider hit)
	{
		if (hit.gameObject.tag == "Player")
		{
			if (triggerType == TriggerType.Slope)
			{
				hit.gameObject.SendMessage("EnteredSlopeHeadWaypoint", this);
			}
			else
			{
				hit.gameObject.SendMessage("RegisterForUserInteraction", this);
			}
		}
	}

	protected void UseTriggerExit(Collider hit)
	{
		if (hit.gameObject.tag == "Player")
		{
			hit.gameObject.SendMessage("UnregisterForUserInteraction", this);
		}
	}

	public bool Use(GameObject go)
	{
		if (activated)
		{
			if (triggerType == TriggerType.Switch && !switchedOn && (this as EpSwitchTrigger).targetElementTrigger != null)
			{
				if (go.tag == "Player")
				{
					go.SendMessage("SwitchOn", this);
				}
				return SwitchOn();
			}
			if (triggerType == TriggerType.Zipline && go.tag == "Player")
			{
				go.SendMessage("UseEp", this);
			}
			if (triggerType == TriggerType.Launcher && go.tag == "Player")
			{
				Debug.Log("Using Launcher");
				go.SendMessage("UseEp", this);
			}
		}
		return false;
	}

	protected bool CrashUse(GameObject go)
	{
		if (activated)
		{
			if (triggerType == TriggerType.Jumppad && go.tag == "Player")
			{
				float addPower = (this as EpJumppadTrigger).addPower;
				go.SendMessage("InsideJumppadRange", addPower);
			}
			if (triggerType == TriggerType.Ring && go.tag == "Player")
			{
				go.SendMessage("UseRing", this);
				Deactive();
			}
		}
		return false;
	}

	public bool SwitchOff()
	{
		if (triggerType == TriggerType.Switch)
		{
			if (switchedOn)
			{
				Vector3 position = transform.position;
				position.y += 0.5f;
				transform.position = position;
			}
			switchedOn = false;
			if ((bool)(this as EpSwitchTrigger).targetElementTrigger)
			{
				Logger.Log("@@@ switch off!");
				return (this as EpSwitchTrigger).targetElementTrigger.Deactive();
			}
		}
		return false;
	}

	public bool SwitchOn()
	{
		if (triggerType == TriggerType.Switch)
		{
			if (!switchedOn)
			{
				Vector3 position = transform.position;
				position.y -= 0.5f;
				transform.position = position;
			}
			switchedOn = true;
			if ((bool)(this as EpSwitchTrigger).targetElementTrigger)
			{
				Logger.Log("@@@ switch on!");
				return (this as EpSwitchTrigger).targetElementTrigger.Active();
			}
		}
		return false;
	}

	public bool Active()
	{
		if (triggerType == TriggerType.Ring)
		{
			gameObject.SetActiveRecursively(state: true);
			gameObject.active = true;
		}
		if (!activated)
		{
			enabled = true;
			activated = true;
			firstStep = true;
			timer = 0f;
			return true;
		}
		return false;
	}

	public bool Deactive()
	{
		if (triggerType == TriggerType.Ring)
		{
			gameObject.SetActiveRecursively(state: false);
			gameObject.active = false;
		}
		if (activated)
		{
			enabled = true;
			activated = false;
			firstStep = true;
			return true;
		}
		return false;
	}

	public void InitFlag(bool bSwitch, bool bActive, ulong uiAccumTime)
	{
		switchedOn = bSwitch;
		activated = bActive;
		if (triggerType == TriggerType.Switch && (bool)(this as EpSwitchTrigger).targetElementTrigger)
		{
			(this as EpSwitchTrigger).CheckSwitch();
		}
		if (triggerType == TriggerType.Platform)
		{
			EpPlatformTrigger epPlatformTrigger = this as EpPlatformTrigger;
		}
		InitTime(uiAccumTime);
	}

	public void InitTime(ulong uiAccumTime)
	{
		if (!updateTransformPosition)
		{
			return;
		}
		if (triggerType == TriggerType.Platform)
		{
			EpPlatformTrigger epPlatformTrigger = this as EpPlatformTrigger;
			ulong num = (ulong)(2000f / epPlatformTrigger.velocity + 0.05f);
			ulong num2 = uiAccumTime / num;
			uiAccumTime -= num2 * num;
			float num3 = uiAccumTime;
			timer = epPlatformTrigger.velocity * (num3 / 1000f);
			if (epPlatformTrigger.moveType == EpPlatformTrigger.MoveType.Line_Path || epPlatformTrigger.moveType == EpPlatformTrigger.MoveType.xRotate_Path || epPlatformTrigger.moveType == EpPlatformTrigger.MoveType.zRotate_Path)
			{
				firstStep = true;
				epPlatformTrigger.MovePath(0f);
			}
			else if (timer < 1f)
			{
				firstStep = true;
				epPlatformTrigger.MoveToTo(0f);
			}
			else
			{
				timer = 2f - timer;
				firstStep = false;
				epPlatformTrigger.MoveToFrom(0f);
			}
		}
		else if (triggerType == TriggerType.Door)
		{
			EpDoorTrigger epDoorTrigger = this as EpDoorTrigger;
			if (activated)
			{
				epDoorTrigger.OpenDoor(1f);
			}
			else
			{
				epDoorTrigger.CloseDoor(1f);
			}
		}
	}
}
