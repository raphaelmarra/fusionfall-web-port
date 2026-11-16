using UnityEngine;

[RequireComponent(typeof(ActorGenerator))]
public class ActorPoseGenerator : MonoBehaviour
{
	public enum CreaterMode
	{
		Avatar,
		NPC
	}

	public CreaterMode currentMode;

	public GameObject actor;

	private ActorGenerator generator;

	private XdtTableScript tables;

	private Vector2 scrollPos;

	private Transform backRifle;

	public int currentWeapon = 2;

	private string currentAnimation = "run";

	private float animatonState;

	private float animatonSpeed = 0.5f;

	private GameObject currentInstanceWeapon;

	private void Start()
	{
		generator = (ActorGenerator)GetComponent(typeof(ActorGenerator));
		tables = generator.tables;
		actor = generator.Generate(null);
		actor.transform.position = Camera.main.transform.position;
		actor.GetComponent<Animation>().wrapMode = WrapMode.Loop;
		actor = generator.Generate(actor);
	}

	private void SetTextureInRenderer(Transform t, Texture tx)
	{
		if ((bool)((Component)t).GetComponent<Renderer>())
		{
			((Component)t).GetComponent<Renderer>().material.SetTexture("_MainTex", tx);
			return;
		}
		foreach (Transform item in t)
		{
			SetTextureInRenderer(item, tx);
		}
	}

	private void OnGUI()
	{
		Rect position = new Rect(250f, 10f, 100f, 20f);
		if (GUI.Button(position, "Next Mode"))
		{
			if (currentMode == CreaterMode.Avatar)
			{
				currentMode = CreaterMode.NPC;
			}
			else
			{
				currentMode = CreaterMode.Avatar;
			}
		}
		if (currentMode == CreaterMode.Avatar)
		{
			AvaterOnGUI();
		}
		else
		{
			NPCOnGUI();
		}
		float num = animatonState + animatonSpeed;
		Rect position2 = new Rect(120f, 30f, 100f, 20f);
		animatonState = GUI.HorizontalSlider(position2, animatonState, 0f, 1f);
		Rect position3 = new Rect(250f, 30f, 100f, 20f);
		animatonSpeed = GUI.HorizontalSlider(position3, animatonSpeed, 0f, 1f);
		if (num != animatonState + animatonSpeed)
		{
			actor.GetComponent<Animation>().Play(currentAnimation);
			actor.GetComponent<Animation>()[currentAnimation].normalizedTime = animatonState;
			actor.GetComponent<Animation>()[currentAnimation].enabled = true;
			actor.GetComponent<Animation>()[currentAnimation].speed = animatonSpeed;
			actor.GetComponent<Animation>().Sample();
		}
		if (!actor.GetComponent<Animation>())
		{
			return;
		}
		int num2 = 0;
		Rect position4 = new Rect(Screen.width - 200, 10f, 180f, 400f);
		Vector2 scrollPosition = scrollPos;
		Rect viewRect = new Rect(0f, 0f, 160f, 2500f);
		scrollPos = GUI.BeginScrollView(position4, scrollPosition, viewRect);
		foreach (AnimationState item in actor.GetComponent<Animation>())
		{
			Rect position5 = new Rect(0f, num2++ * 20, 160f, 20f);
			if (GUI.Button(position5, item.name))
			{
				currentAnimation = item.name;
				actor.GetComponent<Animation>().Play(item.name);
			}
		}
		GUI.EndScrollView();
	}

	private void NPCOnGUI()
	{
		Rect position = new Rect(120f, 50f, 100f, 20f);
		if (GUI.Button(position, "New Character"))
		{
			actor = null;
		}
		Rect position2 = new Rect(120f, 10f, 100f, 20f);
		if (!GUI.Button(position2, "Next NPC"))
		{
			return;
		}
		GameObject gameObject = null;
		while (gameObject == null)
		{
			currentWeapon++;
			if (currentWeapon == generator.tables.m_pNpcTable.m_pNpcMeshData.Length)
			{
				currentWeapon = 0;
				return;
			}
			gameObject = (GameObject)AssetLoader.Load("mob/" + generator.tables.m_pNpcTable.m_pNpcMeshData[currentWeapon].m_pstrMMeshModelString + ".kfm", typeof(GameObject));
			Texture texture = (Texture)AssetLoader.Load("Texture/" + generator.tables.m_pNpcTable.m_pNpcMeshData[currentWeapon].m_pstrMTextureString + ".dds", typeof(Texture));
			if ((bool)texture && (bool)gameObject)
			{
				SetTextureInRenderer(gameObject.transform, texture);
			}
		}
		if ((bool)actor)
		{
			Object.Destroy(actor);
		}
		actor = Object.Instantiate((Object)gameObject, Vector3.zero, Quaternion.identity) as GameObject;
		actor.transform.position = Camera.main.transform.position;
	}

