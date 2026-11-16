using System;
using UnityEngine;

public class cnOption
{
	public enum DetailLevel
	{
		BestQuality,
		GoodQuality,
		Balanced,
		GoodPerformance,
		BestPerformance,
		Custom
	}

	public enum ShadowDetail
	{
		PlayerOnly,
		AllCharacters
	}

	public enum TextureQuality
	{
		High,
		Medium,
		Low
	}

	public class cnGraphicOption
	{
		public int iScreenWidth = 1024;

		public int iScreenHeight = 768;

		public bool bWindow = true;

		public DetailLevel eDetailLevel = DetailLevel.Balanced;

		public float fVisibility = 0.5f;

		public int iParticleEffect = 2;

		public int[] particleCountLimits = new int[4] { 2000, 4000, 6000, 8000 };

		public bool bToonShading = true;

		public bool bGlow = true;

		public bool bFade = true;

		public bool bSoftVegetation = true;

		public bool bAnisotropicFiltering = true;

		public ShadowDetail eShadowDetail = ShadowDetail.AllCharacters;

		public TextureQuality eTextureQuality;

		public float cameraCull = 300f;

		public float terrainCull = 300f;

		public float defaultObjectCull = 175f;

		public float largeObjectCull = 300f;

		public float smallObjectCull = 130f;

		public float tinyObjectCull = 75f;

		public float playerCull = 125f;

		public float npcCull = 120f;

		public float nanoCull = 75f;

		public float detailObjectCull = 80f;

		public float basemapDistance = 150f;

		public float heightmapPixelError = 20f;

		private float[] cameraCulls = new float[5] { 100f, 200f, 300f, 450f, 600f };

		private float[] terrainCulls = new float[5] { 100f, 200f, 300f, 450f, 600f };

		private float[] defaultObjectCulls = new float[5] { 50f, 100f, 175f, 265f, 350f };

		private float[] largeObjectCulls = new float[5] { 100f, 200f, 300f, 450f, 600f };

		private float[] smallObjectCulls = new float[5] { 35f, 75f, 130f, 195f, 260f };

		private float[] tinyObjectCulls = new float[5] { 20f, 40f, 75f, 110f, 150f };

		private float[] playerCulls = new float[5] { 30f, 65f, 125f, 185f, 250f };

		private float[] npcCulls = new float[5] { 30f, 60f, 120f, 180f, 240f };

		private float[] nanoCulls = new float[5] { 20f, 40f, 75f, 110f, 150f };

		private float[] detailObjectCulls = new float[5] { 0f, 40f, 80f, 120f, 160f };

		private float[] baseMapDistances = new float[5] { 40f, 75f, 150f, 225f, 300f };

		private float[] heightMapPixelErrors = new float[5] { 40f, 30f, 20f, 10f, 5f };

		public Resolution desktopResolution;

		private static string[] toonShaders = new string[13]
		{
			"SkinnedToonShading", "SkinnedToonShading_blendOneOne", "SkinnedToonShading_blendSrcalphaInvsrcalpha", "SkinnedToonShading_blendSrcalphaInvsrcalpha_cullOff", "SkinnedToonShading_blendSrcalphaInvsrcalphaTest", "SkinnedToonShading_blendSrcalphaInvsrcalphaTest_cullOff", "SkinnedToonShading_cullOff", "SkinnedToonShading_vertexColorAD", "SkinnedToonShadingWithOutline", "ToonShading",
			"ToonShading_blendOneOne", "ToonShading_blendSrcalphaInvsrcalpha", "ToonShading_blendSrcalphaInvsrcalphaTest"
		};

		private static string[] fadeShaders = new string[16]
		{
			"normal_blendSrcalphaInvsrcalpha_fade_tiny", "normal_blendSrcalphaInvsrcalpha_cullOff_fade_tiny", "normal_blendSrcalphaInvsrcalpha_vertexColorAD_fade_tiny", "normal_blendSrcalphaInvsrcalpha_cullOff_vertexColorAD_fade_tiny", "normal_blendSrcalphaInvsrcalpha_fade_small", "normal_blendSrcalphaInvsrcalpha_cullOff_fade_small", "normal_blendSrcalphaInvsrcalpha_vertexColorAD_fade_small", "normal_blendSrcalphaInvsrcalpha_cullOff_vertexColorAD_fade_small", "normal_blendSrcalphaInvsrcalpha_fade_normal", "normal_blendSrcalphaInvsrcalpha_cullOff_fade_normal",
			"normal_blendSrcalphaInvsrcalpha_vertexColorAD_fade_normal", "normal_blendSrcalphaInvsrcalpha_cullOff_vertexColorAD_fade_normal", "normal_blendSrcalphaInvsrcalpha_fade_huge", "normal_blendSrcalphaInvsrcalpha_cullOff_fade_huge", "normal_blendSrcalphaInvsrcalpha_vertexColorAD_fade_huge", "normal_blendSrcalphaInvsrcalpha_cullOff_vertexColorAD_fade_huge"
		};

