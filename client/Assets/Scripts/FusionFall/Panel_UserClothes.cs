using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class Panel_UserClothes : MonoBehaviour
{
	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated69 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated376
		{
			internal AssetLoader.ResultHolder _003C293_003Arh1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated377
		{
			internal AssetLoader.ResultHolder _003C294_003Arh2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated378
		{
			internal AssetLoader.ResultHolder _003C295_003Arh3_003E;
		}

		internal Panel_UserClothes _003C70_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated378 _003C70_003Ascope295_003E;

		internal _003C_003Ec__CompilerGenerated377 _003C70_003Ascope294_003E;

		internal _003C_003Ec__CompilerGenerated376 _003C70_003Ascope293_003E;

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

		public _003C_003Ec__CompilerGenerated69(int _0024PC, Panel_UserClothes parent)
		{
			this._0024PC = _0024PC;
			_003C70_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					if (_003C70_003A_003C_003ETHIS_003E.backFillImage == null)
					{
						_ = 205;
						_003C70_003Ascope293_003E = new _003C_003Ec__CompilerGenerated376();
						_003C70_003Ascope293_003E._003C293_003Arh1_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("TutorialAssets/panelback.png", typeof(Texture), _003C70_003Ascope293_003E._003C293_003Arh1_003E);
						_0024PC = 1;
						break;
					}
					goto IL_008f;
				case 1:
					_003C70_003A_003C_003ETHIS_003E.backFillImage = _003C70_003Ascope293_003E._003C293_003Arh1_003E.result as Texture;
					goto IL_008f;
				case 2:
					_003C70_003A_003C_003ETHIS_003E.backImage = _003C70_003Ascope294_003E._003C294_003Arh2_003E.result as Texture;
					goto IL_0119;
				case 3:
					_003C70_003A_003C_003ETHIS_003E.backImage2 = _003C70_003Ascope295_003E._003C295_003Arh3_003E.result as Texture;
					goto IL_01a3;
				default:
					{
						return false;
					}
					IL_008f:
					if (_003C70_003A_003C_003ETHIS_003E.backImage == null)
					{
						_ = 206;
						_003C70_003Ascope294_003E = new _003C_003Ec__CompilerGenerated377();
						_003C70_003Ascope294_003E._003C294_003Arh2_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("TutorialAssets/colthback.png", typeof(Texture), _003C70_003Ascope294_003E._003C294_003Arh2_003E);
						_0024PC = 2;
						break;
					}
					goto IL_0119;
					IL_01a3:
					_003C70_003A_003C_003ETHIS_003E.bLoadTexture = true;
					_0024PC = -1;
					goto default;
					IL_0119:
					if (_003C70_003A_003C_003ETHIS_003E.backImage2 == null)
					{
						_ = 207;
						_003C70_003Ascope295_003E = new _003C_003Ec__CompilerGenerated378();
						_003C70_003Ascope295_003E._003C295_003Arh3_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad("TutorialAssets/colthback2.png", typeof(Texture), _003C70_003Ascope295_003E._003C295_003Arh3_003E);
						_0024PC = 3;
						break;
					}
					goto IL_01a3;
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

	public bool bSend;

	public GameObject mInventoryManager;

	public Texture barTexture;

	public Texture fmbarTexture;

	public Texture panelBackText;

	private Texture userBackText;

	public Texture userStText;

	public Texture nanowinText;

	public Texture vehiclewinText;

	public Texture[] nanoTypeText = new Texture[3];

	public Texture backFillImage;

	public Texture backImage;

	public Texture backImage2;

	public Texture OneText;

	public Texture ManyText;

	public Texture DefenseText;

	public Texture GuideBoxText;

	public Texture DexIconText;

	public Texture MojojoIconText;

	public Texture BenIconText;

	public Texture EddIconText;

	public Texture ComIconText;

	public Texture[] GuideIconText = new Texture[5];

	public Texture[] ClassIconText = new Texture[4];

	public Texture infoHpBackText;

	public Texture[] ClassIcon = new Texture[3];

	private float character_hpValue;

	private float character_fmValue;

	public Rect panelBack;

	public Rect userBack;

	public Rect UserClothesRect;

	public Rect ownuser;

	public Rect[] nano;

	public Rect[] nano2;

	public Rect[] nanowin;

	public Rect[] nanowin2;

	public Rect[] nanotype;

	public Rect[] nanotype2;

	public Rect vehicle;

	public Rect vehiclewin;

	public Rect nanoName;

	public Rect nanoSlotNum;

	public Rect nanoTypeRect;

	public Rect nanoSkillIcon;

	public Rect nanoBarStart;

	public Rect nanoAtri;

	public Rect Vehicle;

	public Rect Vehiclewin;

	public Rect rectUserInfo;

	public Rect rectUserInfo2;

	public Rect rectName;

	public Rect rectGuide;

	public Rect rectLevel;

	public Rect rectLevel2;

	public Rect rectSt;

	public Rect rectHpBar;

	public Rect rectHpBar2;

	public Rect rectGuideBox;

	public Rect rectGuideName;

	public Rect rectGuideIcon;

	public Rect rectHpBarBack;

	public Rect rectHpBarBack2;

	public Rect rectHpBarName;

	public Rect rectHpString;

	public Rect rectOneIcon;

	public Rect rectManyIcon;

	public Rect rectDefenseIcon;

	public Rect rectOneLabel;

	public Rect rectManyLabel;

	public Rect rectDefenseLabel;

	public Rect rectAccuracy;

	public Rect rectPower;

	public Rect rectDefense;

	public Rect rectDodge;

	public Rect rectAccuracyVal;

	public Rect rectPowerVal;

	public Rect rectDefenseVal;

	public Rect rectDodgeVal;

	public Rect rectLeftTurn;

	public Rect rectRightTurn;

	private InventoryManagerScript mInventoryManagerScript;

	public cnOwnAvatarStatus ownStatus;

	public cnAvatarStatus avStatus;

	private float fWindowScroll;

	public float fScrollFos;

	private GUIStyle infoStyle;

	private GUIStyle rightLable;

	private GUIStyle centerLable;

	private GUIStyle whitesmalllabel;

	private GUIStyle lightbluesmalllabel;

	private GUIStyle bluesmalllabel;

	private GUIStyle redsmalllabel;

	private GUIStyle yellowsmalllabel;

	private GUIStyle leftTurn;

	private GUIStyle rightTurn;

	private string[] strNanoName;

	private string[] strNanoType;

	private string strVehicleName;

	private float[] fNanoStminaRatio;

	private int[] iNanoType;

	private Texture[] texSkillIcon;

	private bool bLoadTexture;

	private string[] GuideName;

	private string[] ClassName;

	private Rect rectGuideBox2;

	private Rect rectGuide2;

	private Rect rectGuideName2;

	private Rect rectGuideIcon2;

	private Rect rectClassBox;

	private Rect rectClassLabel;

	private Rect rectClassName;

	private Rect rectClassIcon;

	public Camera cmNanoMachine;

	public Camera cmNanoTuningAnimation;

	public bool bNanoTuningAnimation;

	public Rect vrect;

	public Rect vSlot;

	public Rect vButRect;

	public Panel_UserClothes()
	{
		ref Rect reference = ref ownuser;
		reference = new Rect(10f, 0f, 700f, 500f);
		ownuser = ownuser;
		nano = new Rect[3];
		nano2 = new Rect[3];
		nanowin = new Rect[3];
		nanowin2 = new Rect[3];
		nanotype = new Rect[3];
		nanotype2 = new Rect[3];
		ref Rect reference2 = ref vehicle;
		reference2 = new Rect(40f, 149f, 128f, 128f);
		vehicle = vehicle;
		ref Rect reference3 = ref vehiclewin;
		reference3 = new Rect(20f, 260f, 126f, 69f);
		vehiclewin = vehiclewin;
		ref Rect reference4 = ref nanoName;
		reference4 = new Rect(5f, 30f, 100f, 14f);
		nanoName = nanoName;
		ref Rect reference5 = ref nanoSlotNum;
		reference5 = new Rect(5f, 22f, 48f, 9f);
		nanoSlotNum = nanoSlotNum;
		ref Rect reference6 = ref nanoTypeRect;
		reference6 = new Rect(5f, 43f, 92f, 14f);
		nanoTypeRect = nanoTypeRect;
		ref Rect reference7 = ref nanoSkillIcon;
		reference7 = new Rect(100f, 29f, 21f, 21f);
		nanoSkillIcon = nanoSkillIcon;
		Vehicle = default;
		Vehicle = Vehicle;
		Vehiclewin = default;
		Vehiclewin = Vehiclewin;
		ref Rect reference8 = ref rectName;
		reference8 = new Rect(10f, 500f, 100f, 20f);
		rectName = rectName;
		ref Rect reference9 = ref rectAccuracy;
		reference9 = new Rect(200f, 500f, 100f, 20f);
		rectAccuracy = rectAccuracy;
		ref Rect reference10 = ref rectPower;
		reference10 = new Rect(200f, 525f, 100f, 20f);
		rectPower = rectPower;
		ref Rect reference11 = ref rectDefense;
		reference11 = new Rect(200f, 550f, 100f, 20f);
		rectDefense = rectDefense;
		ref Rect reference12 = ref rectDodge;
		reference12 = new Rect(200f, 575f, 100f, 20f);
		rectDodge = rectDodge;
		ref Rect reference13 = ref rectAccuracyVal;
		reference13 = new Rect(200f, 500f, 100f, 20f);
		rectAccuracyVal = rectAccuracyVal;
		ref Rect reference14 = ref rectPowerVal;
		reference14 = new Rect(200f, 525f, 100f, 20f);
		rectPowerVal = rectPowerVal;
		ref Rect reference15 = ref rectDefenseVal;
		reference15 = new Rect(200f, 550f, 100f, 20f);
		rectDefenseVal = rectDefenseVal;
		ref Rect reference16 = ref rectDodgeVal;
		reference16 = new Rect(200f, 575f, 100f, 20f);
		rectDodgeVal = rectDodgeVal;
		strNanoName = new string[3];
		strNanoType = new string[3];
		fNanoStminaRatio = new float[3];
		iNanoType = new int[3];
		texSkillIcon = new Texture[3];
		GuideName = new string[5] { "EDD", "DEXTER", "MOJO JOJO", "BEN TENNYSON", "COMPUTRESS" };
		ClassName = new string[4] { "", "", "", "" };
		cmNanoMachine = new Camera();
		cmNanoTuningAnimation = new Camera();
		base._002Ector();
	}

	private void Start()
	{
		for (int i = 0; i < GuideName.Length; i++)
		{
			GuideName[i] = TextManager.GetStr(GuideName[i]);
		}
		ref Rect reference = ref panelBack;
		reference = new Rect(0f, 0f, 1036f, 653f);
		ref Rect reference2 = ref userBack;
		reference2 = new Rect(0f, 0f, 1036f, 653f);
		ref Rect reference3 = ref ownuser;
		reference3 = new Rect(0f, -50f, 500f, 564f);
		ref Rect reference4 = ref nanowin[0];
		reference4 = new Rect(24f, 215f, 126f, 69f);
		ref Rect reference5 = ref nanowin[1];
		reference5 = new Rect(335f, 175f, 126f, 69f);
		ref Rect reference6 = ref nanowin[2];
		reference6 = new Rect(348f, 350f, 126f, 69f);
		ref Rect reference7 = ref vehiclewin;
		reference7 = new Rect(10f, 270f, 126f, 69f);
		ref Rect reference8 = ref nanowin2[0];
		reference8 = new Rect(27f, 440f, 126f, 69f);
		ref Rect reference9 = ref nanowin2[1];
		reference9 = new Rect(192f, 440f, 126f, 69f);
		ref Rect reference10 = ref nanowin2[2];
		reference10 = new Rect(357f, 440f, 126f, 69f);
		ref Rect reference11 = ref nano[0];
		reference11 = new Rect(45f, 110f, 128f, 128f);
		ref Rect reference12 = ref nano[1];
		reference12 = new Rect(355f, 69f, 128f, 128f);
		ref Rect reference13 = ref nano[2];
		reference13 = new Rect(368f, 244f, 128f, 128f);
		ref Rect reference14 = ref vehicle;
		reference14 = new Rect(40f, 149f, 128f, 128f);
		ref Rect reference15 = ref nano2[0];
		reference15 = new Rect(43f, 328f, 128f, 128f);
		ref Rect reference16 = ref nano2[1];
		reference16 = new Rect(210f, 328f, 128f, 128f);
		ref Rect reference17 = ref nano2[2];
		reference17 = new Rect(380f, 328f, 128f, 128f);
		ref Rect reference18 = ref nanotype[0];
		reference18 = new Rect(nano[0].x + 34f, nano[0].y + 70f, 59f, 61f);
		ref Rect reference19 = ref nanotype[1];
		reference19 = new Rect(nano[1].x + 34f, nano[1].y + 70f, 59f, 61f);
		ref Rect reference20 = ref nanotype[2];
		reference20 = new Rect(nano[2].x + 34f, nano[2].y + 70f, 59f, 61f);
		ref Rect reference21 = ref nanotype2[0];
		reference21 = new Rect(79f, 405f, 59f, 61f);
		ref Rect reference22 = ref nanotype2[1];
		reference22 = new Rect(246f, 405f, 59f, 61f);
		ref Rect reference23 = ref nanotype2[2];
		reference23 = new Rect(411f, 405f, 59f, 61f);
		ref Rect reference24 = ref nanoName;
		reference24 = new Rect(5f, 33f, 100f, 14f);
		ref Rect reference25 = ref nanoBarStart;
		reference25 = new Rect(7f, 59f, 104f, 4f);
		ref Rect reference26 = ref nanoAtri;
		reference26 = new Rect(101f, 31f, 21f, 21f);
		ref Rect reference27 = ref nanoSlotNum;
		reference27 = new Rect(5f, 18f, 48f, 9f);
		ref Rect reference28 = ref nanoTypeRect;
		reference28 = new Rect(5f, 45f, 92f, 14f);
		ref Rect reference29 = ref nanoSkillIcon;
		reference29 = new Rect(101f, 31f, 20f, 20f);
		ref Rect reference30 = ref rectUserInfo;
		reference30 = new Rect(0f, 517f, 498f, 115f);
		ref Rect reference31 = ref rectUserInfo2;
		reference31 = new Rect(0f, 531f, 498f, 108f);
		ref Rect reference32 = ref rectName;
		reference32 = new Rect(13f, 12f, 308f, 40f);
		ref Rect reference33 = ref rectLevel;
		reference33 = new Rect(18f, 43f, 100f, 20f);
		ref Rect reference34 = ref rectLevel2;
		reference34 = new Rect(18f, 58f, 100f, 20f);
		ref Rect reference35 = ref rectSt;
		reference35 = new Rect(333f, 10f, 140f, 80f);
		ref Rect reference36 = ref rectHpBar;
		reference36 = new Rect(14f, 69f, 470f, 15f);
		ref Rect reference37 = ref rectHpBar2;
		reference37 = new Rect(14f, 77f, 310f, 8f);
		ref Rect reference38 = ref rectHpBarBack;
		reference38 = new Rect(13f, 68f, 472f, 17f);
		ref Rect reference39 = ref rectHpBarBack2;
		reference39 = new Rect(13f, 76f, 312f, 10f);
		ref Rect reference40 = ref rectHpBarName;
		reference40 = new Rect(17f, 66f, 200f, 20f);
		ref Rect reference41 = ref rectHpString;
		reference41 = new Rect(17f, 66f, 450f, 20f);
		ref Rect reference42 = ref rectGuideBox;
		reference42 = new Rect(350f, 7f, 139f, 57f);
		ref Rect reference43 = ref rectGuideBox2;
		reference43 = new Rect(350f, 7f, 139f, 46f);
		ref Rect reference44 = ref rectGuide;
		reference44 = new Rect(360f, 16f, 100f, 20f);
		ref Rect reference45 = ref rectGuide2;
		reference45 = new Rect(360f, 16f, 100f, 20f);
		ref Rect reference46 = ref rectGuideName;
		reference46 = new Rect(360f, 36f, 100f, 20f);
		ref Rect reference47 = ref rectGuideName2;
		reference47 = new Rect(360f, 35f, 100f, 20f);
		ref Rect reference48 = ref rectGuideIcon;
		reference48 = new Rect(440f, 16f, 36f, 36f);
		ref Rect reference49 = ref rectGuideIcon2;
		reference49 = new Rect(440f, 14f, 36f, 33f);
		ref Rect reference50 = ref rectClassBox;
		reference50 = new Rect(350f, 56f, 139f, 46f);
		ref Rect reference51 = ref rectClassLabel;
		reference51 = new Rect(360f, 65f, 100f, 20f);
		ref Rect reference52 = ref rectClassName;
		reference52 = new Rect(360f, 84f, 100f, 20f);
		ref Rect reference53 = ref rectClassIcon;
		reference53 = new Rect(440f, 63f, 36f, 33f);
		ref Rect reference54 = ref rectOneIcon;
		reference54 = new Rect(100f, 0f, 92f, 92f);
		ref Rect reference55 = ref rectManyIcon;
		reference55 = new Rect(210f, 0f, 92f, 92f);
		ref Rect reference56 = ref rectDefenseIcon;
		reference56 = new Rect(310f, 0f, 92f, 92f);
		ref Rect reference57 = ref rectOneLabel;
		reference57 = new Rect(100f, 85f, 92f, 20f);
		ref Rect reference58 = ref rectManyLabel;
		reference58 = new Rect(210f, 85f, 92f, 20f);
		ref Rect reference59 = ref rectDefenseLabel;
		reference59 = new Rect(310f, 85f, 92f, 20f);
		ref Rect reference60 = ref rectAccuracy;
		reference60 = new Rect(1f, 3f, 70f, 15f);
		ref Rect reference61 = ref rectPower;
		reference61 = new Rect(1f, 23f, 70f, 15f);
		ref Rect reference62 = ref rectDefense;
		reference62 = new Rect(1f, 42f, 70f, 15f);
		ref Rect reference63 = ref rectDodge;
		reference63 = new Rect(1f, 61f, 70f, 15f);
		ref Rect reference64 = ref rectAccuracyVal;
		reference64 = new Rect(80f, 7f, 70f, 15f);
		ref Rect reference65 = ref rectPowerVal;
		reference65 = new Rect(80f, 25f, 70f, 15f);
		ref Rect reference66 = ref rectDefenseVal;
		reference66 = new Rect(80f, 45f, 70f, 15f);
		ref Rect reference67 = ref rectDodgeVal;
		reference67 = new Rect(80f, 65f, 70f, 15f);
		ref Rect reference68 = ref rectLeftTurn;
		reference68 = new Rect(120f, 440f, 43f, 78f);
		ref Rect reference69 = ref rectRightTurn;
		reference69 = new Rect(340f, 440f, 43f, 78f);
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		infoStyle = mInventoryManagerScript.FFGuiSkin.GetStyle("userstback");
		rightLable = mInventoryManagerScript.FFGuiSkin.GetStyle("rightLabel");
		centerLable = mInventoryManagerScript.FFGuiSkin.GetStyle("centerLabel");
		whitesmalllabel = mInventoryManagerScript.FFGuiSkin.GetStyle("whitesmalllabel");
		lightbluesmalllabel = mInventoryManagerScript.FFGuiSkin.GetStyle("lightbluesmalllabel");
		bluesmalllabel = mInventoryManagerScript.FFGuiSkin.GetStyle("bluesmalllabel");
		redsmalllabel = mInventoryManagerScript.FFGuiSkin.GetStyle("redsmalllabel");
		yellowsmalllabel = mInventoryManagerScript.FFGuiSkin.GetStyle("yellowsmalllabel");
		leftTurn = mInventoryManagerScript.FFGuiSkin.GetStyle("leftturn");
		rightTurn = mInventoryManagerScript.FFGuiSkin.GetStyle("rightturn");
		GuideIconText[0] = EddIconText;
		GuideIconText[1] = DexIconText;
		GuideIconText[2] = MojojoIconText;
		GuideIconText[3] = BenIconText;
		GuideIconText[4] = ComIconText;
		ref Rect reference70 = ref vrect;
		reference70 = new Rect(0f, 375f, 167f, 52f);
		ref Rect reference71 = ref vSlot;
		reference71 = new Rect(6f, 3f, 60f, 20f);
		ref Rect reference72 = ref vButRect;
		reference72 = new Rect(25f, 431f, 100f, 25f);
		fScrollFos = 1f;
	}

	private void Update()
	{
		character_hpValue = Mathf.Min(1f, (float)mInventoryManagerScript.baseStatus.iCurHP / (float)mInventoryManagerScript.baseStatus.iMaxHP);
		character_fmValue = Mathf.Min(1f, (float)mInventoryManagerScript.ownstatus.iFusionMatter / (float)mInventoryManagerScript.ownstatus.iMaxFusionMatter);
	}

	private IEnumerator LoadTexture()
	{
		_ = 204;
		_003C_003Ec__CompilerGenerated69 obj = new _003C_003Ec__CompilerGenerated69(0, this);
		return obj;
	}

	public void ShowWindow()
	{
		if (mInventoryManagerScript != null)
		{
			ownStatus = mInventoryManagerScript.ownstatus;
			avStatus = mInventoryManagerScript.status;
		}
		fWindowScroll = 0f;
		bLoadTexture = false;
		if (backFillImage == null)
		{
			Logger.Log("ShowWindow");
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		if (backImage == null)
		{
			backImage = AssetLoader.Load("TutorialAssets/colthback.png", typeof(Texture)) as Texture;
		}
		if (backImage2 == null)
		{
			backImage2 = AssetLoader.Load("TutorialAssets/colthback2.png", typeof(Texture)) as Texture;
		}
		if (ClassName[0] == "")
		{
			for (int i = 0; i < 4; i++)
			{
				ClassTypeElement classTypeElement = (ClassTypeElement)TableContainer.GetTableData(37, 0, i + 1);
				StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(37, 2, classTypeElement.m_iClassName);
				ClassName[i] = stringTableElement.m_strName;
			}
		}
		NpcIconMode npcIconMode = UnityEngine.Object.FindObjectOfType(typeof(NpcIconMode)) as NpcIconMode;
		cmNanoMachine.SendMessage("SetAvatar", npcIconMode.pTarget);
	}

	public void FreeAssets()
	{
		if (backFillImage != null)
		{
			backFillImage = null;
		}
		if (backImage != null)
		{
			backImage = null;
		}
		if (backImage2 != null)
		{
			backImage2 = null;
		}
		DongLoader.GabageCollect();
		Logger.Log("Panel_UserClothes Gabage Collect");
	}

	private void ScrollWindow()
	{
		int num = 0;
		int num2 = 0;
		if (Screen.width > InventoryManagerScript.iWidth)
		{
			num = (Screen.width - InventoryManagerScript.iWidth) / 2;
		}
		num2 = (Screen.height - InventoryManagerScript.iHeight) / 2;
		if (num2 < 0)
		{
			num2 = 0;
		}
		ref Rect reference = ref panelBack;
		reference = new Rect(num, num2, panelBack.width, panelBack.height);
		ref Rect reference2 = ref userBack;
		reference2 = new Rect(num, num2, userBack.width, userBack.height);
		if (fWindowScroll < 1f)
		{
			fWindowScroll += Time.deltaTime * fScrollFos;
			if (fWindowScroll > 1f)
			{
				fWindowScroll = 1f;
			}
			float num3 = 1f - Mathf.Sin((float)Math.PI / 2f * fWindowScroll);
			num -= (int)((float)(num + 475) * num3);
			GUI.enabled = false;
		}
		ref Rect userClothesRect = ref UserClothesRect;
		userClothesRect = new Rect(num, num2, 512f, 649f);
	}

	private void OnGUI()
	{
		if (bSend || GameFrame.bHelp)
		{
			GUI.enabled = false;
		}
		GUI.depth = 9;
		GUISkin skin = GUI.skin;
		GUI.skin = mInventoryManagerScript.FFGuiSkin;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
		Rect position2 = new Rect((Screen.width - 1036) / 2, (Screen.height - 653) / 2, 585f, 653f);
		if (mInventoryManagerScript.InvenMode == GUIMode.eGui_NanoMachine)
		{
			GUI.DrawTexture(position2, backImage2, ScaleMode.ScaleToFit);
		}
		else
		{
			GUI.DrawTexture(position2, backImage, ScaleMode.ScaleToFit);
		}
		if (ownStatus == null)
		{
			Transform player = UserContainer.GetPlayer();
			ownStatus = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		}
		if (avStatus == null)
		{
			Transform player2 = UserContainer.GetPlayer();
			avStatus = player2.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		}
		ScrollWindow();
		if (cnSystemMessageManager.IsSysPopUp() || PopupControll.IsShowPopup())
		{
			GUI.enabled = false;
		}
		RenderClothe();
		GUI.skin = skin;
	}

	private void DrawBack()
	{
		GUI.depth = 10;
		GUI.DrawTexture(panelBack, panelBackText);
		if (userBackText == null)
		{
			userBackText = AssetLoader.Load("TutorialAssets/userequipback.png", typeof(Texture)) as Texture;
		}
		if ((bool)userBackText)
		{
			GUI.DrawTexture(userBack, userBackText);
		}
		GUI.depth = 7;
	}

	private void DrawNanoWin(Rect rect, int iIndex, bool empty)
	{
		GUI.BeginGroup(rect, nanowinText);
		if (!empty)
		{
			Rect position = nanoBarStart;
			position.width *= fNanoStminaRatio[iIndex];
			GUI.DrawTexture(position, barTexture);
			string text = $"nano {iIndex + 1}";
			GUI.Label(nanoSlotNum, text, whitesmalllabel);
			GUI.Label(nanoName, strNanoName[iIndex], lightbluesmalllabel);
			if (iNanoType[iIndex] == 0)
			{
				GUI.Label(nanoTypeRect, strNanoType[iIndex], bluesmalllabel);
			}
			else if (iNanoType[iIndex] == 1)
			{
				GUI.Label(nanoTypeRect, strNanoType[iIndex], redsmalllabel);
			}
			else if (iNanoType[iIndex] == 2)
			{
				GUI.Label(nanoTypeRect, strNanoType[iIndex], yellowsmalllabel);
			}
			if (texSkillIcon[iIndex] != null)
			{
				GUI.DrawTexture(nanoSkillIcon, texSkillIcon[iIndex]);
			}
		}
		else
		{
			GUI.Label(nanoName, TextManager.GetStr("EMPTY"), lightbluesmalllabel);
		}
		GUI.EndGroup();
	}

	private void DrawVehicle(bool empty)
	{
		GUI.BeginGroup(vrect, vehiclewinText);
		GUI.Label(vSlot, TextManager.GetStr("vehicle"), whitesmalllabel);
		Rect position = nanoSlotNum;
		position.width += 110f;
		position.y += 6f;
		if (!empty)
		{
			GUI.Label(position, TextManager.GetStr(strVehicleName), lightbluesmalllabel);
		}
		else
		{
			GUI.Label(position, TextManager.GetStr("EMPTY"), lightbluesmalllabel);
		}
		GUI.EndGroup();
	}

	private void DrawNanoType(Rect rect, int iIndex, bool empty)
	{
		GUI.BeginGroup(rect);
		if (!empty)
		{
			Rect position = new Rect(0f, 0f, rect.width, rect.height);
			GUI.DrawTexture(position, nanoTypeText[iNanoType[iIndex]]);
		}
		GUI.EndGroup();
	}

	private void DrawUserInfp()
	{
		Color color = GUI.color;
		if (localized.newInv == eNewInv.eUse)
		{
			GUI.BeginGroup(rectUserInfo, infoStyle);
			Color color2 = new Color(0.8f, 1f, 1f);
			GUI.color = color2;
			string text = mInventoryManagerScript.status.szFirstName + " ";
			text += mInventoryManagerScript.status.szLastName;
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.GetStyle("label"));
			gUIStyle.alignment = TextAnchor.UpperLeft;
			GUI.Label(rectName, text, gUIStyle);
			GUILayout.BeginArea(rectLevel);
			GUILayout.BeginHorizontal();
			Color color3 = GUI.color;
			GUI.color = Color.yellow;
			GUILayout.Label(TextManager.GetStr("LEVEL") + " : ", mInventoryManagerScript.FFGuiSkin.GetStyle("label"));
			GUILayout.Label(mInventoryManagerScript.baseStatus.iLevel.ToString(), mInventoryManagerScript.FFGuiSkin.GetStyle("label"));
			GUI.color = color3;
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
			GUI.color = Color.white;
			GUI.DrawTexture(rectHpBarBack, infoHpBackText);
			Rect position = rectHpBar;
			position.width *= character_hpValue;
			GUI.DrawTexture(position, barTexture);
			GUIStyle gUIStyle2 = new GUIStyle(whitesmalllabel);
			gUIStyle2.alignment = TextAnchor.MiddleLeft;
			GUI.Label(rectHpBarName, "health", gUIStyle2);
			gUIStyle2.alignment = TextAnchor.MiddleRight;
			GUI.Label(rectHpString, mInventoryManagerScript.baseStatus.iCurHP + "/" + mInventoryManagerScript.baseStatus.iMaxHP, gUIStyle2);
			Rect position2 = new Rect(rectHpBarBack);
			position2.y += 22f;
			GUI.DrawTexture(position2, infoHpBackText);
			Rect rect = new Rect(rectHpBar);
			rect.y += 22f;
			position = rect;
			position.width *= character_fmValue;
			GUI.DrawTexture(position, fmbarTexture);
			Rect position3 = new Rect(rectHpBarName);
			position3.y += 22f;
			gUIStyle2.alignment = TextAnchor.MiddleLeft;
			GUI.Label(position3, "fusion matter", gUIStyle2);
			Rect position4 = new Rect(rectHpString);
			position4.y += 22f;
			gUIStyle2.alignment = TextAnchor.MiddleRight;
			GUI.Label(position4, mInventoryManagerScript.ownstatus.iFusionMatter + "/" + mInventoryManagerScript.ownstatus.iMaxFusionMatter, gUIStyle2);
			GUI.DrawTexture(rectGuideBox, GuideBoxText);
			GUI.Label(rectGuide, TextManager.GetStr("GUIDE") + ":", lightbluesmalllabel);
			Color color4 = new Color(0.8f, 1f, 1f);
			GUI.color = color4;
			GUI.Label(rectGuideName, GuideName[ownStatus.iGuide - 1], lightbluesmalllabel);
			GUI.color = Color.white;
			GUI.DrawTexture(rectGuideIcon, GuideIconText[ownStatus.iGuide - 1]);
		}
		else if (localized.newInv == eNewInv.eNone)
		{
			GUI.BeginGroup(rectUserInfo2, infoStyle);
			Color color5 = new Color(0.8f, 1f, 1f);
			GUI.color = color5;
			string text2 = mInventoryManagerScript.status.szFirstName + " ";
			text2 += mInventoryManagerScript.status.szLastName;
			GUIStyle gUIStyle3 = new GUIStyle(GUI.skin.GetStyle("label"));
			gUIStyle3.alignment = TextAnchor.UpperLeft;
			GUI.Label(rectName, text2, gUIStyle3);
			GUILayout.BeginArea(rectLevel2);
			GUILayout.BeginHorizontal();
			GUILayout.Label(TextManager.GetStr("LEVEL") + " : ", mInventoryManagerScript.FFGuiSkin.GetStyle("label"));
			GUILayout.Label(mInventoryManagerScript.baseStatus.iLevel.ToString(), mInventoryManagerScript.FFGuiSkin.GetStyle("label"));
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
			GUI.color = Color.white;
			GUI.DrawTexture(rectHpBarBack2, infoHpBackText);
			Rect position5 = rectHpBar2;
			position5.width *= character_hpValue;
			GUI.DrawTexture(position5, barTexture);
			GUI.DrawTexture(rectGuideBox2, GuideBoxText);
			GUI.Label(rectGuide2, TextManager.GetStr("GUIDE") + ":", lightbluesmalllabel);
			Color color6 = new Color(0.8f, 1f, 1f);
			GUI.color = color6;
			GUI.Label(rectGuideName2, GuideName[ownStatus.iGuide - 1], lightbluesmalllabel);
			GUI.color = Color.white;
			GUI.DrawTexture(rectGuideIcon2, GuideIconText[ownStatus.iGuide - 1]);
			GUI.DrawTexture(rectClassBox, GuideBoxText);
			GUI.Label(rectClassLabel, TextManager.GetStr("CLASS") + ":", lightbluesmalllabel);
			Color color7 = new Color(0.8f, 1f, 1f);
			GUI.color = color7;
			GUI.Label(rectClassName, ClassName[avStatus.iClass - 1], lightbluesmalllabel);
			GUI.color = Color.white;
			GUI.DrawTexture(rectClassIcon, ClassIconText[avStatus.iClass - 1]);
		}
		GUI.color = color;
		GUI.EndGroup();
	}

	private void RenderClothe()
	{
		GUI.BeginGroup(UserClothesRect);
		Transform player = UserContainer.GetPlayer();
		cnAvatarAnimation cnAvatarAnimation2 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if (mInventoryManagerScript.InvenMode != GUIMode.eGui_NanoMachine)
		{
			Rect ownposition = ownuser;
			if (cnAvatarAnimation2.iVehicle > 0)
			{
				ownposition.y += 100f;
			}
			mInventoryManagerScript.RenderCharactor(ownposition);
		}
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.GetStyle("label"));
		gUIStyle.alignment = TextAnchor.MiddleCenter;
		if (mInventoryManagerScript.InvenMode != GUIMode.eGui_NanoMachine)
		{
			GUI.Label(rectOneIcon, OneText);
			GUI.Label(rectManyIcon, ManyText);
			GUI.Label(rectDefenseIcon, DefenseText);
			Color color = GUI.color;
			Color color2 = new Color(0.8f, 1f, 1f);
			GUI.color = color2;
			GUI.Label(rectOneLabel, mInventoryManagerScript.status.CurAttrib.iPointRat.ToString(), gUIStyle);
			GUI.Label(rectManyLabel, mInventoryManagerScript.status.CurAttrib.iGroupRat.ToString(), gUIStyle);
			GUI.Label(rectDefenseLabel, mInventoryManagerScript.status.CurAttrib.iDefenseRat.ToString(), gUIStyle);
			GUI.color = color;
		}
		for (int i = 0; i < 3; i++)
		{
			if (mInventoryManagerScript.InvenMode == GUIMode.eGui_NanoMachine)
			{
				if (ownStatus.iNanoSlot[i] > 0)
				{
					DrawNanoWin(nanowin2[i], i, empty: false);
				}
				else
				{
					DrawNanoWin(nanowin2[i], i, empty: true);
				}
			}
			else if (ownStatus.iNanoSlot[i] > 0)
			{
				DrawNanoWin(nanowin[i], i, empty: false);
			}
			else
			{
				DrawNanoWin(nanowin[i], i, empty: true);
			}
		}
		cnAvatarThirdPersonMove cnAvatarThirdPersonMove2 = player.GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		bool flag = cnAvatarAnimation2.iVehicle > 0;
		if (mInventoryManagerScript.InvenMode != GUIMode.eGui_NanoMachine)
		{
			DrawVehicle(strVehicleName == null);
		}
		bool flag2 = GameCondition.IsEventCondition(eCondition.eC_Combat);
		string text = (flag ? "HOP OFF" : "HOP ON");
		GUI.enabled = !flag2 & (strVehicleName != null) & !cnOwnAvatarStatus2.bInsMap & !cnAvatarAnimation2.IsSpecialAnimation();
		if (mInventoryManagerScript.InvenMode != GUIMode.eGui_NanoMachine && strVehicleName != null && GUI.Button(vButRect, text))
		{
			cnSystemMessageManager.SetFocusOUt(focus: true);
			if (flag)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_OFF)), 318767264, default(sP_CL2FE_REQ_PC_VEHICLE_OFF));
			}
			else if (!GameCondition.IsCoolTime(10))
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_VEHICLE_ON)), 318767263, default(sP_CL2FE_REQ_PC_VEHICLE_ON));
			}
			else
			{
				cnSystemMessageManager.SetFocusOUt(focus: false);
			}
		}
		GUI.enabled = true;
		if (mInventoryManagerScript.InvenMode == GUIMode.eGui_NanoMachine)
		{
			Rect position = new Rect(0f, 0f, 500f, 300f);
			AvatarUtil.DrawCamera(position, cmNanoMachine);
			mInventoryManagerScript.RenderNanoMachine(nano2[0], nano2[1], nano2[2]);
			if (bNanoTuningAnimation)
			{
				Rect position2 = new Rect(0f, 0f, 500f, 330f);
				AvatarUtil.DrawCamera(position2, cmNanoTuningAnimation);
			}
		}
		else
		{
			mInventoryManagerScript.RenderClothes(nano[0], nano[1], nano[2]);
		}
		for (int i = 0; i < 3; i++)
		{
			if (mInventoryManagerScript.InvenMode == GUIMode.eGui_NanoMachine)
			{
				if (ownStatus.iNanoSlot[i] > 0)
				{
					DrawNanoType(nanotype2[i], i, empty: false);
				}
				else
				{
					DrawNanoType(nanotype2[i], i, empty: true);
				}
			}
			else if (ownStatus.iNanoSlot[i] > 0)
			{
				DrawNanoType(nanotype[i], i, empty: false);
			}
			else
			{
				DrawNanoType(nanotype[i], i, empty: true);
			}
		}
		DrawUserInfp();
		if (mInventoryManagerScript.InvenMode != GUIMode.eGui_NanoMachine)
		{
			if (GUI.RepeatButton(rectLeftTurn, "", rightTurn))
			{
				mInventoryManagerScript.OwnAvatar.transform.Rotate(0f, 1f, 0f);
			}
			if (GUI.RepeatButton(rectRightTurn, "", leftTurn))
			{
				mInventoryManagerScript.OwnAvatar.transform.Rotate(0f, -1f, 0f);
			}
		}
		InventoryManagerScript inventoryManagerScript = mInventoryManagerScript;
		Rect position3 = new Rect(UserClothesRect.width * 0.2f, UserClothesRect.height * 0.2f, UserClothesRect.width * 0.6f, UserClothesRect.height * 0.6f);
		inventoryManagerScript.DragButton(position3, new GUIContent(""), null, new InventoryManagerScript.PlayerInventoryItem(0, 4, "", 0, 0, InventoryManagerScript.sItemType.eItemType_Hand, mIsEquipped: false), mIsDraggable: false, mIsDropTarget: true, InventoryManagerScript.sItemType.eItemType_Head);
		GUI.EndGroup();
	}

	public void SetNanoInfo()
	{
		Transform player = UserContainer.GetPlayer();
		ownStatus = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		cnAvatarStatus cnAvatarStatus2 = player.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnAvatarAnimation cnAvatarAnimation2 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		for (int i = 0; i < 3; i++)
		{
			texSkillIcon[i] = new Texture();
			if (ownStatus.iNanoSlot[i] > 0)
			{
				int num = 1;
				int num2 = 0;
				NanoElement nanoElement = (NanoElement)TableContainer.GetTableData(9, 0, ownStatus.iNanoSlot[i]);
				StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(9, 1, nanoElement.m_iNanoName);
				num2 = nanoElement.m_iNanoBattery1;
				sNano sNano2 = ownStatus.aNanoBank[ownStatus.iNanoSlot[i]];
				fNanoStminaRatio[i] = Mathf.Min(1f, (float)sNano2.iStamina / (float)num2);
				strNanoName[i] = stringTableElement.m_strName;
				strNanoType[i] = stringTableElement.m_strComment1;
				iNanoType[i] = nanoElement.m_iStyle;
				SkillElement skillElement = (SkillElement)TableContainer.GetTableData(12, 0, sNano2.iSkillID);
				if (skillElement != null)
				{
					IconElement pIconTable = (IconElement)TableContainer.GetTableData(12, 2, skillElement.m_iIcon);
					texSkillIcon[i] = AvatarUtil.GetIconTexture(pIconTable);
				}
			}
		}
		if (cnAvatarStatus2.iEquipSlot[8] > 0)
		{
			ItemElement itemElement = (ItemElement)TableContainer.GetTableData(26, 0, cnAvatarStatus2.iEquipSlot[8]);
			StringTableElement stringTableElement2 = (StringTableElement)TableContainer.GetTableData(26, 1, itemElement.m_iItemName);
			strVehicleName = stringTableElement2.m_strName;
		}
		else
		{
			strVehicleName = null;
		}
	}
}
