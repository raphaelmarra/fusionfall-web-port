using UnityEngine;

internal class cnLauncher : MonoBehaviour
{
	public enum FuncType
	{
		Init,
		Max,
		w
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private Status baseStatus;

	private cnAvatarStatus status;

	private cnOwnAvatarStatus ownstatus;

	private cnAvatarAnimation ani;

	private cnAvatarThirdPersonMove thirdmove;

	private Transform tOwn;

	private EpLauncherTrigger trigger;

	private CnGuiLauncher guiLauncher;

	public Vector3 CurRotate;

	public Vector3 StartRotate;

	public Vector3 MaxRotate;

	private Vector3 OldPosition;

	private float fCurPower;

	private bool bPower;

	private bool bUpDown;

	private cnPlayerCamera cam;

	public float fRotateSpeed = 0.5f;

	private PrintName username;

	public int iAddPos = 10;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[1];

	public void Awake()
	{
		arrayCallFunc[0] = ReceiveLuncherInit;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (username != null)
		{
			username.SetCombatIcon(-1);
		}
		if (cnSystemMessageManager.IsSysPopUp())
		{
			return;
		}
		float axis = ConfigurableInput.GetAxis(ConfigurableInput.Axis.Vertical);
		float axis2 = ConfigurableInput.GetAxis(ConfigurableInput.Axis.Horizontal);
		if (axis != 0f || axis2 != 0f)
		{
		}
		CurRotate.x -= axis * fRotateSpeed;
		CurRotate.x = Mathf.Clamp(CurRotate.x, 0f - MaxRotate.x, 0f);
		CurRotate.y += axis2 * fRotateSpeed;
		float y = CurRotate.y;
		y = Mathf.Abs(y);
		if (y > MaxRotate.y)
		{
			if (CurRotate.y < 0f)
			{
				CurRotate.y = 0f - MaxRotate.y;
			}
			else
			{
				CurRotate.y = MaxRotate.y;
			}
		}
		if (!bPower && ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump))
		{
			SoundUtil.Playsound("Launcher_StartPower");
			SoundUtil.Playsound("Launcher_PowerPulse");
			bPower = true;
			guiLauncher.Down();
		}
		if (bPower)
		{
			if (bUpDown)
			{
				fCurPower += (trigger.maxPower - trigger.minPower) * Time.deltaTime;
				if (fCurPower > trigger.maxPower)
				{
					fCurPower = trigger.maxPower;
					bUpDown = false;
					SoundUtil.Playsound("Launcher_PowerPulse");
				}
			}
			else
			{
				fCurPower -= (trigger.maxPower - trigger.minPower) * Time.deltaTime;
				if (fCurPower < trigger.minPower)
				{
					fCurPower = trigger.minPower;
					bUpDown = true;
					SoundUtil.Playsound("Launcher_PowerPulse");
				}
			}
		}
		guiLauncher.SetPower((fCurPower - trigger.minPower) / (trigger.maxPower - trigger.minPower));
		if (bPower && ConfigurableInput.GetKeyUp(ConfigurableInput.Key.Jump))
		{
			Component[] componentsInChildren = trigger.gameObject.GetComponentsInChildren(typeof(Renderer));
			Component[] array = componentsInChildren;
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				Renderer renderer = (Renderer)array[i];
				renderer.enabled = true;
			}
			componentsInChildren = status.gameObject.GetComponentsInChildren(typeof(Renderer));
			Component[] array2 = componentsInChildren;
			int num2 = array2.Length;
			for (int j = 0; j < num2; j++)
			{
				Renderer renderer2 = (Renderer)array2[j];
				renderer2.enabled = true;
			}
			SoundUtil.Playsound("Launcher_StopPower");
			Vector3 vector = new Vector3(0f, 0f, 1f);
			Quaternion quaternion = Quaternion.Euler(CurRotate.x, StartRotate.y + CurRotate.y + 180f, CurRotate.z);
			vector = quaternion * Vector3.forward;
			Vector3 pos = Camera.main.transform.position + vector * iAddPos;
			vector *= fCurPower;
			cam.pCustomControll = null;
			float num3 = StartRotate.y + CurRotate.y;
			thirdmove.StartLauncher(pos, vector, num3 + 180f, fCurPower);
			cam.RotationY = num3 + 180f;
			SoundUtil.Playsound("Launcher_Firing");
			cnEvent sendevent = new cnEvent(2, 1);
			cnEvent.SendEvent(sendevent);
			PrintName printName = tOwn.GetComponent(typeof(PrintName)) as PrintName;
			printName.enabled = true;
		}
		if (baseStatus.iCurHP <= 0)
		{
			Logger.Log("Launcher Out " + baseStatus.iCurHP);
			Component[] componentsInChildren2 = trigger.gameObject.GetComponentsInChildren(typeof(Renderer));
			Component[] array3 = componentsInChildren2;
			int num4 = array3.Length;
			for (int k = 0; k < num4; k++)
			{
				Renderer renderer3 = (Renderer)array3[k];
				renderer3.enabled = true;
			}
			cam.pCustomControll = null;
			componentsInChildren2 = status.gameObject.GetComponentsInChildren(typeof(Renderer));
			Component[] array4 = componentsInChildren2;
			int num5 = array4.Length;
			for (int l = 0; l < num5; l++)
			{
				Renderer renderer4 = (Renderer)array4[l];
				renderer4.enabled = true;
			}
			cnEvent sendevent2 = new cnEvent(2, 1);
			cnEvent.SendEvent(sendevent2);
			PrintName printName2 = tOwn.GetComponent(typeof(PrintName)) as PrintName;
			tOwn.position = OldPosition;
			printName2.enabled = true;
		}
		else
		{
			if (!ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
			{
				return;
			}
			cnEvent cnEvent2 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent2);
			if (cnEvent2.iReturn == 1)
			{
				Logger.Log("Launcher Out " + baseStatus.iCurHP);
				Component[] componentsInChildren3 = trigger.gameObject.GetComponentsInChildren(typeof(Renderer));
				Component[] array5 = componentsInChildren3;
				int num6 = array5.Length;
				for (int m = 0; m < num6; m++)
				{
					Renderer renderer5 = (Renderer)array5[m];
					renderer5.enabled = true;
				}
				cam.pCustomControll = null;
				componentsInChildren3 = status.gameObject.GetComponentsInChildren(typeof(Renderer));
				Component[] array6 = componentsInChildren3;
				int num7 = array6.Length;
				for (int n = 0; n < num7; n++)
				{
					Renderer renderer6 = (Renderer)array6[n];
					renderer6.enabled = true;
				}
				cnEvent2.Clear();
				cnEvent2 = new cnEvent(2, 1);
				cnEvent.SendEvent(cnEvent2);
				PrintName printName3 = tOwn.GetComponent(typeof(PrintName)) as PrintName;
				printName3.enabled = true;
			}
		}
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
		myevent.iReturn = 1;
	}

	public void ReceivePacket(cnEvent myEvent)
	{
	}

	private void CameraUpdate()
	{
		Vector3 vector = new Vector3(0f, 0f, 1f);
		Quaternion quaternion = Quaternion.Euler(CurRotate.x, CurRotate.y + StartRotate.y + 180f, CurRotate.z);
		vector = quaternion * vector + Camera.main.transform.position;
		Camera.main.transform.LookAt(vector);
	}

	public void ReceiveLuncherInit(cnEvent recEvent)
	{
		Logger.Log("ReceiveLuncherInit");
		SoundUtil.Playsound("Launcher_ClickOn");
		fCurPower = 0f;
		bPower = false;
		bUpDown = true;
		CurRotate = default;
		StartRotate = default;
		MaxRotate = default;
		cnEvent cnEvent2 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent2);
		tOwn = (Transform)cnEvent2[0];
		OldPosition = tOwn.position;
		ownstatus = tOwn.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = tOwn.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		ani = tOwn.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		thirdmove = tOwn.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		baseStatus = tOwn.GetComponent(typeof(Status)) as Status;
		username = tOwn.GetComponent(typeof(PrintName)) as PrintName;
		username.enabled = false;
		guiLauncher = GetComponent(typeof(CnGuiLauncher)) as CnGuiLauncher;
		guiLauncher.SetPower(0f);
		guiLauncher.Start();
		trigger = (EpLauncherTrigger)recEvent[0];
		if (trigger != null)
		{
			fCurPower = trigger.minPower;
			StartRotate = trigger.transform.rotation.eulerAngles;
			StartRotate += trigger.initRotate;
			MaxRotate = trigger.maxRotate;
			Logger.Log("MaxRotate  " + MaxRotate);
			Logger.Log("StartRotate  " + StartRotate);
			Logger.Log("trigger " + trigger.initRotate);
			while (!(StartRotate.y <= 360f))
			{
				StartRotate.y -= 360f;
			}
			while (!(StartRotate.y >= 0f))
			{
				StartRotate.y += 360f;
			}
			Logger.Log("StartRotate  " + StartRotate);
			CurRotate.x = 0f;
			CurRotate.y = 0f;
			cam = Camera.main.GetComponent(typeof(cnPlayerCamera)) as cnPlayerCamera;
			Vector3 vector = new Vector3(trigger.transform.position.x, trigger.transform.position.y, trigger.transform.position.z);
			vector.y += cam.fHeight;
			Camera.main.transform.position = vector;
			Logger.Log("start  " + vector);
			cam.pCustomControll = CameraUpdate;
			Component[] componentsInChildren = trigger.gameObject.GetComponentsInChildren(typeof(Renderer));
			Component[] array = componentsInChildren;
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				Renderer renderer = (Renderer)array[i];
				renderer.enabled = false;
			}
			componentsInChildren = status.gameObject.GetComponentsInChildren(typeof(Renderer));
			Component[] array2 = componentsInChildren;
			int num2 = array2.Length;
			for (int j = 0; j < num2; j++)
			{
				Renderer renderer2 = (Renderer)array2[j];
				renderer2.enabled = false;
			}
		}
	}
}
