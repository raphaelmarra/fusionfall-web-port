using UnityEngine;

public class DamageMotion : MonoBehaviour
{
	private bool bDamage;

	private float fDamageTime;

	private Vector3 vLastVector;

	private Transform Model;

	public float fMaxDamageTime = 0.5f;

	private GameObject pshadow;

	public void SetModel(Transform tr)
	{
		Model = tr;
		tr.gameObject.layer = gameObject.layer;
		AvatarUtil.SetChildLayer(tr, gameObject.layer);
		Component[] componentsInChildren = tr.GetComponentsInChildren(typeof(Renderer));
		float num = 2f;
		CharacterController characterController = GetComponent(typeof(CharacterController)) as CharacterController;
		NpcMoveController npcMoveController = GetComponent(typeof(NpcMoveController)) as NpcMoveController;
		if ((bool)characterController)
		{
			num *= characterController.radius;
		}
		else if ((bool)npcMoveController)
		{
			num = ((npcMoveController.pTable.m_iHNpc != 1) ? (num * npcMoveController.fRadius) : (num * (npcMoveController.fRadius / 2f)));
		}
		Component[] array = componentsInChildren;
		int num2 = array.Length;
		for (int i = 0; i < num2; i++)
		{
			Renderer renderer = (Renderer)array[i];
			float magnitude = renderer.bounds.extents.magnitude;
			if (magnitude > num)
			{
				num = magnitude;
			}
		}
		SetShadow();
		ActorShadowCaster actorShadowCaster = (ActorShadowCaster)pshadow.GetComponent(typeof(ActorShadowCaster));
		actorShadowCaster.scale = num;
		if ((bool)npcMoveController)
		{
			npcMoveController.pShadowCaster = actorShadowCaster;
		}
	}

	public void SetShadow()
	{
		if (pshadow == null)
		{
			pshadow = new GameObject("shadow");
			pshadow.transform.parent = transform;
			pshadow.AddComponent(typeof(ActorShadowCaster));
		}
		ActiveShadow();
	}

	public void VisibleShadow(bool bFlag)
	{
		if ((bool)pshadow)
		{
			pshadow.active = bFlag;
		}
	}

	public void SetVisible(bool bFlag)
	{
		Logger.Log("hide npc");
		if ((bool)pshadow)
		{
			if (!bFlag)
			{
				pshadow.active = false;
			}
			else
			{
				ActiveShadow();
			}
		}
	}

	private void ActiveShadow()
	{
		if ((bool)pshadow)
		{
			if (gameObject.CompareTag("Player"))
			{
				pshadow.active = cnOption.graphicOption.GetOwnPlayerShadow();
			}
			if (gameObject.CompareTag("User"))
			{
				pshadow.active = cnOption.graphicOption.GetPlayerShadows();
			}
			if (gameObject.CompareTag("Npc"))
			{
				pshadow.active = cnOption.graphicOption.GetNpcShadows();
			}
		}
	}

	public void Damage(cnEvent myevent)
	{
		if (!bDamage)
		{
			bDamage = true;
			vLastVector = Vector3.one;
			if (Model != null)
			{
				vLastVector = Model.localScale;
			}
		}
		fDamageTime = Time.time;
	}

	private void Update()
	{
		if (bDamage)
		{
			float num = Time.time - fDamageTime;
			if (num > fMaxDamageTime)
			{
				bDamage = false;
			}
			else if (Model != null)
			{
				float num2 = (Mathf.Cos(num * 3.14f * 4f / fMaxDamageTime) + 1f) * ((fMaxDamageTime - num) / fMaxDamageTime) * 0.05f + 0.9f + num / fMaxDamageTime * 0.1f;
			}
		}
	}
}
