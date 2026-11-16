using UnityEngine;

[RequireComponent(typeof(SkinnedMeshRenderer))]
public class ActorSkinCombiner : MonoBehaviour
{
	public enum AttachName
	{
		Hat,
		Glasses,
		LeftPistol,
		RightPistol,
		Back,
		Zipline,
		Max
	}

	public GameObject[] clothes;

	public Texture[] primaryTextures;

	public Texture[] secondaryTextures;

	public Transform[] actorBones;

	public Color skinColor;

	public Color hairColor;

	public bool female;

	public Texture mMainTexture;

	public Texture mSubTexture;

	public float height;

	public float shape;

	public float oldHeight;

	public float oldShape;

	public GameObject[] AttachObject;

	public Texture[] Mains;

	public Texture[] Subs;

	public GameObject[] Objcontain;

	private AnimationState heightAnimAdd;

	private AnimationState shapeAnimAdd;

	public bool bInitShape;

	public ActorSkinCombiner()
	{
		ref Color reference = ref skinColor;
		reference = new Color(0.7f, 0.5f, 0.1f, 1f);
		skinColor = skinColor;
		ref Color reference2 = ref hairColor;
		reference2 = new Color(0.3f, 0.1f, 0.05f, 1f);
		hairColor = hairColor;
		oldHeight = -1f;
		oldShape = -1f;
		AttachObject = new GameObject[6];
		Mains = new Texture[6];
		Subs = new Texture[6];
		Objcontain = new GameObject[6];
		base._002Ector();
	}

	private void SetChildLayer(Transform tr, int layer)
	{
		tr.gameObject.layer = layer;
		foreach (Transform item in tr)
		{
			SetChildLayer(item, layer);
		}
	}

	public void LinkObjectActive(AttachName aName, bool bActive)
	{
		if (Objcontain[(int)aName] != null)
		{
			Objcontain[(int)aName].SetActiveRecursively(bActive);
		}
	}

