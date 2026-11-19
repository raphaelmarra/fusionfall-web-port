using UnityEngine;

public class cnPlayerCamera : MonoBehaviour
{
	public delegate void CameraMovefunc();

	public float fHeight = 2f;

	public float fMaxDistance = 15f;

	public float fMinDistance = 4f;

	public float minRotationX = -30f;

	public float maxRotationX = 30f;

	public float fMouseSensivity = 6f;

	private Transform Avatar;

	private float fDiagNevoa;

	public float Distance = 5f;

	public float RotationX;

	public float RotationY;

	public float DefaultDistance = 7f;

	public float DefautlRotX = 11.5f;

	private bool bInputEnable = true;

	private cnAvatarThirdPersonMove move;

	private PrintName pname;

	private Transform SubTarget;

	private Quaternion angle;

	private float fDist;

	private float fSubHeight;

	public CameraMovefunc pCustomControll;

	private Material skyMaterial;

	private Material fusionSkyMaterial;

	private bool bPayZoneFlag;

	private float fLockAngle;

	private Rect FutureZoneRect;

	private Rect TutorialZoneRect;

	public cnPlayerCamera()
	{
		ref Rect futureZoneRect = ref FutureZoneRect;
		futureZoneRect = new Rect(5632f, 512f, 2048f, 2048f);
		FutureZoneRect = FutureZoneRect;
		ref Rect tutorialZoneRect = ref TutorialZoneRect;
		tutorialZoneRect = new Rect(512f, 512f, 512f, 512f);
		TutorialZoneRect = TutorialZoneRect;
	}

	private void SetInputEnable(cnEvent myevent)
	{
		bInputEnable = (bool)myevent[0];
	}

	public void SetSubTarget(cnEvent myevent)
	{
		SubTarget = (Transform)myevent[0];
		angle = (Quaternion)myevent[1];
		fDist = (float)myevent[2];
		fSubHeight = (float)myevent[3];
		int num = 0;
		for (int i = 0; i < 32; i++)
		{
			if (i != Avatar.gameObject.layer)
			{
				num |= 1 << (i & 0x1F);
			}
		}
		((Component)this).GetComponent<Camera>().cullingMask = num;
		pname.SetVisible(flag: false);
	}

	public void EndSubTarget()
	{
		SubTarget = null;
		int num = 0;
		for (int i = 0; i < 32; i++)
		{
			num |= 1 << i;
		}
		((Component)this).GetComponent<Camera>().cullingMask = num;
		pname.SetVisible(flag: true);
	}

	public void HideOwnTarget()
	{
		int num = 0;
		for (int i = 0; i < 32; i++)
		{
			if (i != Avatar.gameObject.layer)
			{
				num |= 1 << (i & 0x1F);
			}
		}
		((Component)this).GetComponent<Camera>().cullingMask = num;
		pname.SetVisible(flag: false);
	}

	public void ShowOwnTarget()
	{
		SubTarget = null;
		int num = 0;
		for (int i = 0; i < 32; i++)
		{
			num |= 1 << i;
		}
		((Component)this).GetComponent<Camera>().cullingMask = num;
		pname.SetVisible(flag: true);
	}

	private void SetAvatar(Transform tr)
	{
		Avatar = tr;
		move = Avatar.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		pname = Avatar.GetComponent(typeof(PrintName)) as PrintName;
		((Component)this).GetComponent<Camera>().clearFlags = CameraClearFlags.Skybox;
		transform.rotation = tr.rotation;
		RotationY = move.fCurAngle;
		BroadcastMessage("TurnOn");
	}

	public void SetupRenderOptions()
	{
		((Component)this).GetComponent<Camera>().farClipPlane = cnOption.graphicOption.GetCameraCull();
		float[] array = new float[32];
		array[0] = cnOption.graphicOption.GetDefaultObjectCull();
		array[LayerMask.NameToLayer("TinyStuff")] = cnOption.graphicOption.GetTinyObjectCull();
		array[LayerMask.NameToLayer("SmallStuff")] = cnOption.graphicOption.GetSmallObjectCull();
		array[LayerMask.NameToLayer("BigStuff")] = cnOption.graphicOption.GetLargeObjectCull();
		array[LayerMask.NameToLayer("Terrain")] = cnOption.graphicOption.GetTerrainCull();
		array[LayerMask.NameToLayer("EpElement")] = cnOption.graphicOption.GetCameraCull();
		array[LayerMask.NameToLayer("OwnUser")] = cnOption.graphicOption.GetPlayerCull();
		array[LayerMask.NameToLayer("User")] = cnOption.graphicOption.GetPlayerCull();
		array[LayerMask.NameToLayer("Npc")] = cnOption.graphicOption.GetNpcCull();
		array[LayerMask.NameToLayer("Nano")] = cnOption.graphicOption.GetNanoCull();
		((Component)this).GetComponent<Camera>().layerCullDistances = array;
		MonoBehaviour monoBehaviour = (GlowEffect)GetComponent(typeof(GlowEffect));
		if (monoBehaviour != null)
		{
			monoBehaviour.SendMessage("SetEnable", cnOption.graphicOption.GetGlow());
		}
		Matrix4x4 identity = Matrix4x4.identity;
		identity[0] = 0f;
		identity[4] = 0f;
		identity[8] = 1f;
		identity[12] = 0f;
		identity[1] = 0f;
		identity[5] = 0f;
		identity[9] = 0f;
		identity[13] = 0f;
		Shader.SetGlobalMatrix("_FogMatrix", identity);
	}