		private static string[] treeAndFadeShaders = new string[12]
		{
			"normal_blendSrcalphaInvsrcalphaTest_fade_tiny", "normal_blendSrcalphaInvsrcalphaTest_cullOff_fade_tiny", "normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD_fade_tiny", "normal_blendSrcalphaInvsrcalphaTest_fade_small", "normal_blendSrcalphaInvsrcalphaTest_cullOff_fade_small", "normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD_fade_small", "normal_blendSrcalphaInvsrcalphaTest_fade_normal", "normal_blendSrcalphaInvsrcalphaTest_cullOff_fade_normal", "normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD_fade_normal", "normal_blendSrcalphaInvsrcalphaTest_fade_huge",
			"normal_blendSrcalphaInvsrcalphaTest_cullOff_fade_huge", "normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD_fade_huge"
		};

		private static string[] treeShaders = new string[7] { "normal_blendSrcalphaInvsrcalphaTest", "normal_blendSrcalphaInvsrcalphaTest_cullOff", "normal_blendSrcalphaInvsrcalphaTest_cullOff_fade", "normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD", "normal_blendSrcalphaInvsrcalphaTest_cullOff_vertexColorAD_fade", "normal_blendSrcalphaInvsrcalphaTest_fade", "normal_blendSrcalphaInvsrcalphaTest_vertexColorAD" };

		public bool GetOwnPlayerShadow()
		{
			return eShadowDetail >= ShadowDetail.PlayerOnly;
		}

		public bool GetPlayerShadows()
		{
			return eShadowDetail == ShadowDetail.AllCharacters;
		}

		public bool GetNpcShadows()
		{
			return eShadowDetail == ShadowDetail.AllCharacters;
		}

		public bool GetToonShading()
		{
			return bToonShading;
		}

		public bool GetGlow()
		{
			return bGlow;
		}

		public bool GetFade()
		{
			return bFade;
		}

		public bool GetSoftVegetation()
		{
			return bSoftVegetation;
		}

		public float GetDetailObjectCull()
		{
			return detailObjectCull;
		}

		public float GetBasemapDistance()
		{
			return basemapDistance;
		}

		public float GetHeightMapPixelError()
		{
			return heightmapPixelError;
		}

		public float GetCameraCull()
		{
			return cameraCull;
		}

		public float GetTerrainCull()
		{
			return terrainCull;
		}

		public float GetDefaultObjectCull()
		{
			return defaultObjectCull;
		}

		public float GetLargeObjectCull()
		{
			return largeObjectCull;
		}

		public float GetSmallObjectCull()
		{
			return smallObjectCull;
		}

		public float GetTinyObjectCull()
		{
			return tinyObjectCull;
		}

		public float GetPlayerCull()
		{
			return playerCull;
		}

		public float GetNpcCull()
		{
			return npcCull;
		}

		public float GetNanoCull()
		{
			return nanoCull;
		}

		public int GetCurrentParticleLimit()
		{
			return particleCountLimits[iParticleEffect];
		}

		public void RegisterDesktopResolution()
		{
			desktopResolution = Screen.currentResolution;
			Logger.Log("Registered Desktop resolution " + desktopResolution.width + "x" + desktopResolution.height);
		}

		public void Default()
		{
			cnGraphicOption cnGraphicOption2 = new cnGraphicOption();
			cnGraphicOption2.SetDetailLevel(cnGraphicOption2.GetCurrentLevel());
			CopyFrom(cnGraphicOption2);
			Apply();
		}

