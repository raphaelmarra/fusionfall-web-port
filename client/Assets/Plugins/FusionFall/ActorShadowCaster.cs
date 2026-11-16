using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class ActorShadowCaster : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal ActorShadowCaster _003C1_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated0(int _0024PC, ActorShadowCaster parent)
		{
			this._0024PC = _0024PC;
			_003C1_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C1_003A_003C_003ETHIS_003E.groundY = _003C1_003A_003C_003ETHIS_003E.transform.parent.position.y;
					_003C1_003A_003C_003ETHIS_003E.RegisterModelReady();
					if (ms_ShadowShader != null && ms_ShadowTexture != null)
					{
						((Component)_003C1_003A_003C_003ETHIS_003E).GetComponent<Renderer>().material = new Material(ms_ShadowShader);
						((Component)_003C1_003A_003C_003ETHIS_003E).GetComponent<Renderer>().material.mainTexture = ms_ShadowTexture;
					}
					else
					{
						Debug.LogError("Failed preloading shadow texture or shader");
					}
					_0024current = 0;
					_0024PC = 1;
					return true;
				case 1:
					OptionObserver.RegisterForNotifications(_003C1_003A_003C_003ETHIS_003E.gameObject);
					_0024PC = -1;
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public delegate void CheckOverHit(Color col);

	private const float maxVertexDist = 0.70710677f;

	public float scale = 1f;

	public float maxDistance = 8f;

	public float maxNegDistance = 1f;

	public float offsetTerrain = 0.07f;

	public float offsetMesh = 0.07f;

	public int maxVertices = 1536;

	public float groundY;

	public bool bAutoUpdate = true;

	private Vector3 lastPosition;

	private Quaternion lastRotation;

	private Material[] actorMaterials;

	private Color[] actorMaterialColors;

	private Mesh mesh;

	private bool isEnabledInOptions = true;

	private static Texture2D ms_ShadowTexture;

	private static Shader ms_ShadowShader;

	public CheckOverHit overhit;

	private MeshFilter mf;

	private bool bRefesh;

	public static void PreloadAssets()
	{
		ms_ShadowShader = Shader.Find("shadow");
		if (ms_ShadowShader == null)
		{
			Debug.Log("Unable to find shadow.shader for Actor use");
		}
		ms_ShadowTexture = AssetLoader.Load("Texture/char_shadow.dds", typeof(Texture2D)) as Texture2D;
		if ((bool)ms_ShadowTexture)
		{
			ms_ShadowTexture.wrapMode = TextureWrapMode.Clamp;
		}
	}

	public void SetupRenderOptions()
	{
		isEnabledInOptions = true;
		if (transform.parent.gameObject.layer == LayerMask.NameToLayer("Npc") && !cnOption.graphicOption.GetNpcShadows())
		{
			isEnabledInOptions = false;
		}
		if (transform.parent.gameObject.layer == LayerMask.NameToLayer("User") && !cnOption.graphicOption.GetPlayerShadows())
		{
			isEnabledInOptions = false;
		}
		if (transform.parent.gameObject.layer == LayerMask.NameToLayer("OwnUser") && !cnOption.graphicOption.GetOwnPlayerShadow())
		{
			isEnabledInOptions = false;
		}
	}

	public void RegisterModelReady()
	{
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		bool flag = false;
		Component[] componentsInChildren = transform.parent.GetComponentsInChildren(typeof(Renderer));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = (Renderer)componentsInChildren[i];
			if (!(renderer != ((Component)this).GetComponent<Renderer>()))
			{
				continue;
			}
			Material[] materials = renderer.materials;
			int num2 = materials.Length;
			for (int j = 0; j < num2; j++)
			{
				Material material = materials[j];
				if (material.HasProperty("_Color"))
				{
					arrayList.Add(material);
					arrayList2.Add(material.color);
				}
			}
			if (!flag)
			{
				VisibleSwitch visibleSwitch = renderer.GetComponent(typeof(VisibleSwitch)) as VisibleSwitch;
				if (visibleSwitch == null)
				{
					visibleSwitch = (VisibleSwitch)renderer.gameObject.AddComponent(typeof(VisibleSwitch));
				}
				visibleSwitch.switchable = this;
				flag = true;
			}
		}
		actorMaterials = arrayList.ToArray(typeof(Material)) as Material[];
		actorMaterialColors = arrayList2.ToArray(typeof(Color)) as Color[];
		ref Vector3 reference = ref lastPosition;
		reference = new Vector3(0f, 0f, 0f);
	}

	private IEnumerator Start()
	{
		_ = 1;
		_003C_003Ec__CompilerGenerated0 obj = new _003C_003Ec__CompilerGenerated0(0, this);
		return obj;
	}

	private void OnEnable()
	{
		mf = (MeshFilter)GetComponent(typeof(MeshFilter));
		if (!isEnabledInOptions)
		{
			enabled = false;
			return;
		}
		if (mesh == null)
		{
			mesh = new Mesh();
		}
		((Component)this).GetComponent<Renderer>().enabled = true;
		bRefesh = true;
	}

	private void OnDisable()
	{
		if (mesh != null)
		{
			UnityEngine.Object.Destroy(mesh);
		}
		((Component)this).GetComponent<Renderer>().enabled = false;
	}

	public void OnUpdate()
	{
		if (!enabled || mesh == null)
		{
			return;
		}
		Transform parent = base.transform.parent;
		if (Vector3.Distance(parent.position, Camera.main.transform.position) > 30f)
		{
			((Component)this).GetComponent<Renderer>().enabled = false;
			return;
		}
		((Component)this).GetComponent<Renderer>().enabled = true;
		if (parent.rotation == lastRotation && !bRefesh && (parent.position == lastPosition || Vector3.Distance(parent.position, lastPosition) < 0.5f * Time.deltaTime))
		{
			return;
		}
		bRefesh = false;
		Color color = Color.white;
		if (Physics.Raycast(parent.position + Vector3.up * maxNegDistance, Vector3.down, out var hitInfo, maxDistance))
		{
			groundY = hitInfo.point.y;
			if ((object)hitInfo.collider.GetType() == typeof(MeshCollider))
			{
				Transform transform = hitInfo.collider.transform;
				if (transform.tag != "Water")
				{
					base.transform.position = transform.position + Vector3.up * offsetMesh;
					base.transform.rotation = transform.rotation;
					base.transform.localScale = transform.lossyScale;
					Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
					Matrix4x4 identity = Matrix4x4.identity;
					identity[0] = localToWorldMatrix[0] / scale;
					identity[4] = localToWorldMatrix[4] / scale;
					identity[8] = localToWorldMatrix[8] / scale;
					identity[12] = 0.5f - (parent.position.x - localToWorldMatrix[12]) / scale;
					identity[1] = localToWorldMatrix[2] / scale;
					identity[5] = localToWorldMatrix[6] / scale;
					identity[9] = localToWorldMatrix[10] / scale;
					identity[13] = 0.5f - (parent.position.z - localToWorldMatrix[14]) / scale;
					((Component)this).GetComponent<Renderer>().material.SetMatrix("_TexGen", identity);
					mf.sharedMesh = ((MeshCollider)hitInfo.collider).sharedMesh;
				}
				else
				{
					mf.sharedMesh = null;
				}
			}
			else if ((object)hitInfo.collider.GetType() == typeof(TerrainCollider))
			{
				base.transform.position = hitInfo.transform.position + Vector3.up * offsetTerrain;
				base.transform.rotation = hitInfo.transform.rotation;
				base.transform.localScale = Vector3.one;
				Vector3 vector = parent.position - base.transform.position;
				Matrix4x4 identity2 = Matrix4x4.identity;
				identity2[0] = 1f / scale;
				identity2[4] = 0f;
				identity2[8] = 0f;
				identity2[12] = 0.5f - vector.x / scale;
				identity2[1] = 0f;
				identity2[5] = 0f;
				identity2[9] = 1f / scale;
				identity2[13] = 0.5f - vector.z / scale;
				((Component)this).GetComponent<Renderer>().material.SetMatrix("_TexGen", identity2);
				TerrainData terrainData = ((TerrainCollider)hitInfo.collider).terrainData;
				float num = terrainData.size.x / (float)(terrainData.heightmapResolution - 1);
				float num2 = terrainData.size.z / (float)(terrainData.heightmapResolution - 1);
				float num3 = parent.position.x - base.transform.position.x;
				float num4 = parent.position.z - base.transform.position.z;
				int num5 = (int)Mathf.Floor((num3 - scale * 0.5f) / num) - 1;
				int num6 = (int)Mathf.Floor((num4 - scale * 0.5f) / num2) - 1;
				int num7 = (int)Mathf.Ceil((num3 + scale * 0.5f) / num) + 1;
				int num8 = (int)Mathf.Ceil((num4 + scale * 0.5f) / num2) + 1;
				if (num5 < 0)
				{
					num5 = 0;
				}
				if (num6 < 0)
				{
					num6 = 0;
				}
				if (num7 > terrainData.heightmapResolution - 1)
				{
					num7 = terrainData.heightmapResolution - 1;
				}
				if (num8 > terrainData.heightmapResolution - 1)
				{
					num8 = terrainData.heightmapResolution - 1;
				}
				mf.sharedMesh = mesh;
				terrainData.GetSubMesh(num5, num6, num7 - num5 + 1, num8 - num6 + 1, mesh);
				Texture2D lightmap = Compat25.GetTerrainLightmap(terrainData);
				if ((bool)lightmap)
				{
					float u = num3 / terrainData.size.x;
					float v = num4 / terrainData.size.z;
					color = lightmap.GetPixelBilinear(u, v);
				}
			}
			else
			{
				mf.sharedMesh = null;
			}
		}
		else
		{
			groundY = parent.position.y - maxDistance;
			mf.sharedMesh = null;
		}
		lastPosition = parent.position;
		lastRotation = parent.rotation;
		for (int i = 0; i < actorMaterials.Length; i++)
		{
			Color color2 = actorMaterials[i].color;
			Color color3 = actorMaterialColors[i] * color;
			color3.a = color2.a;
			actorMaterials[i].color = color3;
		}
		if (overhit != null)
		{
			overhit(color);
		}
	}

	public void OnUpdateNano()
	{
		if (!enabled || mesh == null)
		{
			return;
		}
		Transform parent = base.transform.parent;
		if (Vector3.Distance(parent.position, Camera.main.transform.position) > 30f)
		{
			((Component)this).GetComponent<Renderer>().enabled = false;
			return;
		}
		((Component)this).GetComponent<Renderer>().enabled = true;
		if (parent.rotation == lastRotation && !bRefesh && (parent.position == lastPosition || Vector3.Distance(parent.position, lastPosition) < 0.5f * Time.deltaTime))
		{
			return;
		}
		bRefesh = false;
		Color color = Color.white;
		if (Physics.Raycast(parent.position + Vector3.up * maxNegDistance, Vector3.down, out var hitInfo, 15f))
		{
			groundY = hitInfo.point.y;
			if ((object)hitInfo.collider.GetType() == typeof(MeshCollider))
			{
				Transform transform = hitInfo.collider.transform;
				if (!(transform.tag != "Water"))
				{
					mf.sharedMesh = null;
				}
			}
			else if ((object)hitInfo.collider.GetType() == typeof(TerrainCollider))
			{
				base.transform.position = hitInfo.transform.position + Vector3.up * offsetTerrain;
				base.transform.rotation = hitInfo.transform.rotation;
				base.transform.localScale = Vector3.one;
				Vector3 vector = parent.position - base.transform.position;
				Matrix4x4 identity = Matrix4x4.identity;
				identity[0] = 1f / scale;
				identity[4] = 0f;
				identity[8] = 0f;
				identity[12] = 0.5f - vector.x / scale;
				identity[1] = 0f;
				identity[5] = 0f;
				identity[9] = 1f / scale;
				identity[13] = 0.5f - vector.z / scale;
				((Component)this).GetComponent<Renderer>().material.SetMatrix("_TexGen", identity);
				TerrainData terrainData = ((TerrainCollider)hitInfo.collider).terrainData;
				float num = terrainData.size.x / (float)(terrainData.heightmapResolution - 1);
				float num2 = terrainData.size.z / (float)(terrainData.heightmapResolution - 1);
				float num3 = parent.position.x - base.transform.position.x;
				float num4 = parent.position.z - base.transform.position.z;
				int num5 = (int)Mathf.Floor((num3 - scale * 0.5f) / num) - 1;
				int num6 = (int)Mathf.Floor((num4 - scale * 0.5f) / num2) - 1;
				int num7 = (int)Mathf.Ceil((num3 + scale * 0.5f) / num) + 1;
				int num8 = (int)Mathf.Ceil((num4 + scale * 0.5f) / num2) + 1;
				if (num5 < 0)
				{
					num5 = 0;
				}
				if (num6 < 0)
				{
					num6 = 0;
				}
				if (num7 > terrainData.heightmapResolution - 1)
				{
					num7 = terrainData.heightmapResolution - 1;
				}
				if (num8 > terrainData.heightmapResolution - 1)
				{
					num8 = terrainData.heightmapResolution - 1;
				}
				Texture2D lightmap = Compat25.GetTerrainLightmap(terrainData);
				if ((bool)lightmap)
				{
					float u = num3 / terrainData.size.x;
					float v = num4 / terrainData.size.z;
					color = lightmap.GetPixelBilinear(u, v);
				}
			}
			else
			{
				mf.sharedMesh = null;
			}
		}
		else
		{
			groundY = parent.position.y - maxDistance;
			mf.sharedMesh = null;
		}
		lastPosition = parent.position;
		lastRotation = parent.rotation;
		for (int i = 0; i < actorMaterials.Length; i++)
		{
			Color color2 = actorMaterials[i].color;
			Color color3 = actorMaterialColors[i] * color;
			color3.a = color2.a;
			actorMaterials[i].color = color3;
		}
	}

	private void Update()
	{
		if (bAutoUpdate)
		{
			OnUpdate();
		}
	}
}