	private void Start()
	{
		OptionObserver.RegisterForNotifications(gameObject);
	}

	public void SetForceAngle()
	{
		if ((bool)move)
		{
			move.bMoveFlag = true;
			move.SetAngle(RotationY);
		}
	}

	private void SubTargetCamera()
	{
		Vector3 position = SubTarget.position - angle * Vector3.forward * fDist;
		position.y += fSubHeight * 0.6f;
		transform.position = position;
		position = SubTarget.position;
		position.y += fSubHeight * 0.6f;
		transform.LookAt(position);
	}

	public void LookAtPosition(Vector3 kPos)
	{
		Quaternion rotation = transform.rotation;
		transform.LookAt(kPos);
		RotationY = transform.eulerAngles.y;
		transform.rotation = rotation;
		RotationX = 0f;
	}

	public void PositionUpdate()
	{
		if (pCustomControll != null || (bool)SubTarget || move == null)
		{
			return;
		}
		bool flag = false;
		if (bInputEnable && !cnSystemMessageManager.IsSysPopUp() && !cntutorialscript.IsLock(cntutorialscript.eLock.Mouse))
		{
			float padAxisOnly = ConfigurableInput.GetPadAxisOnly(ConfigurableInput.Axis.CameraX);
			float padAxisOnly2 = ConfigurableInput.GetPadAxisOnly(ConfigurableInput.Axis.CameraY);
			if (padAxisOnly == 0f)
			{
				RotationY += ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.CameraX) * 0.4f * ConfigurableInput.CameraSensitivity * fMouseSensivity;
			}
			else
			{
				RotationY += padAxisOnly * 0.2f * ConfigurableInput.CameraSensitivity * fMouseSensivity;
			}
			if (padAxisOnly2 == 0f)
			{
				RotationX -= ConfigurableInput.GetAxisOnly(ConfigurableInput.Axis.CameraY) * 0.2f * ConfigurableInput.CameraSensitivity * fMouseSensivity;
			}
			else
			{
				RotationX -= padAxisOnly2 * 0.1f * ConfigurableInput.CameraSensitivity * fMouseSensivity;
			}
			if (!cntutorialscript.IsLock(cntutorialscript.eLock.Turn) && move.MoveTYPE != cnAvatarStatus.MoveType.BroomStick && move.MoveTYPE != cnAvatarStatus.MoveType.EpZipline && move.MoveTYPE != cnAvatarStatus.MoveType.EpRope)
			{
				if (ConfigurableInput.GetKey(ConfigurableInput.Key.LeftTurn))
				{
					RotationY -= Time.deltaTime * 20f * ConfigurableInput.CameraSensitivity;
				}
				if (ConfigurableInput.GetKey(ConfigurableInput.Key.RightTurn))
				{
					RotationY += Time.deltaTime * 20f * ConfigurableInput.CameraSensitivity;
				}
			}
			RotationX = CoordUtil.ClampAngle(RotationX, minRotationX, maxRotationX);
			RotationY = CoordUtil.ClampAngle(RotationY, -360f, 360f);
			float num = (((!ConfigurableInput.GetKey(ConfigurableInput.Key.ZoomIn)) ? 0f : (-1f)) + ((!ConfigurableInput.GetKey(ConfigurableInput.Key.ZoomOut)) ? 0f : 1f)) * fMouseSensivity * 0.01f;
			if (num == 0f)
			{
				num = ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom);
				num = ((num <= 0.9f && !(num < -0.9f)) ? (num * fMouseSensivity) : (num * fMouseSensivity * 0.01f));
				Distance += num;
			}
			else
			{
				Distance += num;
			}
			Distance = Mathf.Clamp(Distance, fMinDistance, fMaxDistance);
			if (move.MoveTYPE != cnAvatarStatus.MoveType.BroomStick && move.MoveTYPE != cnAvatarStatus.MoveType.EpZipline && move.MoveTYPE != cnAvatarStatus.MoveType.EpRope && (ConfigurableInput.GetAltKey(ConfigurableInput.Key.Up) || ConfigurableInput.GetAltKey(ConfigurableInput.Key.Down) || ConfigurableInput.GetAltKey(ConfigurableInput.Key.LeftTurn) || ConfigurableInput.GetAltKey(ConfigurableInput.Key.RightTurn)))
			{
				Distance = (DefaultDistance + Distance) / 2f;
				RotationX = (DefautlRotX + RotationX) / 2f;
				SetForceAngle();
				flag = true;
			}
		}
		float rotationX = RotationX;
		Quaternion quaternion = Quaternion.Euler(rotationX, RotationY, 0f);
		Quaternion quaternion2 = ((!flag) ? Quaternion.Slerp(transform.rotation, quaternion, 0.5f + ConfigurableInput.CameraSensitivity * 0.1f) : quaternion);
		if ((bool)move && !ConfigurableInput.GetKey(ConfigurableInput.Key.FreeCamera))
		{
			move.SetAngle(RotationY);
		}
		Vector3 vector = Avatar.position + Vector3.up * fHeight;
		Vector3 vector2 = vector - quaternion2 * Vector3.forward * Distance;
		float maxDistance = Vector3.Distance(vector2, vector);
		int layerMask = 112641;
		if (Physics.Raycast(vector, vector2 - vector, out var hitInfo, maxDistance, layerMask))
		{
			vector2 = hitInfo.point;
		}
		maxDistance = Vector3.Distance(vector, vector2);
		transform.position = vector2 + (vector - vector2).normalized * Mathf.Clamp(1f - Vector3.Dot(hitInfo.normal, (vector - vector2).normalized), 0f, maxDistance - 0.1f);
		transform.LookAt(vector);
	}

	private void LateUpdate()
	{
		if (pCustomControll != null)
		{
			pCustomControll();
		}
		else if ((bool)SubTarget)
		{
			SubTargetCamera();
		}
		else if (Avatar == null)
		{
			if (((Component)this).GetComponent<Camera>().clearFlags == CameraClearFlags.Skybox)
			{
				((Component)this).GetComponent<Camera>().clearFlags = CameraClearFlags.Color;
				BroadcastMessage("TurnOff");
			}
		}
		else
		{
			if (!AssetLoader.IsReadyFor(AssetLoader.Mode.Tutorial))
			{
				return;
			}
			if (((Skybox)GetComponent(typeof(Skybox))).material == null)
			{
				skyMaterial = (Material)AssetLoader.Load("TutorialAssets/Skybox.mat", typeof(Material));
				fusionSkyMaterial = (Material)AssetLoader.Load("TutorialAssets/Skybox_FreeZone.mat", typeof(Material));
				if (skyMaterial == null || fusionSkyMaterial == null)
				{
					Logger.LogError("Failed to set skybox to TutorialAssets/Skybox.mat");
					return;
				}
				((Skybox)GetComponent(typeof(Skybox))).material = fusionSkyMaterial;
			}
			DongLoader.GetPositionColor(transform.position, out var fogOut, out var skyOut, out var lightOut, out var fogDepthOut);
			fogOut = fogOut * 0.5f + Color.white * 0.5f;
			skyOut = skyOut * 0.6f + Color.white * 0.4f;
			lightOut = lightOut * 0.6f + Color.white * 0.4f;
			RenderSettings.fogColor = fogOut;
			RenderSettings.fog = (double)fogDepthOut > 0.0;
			RenderSettings.fogDensity = fogDepthOut * 0.01f;
			skyOut.a = 0f;
			((Skybox)GetComponent(typeof(Skybox))).material.SetColor("_Tint", fogOut);
			((GlowEffect)GetComponent(typeof(GlowEffect))).filterColor = lightOut;
			// Diagnóstico temporário (2026-11-19, névoa ausente): uma linha a cada 5 s com a névoa aplicada.
			RenderSettings.fogDensity *= 10f;   // TESTE A/B TEMPORÁRIO: densidade ×10 só para ver se os shaders desenham a névoa
			if (Time.time - fDiagNevoa > 5f)
			{
				fDiagNevoa = Time.time;
				Debug.Log($"[nevoa] pos=({transform.position.x:0},{transform.position.z:0}) fog={RenderSettings.fog} modo={RenderSettings.fogMode} dens={RenderSettings.fogDensity:0.0000} prof={fogDepthOut:0.000} cor={fogOut} luz={lightOut} far={GetComponent<Camera>().farClipPlane:0} glow={((GlowEffect)GetComponent(typeof(GlowEffect))).enabled}");
			}
			MeshRenderer meshRenderer = (MeshRenderer)GetComponentInChildren(typeof(MeshRenderer));
			if (meshRenderer != null && (bool)meshRenderer.material && meshRenderer.material.name.IndexOf("Default") == 0)
			{
				meshRenderer.material = (Material)AssetLoader.Load("TutorialAssets/fusionStar.mat", typeof(Material));
			}
			if (bPayZoneFlag)
			{
				Vector2 point = new Vector2
				{
					x = Avatar.position.x,
					y = Avatar.position.z
				};
				if (FutureZoneRect.Contains(point) || TutorialZoneRect.Contains(point))
				{
					bPayZoneFlag = false;
					BroadcastMessage("SetPayZoneFlag", false);
					((Skybox)GetComponent(typeof(Skybox))).material = fusionSkyMaterial;
				}
			}
			else
			{
				Vector2 point2 = new Vector2
				{
					x = Avatar.position.x,
					y = Avatar.position.z
				};
				if (!FutureZoneRect.Contains(point2) && !TutorialZoneRect.Contains(point2))
				{
					bPayZoneFlag = true;
					BroadcastMessage("SetPayZoneFlag", true);
					((Skybox)GetComponent(typeof(Skybox))).material = skyMaterial;
				}
			}
		}
	}
}