		public void Apply()
		{
			if (fVisibility > 1f)
			{
				fVisibility = 1f;
			}
			else if (fVisibility < 0f)
			{
				fVisibility = 0f;
			}
			Console.WriteLine("Setting resolution " + iScreenWidth + " " + iScreenHeight + " to " + ((!bWindow) ? "Fullscreen" : "Windowed"));
			if (bWindow)
			{
				Screen.SetResolution(iScreenWidth, iScreenHeight, fullscreen: false);
			}
			else if (Screen.currentResolution.width != iScreenWidth || Screen.currentResolution.height != iScreenHeight || !Screen.fullScreen)
			{
				Screen.SetResolution(iScreenWidth, iScreenHeight, fullscreen: true);
			}
			Console.WriteLine("After Setting resolution " + iScreenWidth + " " + iScreenHeight + " to " + ((!bWindow) ? "Fullscreen" : "Windowed") + " " + Screen.fullScreen);
			cnGraphicOption cnGraphicOption2 = new cnGraphicOption();
			cameraCull = cnGraphicOption2.cameraCulls[Mathf.RoundToInt(fVisibility * (float)(cameraCulls.Length - 1))];
			terrainCull = cnGraphicOption2.terrainCulls[Mathf.RoundToInt(fVisibility * (float)(terrainCulls.Length - 1))];
			defaultObjectCull = cnGraphicOption2.defaultObjectCulls[Mathf.RoundToInt(fVisibility * (float)(defaultObjectCulls.Length - 1))];
			largeObjectCull = cnGraphicOption2.largeObjectCulls[Mathf.RoundToInt(fVisibility * (float)(largeObjectCulls.Length - 1))];
			smallObjectCull = cnGraphicOption2.smallObjectCulls[Mathf.RoundToInt(fVisibility * (float)(smallObjectCulls.Length - 1))];
			tinyObjectCull = cnGraphicOption2.tinyObjectCulls[Mathf.RoundToInt(fVisibility * (float)(tinyObjectCulls.Length - 1))];
			playerCull = cnGraphicOption2.playerCulls[Mathf.RoundToInt(fVisibility * (float)(playerCulls.Length - 1))];
			npcCull = cnGraphicOption2.npcCulls[Mathf.RoundToInt(fVisibility * (float)(npcCulls.Length - 1))];
			nanoCull = cnGraphicOption2.nanoCulls[Mathf.RoundToInt(fVisibility * (float)(nanoCulls.Length - 1))];
			detailObjectCull = cnGraphicOption2.detailObjectCulls[Mathf.RoundToInt(fVisibility * (float)(detailObjectCulls.Length - 1))];
			basemapDistance = cnGraphicOption2.baseMapDistances[Mathf.RoundToInt(fVisibility * (float)(baseMapDistances.Length - 1))];
			heightmapPixelError = cnGraphicOption2.heightMapPixelErrors[Mathf.RoundToInt(fVisibility * (float)(heightMapPixelErrors.Length - 1))];
			string[] array = toonShaders;
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				string name = array[i];
				Shader shader = Shader.Find(name);
				if ((bool)shader)
				{
					shader.maximumLOD = (bToonShading ? 300 : 0);
				}
			}
			string[] array2 = fadeShaders;
			int num2 = array2.Length;
			for (int j = 0; j < num2; j++)
			{
				string name2 = array2[j];
				Shader shader2 = Shader.Find(name2);
				if ((bool)shader2)
				{
					shader2.maximumLOD = (bFade ? 300 : 0);
				}
			}
			Matrix4x4 identity = Matrix4x4.identity;
			identity[0] = 0f;
			identity[4] = 0f;
			identity[8] = 0f;
			identity[12] = 0f;
			identity[1] = 0f;
			identity[5] = 0f;
			identity[9] = 0f;
			identity[13] = 0f;
			identity[8] = -1f / tinyObjectCull;
			Shader.SetGlobalMatrix("_FogMatrixTiny", identity);
			identity[8] = -1f / smallObjectCull;
			Shader.SetGlobalMatrix("_FogMatrixSmall", identity);
			identity[8] = -1f / defaultObjectCull;
			Shader.SetGlobalMatrix("_FogMatrixNormal", identity);
			identity[8] = -1f / largeObjectCull;
			Shader.SetGlobalMatrix("_FogMatrixHuge", identity);
			string[] array3 = treeAndFadeShaders;
			int num3 = array3.Length;
			for (int k = 0; k < num3; k++)
			{
				string name3 = array3[k];
				Shader shader3 = Shader.Find(name3);
				if ((bool)shader3)
				{
					if (bSoftVegetation)
					{
						shader3.maximumLOD = ((!bFade) ? 100 : 300);
					}
					else
					{
						shader3.maximumLOD = (bFade ? 200 : 0);
					}
				}
			}
			string[] array4 = treeShaders;
			int num4 = array4.Length;
			for (int l = 0; l < num4; l++)
			{
				string name4 = array4[l];
				Shader shader4 = Shader.Find(name4);
				if ((bool)shader4)
				{
					shader4.maximumLOD = (bSoftVegetation ? 300 : 0);
				}
			}
			QualitySettings.softVegetation = bSoftVegetation;
			QualitySettings.anisotropicFiltering = (bAnisotropicFiltering ? AnisotropicFiltering.Enable : AnisotropicFiltering.Disable);
			if (eTextureQuality == TextureQuality.High)
			{
				QualitySettings.globalTextureMipmapLimit = 0;
			}
			else if (eTextureQuality == TextureQuality.Medium)
			{
				QualitySettings.globalTextureMipmapLimit = 1;
			}
			else
			{
				QualitySettings.globalTextureMipmapLimit = 2;
			}
			OptionObserver.NotifySettingChange();
		}

		public void FindBestResolution()
		{
			if (!bWindow)
			{
				return;
			}
			float num = 1.3333334f;
			float num2 = (float)desktopResolution.width / (float)desktopResolution.height;
			if (num2 > num)
			{
				Resolution[] resolutions = Screen.resolutions;
				int num3 = resolutions.Length;
				for (int i = 0; i < num3; i++)
				{
					Resolution r = resolutions[i];
					if ((float)(r.width / r.height) > num && r.width > 1000 && r.width < 1300)
					{
						SetResolution(r, bWindow);
						return;
					}
				}
				SetResolution(desktopResolution, bWindow);
			}
			else
			{
				SetResolution(1024, 768, bWindow);
			}
		}

		public void ToggleFullScreen()
		{
			FindBestResolution();
			bWindow = !bWindow;
			Console.WriteLine("Setting resolution " + iScreenWidth + " " + iScreenHeight + " to " + ((!bWindow) ? "Fullscreen" : "Windowed"));
			if (bWindow)
			{
				Screen.SetResolution(iScreenWidth, iScreenHeight, fullscreen: false);
			}
			else if (Screen.currentResolution.width != iScreenWidth || Screen.currentResolution.height != iScreenHeight || !Screen.fullScreen)
			{
				Screen.SetResolution(iScreenWidth, iScreenHeight, fullscreen: true);
			}
			Console.WriteLine("After Setting resolution " + iScreenWidth + " " + iScreenHeight + " to " + ((!bWindow) ? "Fullscreen" : "Windowed") + " " + Screen.fullScreen);
			Save();
		}