	private GameObject AttachGO(GameObject go, Texture main, Texture sub, string path, Vector3 position, Quaternion rotation)
	{
		if (go != null)
		{
			Transform transform = base.transform.Find(path);
			if (transform != null)
			{
				GameObject gameObject = (GameObject)Object.Instantiate((Object)go);
				gameObject.transform.parent = transform;
				gameObject.transform.localPosition = position;
				gameObject.transform.localRotation = rotation;
				gameObject.transform.localScale = Vector3.one;
				transform.localScale = Vector3.one;
				gameObject.GetComponent<Animation>().wrapMode = WrapMode.Loop;
				Component[] componentsInChildren = gameObject.GetComponentsInChildren(typeof(Renderer));
				Component[] array = componentsInChildren;
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					Renderer renderer = (Renderer)array[i];
					if (renderer.material.name.Contains("main") && (bool)main)
					{
						renderer.material.SetTexture("_MainTex", main);
						renderer.material.SetTexture("_SpecMap", mMainTexture);
					}
					else if (renderer.material.name.Contains("sub") && (bool)sub)
					{
						renderer.material.SetTexture("_MainTex", sub);
						renderer.material.SetTexture("_SpecMap", mSubTexture);
					}
					if (renderer.material.name.Contains("main"))
					{
						renderer.material.SetTexture("_SpecMap", mMainTexture);
					}
					else if (renderer.material.name.Contains("sub"))
					{
						renderer.material.SetTexture("_SpecMap", mSubTexture);
					}
				}
				SetChildLayer(gameObject.transform, base.gameObject.layer);
				return gameObject;
			}
		}
		return null;
	}

	private void SetAnimationWrapMode()
	{
		if ((bool)(heightAnimAdd = ((Component)this).GetComponent<Animation>()["height_Add"]))
		{
			heightAnimAdd.blendMode = AnimationBlendMode.Additive;
			heightAnimAdd.wrapMode = WrapMode.ClampForever;
			heightAnimAdd.layer = 100;
			heightAnimAdd.weight = 1f;
		}
		if ((bool)(shapeAnimAdd = ((Component)this).GetComponent<Animation>()["shape_Add"]))
		{
			shapeAnimAdd.blendMode = AnimationBlendMode.Additive;
			shapeAnimAdd.wrapMode = WrapMode.ClampForever;
			shapeAnimAdd.layer = 100;
			shapeAnimAdd.weight = 1f;
		}
		if ((bool)((Component)this).GetComponent<Animation>()["shape"])
		{
			((Component)this).GetComponent<Animation>()["shape"].wrapMode = WrapMode.ClampForever;
		}
		if ((bool)((Component)this).GetComponent<Animation>()["height"])
		{
			((Component)this).GetComponent<Animation>()["height"].wrapMode = WrapMode.ClampForever;
		}
	}

	public void Generate()
	{
		int num = clothes.Length;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if ((bool)clothes[i])
			{
				ActorWearSkinTable actorWearSkinTable = clothes[i].GetComponent(typeof(ActorWearSkinTable)) as ActorWearSkinTable;
				if (actorWearSkinTable == null)
				{
					Debug.LogError("Incorrect actor skin. Please reimport." + clothes[i].name, clothes[i]);
				}
				num2 += actorWearSkinTable.skins.Length;
			}
		}
		SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[num2];
		Material[] array2 = new Material[num2];
		CombineInstance[] array3 = new CombineInstance[num2];
		num2 = 0;
		for (int j = 0; j < num; j++)
		{
			if (!clothes[j])
			{
				continue;
			}
			ActorWearSkinTable actorWearSkinTable2 = (ActorWearSkinTable)clothes[j].GetComponent(typeof(ActorWearSkinTable));
			for (int k = 0; k < actorWearSkinTable2.skins.Length; k++)
			{
				array[num2] = actorWearSkinTable2.skins[k];
				array2[num2] = new Material(actorWearSkinTable2.skins[k].sharedMaterials[0]);
				if (array2[num2].name.Contains("sub"))
				{
					array2[num2].color = skinColor * 0.5f;
					array2[num2].mainTexture = secondaryTextures[j];
					array2[num2].SetColor("_Emission", skinColor * array2[num2].GetColor("_Emission"));
					if (array2[num2].HasProperty("_SpecMap"))
					{
						array2[num2].SetTexture("_SpecMap", mSubTexture);
					}
				}
				else
				{
					array2[num2].mainTexture = primaryTextures[j];
					if (array2[num2].HasProperty("_SpecMap"))
					{
						array2[num2].SetTexture("_SpecMap", mSubTexture);
					}
				}
				if (array2[num2].name.Contains("hair"))
				{
					array2[num2].color = hairColor * 0.5f;
					array2[num2].SetColor("_Emission", hairColor * array2[num2].GetColor("_Emission"));
					if (array2[num2].HasProperty("_SpecMap"))
					{
						array2[num2].SetTexture("_SpecMap", mSubTexture);
					}
				}
				array3[num2].mesh = array[num2].sharedMesh;
				array3[num2].subMeshIndex = 0;
				num2++;
			}
		}
		int num3 = 0;
		Transform[][] array4 = new Transform[num2][];
		for (int l = 0; l < num2; l++)
		{
			array4[l] = array[l].bones;
			num3 += array4[l].Length;
		}
		Transform[] array5 = new Transform[num3];
		num3 = 0;
		for (int m = 0; m < num2; m++)
		{
			int[] array6 = ((!female) ? ((ActorWearIndexTable)array[m].GetComponent(typeof(ActorWearIndexTable))).transformIndicesM : ((ActorWearIndexTable)array[m].GetComponent(typeof(ActorWearIndexTable))).transformIndicesF);
			int num4 = array4[m].Length;
			for (int n = 0; n < num4; n++)
			{
				array5[n + num3] = actorBones[array6[n]];
			}
			num3 += num4;
		}
		Mesh mesh = new Mesh();
		mesh.CombineMeshes(array3, mergeSubMeshes: false, useMatrices: false);
		SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)((Component)this).GetComponent<Renderer>();
		skinnedMeshRenderer.bones = array5;
		if ((bool)skinnedMeshRenderer.sharedMesh)
		{
			Object.DestroyImmediate(skinnedMeshRenderer.sharedMesh);
		}
		skinnedMeshRenderer.sharedMesh = mesh;
		skinnedMeshRenderer.sharedMaterials = array2;
		for (int num5 = 0; num5 < 6; num5++)
		{
			if (Objcontain[num5] != null)
			{
				Object.DestroyImmediate(Objcontain[num5]);
			}
		}
		Objcontain[0] = AttachGO(AttachObject[0], Mains[0], Subs[0], "Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 Head/Bip01 helmet01", Vector3.zero, Quaternion.Euler(90f, 0f, 0f));
		Objcontain[1] = AttachGO(AttachObject[1], Mains[1], Subs[1], "Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 Head/Bip01 glass01", Vector3.zero, Quaternion.Euler(90f, 0f, 0f));
		Objcontain[2] = AttachGO(AttachObject[2], Mains[2], Subs[2], "Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 L Clavicle/Bip01 L UpperArm/Bip01 L Forearm/Bip01 L Hand/Bip01 Lweapon01", Vector3.zero, Quaternion.Euler(90f, 0f, 0f));
		Objcontain[3] = AttachGO(AttachObject[3], Mains[3], Subs[3], "Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 R Hand/Bip01 Rweapon01", Vector3.zero, Quaternion.Euler(90f, 0f, 0f));
		Objcontain[5] = AttachGO(AttachObject[5], Mains[5], Subs[5], "Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 R Hand/Bip01 Rweapon01", Vector3.zero, Quaternion.Euler(90f, 0f, 0f));
		Objcontain[4] = AttachGO(AttachObject[4], Mains[4], Subs[4], "Bip01/Bip01 NonAccum/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 back01", Vector3.zero, Quaternion.Euler(90f, 0f, 0f));
		LinkObjectActive(AttachName.Zipline, bActive: false);
		SetAnimationWrapMode();
	}

	private void Update()
	{
		if ((bool)heightAnimAdd)
		{
			heightAnimAdd.enabled = true;
			heightAnimAdd.normalizedTime = height;
		}
		if ((bool)shapeAnimAdd)
		{
			shapeAnimAdd.enabled = true;
			shapeAnimAdd.normalizedTime = shape;
		}
		if ((oldHeight != height || oldShape != shape) && !bInitShape)
		{
			AnimationState animationState = ((Component)this).GetComponent<Animation>()["height"];
			AnimationState animationState2 = ((Component)this).GetComponent<Animation>()["shape"];
			if ((bool)animationState)
			{
				animationState.enabled = true;
				animationState.normalizedTime = height;
				animationState.layer = 100;
				animationState.weight = 1f;
			}
			if ((bool)animationState2)
			{
				animationState2.enabled = true;
				animationState2.normalizedTime = shape;
				animationState2.layer = 100;
				animationState2.weight = 1f;
			}
			((Component)this).GetComponent<Animation>().Sample();
			if ((bool)animationState)
			{
				animationState.enabled = false;
			}
			if ((bool)animationState2)
			{
				animationState2.enabled = false;
			}
			oldHeight = height;
			oldShape = shape;
		}
	}

	public void SetNewShape()
	{
		SetAnimationWrapMode();
		if (oldHeight != height || oldShape != shape)
		{
			bInitShape = true;
			AnimationState animationState = ((Component)this).GetComponent<Animation>()["height"];
			AnimationState animationState2 = ((Component)this).GetComponent<Animation>()["shape"];
			if ((bool)animationState)
			{
				animationState.enabled = true;
				animationState.normalizedTime = height;
				animationState.layer = 100;
				animationState.weight = 1f;
			}
			if ((bool)animationState2)
			{
				animationState2.enabled = true;
				animationState2.normalizedTime = shape;
				animationState2.layer = 100;
				animationState2.weight = 1f;
			}
			((Component)this).GetComponent<Animation>().Sample();
			if ((bool)animationState)
			{
				animationState.enabled = false;
			}
			if ((bool)animationState2)
			{
				animationState2.enabled = false;
			}
			oldHeight = height;
			oldShape = shape;
			bInitShape = false;
		}
	}

	private void OnDisable()
	{
		SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)((Component)this).GetComponent<Renderer>();
		if ((bool)skinnedMeshRenderer.sharedMesh)
		{
			Object.DestroyImmediate(skinnedMeshRenderer.sharedMesh);
		}
	}
}
