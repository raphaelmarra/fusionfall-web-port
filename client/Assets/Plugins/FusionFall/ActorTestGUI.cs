using UnityEngine;

[RequireComponent(typeof(ActorGenerator))]
public class ActorTestGUI : MonoBehaviour
{
	private GameObject actor;

	private ActorGenerator generator;

	private XdtTableScript tables;

	private Vector2 scrollPos;

	private int numActors = 20;

	private void Start()
	{
		generator = (ActorGenerator)GetComponent(typeof(ActorGenerator));
		tables = generator.tables;
		for (int i = 0; i < numActors; i++)
		{
			actor = generator.Generate(null);
			actor.GetComponent<Animation>().wrapMode = WrapMode.Loop;
			actor = generator.Generate(actor);
			actor.transform.position += Vector3.right * (-1 + i % 3) - Vector3.forward * (i / 3);
			int num = Random.Range(0, actor.GetComponent<Animation>().GetClipCount());
			actor.GetComponent<Animation>().Play();
			int num2 = 0;
			foreach (AnimationState item in actor.GetComponent<Animation>())
			{
				if (num2 == num)
				{
					if (item.name.Contains("upper"))
					{
						num++;
					}
					else
					{
						actor.GetComponent<Animation>().Play(item.name);
					}
				}
				num2++;
			}
		}
	}

	private void OnGUI()
	{
		bool flag = false;
		Rect position = new Rect(10f, 10f, 100f, 20f);
		if (GUI.Button(position, "Face +"))
		{
			generator.face++;
			if (generator.face >= tables.m_pFaceItemTable.m_pItemMeshData.Length)
			{
				generator.face = 2;
			}
			flag = true;
		}
		Rect position2 = new Rect(10f, 40f, 100f, 20f);
		if (GUI.Button(position2, "Face -"))
		{
			generator.face--;
			if (generator.face < 2)
			{
				generator.face = tables.m_pFaceItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position3 = new Rect(10f, 70f, 100f, 20f);
		if (GUI.Button(position3, "Head +"))
		{
			generator.head++;
			if (generator.head >= tables.m_pHeadItemTable.m_pItemMeshData.Length)
			{
				generator.head = 2;
			}
			flag = true;
		}
		Rect position4 = new Rect(10f, 100f, 100f, 20f);
		if (GUI.Button(position4, "Head -"))
		{
			generator.head--;
			if (generator.head < 2)
			{
				generator.head = tables.m_pHeadItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position5 = new Rect(10f, 130f, 100f, 20f);
		if (GUI.Button(position5, "Shirt +"))
		{
			generator.shirt++;
			if (generator.shirt >= tables.m_pShirtsItemTable.m_pItemMeshData.Length)
			{
				generator.shirt = 2;
			}
			flag = true;
		}
		Rect position6 = new Rect(10f, 160f, 100f, 20f);
		if (GUI.Button(position6, "Shirt -"))
		{
			generator.shirt--;
			if (generator.shirt < 2)
			{
				generator.shirt = tables.m_pShirtsItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position7 = new Rect(10f, 190f, 100f, 20f);
		if (GUI.Button(position7, "Pants +"))
		{
			generator.pants++;
			if (generator.pants >= tables.m_pPantsItemTable.m_pItemMeshData.Length)
			{
				generator.pants = 2;
			}
			flag = true;
		}
		Rect position8 = new Rect(10f, 220f, 100f, 20f);
		if (GUI.Button(position8, "Pants -"))
		{
			generator.pants--;
			if (generator.pants < 2)
			{
				generator.pants = tables.m_pPantsItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position9 = new Rect(10f, 250f, 100f, 20f);
		if (GUI.Button(position9, "Shoes +"))
		{
			generator.shoes++;
			if (generator.pants >= tables.m_pShoesItemTable.m_pItemMeshData.Length)
			{
				generator.pants = 2;
			}
			flag = true;
		}
		Rect position10 = new Rect(10f, 280f, 100f, 20f);
		if (GUI.Button(position10, "Shoes -"))
		{
			generator.shoes--;
			if (generator.shoes < 2)
			{
				generator.shoes = tables.m_pShoesItemTable.m_pItemMeshData.Length - 2;
			}
			flag = true;
		}
		Rect position11 = new Rect(10f, 310f, 100f, 20f);
		if (GUI.Button(position11, "Girl"))
		{
			generator.sex = ActorGenerator.Sex.Female;
			flag = true;
		}
		Rect position12 = new Rect(10f, 330f, 100f, 20f);
		if (GUI.Button(position12, "Boy"))
		{
			generator.sex = ActorGenerator.Sex.Male;
			flag = true;
		}
		ActorSkinCombiner actorSkinCombiner = (ActorSkinCombiner)actor.GetComponent(typeof(ActorSkinCombiner));
		Rect position13 = new Rect(10f, 360f, 100f, 20f);
		actorSkinCombiner.shape = GUI.HorizontalSlider(position13, actorSkinCombiner.shape, 0f, 1f);
		Rect position14 = new Rect(10f, 390f, 100f, 20f);
		actorSkinCombiner.height = GUI.HorizontalSlider(position14, actorSkinCombiner.height, 1f, 0f);
		generator.shape = actorSkinCombiner.shape;
		generator.height = actorSkinCombiner.height;
		if ((bool)actor.GetComponent<Animation>())
		{
			int num = 0;
			Rect position15 = new Rect(Screen.width - 200, 10f, 180f, 400f);
			Vector2 scrollPosition = scrollPos;
			Rect viewRect = new Rect(0f, 0f, 160f, 2500f);
			scrollPos = GUI.BeginScrollView(position15, scrollPosition, viewRect);
			foreach (AnimationState item in actor.GetComponent<Animation>())
			{
				Rect position16 = new Rect(0f, num++ * 20, 160f, 20f);
				if (GUI.Button(position16, item.name))
				{
					actor.GetComponent<Animation>().Play(item.name);
				}
			}
			GUI.EndScrollView();
		}
		if (flag)
		{
			Object.Destroy(actor);
			actor = generator.Generate(null);
			actor.GetComponent<Animation>().wrapMode = WrapMode.Loop;
			actor = generator.Generate(actor);
		}
	}
}