		public void SetResolution(Resolution r, bool windowed)
		{
			bWindow = windowed;
			iScreenWidth = r.width;
			iScreenHeight = r.height;
			Logger.Log("Set Resolution : " + iScreenWidth + "x" + iScreenHeight + " " + bWindow);
		}

		public void SetResolution(int x, int y, bool windowed)
		{
			bWindow = windowed;
			iScreenWidth = x;
			iScreenHeight = y;
			Logger.Log("Set Resolution : " + iScreenWidth + "x" + iScreenHeight + " " + bWindow);
		}

		public DetailLevel GetCurrentLevel()
		{
			if (SystemInfo.graphicsMemorySize >= 512 && SystemInfo.systemMemorySize >= 2000 && SystemInfo.processorCount >= 2)
			{
				return DetailLevel.BestQuality;
			}
			if (SystemInfo.graphicsMemorySize >= 512 && SystemInfo.processorCount >= 2)
			{
				return DetailLevel.GoodQuality;
			}
			if (SystemInfo.graphicsMemorySize >= 512 && SystemInfo.systemMemorySize >= 2000)
			{
				return DetailLevel.Balanced;
			}
			if (SystemInfo.processorCount >= 2)
			{
				return DetailLevel.Balanced;
			}
			if (SystemInfo.graphicsMemorySize >= 256)
			{
				return DetailLevel.GoodPerformance;
			}
			return DetailLevel.BestPerformance;
		}

		public void SetDetailLevel(DetailLevel eValue)
		{
			eDetailLevel = eValue;
			if (eDetailLevel == DetailLevel.BestQuality)
			{
				fVisibility = 1f;
				iParticleEffect = 3;
				bToonShading = true;
				bGlow = true;
				bAnisotropicFiltering = true;
				bFade = true;
				bSoftVegetation = true;
				eShadowDetail = ShadowDetail.AllCharacters;
				eTextureQuality = TextureQuality.High;
			}
			if (eDetailLevel == DetailLevel.GoodQuality)
			{
				fVisibility = 0.75f;
				iParticleEffect = 3;
				bToonShading = true;
				bGlow = true;
				bAnisotropicFiltering = true;
				bFade = true;
				bSoftVegetation = true;
				eShadowDetail = ShadowDetail.AllCharacters;
				eTextureQuality = TextureQuality.High;
			}
			if (eDetailLevel == DetailLevel.Balanced)
			{
				fVisibility = 0.5f;
				iParticleEffect = 2;
				bToonShading = true;
				bGlow = true;
				bAnisotropicFiltering = true;
				bFade = true;
				bSoftVegetation = false;
				eShadowDetail = ShadowDetail.AllCharacters;
				eTextureQuality = TextureQuality.High;
			}
			if (eDetailLevel == DetailLevel.GoodPerformance)
			{
				fVisibility = 0.25f;
				iParticleEffect = 1;
				bToonShading = true;
				bGlow = true;
				bAnisotropicFiltering = false;
				bFade = false;
				bSoftVegetation = false;
				eShadowDetail = ShadowDetail.PlayerOnly;
				eTextureQuality = TextureQuality.Medium;
			}
			if (eDetailLevel == DetailLevel.BestPerformance)
			{
				fVisibility = 0f;
				iParticleEffect = 0;
				bToonShading = false;
				bGlow = false;
				bAnisotropicFiltering = false;
				bFade = false;
				bSoftVegetation = false;
				eShadowDetail = ShadowDetail.PlayerOnly;
				eTextureQuality = TextureQuality.Low;
			}
		}

		public void SetVisibility(float fValue)
		{
			if (fValue != fVisibility)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			fVisibility = fValue;
		}

		public void SetParticleEffectDensity(int iValue)
		{
			if (iValue != iParticleEffect)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			iParticleEffect = iValue;
		}

		public void SetToonShading(bool bValue)
		{
			if (bValue != bToonShading)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			bToonShading = bValue;
		}

		public void SetGlow(bool bValue)
		{
			if (bValue != bGlow)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			bGlow = bValue;
		}

		public void SetAnisotropicFiltering(bool bValue)
		{
			if (bValue != bAnisotropicFiltering)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			bAnisotropicFiltering = bValue;
		}

		public void SetFade(bool bValue)
		{
			if (bValue != bFade)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			bFade = bValue;
		}

		public void SetSoftVegetation(bool bValue)
		{
			if (bValue != bSoftVegetation)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			bSoftVegetation = bValue;
		}

		public void SetShadowLevel(ShadowDetail eValue)
		{
			if (eValue != eShadowDetail)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			eShadowDetail = eValue;
		}

