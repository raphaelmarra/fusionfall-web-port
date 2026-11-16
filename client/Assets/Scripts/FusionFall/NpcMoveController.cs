using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NpcMoveController : MonoBehaviour
{
	public enum FuncType
	{
		Move,
		Damage,
		Attack,
		AttackResult,
		WarHeadHit,
		SkillReady,
		CorruptionReady,
		CorruptionHit,
		MakeGameIcon,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated94 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated470
		{
			internal string _003C364_003AskinTextureName_003E;

			internal Transform _003C364_003Aactor_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated471
		{
			internal string _003C365_003Akfmname_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated472
		{
			internal AssetLoader.ResultHolder _003C366_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated473
		{
			internal GameObject _003C367_003Aprefab_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated474
		{
			internal GameObject _003C368_003AGO_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated475
		{
			internal ActorSkinCombiner _003C369_003AactorSkin_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated476
		{
			internal AssetLoader.ResultHolder _003C370_003Arh4_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated477
		{
			internal AssetLoader.ResultHolder _003C371_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated478
		{
			internal AssetLoader.ResultHolder _003C372_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated479
		{
			internal ActorShadowCaster _003C373_003Ashadow_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated480
		{
			internal string _003C374_003Aname1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated481
		{
			internal AssetLoader.ResultHolder _003C375_003Arh5_003E;
		}

		internal NpcMoveController _003C95_003A_003C_003ETHIS_003E;

		internal HNpcTableElement _003C95_003Ahnpc_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated475 _003C95_003Ascope369_003E;

		internal _003C_003Ec__CompilerGenerated472 _003C95_003Ascope366_003E;

		internal _003C_003Ec__CompilerGenerated473 _003C95_003Ascope367_003E;

		internal _003C_003Ec__CompilerGenerated471 _003C95_003Ascope365_003E;

		internal _003C_003Ec__CompilerGenerated476 _003C95_003Ascope370_003E;

		internal _003C_003Ec__CompilerGenerated481 _003C95_003Ascope375_003E;

		internal _003C_003Ec__CompilerGenerated474 _003C95_003Ascope368_003E;

		internal _003C_003Ec__CompilerGenerated480 _003C95_003Ascope374_003E;

		internal _003C_003Ec__CompilerGenerated477 _003C95_003Ascope371_003E;

		internal _003C_003Ec__CompilerGenerated479 _003C95_003Ascope373_003E;

		internal _003C_003Ec__CompilerGenerated470 _003C95_003Ascope364_003E;

		internal _003C_003Ec__CompilerGenerated478 _003C95_003Ascope372_003E;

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

		public _003C_003Ec__CompilerGenerated94(int _0024PC, NpcMoveController parent)
		{
			this._0024PC = _0024PC;
			_003C95_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C95_003A_003C_003ETHIS_003E.bLoadComplete = false;
					_ = 308;
					_003C95_003Ascope364_003E = new _003C_003Ec__CompilerGenerated470();
					_003C95_003Ascope364_003E._003C364_003AskinTextureName_003E = "";
					_ = 309;
					_003C95_003Ascope365_003E = new _003C_003Ec__CompilerGenerated471();
					goto case 1;
				case 1:
					if (!GameFrame.IsReadyForPlay())
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					if (_003C95_003Ahnpc_003E.iType % 2 == 0)
					{
						_003C95_003Ascope365_003E._003C365_003Akfmname_003E = "Actor/w.kfm";
						_003C95_003Ascope364_003E._003C364_003AskinTextureName_003E = "f_skin.dds";
					}
					else
					{
						_003C95_003Ascope365_003E._003C365_003Akfmname_003E = "Actor/m.kfm";
						_003C95_003Ascope364_003E._003C364_003AskinTextureName_003E = "m_skin.dds";
					}
					_ = 310;
					_003C95_003Ascope366_003E = new _003C_003Ec__CompilerGenerated472();
					_003C95_003Ascope366_003E._003C366_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C95_003Ascope365_003E._003C365_003Akfmname_003E, typeof(GameObject), _003C95_003Ascope366_003E._003C366_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					_ = 311;
					_003C95_003Ascope367_003E = new _003C_003Ec__CompilerGenerated473();
					_003C95_003Ascope367_003E._003C367_003Aprefab_003E = _003C95_003Ascope366_003E._003C366_003Arh_003E.result as GameObject;
					if (_003C95_003Ascope367_003E._003C367_003Aprefab_003E == null)
					{
						_003C95_003A_003C_003ETHIS_003E.bLoadComplete = true;
						Debug.LogError("hnpc actor load error");
						_0024PC = -1;
					}
					else
					{
						if ((bool)_003C95_003Ascope367_003E._003C367_003Aprefab_003E.GetComponent<Animation>())
						{
							_003C95_003Ascope367_003E._003C367_003Aprefab_003E.GetComponent<Animation>().playAutomatically = false;
						}
						_ = 312;
						_003C95_003Ascope368_003E = new _003C_003Ec__CompilerGenerated474();
						_003C95_003Ascope368_003E._003C368_003AGO_003E = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C95_003Ascope367_003E._003C367_003Aprefab_003E, _003C95_003A_003C_003ETHIS_003E.transform.position, _003C95_003A_003C_003ETHIS_003E.transform.rotation);
						_003C95_003Ascope364_003E._003C364_003Aactor_003E = _003C95_003Ascope368_003E._003C368_003AGO_003E.transform;
						if (!(_003C95_003Ascope364_003E._003C364_003Aactor_003E == null))
						{
							_ = 313;
							_003C95_003Ascope369_003E = new _003C_003Ec__CompilerGenerated475();
							_003C95_003Ascope369_003E._003C369_003AactorSkin_003E = (ActorSkinCombiner)_003C95_003Ascope364_003E._003C364_003Aactor_003E.GetComponent(typeof(ActorSkinCombiner));
							if (_003C95_003Ahnpc_003E.iType % 2 == 0)
							{
								_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.female = true;
							}
							else
							{
								_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.female = false;
							}
							_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.mMainTexture = UserContainer.GetMainSpec();
							_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.mSubTexture = UserContainer.GetSubSpec();
							_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.clothes = new GameObject[6];
							_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.primaryTextures = new Texture[6];
							_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.secondaryTextures = new Texture[6];
							_ = 314;
							_003C95_003Ascope370_003E = new _003C_003Ec__CompilerGenerated476();
							_003C95_003Ascope370_003E._003C370_003Arh4_003E = new AssetLoader.ResultHolder();
							_ = 315;
							_003C95_003Ascope371_003E = new _003C_003Ec__CompilerGenerated477();
							_003C95_003Ascope371_003E._003C371_003Arh3_003E = new AssetLoader.ResultHolder();
							_ = 316;
							_003C95_003Ascope372_003E = new _003C_003Ec__CompilerGenerated478();
							_003C95_003Ascope372_003E._003C372_003Arh2_003E = new AssetLoader.ResultHolder();
							_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ascope364_003E._003C364_003AskinTextureName_003E, typeof(Texture), _003C95_003Ascope370_003E._003C370_003Arh4_003E);
							_0024PC = 3;
							break;
						}
						_003C95_003A_003C_003ETHIS_003E.bLoadComplete = true;
						Debug.LogError("hnpc actor Instantiate error");
						_0024PC = -1;
					}
					goto default;
				case 3:
					if (_003C95_003Ahnpc_003E.strHairMesh.Length > 0 && !_003C95_003Ahnpc_003E.strHairMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strHairMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 4;
						break;
					}
					goto IL_0512;
				case 4:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strHairTexture, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 5;
					break;
				case 5:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.clothes[0] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.primaryTextures[0] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					goto IL_0512;
				case 6:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strFaceTexture, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 7;
					break;
				case 7:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.clothes[1] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.primaryTextures[1] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					goto IL_0634;
				case 8:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strShirtTexture, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 9;
					break;
				case 9:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.clothes[2] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.primaryTextures[2] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.secondaryTextures[2] = _003C95_003Ascope370_003E._003C370_003Arh4_003E.result as Texture;
					goto IL_077e;
				case 10:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strPantsTexture, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 11;
					break;
				case 11:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.clothes[3] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.primaryTextures[3] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.secondaryTextures[3] = _003C95_003Ascope370_003E._003C370_003Arh4_003E.result as Texture;
					goto IL_08c9;
				case 12:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strShoesTexture, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 13;
					break;
				case 13:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.clothes[4] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.primaryTextures[4] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.secondaryTextures[4] = _003C95_003Ascope370_003E._003C370_003Arh4_003E.result as Texture;
					goto IL_0a14;
				case 14:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strHatTextureM, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 15;
					break;
				case 15:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.AttachObject[0] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Mains[0] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					if (!_003C95_003Ahnpc_003E.strHatTextureS.Equals("null"))
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[0] = _003C95_003Ascope370_003E._003C370_003Arh4_003E.result as Texture;
					}
					else
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[0] = null;
					}
					goto IL_0b91;
				case 16:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strGlassTextureM, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 17;
					break;
				case 17:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.AttachObject[1] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Mains[1] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					if (!_003C95_003Ahnpc_003E.strHatTextureS.Equals("null"))
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[1] = _003C95_003Ascope370_003E._003C370_003Arh4_003E.result as Texture;
					}
					else
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[1] = null;
					}
					goto IL_0d0e;
				case 18:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strBackTextureM, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 19;
					break;
				case 19:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.AttachObject[4] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Mains[4] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					if (!_003C95_003Ahnpc_003E.strHatTextureS.Equals("null"))
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[4] = _003C95_003Ascope370_003E._003C370_003Arh4_003E.result as Texture;
					}
					else
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[4] = null;
					}
					goto IL_0e8b;
				case 20:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strRHandWpnTextureM, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 21;
					break;
				case 21:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.AttachObject[3] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Mains[3] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					if (!_003C95_003Ahnpc_003E.strRHandWpnTextureS.Equals("null"))
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[3] = _003C95_003Ascope370_003E._003C370_003Arh4_003E.result as Texture;
					}
					else
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[3] = null;
					}
					goto IL_1008;
				case 22:
					_0024current = AssetLoader.RequestLoad("texture/" + _003C95_003Ahnpc_003E.strLHandWpnTextureM, typeof(Texture), _003C95_003Ascope371_003E._003C371_003Arh3_003E);
					_0024PC = 23;
					break;
				case 23:
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.AttachObject[2] = _003C95_003Ascope372_003E._003C372_003Arh2_003E.result as GameObject;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Mains[2] = _003C95_003Ascope371_003E._003C371_003Arh3_003E.result as Texture;
					if (!_003C95_003Ahnpc_003E.strLHandWpnTextureS.Equals("null"))
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[2] = _003C95_003Ascope370_003E._003C370_003Arh4_003E.result as Texture;
					}
					else
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Subs[2] = null;
					}
					goto IL_1185;
				case 24:
					_003C95_003A_003C_003ETHIS_003E.pMobIcon = _003C95_003Ascope375_003E._003C375_003Arh5_003E.result as Texture;
					_003C95_003A_003C_003ETHIS_003E.MakeGameIcon();
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_0b91:
					if (_003C95_003Ahnpc_003E.strGlassMesh.Length > 0 && !_003C95_003Ahnpc_003E.strGlassMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strGlassMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 16;
						break;
					}
					goto IL_0d0e;
					IL_0634:
					if (_003C95_003Ahnpc_003E.strShirtMesh.Length > 0 && !_003C95_003Ahnpc_003E.strShirtMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strShirtMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 8;
						break;
					}
					goto IL_077e;
					IL_1008:
					if (_003C95_003Ahnpc_003E.strLHandWpnMesh.Length > 0 && !_003C95_003Ahnpc_003E.strLHandWpnMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strLHandWpnMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 22;
						break;
					}
					goto IL_1185;
					IL_077e:
					if (_003C95_003Ahnpc_003E.strPantsMesh.Length > 0 && !_003C95_003Ahnpc_003E.strPantsMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strPantsMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 10;
						break;
					}
					goto IL_08c9;
					IL_0d0e:
					if (_003C95_003Ahnpc_003E.strBackMesh.Length > 0 && !_003C95_003Ahnpc_003E.strBackMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strBackMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 18;
						break;
					}
					goto IL_0e8b;
					IL_08c9:
					if (_003C95_003Ahnpc_003E.strShoesMesh.Length > 0 && !_003C95_003Ahnpc_003E.strShoesMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strShoesMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 12;
						break;
					}
					goto IL_0a14;
					IL_1185:
					if (_003C95_003Ahnpc_003E.iSkinColor >= 0)
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.skinColor = UserContainer.GetSkinColor(_003C95_003Ahnpc_003E.iSkinColor);
					}
					if (_003C95_003Ahnpc_003E.iHairColor >= 0)
					{
						_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.hairColor = UserContainer.GetHairColor(_003C95_003Ahnpc_003E.iHairColor);
					}
					if (_003C95_003A_003C_003ETHIS_003E == null)
					{
						_0024PC = -1;
						goto default;
					}
					_003C95_003Ascope364_003E._003C364_003Aactor_003E.position = _003C95_003A_003C_003ETHIS_003E.transform.position;
					_003C95_003Ascope364_003E._003C364_003Aactor_003E.rotation = _003C95_003A_003C_003ETHIS_003E.transform.rotation;
					_003C95_003Ascope364_003E._003C364_003Aactor_003E.parent = _003C95_003A_003C_003ETHIS_003E.transform;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.Generate();
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.height = 1f - (float)_003C95_003Ahnpc_003E.iHeight / 4f;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.shape = (float)_003C95_003Ahnpc_003E.iShape / 2f;
					_003C95_003Ascope369_003E._003C369_003AactorSkin_003E.SetNewShape();
					_003C95_003A_003C_003ETHIS_003E.bLoadComplete = true;
					_003C95_003A_003C_003ETHIS_003E.SetModel(_003C95_003Ascope364_003E._003C364_003Aactor_003E);
					_ = 317;
					_003C95_003Ascope373_003E = new _003C_003Ec__CompilerGenerated479();
					_003C95_003Ascope373_003E._003C373_003Ashadow_003E = _003C95_003A_003C_003ETHIS_003E.transform.Find("shadow").GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
					if ((bool)_003C95_003Ascope373_003E._003C373_003Ashadow_003E)
					{
						_003C95_003Ascope373_003E._003C373_003Ashadow_003E.RegisterModelReady();
						_003C95_003Ascope373_003E._003C373_003Ashadow_003E.maxDistance = 4f;
					}
					_ = 318;
					_003C95_003Ascope374_003E = new _003C_003Ec__CompilerGenerated480();
					_003C95_003Ascope374_003E._003C374_003Aname1_003E = AvatarUtil.GetIconName(_003C95_003A_003C_003ETHIS_003E.pIconTable);
					_ = 319;
					_003C95_003Ascope375_003E = new _003C_003Ec__CompilerGenerated481();
					_003C95_003Ascope375_003E._003C375_003Arh5_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("Icons/" + _003C95_003Ascope374_003E._003C374_003Aname1_003E + ".png", typeof(Texture), _003C95_003Ascope375_003E._003C375_003Arh5_003E);
					_0024PC = 24;
					break;
					IL_0e8b:
					if (_003C95_003Ahnpc_003E.strRHandWpnMesh.Length > 0 && !_003C95_003Ahnpc_003E.strRHandWpnMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strRHandWpnMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 20;
						break;
					}
					goto IL_1008;
					IL_0a14:
					if (_003C95_003Ahnpc_003E.strHatMesh.Length > 0 && !_003C95_003Ahnpc_003E.strHatMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strHatMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 14;
						break;
					}
					goto IL_0b91;
					IL_0512:
					if (_003C95_003Ahnpc_003E.strFaceMesh.Length > 0 && !_003C95_003Ahnpc_003E.strFaceMesh.Equals("null"))
					{
						_003C95_003Ascope372_003E._003C372_003Arh2_003E.result = null;
						_003C95_003Ascope371_003E._003C371_003Arh3_003E.result = null;
						_0024current = AssetLoader.RequestLoad("wear/" + _003C95_003Ahnpc_003E.strFaceMesh, typeof(GameObject), _003C95_003Ascope372_003E._003C372_003Arh2_003E);
						_0024PC = 6;
						break;
					}
					goto IL_0634;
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
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated95 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated482
		{
			internal AssetLoader.ResultHolder _003C376_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated483
		{
			internal Transform _003C377_003Aprefab_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated484
		{
			internal Texture _003C378_003ATexture2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated485
		{
			internal Texture _003C379_003ATexture1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated486
		{
			internal Transform _003C380_003Amodel_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated487
		{
			internal Component[] _003C381_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated488
		{
			internal Component[] _003C382_003A_0024s_260_003E;

			internal int _003C382_003A_0024s_261_003E;

			internal int _003C382_003A_0024s_262_003E;

			internal Renderer _003C382_003Ard_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated489
		{
			internal ActorShadowCaster _003C383_003Ashadow_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated490
		{
			internal VisibleNpc _003C384_003Avn_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated491
		{
			internal PrintName _003C385_003Apn_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated492
		{
			internal DamageMotion _003C386_003Adam_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated493
		{
			internal string _003C387_003Aname1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated494
		{
			internal AssetLoader.ResultHolder _003C388_003Arh5_003E;
		}

		internal NpcMoveController _003C96_003A_003C_003ETHIS_003E;

		internal MeshNameElement _003C96_003Ameshtable_003E;

		internal NpcTableElement _003C96_003Anpctable_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated492 _003C96_003Ascope386_003E;

		internal _003C_003Ec__CompilerGenerated482 _003C96_003Ascope376_003E;

		internal _003C_003Ec__CompilerGenerated489 _003C96_003Ascope383_003E;

		internal _003C_003Ec__CompilerGenerated485 _003C96_003Ascope379_003E;

		internal _003C_003Ec__CompilerGenerated487 _003C96_003Ascope381_003E;

		internal _003C_003Ec__CompilerGenerated493 _003C96_003Ascope387_003E;

		internal _003C_003Ec__CompilerGenerated483 _003C96_003Ascope377_003E;

		internal _003C_003Ec__CompilerGenerated491 _003C96_003Ascope385_003E;

		internal _003C_003Ec__CompilerGenerated488 _003C96_003Ascope382_003E;

		internal _003C_003Ec__CompilerGenerated494 _003C96_003Ascope388_003E;

		internal _003C_003Ec__CompilerGenerated484 _003C96_003Ascope378_003E;

		internal _003C_003Ec__CompilerGenerated486 _003C96_003Ascope380_003E;

		internal _003C_003Ec__CompilerGenerated490 _003C96_003Ascope384_003E;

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

		public _003C_003Ec__CompilerGenerated95(int _0024PC, NpcMoveController parent)
		{
			this._0024PC = _0024PC;
			_003C96_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C96_003A_003C_003ETHIS_003E.bLoadComplete = false;
					if (_003C96_003Ameshtable_003E == null)
					{
						_003C96_003A_003C_003ETHIS_003E.bLoadComplete = true;
						Debug.LogError("Failed to load asset Mob/ because mesh table doesn't exist");
						_0024PC = -1;
						goto default;
					}
					goto case 1;
				case 1:
					if (!GameFrame.IsReadyForPlay())
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						break;
					}
					_ = 320;
					_003C96_003Ascope376_003E = new _003C_003Ec__CompilerGenerated482();
					_003C96_003Ascope376_003E._003C376_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("Mob/" + _003C96_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm", typeof(Transform), _003C96_003Ascope376_003E._003C376_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					_ = 321;
					_003C96_003Ascope377_003E = new _003C_003Ec__CompilerGenerated483();
					_003C96_003Ascope377_003E._003C377_003Aprefab_003E = _003C96_003Ascope376_003E._003C376_003Arh_003E.result as Transform;
					_ = 322;
					_003C96_003Ascope378_003E = new _003C_003Ec__CompilerGenerated484();
					_003C96_003Ascope378_003E._003C378_003ATexture2_003E = null;
					if (!_003C96_003Ameshtable_003E.m_pstrMTextureString2.Equals("null") && _003C96_003Anpctable_003E.m_iNpcType < 100)
					{
						_003C96_003Ascope376_003E._003C376_003Arh_003E.result = null;
						_0024current = AssetLoader.RequestLoad("texture/" + _003C96_003Ameshtable_003E.m_pstrMTextureString2 + ".dds", typeof(Texture), _003C96_003Ascope376_003E._003C376_003Arh_003E);
						_0024PC = 3;
						break;
					}
					goto IL_01c8;
				case 3:
					_003C96_003Ascope378_003E._003C378_003ATexture2_003E = _003C96_003Ascope376_003E._003C376_003Arh_003E.result as Texture;
					goto IL_01c8;
				case 4:
					_003C96_003Ascope379_003E._003C379_003ATexture1_003E = _003C96_003Ascope376_003E._003C376_003Arh_003E.result as Texture;
					goto IL_028a;
				case 5:
					_003C96_003A_003C_003ETHIS_003E.pMobIcon = _003C96_003Ascope388_003E._003C388_003Arh5_003E.result as Texture;
					_003C96_003A_003C_003ETHIS_003E.MakeGameIcon();
					goto IL_0a88;
				default:
					{
						return false;
					}
					IL_01c8:
					_ = 323;
					_003C96_003Ascope379_003E = new _003C_003Ec__CompilerGenerated485();
					_003C96_003Ascope379_003E._003C379_003ATexture1_003E = null;
					if (!_003C96_003Ameshtable_003E.m_pstrMTextureString.Equals("null") && _003C96_003Anpctable_003E.m_iNpcType < 100)
					{
						_003C96_003Ascope376_003E._003C376_003Arh_003E.result = null;
						_0024current = AssetLoader.RequestLoad("texture/" + _003C96_003Ameshtable_003E.m_pstrMTextureString + ".dds", typeof(Texture), _003C96_003Ascope376_003E._003C376_003Arh_003E);
						_0024PC = 4;
						break;
					}
					goto IL_028a;
					IL_0a88:
					_0024PC = -1;
					goto default;
					IL_028a:
					if (_003C96_003Ascope377_003E._003C377_003Aprefab_003E == null)
					{
						_003C96_003A_003C_003ETHIS_003E.bLoadComplete = true;
						Debug.LogError("Failed to load asset Mob/" + _003C96_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else if (_003C96_003A_003C_003ETHIS_003E == null)
					{
						Debug.LogError("container npc became null during load operation" + _003C96_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					else
					{
						if ((bool)((Component)_003C96_003Ascope377_003E._003C377_003Aprefab_003E).GetComponent<Animation>())
						{
							((Component)_003C96_003Ascope377_003E._003C377_003Aprefab_003E).GetComponent<Animation>().playAutomatically = false;
						}
						_ = 324;
						_003C96_003Ascope380_003E = new _003C_003Ec__CompilerGenerated486();
						_003C96_003Ascope380_003E._003C380_003Amodel_003E = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C96_003Ascope377_003E._003C377_003Aprefab_003E, _003C96_003A_003C_003ETHIS_003E.transform.position, _003C96_003A_003C_003ETHIS_003E.transform.rotation);
						if (!(_003C96_003Ascope380_003E._003C380_003Amodel_003E == null))
						{
							_003C96_003Ascope380_003E._003C380_003Amodel_003E.position = _003C96_003A_003C_003ETHIS_003E.transform.position;
							_003C96_003Ascope380_003E._003C380_003Amodel_003E.rotation = _003C96_003A_003C_003ETHIS_003E.transform.rotation;
							_003C96_003Ascope380_003E._003C380_003Amodel_003E.parent = _003C96_003A_003C_003ETHIS_003E.transform;
							Transform transform = _003C96_003Ascope380_003E._003C380_003Amodel_003E;
							Vector3 localScale = new Vector3(_003C96_003Anpctable_003E.m_fScale, _003C96_003Anpctable_003E.m_fScale, _003C96_003Anpctable_003E.m_fScale);
							transform.localScale = localScale;
							if (_003C96_003Anpctable_003E.m_iNpcType < 100)
							{
								_ = 325;
								_003C96_003Ascope381_003E = new _003C_003Ec__CompilerGenerated487();
								_003C96_003Ascope381_003E._003C381_003Arenders_003E = _003C96_003Ascope380_003E._003C380_003Amodel_003E.GetComponentsInChildren(typeof(Renderer));
								_ = 326;
								_003C96_003Ascope382_003E = new _003C_003Ec__CompilerGenerated488();
								_003C96_003Ascope382_003E._003C382_003A_0024s_260_003E = _003C96_003Ascope381_003E._003C381_003Arenders_003E;
								_003C96_003Ascope382_003E._003C382_003A_0024s_262_003E = _003C96_003Ascope382_003E._003C382_003A_0024s_260_003E.Length;
								_003C96_003Ascope382_003E._003C382_003A_0024s_261_003E = 0;
								while (_003C96_003Ascope382_003E._003C382_003A_0024s_261_003E < _003C96_003Ascope382_003E._003C382_003A_0024s_262_003E)
								{
									_003C96_003Ascope382_003E._003C382_003Ard_003E = (Renderer)_003C96_003Ascope382_003E._003C382_003A_0024s_260_003E[_003C96_003Ascope382_003E._003C382_003A_0024s_261_003E];
									if ((bool)_003C96_003Ascope382_003E._003C382_003Ard_003E && _003C96_003Ascope382_003E._003C382_003Ard_003E.material.name.Contains("sub") && !_003C96_003Ameshtable_003E.m_pstrMTextureString2.Equals("null"))
									{
										if ((bool)_003C96_003Ascope382_003E._003C382_003Ard_003E && (bool)_003C96_003Ascope378_003E._003C378_003ATexture2_003E)
										{
											_003C96_003Ascope382_003E._003C382_003Ard_003E.material.SetTexture("_MainTex", _003C96_003Ascope378_003E._003C378_003ATexture2_003E);
											if (_003C96_003Ascope382_003E._003C382_003Ard_003E.material.HasProperty("_SpecMap"))
											{
												_003C96_003Ascope382_003E._003C382_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
											}
										}
									}
									else if ((bool)_003C96_003Ascope382_003E._003C382_003Ard_003E && _003C96_003Ascope382_003E._003C382_003Ard_003E.material.name.Contains("main") && !_003C96_003Ameshtable_003E.m_pstrMTextureString.Equals("null"))
									{
										if ((bool)_003C96_003Ascope382_003E._003C382_003Ard_003E && (bool)_003C96_003Ascope379_003E._003C379_003ATexture1_003E)
										{
											_003C96_003Ascope382_003E._003C382_003Ard_003E.material.SetTexture("_MainTex", _003C96_003Ascope379_003E._003C379_003ATexture1_003E);
											if (_003C96_003Ascope382_003E._003C382_003Ard_003E.material.HasProperty("_SpecMap"))
											{
												if (_003C96_003Anpctable_003E.m_iNpcType == 0)
												{
													_003C96_003Ascope382_003E._003C382_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetMainSpec());
												}
												else
												{
													_003C96_003Ascope382_003E._003C382_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
												}
											}
										}
									}
									else if ((bool)_003C96_003Ascope382_003E._003C382_003Ard_003E && _003C96_003Ascope382_003E._003C382_003Ard_003E.material.HasProperty("_SpecMap"))
									{
										if (_003C96_003Anpctable_003E.m_iNpcType == 0)
										{
											_003C96_003Ascope382_003E._003C382_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetMainSpec());
										}
										else
										{
											_003C96_003Ascope382_003E._003C382_003Ard_003E.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
										}
									}
									_003C96_003Ascope382_003E._003C382_003A_0024s_261_003E++;
								}
							}
							_003C96_003A_003C_003ETHIS_003E.SetModel(_003C96_003Ascope380_003E._003C380_003Amodel_003E);
							_003C96_003A_003C_003ETHIS_003E.bLoadComplete = true;
							_ = 327;
							_003C96_003Ascope383_003E = new _003C_003Ec__CompilerGenerated489();
							_003C96_003Ascope383_003E._003C383_003Ashadow_003E = _003C96_003A_003C_003ETHIS_003E.transform.Find("shadow").GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
							if ((bool)_003C96_003Ascope383_003E._003C383_003Ashadow_003E)
							{
								_003C96_003Ascope383_003E._003C383_003Ashadow_003E.RegisterModelReady();
								_003C96_003Ascope383_003E._003C383_003Ashadow_003E.maxDistance = 4f;
							}
							if (_003C96_003Anpctable_003E.m_iNpcType >= 100)
							{
								_ = 328;
								_003C96_003Ascope384_003E = new _003C_003Ec__CompilerGenerated490();
								_003C96_003Ascope384_003E._003C384_003Avn_003E = _003C96_003A_003C_003ETHIS_003E.GetComponent(typeof(VisibleNpc)) as VisibleNpc;
								if ((bool)_003C96_003Ascope384_003E._003C384_003Avn_003E)
								{
									_003C96_003Ascope384_003E._003C384_003Avn_003E.SetVisible(flag: false);
								}
								_ = 329;
								_003C96_003Ascope385_003E = new _003C_003Ec__CompilerGenerated491();
								_003C96_003Ascope385_003E._003C385_003Apn_003E = _003C96_003A_003C_003ETHIS_003E.GetComponent(typeof(PrintName)) as PrintName;
								if ((bool)_003C96_003Ascope385_003E._003C385_003Apn_003E)
								{
									_003C96_003Ascope385_003E._003C385_003Apn_003E.SetVisible(flag: false);
								}
								_ = 330;
								_003C96_003Ascope386_003E = new _003C_003Ec__CompilerGenerated492();
								_003C96_003Ascope386_003E._003C386_003Adam_003E = _003C96_003A_003C_003ETHIS_003E.GetComponent(typeof(DamageMotion)) as DamageMotion;
								if ((bool)_003C96_003Ascope386_003E._003C386_003Adam_003E)
								{
									_003C96_003Ascope386_003E._003C386_003Adam_003E.SetVisible(bFlag: false);
								}
								goto IL_0a88;
							}
							_ = 331;
							_003C96_003Ascope387_003E = new _003C_003Ec__CompilerGenerated493();
							_003C96_003Ascope387_003E._003C387_003Aname1_003E = AvatarUtil.GetIconName(_003C96_003A_003C_003ETHIS_003E.pIconTable);
							_ = 332;
							_003C96_003Ascope388_003E = new _003C_003Ec__CompilerGenerated494();
							_003C96_003Ascope388_003E._003C388_003Arh5_003E = new AssetLoader.ResultHolder();
							_0024current = AssetLoader.RequestLoad("Icons/" + _003C96_003Ascope387_003E._003C387_003Aname1_003E + ".png", typeof(Texture), _003C96_003Ascope388_003E._003C388_003Arh5_003E);
							_0024PC = 5;
							break;
						}
						_003C96_003A_003C_003ETHIS_003E.bLoadComplete = true;
						Debug.LogError("Failed to Instantiate asset Mob/" + _003C96_003Ameshtable_003E.m_pstrMMeshModelString + ".kfm");
						_0024PC = -1;
					}
					goto default;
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
			case 4:
			case 5:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated96 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated495
		{
			internal Transform _003C389_003ApRoot_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated496
		{
			internal Vector3 _003C390_003Alocalpos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated497
		{
			internal Quaternion _003C391_003Aq_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated498
		{
			internal Vector3 _003C392_003AvPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated499
		{
			internal AssetBundleRequest _003C393_003Arequest_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated500
		{
			internal int _003C394_003Acount_003E;
		}

		internal NpcMoveController _003C97_003A_003C_003ETHIS_003E;

		internal int _003C97_003AiParticleNum_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated498 _003C97_003Ascope392_003E;

		internal _003C_003Ec__CompilerGenerated499 _003C97_003Ascope393_003E;

		internal _003C_003Ec__CompilerGenerated497 _003C97_003Ascope391_003E;

		internal _003C_003Ec__CompilerGenerated496 _003C97_003Ascope390_003E;

		internal _003C_003Ec__CompilerGenerated495 _003C97_003Ascope389_003E;

		internal _003C_003Ec__CompilerGenerated500 _003C97_003Ascope394_003E;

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

		public _003C_003Ec__CompilerGenerated96(int _0024PC, NpcMoveController parent)
		{
			this._0024PC = _0024PC;
			_003C97_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
				{
					_003C97_003A_003C_003ETHIS_003E.bEffectIcon = true;
					if (_003C97_003A_003C_003ETHIS_003E.pModel == null)
					{
						EffectController.PreloadEffect(_003C97_003AiParticleNum_003E);
						_003C97_003A_003C_003ETHIS_003E.bEffectIcon = false;
						_0024PC = -1;
						break;
					}
					if ((bool)_003C97_003A_003C_003ETHIS_003E.pEffectGameIcon)
					{
						_0024PC = -1;
						break;
					}
					_ = 333;
					_003C97_003Ascope389_003E = new _003C_003Ec__CompilerGenerated495();
					_003C97_003Ascope389_003E._003C389_003ApRoot_003E = null;
					_ = 334;
					_003C97_003Ascope390_003E = new _003C_003Ec__CompilerGenerated496();
					ref Vector3 reference = ref _003C97_003Ascope390_003E._003C390_003Alocalpos_003E;
					reference = new Vector3(0f, 0f, 0f);
					_003C97_003Ascope389_003E._003C389_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C97_003A_003C_003ETHIS_003E.transform, "GameIcon");
					_ = 335;
					_003C97_003Ascope391_003E = new _003C_003Ec__CompilerGenerated497();
					_003C97_003Ascope391_003E._003C391_003Aq_003E = Quaternion.identity;
					if (_003C97_003Ascope389_003E._003C389_003ApRoot_003E == null)
					{
						_003C97_003Ascope389_003E._003C389_003ApRoot_003E = AvatarUtil.FindObjectByName(_003C97_003A_003C_003ETHIS_003E.transform, "Bip01 Head");
						ref Vector3 reference2 = ref _003C97_003Ascope390_003E._003C390_003Alocalpos_003E;
						reference2 = new Vector3(-0.6f, 0f, 0f);
					}
					if (_003C97_003Ascope389_003E._003C389_003ApRoot_003E == null)
					{
						_003C97_003Ascope389_003E._003C389_003ApRoot_003E = _003C97_003A_003C_003ETHIS_003E.transform;
						_003C97_003Ascope391_003E._003C391_003Aq_003E = Quaternion.Euler(90f, 0f, 0f);
						ref Vector3 reference3 = ref _003C97_003Ascope390_003E._003C390_003Alocalpos_003E;
						reference3 = new Vector3(0f, _003C97_003A_003C_003ETHIS_003E.fHeight * 0.9f, 0f);
					}
					_ = 336;
					_003C97_003Ascope392_003E = new _003C_003Ec__CompilerGenerated498();
					_003C97_003Ascope392_003E._003C392_003AvPos_003E = _003C97_003Ascope389_003E._003C389_003ApRoot_003E.position;
					_ = 337;
					_003C97_003Ascope393_003E = new _003C_003Ec__CompilerGenerated499();
					_003C97_003Ascope393_003E._003C393_003Arequest_003E = EffectController.PreloadEffect(_003C97_003AiParticleNum_003E);
					if (_003C97_003Ascope393_003E._003C393_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_0265;
				}
				case 1:
					{
						if (!((AsynchronousOperation)_003C97_003Ascope393_003E._003C393_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_0265;
					}
					IL_0265:
					_ = 338;
					_003C97_003Ascope394_003E = new _003C_003Ec__CompilerGenerated500();
					_003C97_003Ascope394_003E._003C394_003Acount_003E = 0;
					UnityEngine.Object.Destroy(_003C97_003A_003C_003ETHIS_003E.pEffectGameIcon);
					_003C97_003A_003C_003ETHIS_003E.pEffectGameIcon = EffectController.InstantiateEffect(_003C97_003AiParticleNum_003E, _003C97_003Ascope392_003E._003C392_003AvPos_003E, _003C97_003Ascope389_003E._003C389_003ApRoot_003E.rotation);
					if (_003C97_003A_003C_003ETHIS_003E.gameObject == null)
					{
						_003C97_003A_003C_003ETHIS_003E.bEffectIcon = false;
						_0024PC = -1;
						break;
					}
					if ((bool)_003C97_003A_003C_003ETHIS_003E.pEffectGameIcon)
					{
						_003C97_003A_003C_003ETHIS_003E.pEffectGameIcon.transform.parent = _003C97_003Ascope389_003E._003C389_003ApRoot_003E;
						_003C97_003A_003C_003ETHIS_003E.pEffectGameIcon.transform.localRotation = _003C97_003Ascope391_003E._003C391_003Aq_003E;
						_003C97_003A_003C_003ETHIS_003E.pEffectGameIcon.transform.localPosition = _003C97_003Ascope390_003E._003C390_003Alocalpos_003E;
					}
					_003C97_003A_003C_003ETHIS_003E.bEffectIcon = false;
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated97 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated501
		{
			internal GameObject _003C395_003AGO_003E;
		}

		internal int _003C98_003AiNum_003E;

		internal AssetBundleRequest _003C98_003Arequest_003E;

		internal Vector3 _003C98_003Apos_003E;

		internal Quaternion _003C98_003AqR_003E;

		internal float _003C98_003Ascale_003E;

		internal Transform _003C98_003ApRoot_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated501 _003C98_003Ascope395_003E;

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

		public _003C_003Ec__CompilerGenerated97(int _0024PC)
		{
			this._0024PC = _0024PC;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C98_003Arequest_003E = EffectController.PreloadEffect(_003C98_003AiNum_003E);
					if (_003C98_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C98_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 339;
					_003C98_003Ascope395_003E = new _003C_003Ec__CompilerGenerated501();
					_003C98_003Ascope395_003E._003C395_003AGO_003E = EffectController.InstantiateEffectPriority(_003C98_003AiNum_003E, _003C98_003Apos_003E, _003C98_003AqR_003E, 1);
					if ((bool)_003C98_003Ascope395_003E._003C395_003AGO_003E)
					{
						(_003C98_003Ascope395_003E._003C395_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C98_003Ascale_003E);
						if ((bool)_003C98_003ApRoot_003E)
						{
							_003C98_003Ascope395_003E._003C395_003AGO_003E.transform.parent = _003C98_003ApRoot_003E;
						}
					}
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated98 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated502
		{
			internal AssetBundleRequest _003C396_003Arequest_003E;
		}

		internal NpcMoveController _003C99_003A_003C_003ETHIS_003E;

		internal int _003C99_003AiNum_003E;

		internal Vector3 _003C99_003Apos_003E;

		internal Quaternion _003C99_003AqR_003E;

		internal float _003C99_003Ascale_003E;

		internal Transform _003C99_003ApRoot_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated502 _003C99_003Ascope396_003E;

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

		public _003C_003Ec__CompilerGenerated98(int _0024PC, NpcMoveController parent)
		{
			this._0024PC = _0024PC;
			_003C99_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C99_003A_003C_003ETHIS_003E.bLoadIndicator = true;
					_ = 340;
					_003C99_003Ascope396_003E = new _003C_003Ec__CompilerGenerated502();
					_003C99_003Ascope396_003E._003C396_003Arequest_003E = EffectController.PreloadEffect(_003C99_003AiNum_003E);
					if (_003C99_003Ascope396_003E._003C396_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_007d;
				case 1:
					{
						if (!((AsynchronousOperation)_003C99_003Ascope396_003E._003C396_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_007d;
					}
					IL_007d:
					_003C99_003A_003C_003ETHIS_003E.pSmartIdicator = EffectController.InstantiateEffectPriority(_003C99_003AiNum_003E, _003C99_003Apos_003E, _003C99_003AqR_003E, 1);
					if ((bool)_003C99_003A_003C_003ETHIS_003E.pSmartIdicator)
					{
						(_003C99_003A_003C_003ETHIS_003E.pSmartIdicator.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C99_003Ascale_003E);
						if ((bool)_003C99_003ApRoot_003E)
						{
							_003C99_003A_003C_003ETHIS_003E.pSmartIdicator.transform.parent = _003C99_003ApRoot_003E;
						}
					}
					Logger.Log("LoadSmartIndicator");
					_003C99_003A_003C_003ETHIS_003E.bLoadIndicator = false;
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated99 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated503
		{
			internal AssetBundleRequest _003C397_003Arequest_003E;
		}

		internal NpcMoveController _003C100_003A_003C_003ETHIS_003E;

		internal int _003C100_003AiNum_003E;

		internal Vector3 _003C100_003Apos_003E;

		internal Quaternion _003C100_003AqR_003E;

		internal Transform _003C100_003ApRoot_003E;

		internal Quaternion _003C100_003AlocalR_003E;

		internal Vector3 _003C100_003AlocalPos_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated503 _003C100_003Ascope397_003E;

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

		public _003C_003Ec__CompilerGenerated99(int _0024PC, NpcMoveController parent)
		{
			this._0024PC = _0024PC;
			_003C100_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C100_003A_003C_003ETHIS_003E.bLoadQuestSymbol = true;
					_ = 341;
					_003C100_003Ascope397_003E = new _003C_003Ec__CompilerGenerated503();
					_003C100_003Ascope397_003E._003C397_003Arequest_003E = EffectController.PreloadEffect(_003C100_003AiNum_003E);
					if (_003C100_003Ascope397_003E._003C397_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_007d;
				case 1:
					{
						if (!((AsynchronousOperation)_003C100_003Ascope397_003E._003C397_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_007d;
					}
					IL_007d:
					_003C100_003A_003C_003ETHIS_003E.pQuestSymbol = EffectController.InstantiateEffectPriority(_003C100_003AiNum_003E, _003C100_003Apos_003E, _003C100_003AqR_003E, 0);
					if ((bool)_003C100_003A_003C_003ETHIS_003E.pQuestSymbol && (bool)_003C100_003ApRoot_003E)
					{
						_003C100_003A_003C_003ETHIS_003E.pQuestSymbol.transform.parent = _003C100_003ApRoot_003E;
						_003C100_003A_003C_003ETHIS_003E.pQuestSymbol.transform.localRotation = _003C100_003AlocalR_003E;
						_003C100_003A_003C_003ETHIS_003E.pQuestSymbol.transform.localPosition = _003C100_003AlocalPos_003E;
					}
					Logger.Log("LoadQuestSymbol");
					_003C100_003A_003C_003ETHIS_003E.bLoadQuestSymbol = false;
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated100 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated504
		{
			internal GameObject _003C398_003AGO_003E;
		}

		internal int _003C101_003AiNum_003E;

		internal AssetBundleRequest _003C101_003Arequest_003E;

		internal Vector3 _003C101_003Apos_003E;

		internal Quaternion _003C101_003AqR_003E;

		internal float _003C101_003Ascale_003E;

		internal Transform _003C101_003ApRoot_003E;

		internal Quaternion _003C101_003Aq_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated504 _003C101_003Ascope398_003E;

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

		public _003C_003Ec__CompilerGenerated100(int _0024PC)
		{
			this._0024PC = _0024PC;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C101_003Arequest_003E = EffectController.PreloadEffect(_003C101_003AiNum_003E);
					if (_003C101_003Arequest_003E != null)
					{
						goto case 1;
					}
					goto IL_004f;
				case 1:
					{
						if (!((AsynchronousOperation)_003C101_003Arequest_003E).isDone)
						{
							_0024current = 0;
							_0024PC = 1;
							return true;
						}
						goto IL_004f;
					}
					IL_004f:
					_ = 342;
					_003C101_003Ascope398_003E = new _003C_003Ec__CompilerGenerated504();
					_003C101_003Ascope398_003E._003C398_003AGO_003E = EffectController.InstantiateEffectPriority(_003C101_003AiNum_003E, _003C101_003Apos_003E, _003C101_003AqR_003E, 1);
					if ((bool)_003C101_003Ascope398_003E._003C398_003AGO_003E)
					{
						(_003C101_003Ascope398_003E._003C398_003AGO_003E.GetComponent(typeof(EffectEmitterController)) as EffectEmitterController).SetParticleScale(_003C101_003Ascale_003E);
						if ((bool)_003C101_003ApRoot_003E)
						{
							_003C101_003Ascope398_003E._003C398_003AGO_003E.transform.parent = _003C101_003ApRoot_003E;
						}
						_003C101_003Ascope398_003E._003C398_003AGO_003E.transform.localRotation = _003C101_003Aq_003E;
					}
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated101 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated505
		{
			internal AssetLoader.ResultHolder _003C399_003Arh_003E;
		}

		internal string _003C102_003Aname_003E;

		internal NpcMoveController _003C102_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated505 _003C102_003Ascope399_003E;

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

		public _003C_003Ec__CompilerGenerated101(int _0024PC, NpcMoveController parent)
		{
			this._0024PC = _0024PC;
			_003C102_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					Debug.Log("PlayVO " + _003C102_003Aname_003E);
					_ = 343;
					_003C102_003Ascope399_003E = new _003C_003Ec__CompilerGenerated505();
					_003C102_003Ascope399_003E._003C399_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C102_003Aname_003E, typeof(AudioClip), _003C102_003Ascope399_003E._003C399_003Arh_003E);
					_0024PC = 1;
					return true;
				case 1:
					if (_003C102_003Ascope399_003E._003C399_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					if (_003C102_003A_003C_003ETHIS_003E.gameObject == null)
					{
						_0024PC = -1;
						break;
					}
					if (((Component)_003C102_003A_003C_003ETHIS_003E).GetComponent<AudioSource>().isPlaying)
					{
						_003C102_003A_003C_003ETHIS_003E.bVOPlay = false;
						((Component)_003C102_003A_003C_003ETHIS_003E).GetComponent<AudioSource>().Stop();
						SoundUtil.DecSndCount(_003C102_003A_003C_003ETHIS_003E.gameObject);
					}
					((Component)_003C102_003A_003C_003ETHIS_003E).GetComponent<AudioSource>().playOnAwake = false;
					((Component)_003C102_003A_003C_003ETHIS_003E).GetComponent<AudioSource>().clip = (AudioClip)_003C102_003Ascope399_003E._003C399_003Arh_003E.result;
					Compat25.SetRolloffFactor(((Component)_003C102_003A_003C_003ETHIS_003E).GetComponent<AudioSource>(), 0.1f);
					((Component)_003C102_003A_003C_003ETHIS_003E).GetComponent<AudioSource>().volume = cnOption.soundOption.GetVOVolume();
					_003C102_003A_003C_003ETHIS_003E.bVOPlay = true;
					((Component)_003C102_003A_003C_003ETHIS_003E).GetComponent<AudioSource>().Play();
					SoundUtil.IncSndCount(_003C102_003A_003C_003ETHIS_003E.gameObject);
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

	public delegate void ManagerFunc(cnEvent myevent);

	public NpcTableElement pTable;

	public StringTableElement pStringTable;

	public StringTableElement pBarkerTable;

	public IconElement pIconTable;

	public MeshNameElement pMeshTable;

	public GameObject pEffectGameIcon;

	public GameObject pQuestSymbol;

	public GameObject pSmartIdicator;

	public bool bAddGravity = true;

	public Vector3 ServerStartPos;

	public int iQuestSymbol;

	private Vector3 UpAngle;

	private float fVelocityZ;

	private Quaternion kRotation;

	private float fGravity = 10f;

	private Vector3 kTargetPosition;

	private float fMoveSpeed = 6f;

	private float fBarkerTime;

	private NpcAnimation anicontroller;

	public int iBarkerChance = 10;

	public float fBarketPeriod = 15f;

	public float fBarketDistance = 10f;

	public Texture pMobIcon;

	public int iUseSkill;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[9];

	public float fRadius = 0.5f;

	public float fHeight = 2f;

	public ActorShadowCaster pShadowCaster;

	private int iNPCSkillReadyTargetPosEffect = 486;

	private int iNpcCorruptionSkillReadyEffect1 = 530;

	private int iNpcCorruptionSkillReadyEffect2 = 592;

	private int hitMask;

	private Transform pModel;

	private bool bWalk;

	private PrintName Printname;

	private int iParticleNum = -1;

	public bool bLoadComplete;

	private bool bEffectIcon;

	private Quaternion targetRotation;

	private bool bForceUpdate;

	private bool bForceDeleteIndicator;

	private bool bLoadIndicator;

	private bool bLoadQuestSymbol;

	private bool bVOPlay;

	public bool bCorruptionReady;

	private float fCorruptTimer;

	private void Awake()
	{
		hitMask = 18176;
		hitMask = ~hitMask;
		arrayCallFunc[0] = ReceiveMove;
		arrayCallFunc[1] = Damage;
		arrayCallFunc[3] = ReceiveAttackResult;
		arrayCallFunc[2] = ReceiveAttack;
		arrayCallFunc[4] = ReceiveWarHeadHit;
		arrayCallFunc[5] = ReceiveSkillReady;
		arrayCallFunc[6] = ReceiveCorruptionSkillReady;
		arrayCallFunc[7] = ReceiveCorruptionSkillHit;
		arrayCallFunc[8] = ReceiveMakeGameIcon;
		anicontroller = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
		Printname = GetComponent(typeof(PrintName)) as PrintName;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void Start()
	{
		fBarkerTime = UnityEngine.Random.RandomRange(0f, fBarketPeriod);
	}

	private void SetModel(Transform tr)
	{
		pModel = tr;
		DeadMotion deadMotion = GetComponent(typeof(DeadMotion)) as DeadMotion;
		if ((bool)deadMotion)
		{
			deadMotion.SetModel(tr);
		}
		NpcAnimation npcAnimation = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
		if ((bool)npcAnimation)
		{
			npcAnimation.SetModel(tr);
		}
		Status status = GetComponent(typeof(Status)) as Status;
		if ((bool)status)
		{
			status.SetModel(tr);
		}
		VisibleNpc visibleNpc = GetComponent(typeof(VisibleNpc)) as VisibleNpc;
		if ((bool)visibleNpc)
		{
			visibleNpc.SetModel(tr);
		}
		DamageMotion damageMotion = GetComponent(typeof(DamageMotion)) as DamageMotion;
		if ((bool)damageMotion)
		{
			damageMotion.SetModel(tr);
		}
		AppearEffect appearEffect = GetComponent(typeof(AppearEffect)) as AppearEffect;
		if ((bool)appearEffect)
		{
			appearEffect.Appear();
		}
	}

	public void MakeGameIcon()
	{
		if (pTable == null)
		{
			return;
		}
		if (pTable.m_iNpcType == 17)
		{
			Transform player = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			Status status = GetComponent(typeof(Status)) as Status;
			if (cnOwnAvatarStatus2.iRXCom != status.iID)
			{
				if ((bool)pEffectGameIcon)
				{
					UnityEngine.Object.Destroy(pEffectGameIcon);
					pEffectGameIcon = null;
				}
				iParticleNum = pTable.m_iEffect;
			}
			else
			{
				iParticleNum = 811;
			}
		}
		else if (pTable.m_iNpcType == 13)
		{
			Transform player2 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus3 = player2.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			if (!cnOwnAvatarStatus3.bRingRace)
			{
				iParticleNum = pTable.m_iEffect;
			}
		}
		else if (pTable.m_iNpcType == 14)
		{
			Transform player3 = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus4 = player3.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			if (cnOwnAvatarStatus4.bRingRace)
			{
				iParticleNum = pTable.m_iEffect;
			}
		}
		else if (pTable.m_iNpcType != 0 && pTable.m_iNpcType != 6 && pTable.m_iEffect != 0)
		{
			iParticleNum = pTable.m_iEffect;
		}
		MakeGameIcon(iParticleNum);
	}

	public IEnumerator WearItems(HNpcTableElement hnpc)
	{
		_ = 300;
		_003C_003Ec__CompilerGenerated94 obj = new _003C_003Ec__CompilerGenerated94(0, this);
		obj._003C95_003Ahnpc_003E = hnpc;
		return obj;
	}

	public IEnumerator SetupNPC(MeshNameElement meshtable, NpcTableElement npctable)
	{
		_ = 301;
		_003C_003Ec__CompilerGenerated95 obj = new _003C_003Ec__CompilerGenerated95(0, this);
		obj._003C96_003Ameshtable_003E = meshtable;
		obj._003C96_003Anpctable_003E = npctable;
		return obj;
	}

	public void MakeGameIcon(int iParticleNum)
	{
		if (iParticleNum >= 0 && iParticleNum != 30)
		{
			StartCoroutine(GameIconCoroutine(iParticleNum));
		}
	}

	private IEnumerator GameIconCoroutine(int iParticleNum)
	{
		_ = 302;
		_003C_003Ec__CompilerGenerated96 obj = new _003C_003Ec__CompilerGenerated96(0, this);
		obj._003C97_003AiParticleNum_003E = iParticleNum;
		return obj;
	}

	public void SetAngle(float fYaw)
	{
		targetRotation = Quaternion.Euler(0f, fYaw, 0f);
	}

	public void ForceStop()
	{
		kTargetPosition = transform.position;
	}

	public void SetAngle(Transform tr)
	{
		Quaternion rotation = transform.rotation;
		transform.LookAt(tr);
		targetRotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);
		transform.rotation = rotation;
	}

	public void SetAngle(Vector3 kPos)
	{
		Quaternion rotation = transform.rotation;
		transform.LookAt(kPos);
		targetRotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);
		transform.rotation = rotation;
	}

	public void SetForceAngle(float fYaw)
	{
		targetRotation = Quaternion.Euler(0f, fYaw, 0f);
		kRotation = targetRotation;
		transform.rotation = kRotation;
	}

	public void SetForceAngle(Transform tr)
	{
		transform.LookAt(tr);
		targetRotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);
		kRotation = targetRotation;
		transform.rotation = kRotation;
	}

	private void ReceiveMove(cnEvent myevent)
	{
		sP_FE2CL_NPC_MOVE sP_FE2CL_NPC_MOVE2 = (sP_FE2CL_NPC_MOVE)myevent[1];
		fMoveSpeed = CoordUtil.Distance_SToC(sP_FE2CL_NPC_MOVE2.iSpeed);
		if (sP_FE2CL_NPC_MOVE2.iMoveStyle == 0)
		{
			bWalk = true;
		}
		else
		{
			bWalk = false;
		}
		CoordUtil.ServerToClient(ref sP_FE2CL_NPC_MOVE2.iToX, ref sP_FE2CL_NPC_MOVE2.iToY, ref sP_FE2CL_NPC_MOVE2.iToZ, ref kTargetPosition);
	}

	public void Move(sP_FE2CL_NPC_MOVE move)
	{
		fMoveSpeed = CoordUtil.Distance_SToC(move.iSpeed);
		if (move.iMoveStyle == 0)
		{
			bWalk = true;
		}
		else
		{
			bWalk = false;
		}
		CoordUtil.ServerToClient(ref move.iToX, ref move.iToY, ref move.iToZ, ref kTargetPosition);
	}

	private void ReceiveAttack(cnEvent myevent)
	{
		sAttackResult result = (sAttackResult)myevent[3];
		int type = (int)myevent[2];
		myevent[0] = transform;
		myevent[1] = Attack(result, type);
		anicontroller.AttackMotion();
	}

	public int Attack(sAttackResult result, int type)
	{
		Transform transform = ((type != 2) ? NpcContainer.SearchNpc(result.iID) : UserContainer.SearchPlayer(result.iID));
		anicontroller.AttackMotion();
		if ((bool)transform)
		{
			Vector3 position = transform.position;
			position.y = base.transform.position.y;
			Vector3 forward = transform.position - base.transform.position;
			forward.y = 0f;
			targetRotation = Quaternion.LookRotation(forward);
		}
		return pTable.m_iEffect;
	}

	private void ReceiveAttackResult(cnEvent myevent)
	{
		sAttackResult sAttackResult2 = (sAttackResult)myevent[1];
		Status status = GetComponent(typeof(Status)) as Status;
		status.iCurHP = sAttackResult2.iHP;
		myevent[0] = transform;
	}

	public void AttackResult(sAttackResult result)
	{
		Status status = GetComponent(typeof(Status)) as Status;
		status.iCurHP = result.iHP;
	}

	public void Goto(Vector3 Target, float fSpeed)
	{
		fMoveSpeed = fSpeed;
		kTargetPosition = Target;
	}

	public void Damage(cnEvent myevent)
	{
		if (myevent.GetCount() < 1)
		{
			return;
		}
		int num = (int)myevent[0];
		if (pMeshTable != null)
		{
			if (num == 7)
			{
				SoundUtil.PlaySoundAtPoint("sound/" + pMeshTable.m_pstrFTextureString2 + ".wav", base.transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
			}
			else
			{
				int num2 = UnityEngine.Random.Range(0, 2);
				string text = ((num2 != 1) ? pMeshTable.m_pstrFTextureString : pMeshTable.m_pstrFMeshModelString);
				if (text.Equals("null"))
				{
					text = pMeshTable.m_pstrFMeshModelString;
				}
				if (!text.Equals("null"))
				{
					SoundUtil.PlaySoundAtPoint("sound/" + text + ".wav", base.transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
				}
			}
		}
		Status status = GetComponent(typeof(Status)) as Status;
		if (status.iCurHP <= 0)
		{
			Transform transform = (Transform)myevent[2];
			DeadMotion deadMotion = GetComponent(typeof(DeadMotion)) as DeadMotion;
			if ((bool)deadMotion)
			{
				deadMotion.Dead(transform);
			}
			anicontroller.DeadMotion();
		}
		else
		{
			anicontroller.DamageMotion();
		}
	}

	private void SetForceUpdate(bool bFlag)
	{
		bForceUpdate = bFlag;
	}

	public void SetStartAngle()
	{
		kRotation = transform.rotation;
		targetRotation = kRotation;
	}

	private void Update()
	{
		if (bCorruptionReady && Time.time - fCorruptTimer > 2f)
		{
			bCorruptionReady = false;
		}
		if (bVOPlay && !((Component)this).GetComponent<AudioSource>().isPlaying)
		{
			bVOPlay = false;
			SoundUtil.DecSndCount(gameObject);
		}
		if (bForceUpdate || (pTable != null && pTable.m_iNpcType >= 100))
		{
			return;
		}
		if (pTable.m_iLegStyle == 0)
		{
			UpAngle = Vector3.Lerp(UpAngle, Vector3.up, Time.deltaTime);
		}
		else
		{
			UpAngle = Vector3.up;
		}
		Vector3 position = base.transform.position;
		Vector3 vector = kTargetPosition - position;
		if (anicontroller.bStandAttack)
		{
			vector = position - position;
		}
		if (!cntutorialscript.bTutorial && vector.magnitude > fMoveSpeed * 2f)
		{
			base.transform.position = base.transform.position + (kTargetPosition - position) / 2f;
			position = base.transform.position;
			vector = kTargetPosition - position;
		}
		vector.y = 0f;
		bool flag = false;
		if (vector.magnitude >= 0.1f)
		{
			float magnitude = vector.magnitude;
			vector.Normalize();
			if (magnitude < fMoveSpeed * Time.deltaTime)
			{
				vector.x *= magnitude / Time.deltaTime;
				vector.z *= magnitude / Time.deltaTime;
			}
			else
			{
				vector.x *= fMoveSpeed;
				vector.z *= fMoveSpeed;
			}
			anicontroller.MoveMotion(bWalk);
			flag = true;
		}
		else
		{
			if (vector.magnitude < 0.1f)
			{
				vector = Vector3.zero;
			}
			anicontroller.StandMotion();
		}
		Vector3 origin = position + Vector3.up * fHeight;
		RaycastHit hitInfo;
		if (GameFrame.IsReadyForPlay())
		{
			float num;
			if (Physics.Raycast(origin, Vector3.down, out hitInfo, fHeight + 10f, hitMask))
			{
				num = hitInfo.point.y;
				if (pTable.m_iLegStyle == 0)
				{
					UpAngle = hitInfo.normal;
				}
			}
			else
			{
				num = position.y - (fHeight + 10f);
			}
			if (num < position.y)
			{
				fVelocityZ -= fGravity * Time.deltaTime;
				if (fVelocityZ < 0f - fGravity)
				{
					fVelocityZ = 0f - fGravity;
					float height = MapAttributeTable.GetHeight(base.transform.position);
					if (height > base.transform.position.y)
					{
						position.y = height;
						base.transform.position = position;
						fVelocityZ = 0f;
					}
				}
				vector.y = fVelocityZ;
				if (position.y + vector.y * Time.deltaTime < num)
				{
					vector.y = (num - position.y) / Time.deltaTime;
					fVelocityZ = 0f;
				}
			}
			else
			{
				vector.y = (num - position.y) / Time.deltaTime;
				fVelocityZ = 0f;
			}
		}
		else
		{
			vector.y = 0f;
		}
		Vector3 vector2 = vector * Time.deltaTime;
		if (GameFrame.IsReadyForPlay())
		{
			Vector3 vector3 = new Vector3(vector2.x, 0f, vector2.z);
			float magnitude2 = vector3.magnitude;
			Vector3 vector4 = vector3 * (1f / magnitude2);
			float num2 = fRadius + magnitude2;
			if (Physics.Raycast(origin, vector4, out hitInfo, num2, hitMask))
			{
				vector2 += hitInfo.normal * Vector3.Dot(-vector4, hitInfo.normal) * (num2 - hitInfo.distance);
			}
		}
		base.transform.position += vector2;
		if (flag)
		{
			Vector3 upwards = vector;
			upwards.y = 0f;
			upwards.Normalize();
			targetRotation = Quaternion.LookRotation(UpAngle, upwards) * Quaternion.Euler(270f, 0f, 180f);
		}
		kRotation = Quaternion.Slerp(kRotation, targetRotation, Time.deltaTime * 4f);
		base.transform.rotation = kRotation;
		if (base.transform.position.y - ServerStartPos.y < -100f)
		{
			Debug.Log("Npc fall!!");
			Transform transform = base.transform;
			Vector3 position2 = new Vector3(base.transform.position.x, ServerStartPos.y, base.transform.position.z);
			transform.position = position2;
		}
		if (pBarkerTable == null || !(Time.time - fBarkerTime > fBarketPeriod))
		{
			return;
		}
		fBarkerTime = Time.time;
		int num3 = UnityEngine.Random.Range(0, 100);
		if (num3 < iBarkerChance)
		{
			Transform player = UserContainer.GetPlayer();
			if ((player.position - base.transform.position).magnitude < fBarketDistance)
			{
				string chat = UnityEngine.Random.Range(0, 4) switch
				{
					0 => pBarkerTable.m_strName, 
					1 => pBarkerTable.m_strComment, 
					2 => pBarkerTable.m_strComment1, 
					_ => pBarkerTable.m_strComment2, 
				};
				Printname.SetChatBubble(chat, eChatbubbleType.Barker);
			}
		}
	}

	public void SetSmartIndicatorDelete(bool bFlag)
	{
		bForceDeleteIndicator = bFlag;
		if (bForceDeleteIndicator && (bool)pSmartIdicator)
		{
			UnityEngine.Object.DestroyImmediate(pSmartIdicator);
		}
	}

	public void SetSmartIndicator(bool bFlag)
	{
		if (bForceDeleteIndicator)
		{
			return;
		}
		if (bFlag)
		{
			if (pSmartIdicator == null && !bLoadIndicator)
			{
				Vector3 position = transform.position;
				StartCoroutine(LoadSmartIndicator(668, position, transform.rotation, fRadius * 2f, transform));
			}
		}
		else if (pSmartIdicator != null && !bLoadIndicator)
		{
			Logger.Log("Delete smart indicator");
			UnityEngine.Object.DestroyImmediate(pSmartIdicator);
		}
	}

	public void SetQuestSymbol(int iSymbol)
	{
		if (pModel == null || bLoadQuestSymbol)
		{
			return;
		}
		if (iSymbol == 0 && pQuestSymbol != null)
		{
			iQuestSymbol = 0;
			UnityEngine.Object.DestroyImmediate(pQuestSymbol);
			MakeGameIcon();
		}
		else if (!bEffectIcon && (iQuestSymbol != iSymbol || !(pQuestSymbol != null)) && iSymbol != 0)
		{
			if (pEffectGameIcon != null)
			{
				UnityEngine.Object.DestroyImmediate(pEffectGameIcon);
			}
			if (pQuestSymbol != null)
			{
				UnityEngine.Object.DestroyImmediate(pQuestSymbol);
			}
			iQuestSymbol = iSymbol;
			Transform transform = null;
			Vector3 localPos = new Vector3(0f, 0f, 0f);
			transform = AvatarUtil.FindObjectByName(base.transform, "GameIcon");
			Quaternion localR = Quaternion.identity;
			if (transform == null)
			{
				transform = AvatarUtil.FindObjectByName(base.transform, "Bip01 Head");
				localPos = new Vector3(-0.6f, 0f, 0f);
			}
			if (transform == null)
			{
				transform = base.transform;
				localR = Quaternion.Euler(90f, 0f, 0f);
				localPos = new Vector3(0f, fHeight * 0.9f, 0f);
			}
			Vector3 position = transform.position;
			StartCoroutine(LoadQuestSymbol(iQuestSymbol, position, transform.rotation, transform, localPos, localR));
		}
	}

	private IEnumerator LoadEffect(int iNum, Vector3 pos, Quaternion qR, float scale, Transform pRoot)
	{
		_ = 303;
		_003C_003Ec__CompilerGenerated97 obj = new _003C_003Ec__CompilerGenerated97(0);
		obj._003C98_003Apos_003E = pos;
		obj._003C98_003ApRoot_003E = pRoot;
		obj._003C98_003AqR_003E = qR;
		obj._003C98_003AiNum_003E = iNum;
		obj._003C98_003Ascale_003E = scale;
		return obj;
	}

	private IEnumerator LoadSmartIndicator(int iNum, Vector3 pos, Quaternion qR, float scale, Transform pRoot)
	{
		_ = 304;
		_003C_003Ec__CompilerGenerated98 obj = new _003C_003Ec__CompilerGenerated98(0, this);
		obj._003C99_003Ascale_003E = scale;
		obj._003C99_003Apos_003E = pos;
		obj._003C99_003ApRoot_003E = pRoot;
		obj._003C99_003AqR_003E = qR;
		obj._003C99_003AiNum_003E = iNum;
		return obj;
	}

	private IEnumerator LoadQuestSymbol(int iNum, Vector3 pos, Quaternion qR, Transform pRoot, Vector3 localPos, Quaternion localR)
	{
		_ = 305;
		_003C_003Ec__CompilerGenerated99 obj = new _003C_003Ec__CompilerGenerated99(0, this);
		obj._003C100_003AlocalPos_003E = localPos;
		obj._003C100_003AqR_003E = qR;
		obj._003C100_003AiNum_003E = iNum;
		obj._003C100_003AlocalR_003E = localR;
		obj._003C100_003ApRoot_003E = pRoot;
		obj._003C100_003Apos_003E = pos;
		return obj;
	}

	private IEnumerator LoadEffect(int iNum, Vector3 pos, Quaternion qR, float scale, Transform pRoot, Quaternion q)
	{
		_ = 306;
		_003C_003Ec__CompilerGenerated100 obj = new _003C_003Ec__CompilerGenerated100(0);
		obj._003C101_003AqR_003E = qR;
		obj._003C101_003AiNum_003E = iNum;
		obj._003C101_003Aq_003E = q;
		obj._003C101_003Ascale_003E = scale;
		obj._003C101_003Apos_003E = pos;
		obj._003C101_003ApRoot_003E = pRoot;
		return obj;
	}

	public IEnumerator PlayVO(string name)
	{
		_ = 307;
		_003C_003Ec__CompilerGenerated101 obj = new _003C_003Ec__CompilerGenerated101(0, this);
		obj._003C102_003Aname_003E = name;
		return obj;
	}

	private void ReceiveWarHeadHit(cnEvent myevent)
	{
		int num = (int)myevent[1];
		cnWarHeadContainer cnWarHeadContainer2 = GetComponent(typeof(cnWarHeadContainer)) as cnWarHeadContainer;
		sPCBullet sPCBullet2 = (sPCBullet)myevent[2];
		int index;
		if (sPCBullet2.eAT == 2)
		{
			SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, sPCBullet2.iID);
			index = skillElement.m_iTargetEffect;
		}
		else
		{
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(25, 0, sPCBullet2.iID);
			index = itemElement.m_iEffect1;
		}
		BulletElement tableData = BulletContainer.GetTableData(index);
		if (cnWarHeadContainer2.pWarHead[num] != null)
		{
			Transform transform = cnWarHeadContainer2.pWarHead[num].transform;
			if (tableData != null)
			{
				StartCoroutine(LoadEffect(tableData.m_iSuccScript, transform.position, transform.rotation, tableData.m_fSuccModelScale, base.transform));
			}
			UnityEngine.Object.Destroy(cnWarHeadContainer2.pWarHead[num]);
		}
		if (tableData == null)
		{
			return;
		}
		for (int i = 3; i < myevent.GetCount(); i++)
		{
			Transform transform2 = (Transform)myevent[i];
			if (!(transform2 == null))
			{
				cnEvent value = new cnEvent();
				myevent[0] = 0;
				myevent[1] = 0;
				myevent[2] = base.transform;
				transform2.SendMessage("Damage", value);
				StartCoroutine(LoadEffect(tableData.m_iSuccScript, transform2.position + Vector3.up, transform2.rotation, tableData.m_fSuccModelScale * 0.5f, transform2));
			}
		}
	}

	public void ReceiveSkillReady(cnEvent myevent)
	{
		sP_FE2CL_NPC_SKILL_READY sP_FE2CL_NPC_SKILL_READY2 = (sP_FE2CL_NPC_SKILL_READY)myevent[1];
		int iSkillID = sP_FE2CL_NPC_SKILL_READY2.iSkillID;
		SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, iSkillID);
		Vector3 kVec = Vector3.zero;
		CoordUtil.ServerToClient(ref sP_FE2CL_NPC_SKILL_READY2.iValue1, ref sP_FE2CL_NPC_SKILL_READY2.iValue2, ref sP_FE2CL_NPC_SKILL_READY2.iValue3, ref kVec);
		if (skillElement.m_iEffectTarget != 2 || skillElement.m_iEffectTarget != 5)
		{
			Vector3 vector = kVec - transform.position;
			float magnitude = vector.magnitude;
			if (magnitude > 0f)
			{
				vector.Normalize();
				float angle = (Mathf.Atan2(vector.x, vector.z) + (float)Math.PI) * 180f / (float)Math.PI + 180f;
				SetAngle(angle);
			}
		}
		if (pTable.m_iMegaType == iSkillID && skillElement.m_iSkillType != 23)
		{
			GameObject gameObject = new GameObject("Mega Attack Object");
			MegaAttackMark megaAttackMark = gameObject.AddComponent<MegaAttackMark>() as MegaAttackMark;
			megaAttackMark.kTargetPos = kVec;
			megaAttackMark.scale = (float)skillElement.m_iEffectArea * 0.02f * 1.414f * 1.3f;
			megaAttackMark.fMaxTimer = 3f;
			SoundUtil.PlaySoundAtPoint("sound/MegaAttackSpell.wav", transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
			AvatarUtil.MakeBullet(transform, transform, skillElement.m_iEffect, 0);
			anicontroller.MegaReadyMotion();
		}
		else
		{
			anicontroller.SkillReadyMotion();
		}
		StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(10, 1, FindNpcSkillString(iSkillID));
		PrintName printName = GetComponent(typeof(PrintName)) as PrintName;
		printName.SetChatBubble(stringTableElement.m_strComment1, eChatbubbleType.Barker);
	}

	public void SkillHit(sP_FE2CL_NPC_SKILL_HIT hit)
	{
		if (pTable != null && anicontroller != null)
		{
			if (pTable.m_iMegaType == hit.iSkillID)
			{
				anicontroller.Skill(pTable.m_iMegaAni);
				Vector3 kVec = default;
				CoordUtil.ServerToClient(ref hit.iValue1, ref hit.iValue2, ref hit.iValue3, ref kVec);
				SoundUtil.PlaySoundAtPoint("sound/MegaAttackMissile.wav", transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
				StartCoroutine(LoadEffect(766, kVec, Quaternion.identity, 0.6f, null));
			}
			else if (pTable.m_iActiveSkill1 == hit.iSkillID)
			{
				anicontroller.Skill(pTable.m_iActiveSkill1Ani);
			}
			else if (pTable.m_iActiveSkill2 == hit.iSkillID)
			{
				anicontroller.Skill(pTable.m_iActiveSkill2Ani);
			}
			else if (pTable.m_iSupportSkill == hit.iSkillID)
			{
				anicontroller.Skill(pTable.m_iSupportSkillAni);
			}
		}
	}

	private int FindNpcSkillString(int iSkillID)
	{
		int result = 0;
		if (pTable != null)
		{
			if (pTable.m_iMegaType == iSkillID)
			{
				result = pTable.m_iMegaString;
			}
			else if (pTable.m_iActiveSkill1 == iSkillID)
			{
				result = pTable.m_iActiveSkill1String;
			}
			else if (pTable.m_iActiveSkill2 == iSkillID)
			{
				result = pTable.m_iActiveSkill2String;
			}
			else if (pTable.m_iSupportSkill == iSkillID)
			{
				result = pTable.m_iSupportSkillString;
			}
		}
		return result;
	}

	public void ReceiveCorruptionSkillReady(cnEvent myevent)
	{
		bCorruptionReady = true;
		fCorruptTimer = Time.time;
		Logger.Log("Corruption skill ready!! " + Time.time);
		sP_FE2CL_NPC_SKILL_CORRUPTION_READY sP_FE2CL_NPC_SKILL_CORRUPTION_READY2 = (sP_FE2CL_NPC_SKILL_CORRUPTION_READY)myevent[1];
		Vector3 kVec = new Vector3(0f, 0f, 0f);
		CoordUtil.ServerToClient(ref sP_FE2CL_NPC_SKILL_CORRUPTION_READY2.iValue1, ref sP_FE2CL_NPC_SKILL_CORRUPTION_READY2.iValue2, ref sP_FE2CL_NPC_SKILL_CORRUPTION_READY2.iValue3, ref kVec);
		Vector3 forward = kVec - base.transform.position;
		forward.y = 0f;
		kRotation = Quaternion.LookRotation(forward);
		if ((bool)anicontroller)
		{
			anicontroller.CorrupReadyMotion();
		}
		Transform transform = AvatarUtil.FindObjectByName(base.transform, "center");
		Quaternion q = Quaternion.identity;
		if (transform == null)
		{
			transform = base.transform;
		}
		else
		{
			q = Quaternion.Euler(90f, 0f, 0f);
		}
		StartCoroutine(LoadEffect(iNpcCorruptionSkillReadyEffect1 + sP_FE2CL_NPC_SKILL_CORRUPTION_READY2.iStyle, transform.position, transform.rotation, fRadius * 2f, transform, q));
		if (sP_FE2CL_NPC_SKILL_CORRUPTION_READY2.iStyle == 0)
		{
			SoundUtil.PlaySoundAtPoint("sound/CorruptionAtypeCasting.wav", base.transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
		}
		else if (sP_FE2CL_NPC_SKILL_CORRUPTION_READY2.iStyle == 1)
		{
			SoundUtil.PlaySoundAtPoint("sound/CorruptionBtypeCasting.wav", base.transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
		}
		else if (sP_FE2CL_NPC_SKILL_CORRUPTION_READY2.iStyle == 2)
		{
			SoundUtil.PlaySoundAtPoint("sound/CorruptionCtypeCasting.wav", base.transform.position, "SFXSound", loop: false, cnOption.soundOption.GetSFXVolume());
		}
		if (pTable != null)
		{
			if (pTable.m_iSound == 2)
			{
				StartCoroutine(LoadEffect(iNpcCorruptionSkillReadyEffect2, transform.position, transform.rotation, fRadius * 2f, transform, q));
			}
			StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(10, 1, pTable.m_iCorruptionString);
			PrintName printName = GetComponent(typeof(PrintName)) as PrintName;
			printName.SetChatBubble(stringTableElement.m_strComment1, eChatbubbleType.Barker);
		}
	}

	public void ReceiveCorruptionSkillHit(cnEvent myevent)
	{
		bCorruptionReady = false;
		Logger.Log("Corruption skill hit!! " + Time.time);
		sP_FE2CL_NPC_SKILL_CORRUPTION_HIT sP_FE2CL_NPC_SKILL_CORRUPTION_HIT2 = (sP_FE2CL_NPC_SKILL_CORRUPTION_HIT)myevent[1];
		Vector3 kVec = new Vector3(0f, 0f, 0f);
		CoordUtil.ServerToClient(ref sP_FE2CL_NPC_SKILL_CORRUPTION_HIT2.iValue1, ref sP_FE2CL_NPC_SKILL_CORRUPTION_HIT2.iValue2, ref sP_FE2CL_NPC_SKILL_CORRUPTION_HIT2.iValue3, ref kVec);
		Vector3 forward = kVec - transform.position;
		forward.y = 0f;
		kRotation = Quaternion.LookRotation(forward);
		NpcAnimation npcAnimation = GetComponent(typeof(NpcAnimation)) as NpcAnimation;
		if ((bool)npcAnimation)
		{
			npcAnimation.CorruptAttackMotion();
		}
	}

	private void ReceiveMakeGameIcon(cnEvent eve)
	{
		MakeGameIcon();
	}
}
