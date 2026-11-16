using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class MegaAttackMark : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated11 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated197
		{
			internal AssetLoader.ResultHolder _003C198_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated198
		{
			internal MeshFilter _003C199_003Amf_003E;

			internal RaycastHit _003C199_003Ahit_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated199
		{
			internal Transform _003C200_003AcollTrans_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated200
		{
			internal Matrix4x4 _003C201_003Am1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated201
		{
			internal Matrix4x4 _003C202_003Am2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated202
		{
			internal Vector3 _003C203_003Adiff_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated203
		{
			internal Matrix4x4 _003C204_003Am_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated204
		{
			internal TerrainData _003C205_003Aterrain_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated205
		{
			internal float _003C206_003AxFactor_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated206
		{
			internal float _003C207_003AzFactor_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated207
		{
			internal float _003C208_003AxRelative_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated208
		{
			internal float _003C209_003AzRelative_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated209
		{
			internal int _003C210_003AtXMin_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated210
		{
			internal int _003C211_003AtZMin_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated211
		{
			internal int _003C212_003AtXMax_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated212
		{
			internal int _003C213_003AtZMax_003E;
		}

		internal MegaAttackMark _003C12_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated201 _003C12_003Ascope202_003E;

		internal _003C_003Ec__CompilerGenerated202 _003C12_003Ascope203_003E;

		internal _003C_003Ec__CompilerGenerated197 _003C12_003Ascope198_003E;

		internal _003C_003Ec__CompilerGenerated199 _003C12_003Ascope200_003E;

		internal _003C_003Ec__CompilerGenerated211 _003C12_003Ascope212_003E;

		internal _003C_003Ec__CompilerGenerated212 _003C12_003Ascope213_003E;

		internal _003C_003Ec__CompilerGenerated210 _003C12_003Ascope211_003E;

		internal _003C_003Ec__CompilerGenerated206 _003C12_003Ascope207_003E;

		internal _003C_003Ec__CompilerGenerated207 _003C12_003Ascope208_003E;

		internal _003C_003Ec__CompilerGenerated203 _003C12_003Ascope204_003E;

		internal _003C_003Ec__CompilerGenerated208 _003C12_003Ascope209_003E;

		internal _003C_003Ec__CompilerGenerated200 _003C12_003Ascope201_003E;

		internal _003C_003Ec__CompilerGenerated205 _003C12_003Ascope206_003E;

		internal _003C_003Ec__CompilerGenerated198 _003C12_003Ascope199_003E;

		internal _003C_003Ec__CompilerGenerated204 _003C12_003Ascope205_003E;

		internal _003C_003Ec__CompilerGenerated209 _003C12_003Ascope210_003E;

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

		public _003C_003Ec__CompilerGenerated11(int _0024PC, MegaAttackMark parent)
		{
			this._0024PC = _0024PC;
			_003C12_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C12_003A_003C_003ETHIS_003E.m_Shader = Shader.Find("shadow");
					if (!_003C12_003A_003C_003ETHIS_003E.m_Shader)
					{
						UnityEngine.Object.Destroy(_003C12_003A_003C_003ETHIS_003E.gameObject);
						_0024PC = -1;
						goto default;
					}
					_ = 52;
					_003C12_003Ascope198_003E = new _003C_003Ec__CompilerGenerated197();
					_003C12_003Ascope198_003E._003C198_003Arh_003E = new AssetLoader.ResultHolder();
					_003C12_003Ascope198_003E._003C198_003Arh_003E.result = null;
					_0024current = AssetLoader.RequestLoad("Texture/mega_area_e01_1.dds", typeof(Texture2D), _003C12_003Ascope198_003E._003C198_003Arh_003E);
					_0024PC = 1;
					break;
				case 1:
					if (_003C12_003Ascope198_003E._003C198_003Arh_003E.result != null)
					{
						_003C12_003A_003C_003ETHIS_003E.m_Texture = (Texture2D)_003C12_003Ascope198_003E._003C198_003Arh_003E.result;
						goto IL_015c;
					}
					_0024current = AssetLoader.RequestLoad("Texture/char_shadow.dds", typeof(Texture2D), _003C12_003Ascope198_003E._003C198_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					if (_003C12_003Ascope198_003E._003C198_003Arh_003E.result != null)
					{
						_003C12_003A_003C_003ETHIS_003E.m_Texture = (Texture2D)_003C12_003Ascope198_003E._003C198_003Arh_003E.result;
					}
					goto IL_015c;
				case 3:
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_015c:
					if (_003C12_003A_003C_003ETHIS_003E.m_Texture != null)
					{
						_003C12_003A_003C_003ETHIS_003E.m_Texture.wrapMode = TextureWrapMode.Clamp;
					}
					_003C12_003A_003C_003ETHIS_003E.mesh = new Mesh();
					((Component)_003C12_003A_003C_003ETHIS_003E).GetComponent<Renderer>().enabled = true;
					((Component)_003C12_003A_003C_003ETHIS_003E).GetComponent<Renderer>().material = new Material(_003C12_003A_003C_003ETHIS_003E.m_Shader);
					((Component)_003C12_003A_003C_003ETHIS_003E).GetComponent<Renderer>().material.mainTexture = _003C12_003A_003C_003ETHIS_003E.m_Texture;
					_ = 53;
					_003C12_003Ascope199_003E = new _003C_003Ec__CompilerGenerated198();
					_003C12_003Ascope199_003E._003C199_003Amf_003E = (MeshFilter)_003C12_003A_003C_003ETHIS_003E.GetComponent(typeof(MeshFilter));
					_003C12_003Ascope199_003E._003C199_003Amf_003E.sharedMesh = null;
					if (Physics.Raycast(_003C12_003A_003C_003ETHIS_003E.kTargetPos + Vector3.up * _003C12_003A_003C_003ETHIS_003E.maxNegDistance, Vector3.down, out _003C12_003Ascope199_003E._003C199_003Ahit_003E, _003C12_003A_003C_003ETHIS_003E.maxDistance))
					{
						if ((object)_003C12_003Ascope199_003E._003C199_003Ahit_003E.collider.GetType() == typeof(MeshCollider))
						{
							_ = 54;
							_003C12_003Ascope200_003E = new _003C_003Ec__CompilerGenerated199();
							_003C12_003Ascope200_003E._003C200_003AcollTrans_003E = _003C12_003Ascope199_003E._003C199_003Ahit_003E.collider.transform;
							if (_003C12_003Ascope200_003E._003C200_003AcollTrans_003E.tag != "Water")
							{
								_003C12_003A_003C_003ETHIS_003E.transform.position = _003C12_003Ascope200_003E._003C200_003AcollTrans_003E.position + Vector3.up * _003C12_003A_003C_003ETHIS_003E.offsetMesh;
								_003C12_003A_003C_003ETHIS_003E.transform.rotation = _003C12_003Ascope200_003E._003C200_003AcollTrans_003E.rotation;
								_003C12_003A_003C_003ETHIS_003E.transform.localScale = _003C12_003Ascope200_003E._003C200_003AcollTrans_003E.lossyScale;
								_ = 55;
								_003C12_003Ascope201_003E = new _003C_003Ec__CompilerGenerated200();
								_003C12_003Ascope201_003E._003C201_003Am1_003E = _003C12_003A_003C_003ETHIS_003E.transform.localToWorldMatrix;
								_ = 56;
								_003C12_003Ascope202_003E = new _003C_003Ec__CompilerGenerated201();
								_003C12_003Ascope202_003E._003C202_003Am2_003E = Matrix4x4.identity;
								_003C12_003Ascope202_003E._003C202_003Am2_003E[0] = _003C12_003Ascope201_003E._003C201_003Am1_003E[0] / _003C12_003A_003C_003ETHIS_003E.scale;
								_003C12_003Ascope202_003E._003C202_003Am2_003E[4] = _003C12_003Ascope201_003E._003C201_003Am1_003E[4] / _003C12_003A_003C_003ETHIS_003E.scale;
								_003C12_003Ascope202_003E._003C202_003Am2_003E[8] = _003C12_003Ascope201_003E._003C201_003Am1_003E[8] / _003C12_003A_003C_003ETHIS_003E.scale;
								_003C12_003Ascope202_003E._003C202_003Am2_003E[12] = 0.5f - (_003C12_003A_003C_003ETHIS_003E.kTargetPos.x - _003C12_003Ascope201_003E._003C201_003Am1_003E[12]) / _003C12_003A_003C_003ETHIS_003E.scale;
								_003C12_003Ascope202_003E._003C202_003Am2_003E[1] = _003C12_003Ascope201_003E._003C201_003Am1_003E[2] / _003C12_003A_003C_003ETHIS_003E.scale;
								_003C12_003Ascope202_003E._003C202_003Am2_003E[5] = _003C12_003Ascope201_003E._003C201_003Am1_003E[6] / _003C12_003A_003C_003ETHIS_003E.scale;
								_003C12_003Ascope202_003E._003C202_003Am2_003E[9] = _003C12_003Ascope201_003E._003C201_003Am1_003E[10] / _003C12_003A_003C_003ETHIS_003E.scale;
								_003C12_003Ascope202_003E._003C202_003Am2_003E[13] = 0.5f - (_003C12_003A_003C_003ETHIS_003E.kTargetPos.z - _003C12_003Ascope201_003E._003C201_003Am1_003E[14]) / _003C12_003A_003C_003ETHIS_003E.scale;
								((Component)_003C12_003A_003C_003ETHIS_003E).GetComponent<Renderer>().material.SetMatrix("_TexGen", _003C12_003Ascope202_003E._003C202_003Am2_003E);
								_003C12_003Ascope199_003E._003C199_003Amf_003E.sharedMesh = ((MeshCollider)_003C12_003Ascope199_003E._003C199_003Ahit_003E.collider).sharedMesh;
							}
						}
						else if ((object)_003C12_003Ascope199_003E._003C199_003Ahit_003E.collider.GetType() == typeof(TerrainCollider))
						{
							_003C12_003A_003C_003ETHIS_003E.transform.position = _003C12_003Ascope199_003E._003C199_003Ahit_003E.transform.position + Vector3.up * _003C12_003A_003C_003ETHIS_003E.offsetTerrain;
							_003C12_003A_003C_003ETHIS_003E.transform.rotation = _003C12_003Ascope199_003E._003C199_003Ahit_003E.transform.rotation;
							_003C12_003A_003C_003ETHIS_003E.transform.localScale = Vector3.one;
							_ = 57;
							_003C12_003Ascope203_003E = new _003C_003Ec__CompilerGenerated202();
							_003C12_003Ascope203_003E._003C203_003Adiff_003E = _003C12_003A_003C_003ETHIS_003E.kTargetPos - _003C12_003A_003C_003ETHIS_003E.transform.position;
							_ = 58;
							_003C12_003Ascope204_003E = new _003C_003Ec__CompilerGenerated203();
							_003C12_003Ascope204_003E._003C204_003Am_003E = Matrix4x4.identity;
							_003C12_003Ascope204_003E._003C204_003Am_003E[0] = 1f / _003C12_003A_003C_003ETHIS_003E.scale;
							_003C12_003Ascope204_003E._003C204_003Am_003E[4] = 0f;
							_003C12_003Ascope204_003E._003C204_003Am_003E[8] = 0f;
							_003C12_003Ascope204_003E._003C204_003Am_003E[12] = 0.5f - _003C12_003Ascope203_003E._003C203_003Adiff_003E.x / _003C12_003A_003C_003ETHIS_003E.scale;
							_003C12_003Ascope204_003E._003C204_003Am_003E[1] = 0f;
							_003C12_003Ascope204_003E._003C204_003Am_003E[5] = 0f;
							_003C12_003Ascope204_003E._003C204_003Am_003E[9] = 1f / _003C12_003A_003C_003ETHIS_003E.scale;
							_003C12_003Ascope204_003E._003C204_003Am_003E[13] = 0.5f - _003C12_003Ascope203_003E._003C203_003Adiff_003E.z / _003C12_003A_003C_003ETHIS_003E.scale;
							((Component)_003C12_003A_003C_003ETHIS_003E).GetComponent<Renderer>().material.SetMatrix("_TexGen", _003C12_003Ascope204_003E._003C204_003Am_003E);
							_ = 59;
							_003C12_003Ascope205_003E = new _003C_003Ec__CompilerGenerated204();
							_003C12_003Ascope205_003E._003C205_003Aterrain_003E = ((TerrainCollider)_003C12_003Ascope199_003E._003C199_003Ahit_003E.collider).terrainData;
							_ = 60;
							_003C12_003Ascope206_003E = new _003C_003Ec__CompilerGenerated205();
							_003C12_003Ascope206_003E._003C206_003AxFactor_003E = _003C12_003Ascope205_003E._003C205_003Aterrain_003E.size.x / (float)(_003C12_003Ascope205_003E._003C205_003Aterrain_003E.heightmapResolution - 1);
							_ = 61;
							_003C12_003Ascope207_003E = new _003C_003Ec__CompilerGenerated206();
							_003C12_003Ascope207_003E._003C207_003AzFactor_003E = _003C12_003Ascope205_003E._003C205_003Aterrain_003E.size.z / (float)(_003C12_003Ascope205_003E._003C205_003Aterrain_003E.heightmapResolution - 1);
							_ = 62;
							_003C12_003Ascope208_003E = new _003C_003Ec__CompilerGenerated207();
							_003C12_003Ascope208_003E._003C208_003AxRelative_003E = _003C12_003A_003C_003ETHIS_003E.kTargetPos.x - _003C12_003A_003C_003ETHIS_003E.transform.position.x;
							_ = 63;
							_003C12_003Ascope209_003E = new _003C_003Ec__CompilerGenerated208();
							_003C12_003Ascope209_003E._003C209_003AzRelative_003E = _003C12_003A_003C_003ETHIS_003E.kTargetPos.z - _003C12_003A_003C_003ETHIS_003E.transform.position.z;
							_ = 64;
							_003C12_003Ascope210_003E = new _003C_003Ec__CompilerGenerated209();
							_003C12_003Ascope210_003E._003C210_003AtXMin_003E = (int)Mathf.Floor((_003C12_003Ascope208_003E._003C208_003AxRelative_003E - _003C12_003A_003C_003ETHIS_003E.scale * 0.5f) / _003C12_003Ascope206_003E._003C206_003AxFactor_003E) - 1;
							_ = 65;
							_003C12_003Ascope211_003E = new _003C_003Ec__CompilerGenerated210();
							_003C12_003Ascope211_003E._003C211_003AtZMin_003E = (int)Mathf.Floor((_003C12_003Ascope209_003E._003C209_003AzRelative_003E - _003C12_003A_003C_003ETHIS_003E.scale * 0.5f) / _003C12_003Ascope207_003E._003C207_003AzFactor_003E) - 1;
							_ = 66;
							_003C12_003Ascope212_003E = new _003C_003Ec__CompilerGenerated211();
							_003C12_003Ascope212_003E._003C212_003AtXMax_003E = (int)Mathf.Ceil((_003C12_003Ascope208_003E._003C208_003AxRelative_003E + _003C12_003A_003C_003ETHIS_003E.scale * 0.5f) / _003C12_003Ascope206_003E._003C206_003AxFactor_003E) + 1;
							_ = 67;
							_003C12_003Ascope213_003E = new _003C_003Ec__CompilerGenerated212();
							_003C12_003Ascope213_003E._003C213_003AtZMax_003E = (int)Mathf.Ceil((_003C12_003Ascope209_003E._003C209_003AzRelative_003E + _003C12_003A_003C_003ETHIS_003E.scale * 0.5f) / _003C12_003Ascope207_003E._003C207_003AzFactor_003E) + 1;
							if (_003C12_003Ascope210_003E._003C210_003AtXMin_003E < 0)
							{
								_003C12_003Ascope210_003E._003C210_003AtXMin_003E = 0;
							}
							if (_003C12_003Ascope211_003E._003C211_003AtZMin_003E < 0)
							{
								_003C12_003Ascope211_003E._003C211_003AtZMin_003E = 0;
							}
							if (_003C12_003Ascope212_003E._003C212_003AtXMax_003E > _003C12_003Ascope205_003E._003C205_003Aterrain_003E.heightmapResolution - 1)
							{
								_003C12_003Ascope212_003E._003C212_003AtXMax_003E = _003C12_003Ascope205_003E._003C205_003Aterrain_003E.heightmapResolution - 1;
							}
							if (_003C12_003Ascope213_003E._003C213_003AtZMax_003E > _003C12_003Ascope205_003E._003C205_003Aterrain_003E.heightmapResolution - 1)
							{
								_003C12_003Ascope213_003E._003C213_003AtZMax_003E = _003C12_003Ascope205_003E._003C205_003Aterrain_003E.heightmapResolution - 1;
							}
							_003C12_003Ascope199_003E._003C199_003Amf_003E.sharedMesh = _003C12_003A_003C_003ETHIS_003E.mesh;
							_003C12_003Ascope205_003E._003C205_003Aterrain_003E.GetSubMesh(_003C12_003Ascope210_003E._003C210_003AtXMin_003E, _003C12_003Ascope211_003E._003C211_003AtZMin_003E, _003C12_003Ascope212_003E._003C212_003AtXMax_003E - _003C12_003Ascope210_003E._003C210_003AtXMin_003E + 1, _003C12_003Ascope213_003E._003C213_003AtZMax_003E - _003C12_003Ascope211_003E._003C211_003AtZMin_003E + 1, _003C12_003A_003C_003ETHIS_003E.mesh);
						}
					}
					_0024current = 0;
					_0024PC = 3;
					break;
				}
				return true;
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
			case 2:
			case 3:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private const float maxVertexDist = 0.70710677f;

	public float scale = 1f;

	public float maxDistance = 8f;

	public float maxNegDistance = 1f;

	public float offsetTerrain = 0.05f;

	public float offsetMesh = 0.07f;

	public int maxVertices = 1536;

	public float fMaxTimer = 5f;

	public Vector3 kTargetPos;

	private Texture2D m_Texture;

	private Shader m_Shader;

	private Mesh mesh;

	private IEnumerator Start()
	{
		_ = 51;
		_003C_003Ec__CompilerGenerated11 obj = new _003C_003Ec__CompilerGenerated11(0, this);
		return obj;
	}

	private void Update()
	{
		fMaxTimer -= Time.deltaTime;
		if (fMaxTimer < 0f)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