		public void SetTextureQuality(TextureQuality eValue)
		{
			if (eValue != eTextureQuality)
			{
				eDetailLevel = DetailLevel.Custom;
			}
			eTextureQuality = eValue;
		}

		public void CopyFrom(cnGraphicOption option)
		{
			iScreenHeight = option.iScreenHeight;
			iScreenWidth = option.iScreenWidth;
			bWindow = option.bWindow;
			eDetailLevel = option.eDetailLevel;
			fVisibility = option.fVisibility;
			iParticleEffect = option.iParticleEffect;
			bToonShading = option.bToonShading;
			bGlow = option.bGlow;
			bAnisotropicFiltering = option.bAnisotropicFiltering;
			bFade = option.bFade;
			bSoftVegetation = option.bSoftVegetation;
			eShadowDetail = option.eShadowDetail;
			eTextureQuality = option.eTextureQuality;
		}

		public void Save()
		{
			SetValue("Screen Width", iScreenWidth);
			SetValue("Screen Height", iScreenHeight);
			SetValue("Window", bWindow);
			SetValue("Detail Level", eDetailLevel);
			SetValue("Visibility", fVisibility);
			SetValue("Particle Effect", iParticleEffect);
			SetValue("Toon shading", bToonShading);
			SetValue("Glow", bGlow);
			SetValue("AnisotropicFiltering", bAnisotropicFiltering);
			SetValue("Fade", bFade);
			SetValue("Soft Vegetation", bSoftVegetation);
			SetValue("Shadow Detail", eShadowDetail);
			SetValue("Texture Quality", eTextureQuality);
		}

