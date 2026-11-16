using UnityEngine;

public class AppearEffect : MonoBehaviour
{
	private enum eCharacterType
	{
		eNPC,
		eUSER,
		eBUS,
		eNANO
	}

	private int iType;

	private bool bAppear;

	private bool bDelete;

	private float fTimer;

	private void Start()
	{
		if ((bool)GetComponent(typeof(cnAvatarStatus)))
		{
			iType = 1;
		}
		else if ((bool)GetComponent(typeof(NpcAnimation)))
		{
			iType = 0;
		}
		else if ((bool)GetComponent(typeof(cnBusMoveController)))
		{
			iType = 2;
		}
		else
		{
			iType = 3;
		}
	}

	public void Appear()
	{
		bAppear = true;
		fTimer = 2f;
		ApearFunc(0f);
	}

	public void Delete()
	{
		bDelete = true;
		fTimer = 2f;
	}

	private void ApearFunc(float fAlpha)
	{
		if (iType != 2)
		{
			fAlpha *= 0.5f;
		}
		Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
		Component[] array = componentsInChildren;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = (Renderer)array[i];
			if (renderer.material.HasProperty("_Color"))
			{
				Color color = renderer.material.GetColor("_Color");
				color.a = fAlpha;
				renderer.material.SetColor("_Color", color);
			}
			if (renderer.material.HasProperty("_OutlineColor"))
			{
				Color color2 = renderer.material.GetColor("_OutlineColor");
				color2.a = Mathf.Min(1f, fAlpha);
				renderer.material.SetColor("_OutlineColor", color2);
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			int num2 = sharedMaterials.Length;
			for (int j = 0; j < num2; j++)
			{
				Material material = sharedMaterials[j];
				if (material.HasProperty("_Color"))
				{
					Color color3 = material.GetColor("_Color");
					color3.a = fAlpha;
					material.SetColor("_Color", color3);
				}
				if (material.HasProperty("_OutlineColor"))
				{
					Color color4 = material.GetColor("_OutlineColor");
					color4.a = Mathf.Min(1f, fAlpha);
					material.SetColor("_OutlineColor", color4);
				}
			}
		}
	}

	private void Update()
	{
		if (bAppear)
		{
			fTimer -= Time.deltaTime;
			float fAlpha = 1f - fTimer * 0.5f;
			if (fTimer <= 0f)
			{
				fTimer = 0f;
				bAppear = false;
				fAlpha = 2f;
			}
			ApearFunc(fAlpha);
		}
		else
		{
			if (!bDelete)
			{
				return;
			}
			fTimer -= Time.deltaTime;
			if (fTimer <= 0f)
			{
				fTimer = 0f;
				bAppear = false;
				Status status = GetComponent(typeof(Status)) as Status;
				if (iType == 0)
				{
					NpcContainer.DeleteNpc(status.iID);
				}
				else if (iType == 1)
				{
					UserContainer.DeletePlayer(status.iID);
				}
				else if (iType == 2)
				{
					cnBusMoveController cnBusMoveController2 = GetComponent(typeof(cnBusMoveController)) as cnBusMoveController;
					cnBusContainer.DeleteBus(cnBusMoveController2.iD);
				}
			}
			else
			{
				float fAlpha2 = fTimer * 0.5f;
				ApearFunc(fAlpha2);
			}
		}
	}
}