	private void AvaterOnGUI()
	{
		bool flag = false;
		Rect position = new Rect(120f, 10f, 100f, 20f);
		if (GUI.Button(position, "Next Weapon"))
		{
			GameObject gameObject = null;
			while (gameObject == null)
			{
				currentWeapon++;
				if (currentWeapon == generator.tables.m_pNpcTable.m_pNpcMeshData.Length)
				{
					currentWeapon = 0;
				}
				gameObject = (GameObject)AssetLoader.Load("wear/" + generator.tables.m_pWeaponItemTable.m_pItemMeshData[currentWeapon].m_pstrMMeshModelString + ".nif", typeof(GameObject));
				Texture texture = (Texture)AssetLoader.Load("Texture/" + generator.tables.m_pWeaponItemTable.m_pItemMeshData[currentWeapon].m_pstrMTextureString + ".dds", typeof(Texture));
				if ((bool)texture)
				{
					SetTextureInRenderer(gameObject.transform, texture);
				}
			}
			if ((bool)gameObject)
			{
				if ((bool)currentInstanceWeapon)
				{
					Object.Destroy(currentInstanceWeapon);
				}
				currentInstanceWeapon = Object.Instantiate((Object)gameObject, actor.transform.position, actor.transform.rotation) as GameObject;
				backRifle = actor.transform.Find("Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 R Hand/Bip01 Rweapon01");
				if ((bool)backRifle)
				{
					currentInstanceWeapon.transform.parent = backRifle;
					currentInstanceWeapon.transform.position = currentInstanceWeapon.transform.parent.position;
					currentInstanceWeapon.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
				}
			}
		}
		Rect position2 = new Rect(120f, 50f, 100f, 20f);
		if (GUI.Button(position2, "New Character"))
		{
			backRifle = null;
			currentInstanceWeapon = null;
			actor = generator.Generate(null);
			actor.transform.position = Camera.main.transform.position;
		}
		Rect position3 = new Rect(10f, 10f, 100f, 20f);
		if (GUI.Button(position3, "Face +"))
		{
			generator.face++;
			if (generator.face >= tables.m_pFaceItemTable.m_pItemMeshData.Length)
			{
				generator.face = 2;
			}
			flag = true;
		}
		Rect position4 = new Rect(10f, 40f, 100f, 20f);
		if (GUI.Button(position4, "Face -"))
		{
			generator.face--;
			if (generator.face < 2)
			{
				generator.face = tables.m_pFaceItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position5 = new Rect(10f, 70f, 100f, 20f);
		if (GUI.Button(position5, "Head +"))
		{
			generator.head++;
			if (generator.head >= tables.m_pHeadItemTable.m_pItemMeshData.Length)
			{
				generator.head = 2;
			}
			flag = true;
		}
		Rect position6 = new Rect(10f, 100f, 100f, 20f);
		if (GUI.Button(position6, "Head -"))
		{
			generator.head--;
			if (generator.head < 2)
			{
				generator.head = tables.m_pHeadItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position7 = new Rect(10f, 130f, 100f, 20f);
		if (GUI.Button(position7, "Shirt +"))
		{
			generator.shirt++;
			if (generator.shirt >= tables.m_pShirtsItemTable.m_pItemMeshData.Length)
			{
				generator.shirt = 2;
			}
			flag = true;
		}
		Rect position8 = new Rect(10f, 160f, 100f, 20f);
		if (GUI.Button(position8, "Shirt -"))
		{
			generator.shirt--;
			if (generator.shirt < 2)
			{
				generator.shirt = tables.m_pShirtsItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position9 = new Rect(10f, 190f, 100f, 20f);
		if (GUI.Button(position9, "Pants +"))
		{
			generator.pants++;
			if (generator.pants >= tables.m_pPantsItemTable.m_pItemMeshData.Length)
			{
				generator.pants = 2;
			}
			flag = true;
		}
		Rect position10 = new Rect(10f, 220f, 100f, 20f);
		if (GUI.Button(position10, "Pants -"))
		{
			generator.pants--;
			if (generator.pants < 2)
			{
				generator.pants = tables.m_pPantsItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position11 = new Rect(10f, 250f, 100f, 20f);
		if (GUI.Button(position11, "Shoes +"))
		{
			generator.shoes++;
			if (generator.pants >= tables.m_pShoesItemTable.m_pItemMeshData.Length)
			{
				generator.pants = 2;
			}
			flag = true;
		}
		Rect position12 = new Rect(10f, 280f, 100f, 20f);
		if (GUI.Button(position12, "Shoes -"))
		{
			generator.shoes--;
			if (generator.shoes < 2)
			{
				generator.shoes = tables.m_pShoesItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position13 = new Rect(10f, 310f, 100f, 20f);
		if (GUI.Button(position13, "Girl"))
		{
			generator.sex = ActorGenerator.Sex.Female;
			flag = true;
		}
		Rect position14 = new Rect(10f, 330f, 100f, 20f);
		if (GUI.Button(position14, "Boy"))
		{
			generator.sex = ActorGenerator.Sex.Male;
			flag = true;
		}
		ActorSkinCombiner actorSkinCombiner = (ActorSkinCombiner)actor.GetComponent(typeof(ActorSkinCombiner));
		Rect position15 = new Rect(10f, 360f, 100f, 20f);
		actorSkinCombiner.shape = GUI.HorizontalSlider(position15, actorSkinCombiner.shape, 0f, 1f);
		Rect position16 = new Rect(10f, 390f, 100f, 20f);
		actorSkinCombiner.height = GUI.HorizontalSlider(position16, actorSkinCombiner.height, 1f, 0f);
		generator.shape = actorSkinCombiner.shape;
		generator.height = actorSkinCombiner.height;
		if (flag)
		{
			actor = generator.Generate(actor);
		}
	}
}
