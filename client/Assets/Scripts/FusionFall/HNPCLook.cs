using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HNPCLook : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated92 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated440
		{
			internal string _003C334_003Akfmname_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated441
		{
			internal AssetLoader.ResultHolder _003C335_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated442
		{
			internal ActorSkinCombiner _003C336_003AactorSkin_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated443
		{
			internal AssetLoader.ResultHolder _003C337_003Arh4_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated444
		{
			internal AssetLoader.ResultHolder _003C338_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated445
		{
			internal AssetLoader.ResultHolder _003C339_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated446
		{
			internal AssetLoader.ResultHolder _003C340_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated447
		{
			internal AssetLoader.ResultHolder _003C341_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated448
		{
			internal AssetLoader.ResultHolder _003C342_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated449
		{
			internal AssetLoader.ResultHolder _003C343_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated450
		{
			internal AssetLoader.ResultHolder _003C344_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated451
		{
			internal AssetLoader.ResultHolder _003C345_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated452
		{
			internal AssetLoader.ResultHolder _003C346_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated453
		{
			internal AssetLoader.ResultHolder _003C347_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated454
		{
			internal AssetLoader.ResultHolder _003C348_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated455
		{
			internal AssetLoader.ResultHolder _003C349_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated456
		{
			internal AssetLoader.ResultHolder _003C350_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated457
		{
			internal AssetLoader.ResultHolder _003C351_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated458
		{
			internal AssetLoader.ResultHolder _003C352_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated459
		{
			internal AssetLoader.ResultHolder _003C353_003Arh3_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated460
		{
			internal ActorShadowCaster _003C354_003Ashadow_003E;
		}

		internal string _003C93_003AskinTextureName_003E;

		internal HNpcTableElement _003C93_003Ahnpc_003E;

		internal Transform _003C93_003AparentTransform_003E;

		internal Transform _003C93_003Aactor_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated459 _003C93_003Ascope353_003E;

		internal _003C_003Ec__CompilerGenerated454 _003C93_003Ascope348_003E;

		internal _003C_003Ec__CompilerGenerated453 _003C93_003Ascope347_003E;

		internal _003C_003Ec__CompilerGenerated443 _003C93_003Ascope337_003E;

		internal _003C_003Ec__CompilerGenerated450 _003C93_003Ascope344_003E;

		internal _003C_003Ec__CompilerGenerated451 _003C93_003Ascope345_003E;

		internal _003C_003Ec__CompilerGenerated441 _003C93_003Ascope335_003E;

		internal _003C_003Ec__CompilerGenerated447 _003C93_003Ascope341_003E;

		internal _003C_003Ec__CompilerGenerated457 _003C93_003Ascope351_003E;

		internal _003C_003Ec__CompilerGenerated444 _003C93_003Ascope338_003E;

		internal _003C_003Ec__CompilerGenerated455 _003C93_003Ascope349_003E;

		internal _003C_003Ec__CompilerGenerated445 _003C93_003Ascope339_003E;

		internal _003C_003Ec__CompilerGenerated456 _003C93_003Ascope350_003E;

		internal _003C_003Ec__CompilerGenerated460 _003C93_003Ascope354_003E;

		internal _003C_003Ec__CompilerGenerated452 _003C93_003Ascope346_003E;

		internal _003C_003Ec__CompilerGenerated442 _003C93_003Ascope336_003E;

		internal _003C_003Ec__CompilerGenerated448 _003C93_003Ascope342_003E;

		internal _003C_003Ec__CompilerGenerated458 _003C93_003Ascope352_003E;

		internal _003C_003Ec__CompilerGenerated449 _003C93_003Ascope343_003E;

		internal _003C_003Ec__CompilerGenerated440 _003C93_003Ascope334_003E;

		internal _003C_003Ec__CompilerGenerated446 _003C93_003Ascope340_003E;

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

		public _003C_003Ec__CompilerGenerated92(int _0024PC)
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
					_003C93_003AskinTextureName_003E = "";
					_ = 269;
					_003C93_003Ascope334_003E = new _003C_003Ec__CompilerGenerated440();
					if (_003C93_003Ahnpc_003E.iType % 2 == 0)
					{
						_003C93_003Ascope334_003E._003C334_003Akfmname_003E = "Actor/w.kfm";
						_003C93_003AskinTextureName_003E = "f_skin.dds";
					}
					else
					{
						_003C93_003Ascope334_003E._003C334_003Akfmname_003E = "Actor/m.kfm";
						_003C93_003AskinTextureName_003E = "m_skin.dds";
					}
					_ = 270;
					_003C93_003Ascope335_003E = new _003C_003Ec__CompilerGenerated441();
					_003C93_003Ascope335_003E._003C335_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad(_003C93_003Ascope334_003E._003C334_003Akfmname_003E, typeof(Transform), _003C93_003Ascope335_003E._003C335_003Arh_003E);
					_0024PC = 1;
					break;
				case 1:
					_003C93_003Aactor_003E = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)(_003C93_003Ascope335_003E._003C335_003Arh_003E.result as Transform), _003C93_003AparentTransform_003E.position, _003C93_003AparentTransform_003E.rotation);
					_ = 271;
					_003C93_003Ascope336_003E = new _003C_003Ec__CompilerGenerated442();
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E = (ActorSkinCombiner)_003C93_003Aactor_003E.GetComponent(typeof(ActorSkinCombiner));
					if (_003C93_003Ahnpc_003E.iType % 2 == 0)
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.female = true;
					}
					else
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.female = false;
					}
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.mMainTexture = UserContainer.GetMainSpec();
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.mSubTexture = UserContainer.GetSubSpec();
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.clothes = new GameObject[6];
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.primaryTextures = new Texture[6];
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.secondaryTextures = new Texture[6];
					_ = 272;
					_003C93_003Ascope337_003E = new _003C_003Ec__CompilerGenerated443();
					_003C93_003Ascope337_003E._003C337_003Arh4_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003AskinTextureName_003E, typeof(Texture), _003C93_003Ascope337_003E._003C337_003Arh4_003E);
					_0024PC = 2;
					break;
				case 2:
					if (_003C93_003Ahnpc_003E.strHairMesh.Length > 0 && !_003C93_003Ahnpc_003E.strHairMesh.Equals("null"))
					{
						_ = 273;
						_003C93_003Ascope338_003E = new _003C_003Ec__CompilerGenerated444();
						_003C93_003Ascope338_003E._003C338_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("wear/" + _003C93_003Ahnpc_003E.strHairMesh, typeof(GameObject), _003C93_003Ascope338_003E._003C338_003Arh2_003E);
						_0024PC = 3;
						break;
					}
					goto IL_0387;
				case 3:
					_ = 274;
					_003C93_003Ascope339_003E = new _003C_003Ec__CompilerGenerated445();
					_003C93_003Ascope339_003E._003C339_003Arh3_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003Ahnpc_003E.strHairTexture, typeof(Texture), _003C93_003Ascope339_003E._003C339_003Arh3_003E);
					_0024PC = 4;
					break;
				case 4:
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.clothes[0] = _003C93_003Ascope338_003E._003C338_003Arh2_003E.result as GameObject;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.primaryTextures[0] = _003C93_003Ascope339_003E._003C339_003Arh3_003E.result as Texture;
					goto IL_0387;
				case 5:
					_ = 276;
					_003C93_003Ascope341_003E = new _003C_003Ec__CompilerGenerated447();
					_003C93_003Ascope341_003E._003C341_003Arh3_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003Ahnpc_003E.strFaceTexture, typeof(Texture), _003C93_003Ascope341_003E._003C341_003Arh3_003E);
					_0024PC = 6;
					break;
				case 6:
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.clothes[1] = _003C93_003Ascope340_003E._003C340_003Arh2_003E.result as GameObject;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.primaryTextures[1] = _003C93_003Ascope341_003E._003C341_003Arh3_003E.result as Texture;
					goto IL_04cd;
				case 7:
					_ = 278;
					_003C93_003Ascope343_003E = new _003C_003Ec__CompilerGenerated449();
					_003C93_003Ascope343_003E._003C343_003Arh3_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003Ahnpc_003E.strShirtTexture, typeof(Texture), _003C93_003Ascope343_003E._003C343_003Arh3_003E);
					_0024PC = 8;
					break;
				case 8:
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.clothes[2] = _003C93_003Ascope342_003E._003C342_003Arh2_003E.result as GameObject;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.primaryTextures[2] = _003C93_003Ascope343_003E._003C343_003Arh3_003E.result as Texture;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.secondaryTextures[2] = _003C93_003Ascope337_003E._003C337_003Arh4_003E.result as Texture;
					goto IL_063a;
				case 9:
					_ = 280;
					_003C93_003Ascope345_003E = new _003C_003Ec__CompilerGenerated451();
					_003C93_003Ascope345_003E._003C345_003Arh3_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003Ahnpc_003E.strPantsTexture, typeof(Texture), _003C93_003Ascope345_003E._003C345_003Arh3_003E);
					_0024PC = 10;
					break;
				case 10:
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.clothes[3] = _003C93_003Ascope344_003E._003C344_003Arh2_003E.result as GameObject;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.primaryTextures[3] = _003C93_003Ascope345_003E._003C345_003Arh3_003E.result as Texture;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.secondaryTextures[3] = _003C93_003Ascope337_003E._003C337_003Arh4_003E.result as Texture;
					goto IL_07a9;
				case 11:
					_ = 282;
					_003C93_003Ascope347_003E = new _003C_003Ec__CompilerGenerated453();
					_003C93_003Ascope347_003E._003C347_003Arh3_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003Ahnpc_003E.strShoesTexture, typeof(Texture), _003C93_003Ascope347_003E._003C347_003Arh3_003E);
					_0024PC = 12;
					break;
				case 12:
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.clothes[4] = _003C93_003Ascope346_003E._003C346_003Arh2_003E.result as GameObject;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.primaryTextures[4] = _003C93_003Ascope347_003E._003C347_003Arh3_003E.result as Texture;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.secondaryTextures[4] = _003C93_003Ascope337_003E._003C337_003Arh4_003E.result as Texture;
					goto IL_0918;
				case 13:
					_ = 284;
					_003C93_003Ascope349_003E = new _003C_003Ec__CompilerGenerated455();
					_003C93_003Ascope349_003E._003C349_003Arh3_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003Ahnpc_003E.strHatTextureM, typeof(Texture), _003C93_003Ascope349_003E._003C349_003Arh3_003E);
					_0024PC = 14;
					break;
				case 14:
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.AttachObject[0] = _003C93_003Ascope348_003E._003C348_003Arh2_003E.result as GameObject;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Mains[0] = _003C93_003Ascope349_003E._003C349_003Arh3_003E.result as Texture;
					if (!_003C93_003Ahnpc_003E.strHatTextureS.Equals("null"))
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Subs[0] = _003C93_003Ascope337_003E._003C337_003Arh4_003E.result as Texture;
					}
					else
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Subs[0] = null;
					}
					goto IL_0ab9;
				case 15:
					_ = 286;
					_003C93_003Ascope351_003E = new _003C_003Ec__CompilerGenerated457();
					_003C93_003Ascope351_003E._003C351_003Arh3_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003Ahnpc_003E.strGlassTextureM, typeof(Texture), _003C93_003Ascope351_003E._003C351_003Arh3_003E);
					_0024PC = 16;
					break;
				case 16:
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.AttachObject[1] = _003C93_003Ascope350_003E._003C350_003Arh2_003E.result as GameObject;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Mains[1] = _003C93_003Ascope351_003E._003C351_003Arh3_003E.result as Texture;
					if (!_003C93_003Ahnpc_003E.strHatTextureS.Equals("null"))
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Subs[1] = _003C93_003Ascope337_003E._003C337_003Arh4_003E.result as Texture;
					}
					else
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Subs[1] = null;
					}
					goto IL_0c5a;
				case 17:
					_ = 288;
					_003C93_003Ascope353_003E = new _003C_003Ec__CompilerGenerated459();
					_003C93_003Ascope353_003E._003C353_003Arh3_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("texture/" + _003C93_003Ahnpc_003E.strBackTextureM, typeof(Texture), _003C93_003Ascope353_003E._003C353_003Arh3_003E);
					_0024PC = 18;
					break;
				case 18:
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.AttachObject[4] = _003C93_003Ascope352_003E._003C352_003Arh2_003E.result as GameObject;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Mains[4] = _003C93_003Ascope353_003E._003C353_003Arh3_003E.result as Texture;
					if (!_003C93_003Ahnpc_003E.strHatTextureS.Equals("null"))
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Subs[4] = _003C93_003Ascope337_003E._003C337_003Arh4_003E.result as Texture;
					}
					else
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Subs[4] = null;
					}
					goto IL_0dfb;
				default:
					{
						return false;
					}
					IL_04cd:
					if (_003C93_003Ahnpc_003E.strShirtMesh.Length > 0 && !_003C93_003Ahnpc_003E.strShirtMesh.Equals("null"))
					{
						_ = 277;
						_003C93_003Ascope342_003E = new _003C_003Ec__CompilerGenerated448();
						_003C93_003Ascope342_003E._003C342_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("wear/" + _003C93_003Ahnpc_003E.strShirtMesh, typeof(GameObject), _003C93_003Ascope342_003E._003C342_003Arh2_003E);
						_0024PC = 7;
						break;
					}
					goto IL_063a;
					IL_063a:
					if (_003C93_003Ahnpc_003E.strPantsMesh.Length > 0 && !_003C93_003Ahnpc_003E.strPantsMesh.Equals("null"))
					{
						_ = 279;
						_003C93_003Ascope344_003E = new _003C_003Ec__CompilerGenerated450();
						_003C93_003Ascope344_003E._003C344_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("wear/" + _003C93_003Ahnpc_003E.strPantsMesh, typeof(GameObject), _003C93_003Ascope344_003E._003C344_003Arh2_003E);
						_0024PC = 9;
						break;
					}
					goto IL_07a9;
					IL_0ab9:
					if (_003C93_003Ahnpc_003E.strGlassMesh.Length > 0 && !_003C93_003Ahnpc_003E.strGlassMesh.Equals("null"))
					{
						_ = 285;
						_003C93_003Ascope350_003E = new _003C_003Ec__CompilerGenerated456();
						_003C93_003Ascope350_003E._003C350_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("wear/" + _003C93_003Ahnpc_003E.strGlassMesh, typeof(GameObject), _003C93_003Ascope350_003E._003C350_003Arh2_003E);
						_0024PC = 15;
						break;
					}
					goto IL_0c5a;
					IL_0dfb:
					if (ucon == null)
					{
						ucon = UnityEngine.Object.FindObjectOfType(typeof(UserContainer)) as UserContainer;
					}
					if (_003C93_003Ahnpc_003E.iSkinColor >= 0)
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.skinColor = ucon.bsdManager.cSkinColor.skinColor[_003C93_003Ahnpc_003E.iSkinColor];
					}
					if (_003C93_003Ahnpc_003E.iHairColor >= 0)
					{
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.hairColor = ucon.bsdManager.cHairColor.hairColor[_003C93_003Ahnpc_003E.iHairColor];
					}
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.height = 1f - (float)_003C93_003Ahnpc_003E.iHeight / 4f;
					_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.shape = (float)_003C93_003Ahnpc_003E.iShape / 2f;
					if (_003C93_003AparentTransform_003E == null)
					{
						UnityEngine.Object.Destroy(_003C93_003Aactor_003E.gameObject);
						_0024PC = -1;
					}
					else
					{
						_003C93_003Aactor_003E.position = _003C93_003AparentTransform_003E.position;
						_003C93_003Aactor_003E.rotation = _003C93_003AparentTransform_003E.rotation;
						_003C93_003Aactor_003E.parent = _003C93_003AparentTransform_003E;
						_003C93_003AparentTransform_003E.SendMessage("SetModel", _003C93_003Aactor_003E);
						_003C93_003Ascope336_003E._003C336_003AactorSkin_003E.Generate();
						_ = 289;
						_003C93_003Ascope354_003E = new _003C_003Ec__CompilerGenerated460();
						_003C93_003Ascope354_003E._003C354_003Ashadow_003E = _003C93_003AparentTransform_003E.Find("shadow").GetComponent(typeof(ActorShadowCaster)) as ActorShadowCaster;
						if ((bool)_003C93_003Ascope354_003E._003C354_003Ashadow_003E)
						{
							_003C93_003Ascope354_003E._003C354_003Ashadow_003E.RegisterModelReady();
						}
						_003C93_003AparentTransform_003E.SendMessage("MakeGameIcon");
						_0024PC = -1;
					}
					goto default;
					IL_07a9:
					if (_003C93_003Ahnpc_003E.strShoesMesh.Length > 0 && !_003C93_003Ahnpc_003E.strShoesMesh.Equals("null"))
					{
						_ = 281;
						_003C93_003Ascope346_003E = new _003C_003Ec__CompilerGenerated452();
						_003C93_003Ascope346_003E._003C346_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("wear/" + _003C93_003Ahnpc_003E.strShoesMesh, typeof(GameObject), _003C93_003Ascope346_003E._003C346_003Arh2_003E);
						_0024PC = 11;
						break;
					}
					goto IL_0918;
					IL_0387:
					if (_003C93_003Ahnpc_003E.strFaceMesh.Length > 0 && !_003C93_003Ahnpc_003E.strFaceMesh.Equals("null"))
					{
						_ = 275;
						_003C93_003Ascope340_003E = new _003C_003Ec__CompilerGenerated446();
						_003C93_003Ascope340_003E._003C340_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("wear/" + _003C93_003Ahnpc_003E.strFaceMesh, typeof(GameObject), _003C93_003Ascope340_003E._003C340_003Arh2_003E);
						_0024PC = 5;
						break;
					}
					goto IL_04cd;
					IL_0c5a:
					if (_003C93_003Ahnpc_003E.strBackMesh.Length > 0 && !_003C93_003Ahnpc_003E.strBackMesh.Equals("null"))
					{
						_ = 287;
						_003C93_003Ascope352_003E = new _003C_003Ec__CompilerGenerated458();
						_003C93_003Ascope352_003E._003C352_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("wear/" + _003C93_003Ahnpc_003E.strBackMesh, typeof(GameObject), _003C93_003Ascope352_003E._003C352_003Arh2_003E);
						_0024PC = 17;
						break;
					}
					goto IL_0dfb;
					IL_0918:
					if (_003C93_003Ahnpc_003E.strHatMesh.Length > 0 && !_003C93_003Ahnpc_003E.strHatMesh.Equals("null"))
					{
						_ = 283;
						_003C93_003Ascope348_003E = new _003C_003Ec__CompilerGenerated454();
						_003C93_003Ascope348_003E._003C348_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("wear/" + _003C93_003Ahnpc_003E.strHatMesh, typeof(GameObject), _003C93_003Ascope348_003E._003C348_003Arh2_003E);
						_0024PC = 13;
						break;
					}
					goto IL_0ab9;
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
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static UserContainer ucon;

	public static IEnumerator WearItems(HNpcTableElement hnpc, Transform parentTransform)
	{
		_ = 268;
		_003C_003Ec__CompilerGenerated92 obj = new _003C_003Ec__CompilerGenerated92(0);
		obj._003C93_003Ahnpc_003E = hnpc;
		obj._003C93_003AparentTransform_003E = parentTransform;
		return obj;
	}
}
