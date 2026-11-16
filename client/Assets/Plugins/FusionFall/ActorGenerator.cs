using UnityEngine;

public class ActorGenerator : MonoBehaviour
{
	public enum Sex
	{
		Male,
		Female
	}

	public XdtTableScript tables;

	public int face = 2;

	public int head = 2;

	public int shirt = 2;

	public int pants = 2;

	public int shoes = 2;

	public float shadowSize = 1f;

	public float shape = 0.5f;

	public float height = 0.5f;

	public Sex sex;

	private void Awake()
	{
		tables = (XdtTableScript)AssetLoader.Load("xdtdatas.asset", typeof(XdtTableScript));
	}

	private void AddClothingItem(ActorSkinCombiner actorSkin, MeshNameElement cloth, ref int index)
	{
		switch (sex)
		{
		case Sex.Male:
			actorSkin.clothes[index] = (GameObject)AssetLoader.Load("wear/" + cloth.m_pstrMMeshModelString + ".nif", typeof(GameObject));
			if (actorSkin.clothes[index] == null)
			{
				actorSkin.clothes[index] = (GameObject)AssetLoader.Load("wear/" + cloth.m_pstrMMeshModelString + "_type01.nif", typeof(GameObject));
			}
			actorSkin.primaryTextures[index] = (Texture)AssetLoader.Load("Texture/" + cloth.m_pstrMTextureString + ".dds", typeof(Texture));
			if (actorSkin.primaryTextures[index] == null)
			{
				actorSkin.primaryTextures[index] = (Texture)AssetLoader.Load("Texture/" + cloth.m_pstrMTextureString + "_a.dds", typeof(Texture));
			}
			actorSkin.secondaryTextures[index] = (Texture)AssetLoader.Load("Texture/" + cloth.m_pstrMTextureString2 + ".dds", typeof(Texture));
			break;
		case Sex.Female:
			actorSkin.clothes[index] = (GameObject)AssetLoader.Load("wear/" + cloth.m_pstrFMeshModelString + ".nif", typeof(GameObject));
			if (actorSkin.clothes[index] == null)
			{
				actorSkin.clothes[index] = (GameObject)AssetLoader.Load("wear/" + cloth.m_pstrFMeshModelString + "_type01.nif", typeof(GameObject));
			}
			actorSkin.primaryTextures[index] = (Texture)AssetLoader.Load("Texture/" + cloth.m_pstrFTextureString + ".dds", typeof(Texture));
			if (actorSkin.primaryTextures[index] == null)
			{
				actorSkin.primaryTextures[index] = (Texture)AssetLoader.Load("Texture/" + cloth.m_pstrFTextureString + "_a.dds", typeof(Texture));
			}
			actorSkin.secondaryTextures[index] = (Texture)AssetLoader.Load("Texture/" + cloth.m_pstrFTextureString2 + ".dds", typeof(Texture));
			break;
		}
		index++;
	}

	public GameObject Generate(GameObject actor)
	{
		if (!actor)
		{
			switch (sex)
			{
			case Sex.Male:
				actor = (GameObject)Object.Instantiate(AssetLoader.Load("Actor/m.kfm", typeof(GameObject)));
				break;
			case Sex.Female:
				actor = (GameObject)Object.Instantiate(AssetLoader.Load("Actor/w.kfm", typeof(GameObject)));
				break;
			}
			if (shadowSize > 0f)
			{
				GameObject gameObject = new GameObject("shadow");
				gameObject.transform.parent = actor.transform;
				((ActorShadowCaster)gameObject.AddComponent(typeof(ActorShadowCaster))).scale = shadowSize;
			}
		}
		if (!actor)
		{
			return null;
		}
		ActorSkinCombiner actorSkinCombiner = (ActorSkinCombiner)actor.GetComponent(typeof(ActorSkinCombiner));
		actorSkinCombiner.height = height;
		actorSkinCombiner.shape = shape;
		actorSkinCombiner.clothes = new GameObject[5];
		actorSkinCombiner.primaryTextures = new Texture[5];
		actorSkinCombiner.secondaryTextures = new Texture[5];
		int index = 0;
		AddClothingItem(actorSkinCombiner, tables.m_pFaceItemTable.m_pItemMeshData[face], ref index);
		AddClothingItem(actorSkinCombiner, tables.m_pHeadItemTable.m_pItemMeshData[head], ref index);
		AddClothingItem(actorSkinCombiner, tables.m_pShirtsItemTable.m_pItemMeshData[shirt], ref index);
		AddClothingItem(actorSkinCombiner, tables.m_pPantsItemTable.m_pItemMeshData[pants], ref index);
		AddClothingItem(actorSkinCombiner, tables.m_pShoesItemTable.m_pItemMeshData[shoes], ref index);
		actorSkinCombiner.Generate();
		return actor;
	}
}