		public void Load()
		{
			SetDetailLevel(GetCurrentLevel());
			iScreenWidth = GetValue("Screen Width", iScreenWidth);
			iScreenHeight = GetValue("Screen Height", iScreenHeight);
			bWindow = GetValue("Window", bWindow);
			eDetailLevel = GetValue("Detail Level", eDetailLevel);
			fVisibility = GetValue("Visibility", fVisibility);
			if (fVisibility > 1f)
			{
				fVisibility = 1f;
			}
			iParticleEffect = GetValue("Particle Effect", iParticleEffect);
			bToonShading = GetValue("Toon shading", bToonShading);
			bGlow = GetValue("Glow", bGlow);
			bAnisotropicFiltering = GetValue("AnisotropicFiltering", bAnisotropicFiltering);
			bFade = GetValue("Fade", bFade);
			bSoftVegetation = GetValue("Soft Vegetation", bSoftVegetation);
			eShadowDetail = GetValue("Shadow Detail", eShadowDetail);
			eTextureQuality = GetValue("Texture Quality", eTextureQuality);
		}
	}

	public class cnSoundOption
	{
		public bool bMasterVolume = true;

		public float fMasterVolume = 0.5f;

		public bool bSFXVolume = true;

		public float fSFXVolume = 0.5f;

		public bool bVOVolume = true;

		public float fVOVolume = 0.5f;

		public bool bAmbientVolume = true;

		public float fAmbientVolume = 0.5f;

		public bool bMusicVolume = true;

		public float fMusicVolume = 0.5f;

		public float GetMasterVolume()
		{
			return (!bMasterVolume) ? 0f : fMasterVolume;
		}

		public float GetSFXVolume()
		{
			return (!bSFXVolume) ? 0f : fSFXVolume;
		}

		public float GetVOVolume()
		{
			return (!bVOVolume) ? 0f : fVOVolume;
		}

		public float GetAmbientVolume()
		{
			return (!bAmbientVolume) ? 0f : fAmbientVolume;
		}

		public float GetMusicVolume()
		{
			return (!bMusicVolume) ? 0f : fMusicVolume;
		}

		public void Default()
		{
			cnSoundOption option = new cnSoundOption();
			CopyForm(option);
			Apply();
		}

		public void Apply()
		{
			Logger.Log("Sound Setting Apply");
			AudioListener.volume = GetMasterVolume();
			GameObject[] array = GameObject.FindGameObjectsWithTag("SFXSound");
			GameObject[] array2 = array;
			int num = array2.Length;
			for (int i = 0; i < num; i++)
			{
				GameObject gameObject = array2[i];
				if ((bool)gameObject.GetComponent<AudioSource>())
				{
					gameObject.GetComponent<AudioSource>().volume = GetSFXVolume();
				}
			}
			GameObject[] array3 = GameObject.FindGameObjectsWithTag("VoiceSound");
			GameObject[] array4 = array3;
			int num2 = array4.Length;
			for (int j = 0; j < num2; j++)
			{
				GameObject gameObject2 = array4[j];
				if ((bool)gameObject2.GetComponent<AudioSource>())
				{
					gameObject2.GetComponent<AudioSource>().volume = GetVOVolume();
				}
			}
			GameObject[] array5 = GameObject.FindGameObjectsWithTag("EnviroSound");
			GameObject[] array6 = array5;
			int num3 = array6.Length;
			for (int k = 0; k < num3; k++)
			{
				GameObject gameObject3 = array6[k];
				if ((bool)gameObject3.GetComponent<AudioSource>())
				{
					gameObject3.GetComponent<AudioSource>().volume = GetAmbientVolume();
				}
			}
			MusicController musicController = UnityEngine.Object.FindObjectOfType(typeof(MusicController)) as MusicController;
			if ((bool)musicController)
			{
				musicController.SetMusicVolume(GetMusicVolume());
			}
			if ((bool)musicController)
			{
				musicController.SetAmbientVolume(GetAmbientVolume());
			}
		}

		public void CopyForm(cnSoundOption option)
		{
			bMasterVolume = option.bMasterVolume;
			fMasterVolume = option.fMasterVolume;
			bSFXVolume = option.bSFXVolume;
			fSFXVolume = option.fSFXVolume;
			bVOVolume = option.bVOVolume;
			fVOVolume = option.fVOVolume;
			bAmbientVolume = option.bAmbientVolume;
			fAmbientVolume = option.fAmbientVolume;
			bMusicVolume = option.bMusicVolume;
			fMusicVolume = option.fMusicVolume;
		}

		public void Save()
		{
			SetValue("Master Volume Flag", bMasterVolume);
			SetValue("Master Volume", fMasterVolume);
			SetValue("SFX Volume Flag", bSFXVolume);
			SetValue("SFX Volume", fSFXVolume);
			SetValue("Voice Volume Flag", bVOVolume);
			SetValue("Voice Volume", fVOVolume);
			SetValue("Ambient Volume Flag", bAmbientVolume);
			SetValue("Ambient Volume", fAmbientVolume);
			SetValue("Music Volume Flag", bMusicVolume);
			SetValue("Music Volume", fMusicVolume);
		}

		public void Load()
		{
			bMasterVolume = GetValue("Master Volume Flag", bMasterVolume);
			fMasterVolume = GetValue("Master Volume", fMasterVolume);
			bSFXVolume = GetValue("SFX Volume Flag", bSFXVolume);
			fSFXVolume = GetValue("SFX Volume", fSFXVolume);
			bVOVolume = GetValue("Voice Volume Flag", bVOVolume);
			fVOVolume = GetValue("Voice Volume", fVOVolume);
			bAmbientVolume = GetValue("Ambient Volume Flag", bAmbientVolume);
			fAmbientVolume = GetValue("Ambient Volume", fAmbientVolume);
			bMusicVolume = GetValue("Music Volume Flag", bMusicVolume);
			fMusicVolume = GetValue("Music Volume", fMusicVolume);
		}
	}

	public class cnDisplayOption
	{
		public bool bMyName;

		public bool bOtherName;

		public bool bGroupName;

		public bool bNpcName;

		public bool bMonsterName;

		public bool bFloatNumber;

		public bool bBaloonChat = true;

		public bool bCurrentObjective = true;

		public bool bGuideEmail = true;

		public bool bWayPoint = true;

		public bool bGameHint = true;

		public bool bEventMessage1 = true;

		public bool bEventMessage2;

		public void Default()
		{
			cnDisplayOption cnDisplayOption2 = new cnDisplayOption();
			if (localized.DisplayOpt == eDisplayNameOption.eView)
			{
				cnDisplayOption2.bMyName = true;
				cnDisplayOption2.bNpcName = true;
				cnDisplayOption2.bFloatNumber = true;
			}
			CopyFrom(cnDisplayOption2);
			Apply();
		}

		public void Apply()
		{
		}

		public void CopyFrom(cnDisplayOption option)
		{
			bMyName = option.bMyName;
			bOtherName = option.bOtherName;
			bGroupName = option.bGroupName;
			bNpcName = option.bNpcName;
			bMonsterName = option.bMonsterName;
			bFloatNumber = option.bFloatNumber;
			bBaloonChat = option.bBaloonChat;
			bCurrentObjective = option.bCurrentObjective;
			bGuideEmail = option.bGuideEmail;
			bWayPoint = option.bWayPoint;
			bGameHint = option.bGameHint;
			bEventMessage1 = option.bEventMessage1;
			bEventMessage2 = option.bEventMessage2;
		}

		public void Save()
		{
			SetValue("Floating My Name", bMyName);
			SetValue("Floating User Name", bOtherName);
			SetValue("Floating Group Name", bGroupName);
			SetValue("Floating Npc Name", bNpcName);
			SetValue("Floating Monster Name", bMonsterName);
			SetValue("Floating Number", bFloatNumber);
			SetValue("Baloon Chat", bBaloonChat);
			SetValue("Current Objective", bCurrentObjective);
			SetValue("Guide Email", bGuideEmail);
			SetValue("Game WayPoint", bWayPoint);
			SetValue("Game Hint", bGameHint);
			SetValue("Event msg1", bEventMessage1);
			SetValue("Event msg2", bEventMessage2);
		}

		public void Load()
		{
			if (localized.DisplayOpt == eDisplayNameOption.eView)
			{
				bMyName = true;
				bNpcName = true;
				bFloatNumber = true;
			}
			bMyName = GetValue("Floating My Name", bMyName);
			bOtherName = GetValue("Floating User Name", bOtherName);
			bGroupName = GetValue("Floating Group Name", bGroupName);
			bNpcName = GetValue("Floating Npc Name", bNpcName);
			bMonsterName = GetValue("Floating Monster Name", bMonsterName);
			bFloatNumber = GetValue("Floating Number", bFloatNumber);
			bBaloonChat = GetValue("Baloon Chat", bBaloonChat);
			bCurrentObjective = GetValue("Current Objective", bCurrentObjective);
			bGuideEmail = GetValue("Guide Email", bGuideEmail);
			bWayPoint = GetValue("Game WayPoint", bWayPoint);
			bGameHint = GetValue("Game Hint", bGameHint);
			bEventMessage1 = GetValue("Event msg1", bEventMessage1);
			bEventMessage2 = GetValue("Event msg2", bEventMessage2);
		}
	}

	public class cnTextColorOption
	{
		public int iGeneral = 1;

		public int iBuddy = 2;

		public int iGroup = 3;

		public void Default()
		{
			cnTextColorOption option = new cnTextColorOption();
			CopyFrom(option);
			Apply();
		}

		public void Apply()
		{
		}

		public void CopyFrom(cnTextColorOption option)
		{
			iGeneral = option.iGeneral;
			iBuddy = option.iBuddy;
			iGroup = option.iGroup;
		}

		public void Save()
		{
			SetValue("General Text Color", iGeneral);
			SetValue("Buddy Text Color", iBuddy);
			SetValue("Group Text Color", iGroup);
		}

		public void Load()
		{
			iGeneral = GetValue("General Text Color", iGeneral);
			iBuddy = GetValue("Buddy Text Color", iBuddy);
			iGroup = GetValue("Group Text Color", iGroup);
		}
	}

	public class cnSocialOption
	{
		public bool bGroup = true;

		public bool bBuddy = true;

		public bool bTrade = true;

		public void Default()
		{
			cnSocialOption option = new cnSocialOption();
			CopyFrom(option);
			Apply();
		}

		public void Apply()
		{
		}

		public void CopyFrom(cnSocialOption option)
		{
			bGroup = option.bGroup;
			bBuddy = option.bBuddy;
			bTrade = option.bTrade;
		}

		public void Save()
		{
			SetValue("Allow Group", bGroup);
			SetValue("Allow Buddy", bBuddy);
			SetValue("Allow Trade", bTrade);
		}

		public void Load()
		{
			bGroup = GetValue("Allow Group", bGroup);
			bBuddy = GetValue("Allow Buddy", bBuddy);
			bTrade = GetValue("Allow Trade", bTrade);
		}
	}

	public static Color[] arrayColor;

	public static cnGraphicOption graphicOption;

	public static cnSoundOption soundOption;

	public static cnDisplayOption displayOption;

	public static cnTextColorOption textOption;

	public static cnSocialOption socialOption;

	public static cnGraphicOption Backup_graphicOption;

	public static cnSoundOption Backup_soundOption;

	public static cnDisplayOption Backup_displayOption;

	public static cnTextColorOption Backup_textOption;

	public static cnSocialOption Backup_socialOption;

	static cnOption()
	{
		Color[] array = new Color[24];
		ref Color reference = ref array[0];
		Color color = new Color(1f, 0f, 0f);
		reference = color;
		ref Color reference2 = ref array[1];
		Color color2 = new Color(1f, 0.6f, 0f);
		reference2 = color2;
		ref Color reference3 = ref array[2];
		Color color3 = new Color(0.5f, 0.66f, 0f);
		reference3 = color3;
		ref Color reference4 = ref array[3];
		Color color4 = new Color(0f, 0.39f, 0f);
		reference4 = color4;
		ref Color reference5 = ref array[4];
		Color color5 = new Color(0f, 0.47f, 0.47f);
		reference5 = color5;
		ref Color reference6 = ref array[5];
		Color color6 = new Color(0.5f, 0f, 0.5f);
		reference6 = color6;
		ref Color reference7 = ref array[6];
		Color color7 = new Color(1f, 1f, 0f);
		reference7 = color7;
		ref Color reference8 = ref array[7];
		Color color8 = new Color(0f, 0f, 0f);
		reference8 = color8;
		ref Color reference9 = ref array[8];
		Color color9 = new Color(1f, 0f, 1f);
		reference9 = color9;
		ref Color reference10 = ref array[9];
		Color color10 = new Color(1f, 0.78f, 0f);
		reference10 = color10;
		ref Color reference11 = ref array[10];
		Color color11 = new Color(1f, 1f, 0f);
		reference11 = color11;
		ref Color reference12 = ref array[11];
		Color color12 = new Color(0f, 1f, 0f);
		reference12 = color12;
		ref Color reference13 = ref array[12];
		Color color13 = new Color(0f, 1f, 1f);
		reference13 = color13;
		ref Color reference14 = ref array[13];
		Color color14 = new Color(0f, 0.7f, 1f);
		reference14 = color14;
		ref Color reference15 = ref array[14];
		Color color15 = new Color(0.56f, 0.12f, 0.35f);
		reference15 = color15;
		ref Color reference16 = ref array[15];
		Color color16 = new Color(0.39f, 0.39f, 0.39f);
		reference16 = color16;
		ref Color reference17 = ref array[16];
		Color color17 = new Color(1f, 0.6f, 0.8f);
		reference17 = color17;
		ref Color reference18 = ref array[17];
		Color color18 = new Color(1f, 0.8f, 0.6f);
		reference18 = color18;
		ref Color reference19 = ref array[18];
		Color color19 = new Color(1f, 1f, 0.6f);
		reference19 = color19;
		ref Color reference20 = ref array[19];
		Color color20 = new Color(0.8f, 1f, 0.8f);
		reference20 = color20;
		ref Color reference21 = ref array[20];
		Color color21 = new Color(0.8f, 1f, 1f);
		reference21 = color21;
		ref Color reference22 = ref array[21];
		Color color22 = new Color(0.6f, 0.8f, 1f);
		reference22 = color22;
		ref Color reference23 = ref array[22];
		Color color23 = new Color(0.8f, 0.6f, 1f);
		reference23 = color23;
		ref Color reference24 = ref array[23];
		Color color24 = new Color(1f, 1f, 1f);
		reference24 = color24;
		arrayColor = array;
		graphicOption = new cnGraphicOption();
		soundOption = new cnSoundOption();
		displayOption = new cnDisplayOption();
		textOption = new cnTextColorOption();
		socialOption = new cnSocialOption();
		Backup_graphicOption = new cnGraphicOption();
		Backup_soundOption = new cnSoundOption();
		Backup_displayOption = new cnDisplayOption();
		Backup_textOption = new cnTextColorOption();
		Backup_socialOption = new cnSocialOption();
	}

	public static void SetValue(string key, int iFlag)
	{
		PlayerPrefs.SetInt(key, iFlag);
	}

	public static void SetValue(string key, float fFlag)
	{
		PlayerPrefs.SetFloat(key, fFlag);
	}

	public static void SetValue(string key, DetailLevel eValue)
	{
		PlayerPrefs.SetInt(key, (int)eValue);
	}

	public static void SetValue(string key, ShadowDetail eValue)
	{
		PlayerPrefs.SetInt(key, (int)eValue);
	}

	public static void SetValue(string key, TextureQuality eValue)
	{
		PlayerPrefs.SetInt(key, (int)eValue);
	}

	public static void SetValue(string key, bool bFlag)
	{
		if (bFlag)
		{
			PlayerPrefs.SetString(key, "true");
		}
		else
		{
			PlayerPrefs.SetString(key, "false");
		}
	}

	public static void SetValue(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
	}

	public static int GetValue(string key, int iFlag)
	{
		return PlayerPrefs.GetInt(key, iFlag);
	}

	public static float GetValue(string key, float fFlag)
	{
		return PlayerPrefs.GetFloat(key, fFlag);
	}

	public static TextureQuality GetValue(string key, TextureQuality eValue)
	{
		int value = PlayerPrefs.GetInt(key, (int)eValue);
		return (TextureQuality)Enum.ToObject(typeof(TextureQuality), value);
	}

	public static DetailLevel GetValue(string key, DetailLevel eValue)
	{
		int value = PlayerPrefs.GetInt(key, (int)eValue);
		return (DetailLevel)Enum.ToObject(typeof(DetailLevel), value);
	}

	public static ShadowDetail GetValue(string key, ShadowDetail eValue)
	{
		int value = PlayerPrefs.GetInt(key, (int)eValue);
		return (ShadowDetail)Enum.ToObject(typeof(ShadowDetail), value);
	}

	public static bool GetValue(string key, bool bFlag)
	{
		string defaultValue = "false";
		if (bFlag)
		{
			defaultValue = "true";
		}
		string text = PlayerPrefs.GetString(key, defaultValue);
		if (text.Equals("true"))
		{
			return true;
		}
		return false;
	}

	public static string GetValue(string key, string str)
	{
		return PlayerPrefs.GetString(key, str);
	}

	public static void Push()
	{
		Backup_displayOption.CopyFrom(displayOption);
		Backup_graphicOption.CopyFrom(graphicOption);
		Backup_socialOption.CopyFrom(socialOption);
		Backup_soundOption.CopyForm(soundOption);
		Backup_textOption.CopyFrom(textOption);
	}

	public static void Pop()
	{
		displayOption.CopyFrom(Backup_displayOption);
		graphicOption.CopyFrom(Backup_graphicOption);
		socialOption.CopyFrom(Backup_socialOption);
		soundOption.CopyForm(Backup_soundOption);
		textOption.CopyFrom(Backup_textOption);
	}

	public static void Save()
	{
		displayOption.Save();
		graphicOption.Save();
		socialOption.Save();
		soundOption.Save();
		textOption.Save();
	}

	public static void Load()
	{
		displayOption.Load();
		graphicOption.Load();
		socialOption.Load();
		soundOption.Load();
		textOption.Load();
		Apply();
	}

	public static void Apply()
	{
		displayOption.Apply();
		graphicOption.Apply();
		socialOption.Apply();
		soundOption.Apply();
		textOption.Apply();
		Save();
	}

	public static void RegisterDesktopResolution()
	{
		graphicOption.RegisterDesktopResolution();
	}

	public static void ToggleScreen()
	{
		graphicOption.ToggleFullScreen();
	}
}
