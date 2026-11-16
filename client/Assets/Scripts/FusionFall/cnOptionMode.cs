using System.Runtime.InteropServices;
using UnityEngine;

public class cnOptionMode : MonoBehaviour
{
	public enum eOptionFrame
	{
		Graphics,
		GameUI,
		Social,
		Controls,
		Max
	}

	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private delegate void FrameFunc();

	public Rect ExitButton;

	public Rect[] NameRect;

	public Rect[] SelRect;

	private string[] Names;

	private bool[] bTabEnable;

	private int iSelectTab;

	public Texture backFillImage;

	public Rect WindowRect;

	public Rect FrameRect;

	public Rect ApplyRect;

	public Rect SaveRect;

	private Rect ResetRect;

	public Rect PadBox;

	public Rect PadTitle;

	public static string OwnName = "OptionMode";

	private ManagerFunc[] arrayCallFunc;

	private FrameFunc[] arrayFrameFunc;

	public GUISkin pMenuSkin;

	private bool bCursor;

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	private bool apply;

	private bool PadFlag;

	public string[] tabName;

	public Texture SkyTex;

	public Texture ChkTex1;

	public Texture ChkTex2;

	public Texture ProTex;

	public Rect LeftSky;

	public Rect RightSky;

	public Rect[] Box;

	public Rect[] LRadioBox;

	public Rect[] LProBox;

	public Rect[] LPDownBox;

	public bool[] LPDownFlag;

	public Rect[] RProBox;

	public Rect[] RRadioBox;

	public Rect[] SocialBox;

	public Rect[] SocialRRadioBox;

	public Rect[] BlockBox;

	public int m_iBlockedIndex;

	public int iDraw;

	public float fBuddyListHeight;

	public Texture BlkSel;

	public Texture ChatColorBox;

	public Texture ChatColorBox2;

	public Texture ChatColorSel;

	public Rect[] DisplayBox;

	public Rect[] DisplayName;

	public Rect[] DisplayRadioBox;

	public int offset_x;

	public int offset_y;

	public Rect[] ChatBox;

	public int offset_x2;

	public int offset_y2;

	public int offset_dist;

	public Rect ColorBox;

	public Rect[] CBoxSel;

	public int iDiff;

	public Rect[] InputBox;

	public Rect[] KeyMapBox;

	public string KeyMapStr;

	public string KeyMapTmp;

	public int iDiff2;

	public int iDiff3;

	public Rect[] KeyWrapBox;

	public Rect[] KeyWrapTitle;

	public string[] KeyWrapTitleStr;

	private bool bSelectResolution;

	private bool bSelectDetailSetting;

	private bool bSelectShadowLevel;

	private bool bSelectTextureQuality;

	private bool[] bDel;

	public Rect nRect;

	public Vector2 scrollpos2;

	private ConfigurableInput.Key curKey;

	private ConfigurableInput.Axis curAxis;

	private float changeTime;

	private int config;

	private ConfigurableInput.Key selection;

	private ConfigurableInput.Axis selectionA;

	private Vector2 scrollPos;

	private bool bApply
	{
		get
		{
			return apply;
		}
		set
		{
			apply = value;
			Logger.Log("bApply");
		}
	}

	public cnOptionMode()
	{
		ref Rect exitButton = ref ExitButton;
		exitButton = new Rect(987f, 0f, 30f, 30f);
		ExitButton = ExitButton;
		NameRect = new Rect[4]
		{
			new Rect(8f, 19f, 275f, 44f),
			new Rect(330f, 21f, 188f, 32f),
			new Rect(560f, 21f, 189f, 33f),
			new Rect(798f, 19f, 196f, 45f)
		};
		SelRect = new Rect[4]
		{
			new Rect(8f, 17f, 271f, 49f),
			new Rect(329f, 19f, 192f, 44f),
			new Rect(557f, 20f, 197f, 44f),
			new Rect(799f, 3f, 194f, 61f)
		};
		Names = new string[4] { "graphics_tab", "gameUI_tab", "social_tab", "controls_tab" };
		bTabEnable = new bool[4];
		ref Rect windowRect = ref WindowRect;
		windowRect = new Rect(0f, 0f, 1020f, 638f);
		WindowRect = WindowRect;
		ref Rect frameRect = ref FrameRect;
		frameRect = new Rect(10f, 50f, 980f, 540f);
		FrameRect = FrameRect;
		ref Rect applyRect = ref ApplyRect;
		applyRect = new Rect(500f, 600f, 180f, 25f);
		ApplyRect = ApplyRect;
		ref Rect saveRect = ref SaveRect;
		saveRect = new Rect(695f, 600f, 180f, 25f);
		SaveRect = SaveRect;
		ref Rect resetRect = ref ResetRect;
		resetRect = new Rect(435f, 600f, 160f, 25f);
		ResetRect = ResetRect;
		ref Rect padBox = ref PadBox;
		padBox = new Rect(0f, 0f, 0f, 0f);
		PadBox = PadBox;
		ref Rect padTitle = ref PadTitle;
		padTitle = new Rect(0f, 0f, 0f, 0f);
		PadTitle = PadTitle;
		arrayCallFunc = new ManagerFunc[2];
		arrayFrameFunc = new FrameFunc[4];
		tabName = new string[4];
		Box = new Rect[34];
		LRadioBox = new Rect[10];
		LProBox = new Rect[8];
		LPDownBox = new Rect[8];
		LPDownFlag = new bool[4];
		RProBox = new Rect[20];
		RRadioBox = new Rect[10];
		SocialBox = new Rect[12];
		SocialRRadioBox = new Rect[6];
		BlockBox = new Rect[6];
		fBuddyListHeight = 16f;
		DisplayBox = new Rect[9];
		DisplayName = new Rect[12];
		DisplayRadioBox = new Rect[24];
		ChatBox = new Rect[12];
		ColorBox = default;
		ColorBox = ColorBox;
		CBoxSel = new Rect[3];
		InputBox = new Rect[8];
		KeyMapBox = new Rect[2];
		KeyMapStr = "DYNAMIC FEEDBACK FPO  Select the key or button to map to ";
		KeyMapTmp = "";
		KeyWrapBox = new Rect[12];
		KeyWrapTitle = new Rect[4];
		KeyWrapTitleStr = new string[4];
		bDel = new bool[50];
		curKey = ConfigurableInput.Key.None;
		changeTime = -2f;
		config = -1;
		selection = ConfigurableInput.Key.None;
		scrollPos = Vector2.zero;
		base._002Ector();
	}

	private void Start()
	{
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
	}

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[1] = ReceivePacket;
		bTabEnable[0] = true;
		iSelectTab = 0;
		ref Rect reference = ref nRect;
		reference = new Rect(0f, 0f, 350f, 200f);
		ref Rect leftSky = ref LeftSky;
		leftSky = new Rect(10f, 20f, 450f, 45f);
		ref Rect rightSky = ref RightSky;
		rightSky = new Rect(490f, 20f, 450f, 45f);
		ref Rect reference2 = ref Box[0];
		reference2 = new Rect(0f, 0f, 0f, 0f);
		ref Rect reference3 = ref Box[1];
		reference3 = new Rect(20f, 160f, 239f, 36f);
		ref Rect reference4 = ref Box[2];
		reference4 = new Rect(20f, 181f, 430f, 319f);
		ref Rect reference5 = ref Box[3];
		reference5 = new Rect(10f, 50f, 240f, 460f);
		ref Rect reference6 = ref Box[4];
		reference6 = new Rect(248f, 47f, 26f, 27f);
		ref Rect reference7 = ref Box[5];
		reference7 = new Rect(220f, 64f, 240f, 446f);
		ref Rect reference8 = ref Box[6];
		reference8 = new Rect(0f, 0f, 170f, 350f);
		ref Rect reference9 = ref Box[7];
		reference9 = new Rect(500f, 150f, 209f, 36f);
		ref Rect reference10 = ref Box[8];
		reference10 = new Rect(500f, 171f, 435f, 329f);
		ref Rect reference11 = ref Box[9];
		reference11 = new Rect(490f, 50f, 240f, 460f);
		ref Rect reference12 = ref Box[10];
		reference12 = new Rect(730f, 47f, 26f, 27f);
		ref Rect reference13 = ref Box[11];
		reference13 = new Rect(700f, 64f, 240f, 446f);
		ref Rect reference14 = ref Box[12];
		reference14 = new Rect(20f, 28f, 100f, 50f);
		ref Rect reference15 = ref Box[13];
		reference15 = new Rect(500f, 28f, 100f, 50f);
		ref Rect reference16 = ref Box[14];
		reference16 = new Rect(275f, 30f, 180f, 25f);
		ref Rect reference17 = ref Box[15];
		reference17 = new Rect(755f, 30f, 180f, 25f);
		ref Rect reference18 = ref Box[27];
		reference18 = new Rect(510f, 80f, 150f, 50f);
		ref Rect reference19 = ref Box[16];
		reference19 = new Rect(9f, 65f, 150f, 50f);
		ref Rect reference20 = ref Box[17];
		reference20 = new Rect(0f, 100f, 150f, 50f);
		ref Rect reference21 = ref Box[18];
		reference21 = new Rect(30f, 200f, 150f, 50f);
		ref Rect reference22 = ref Box[19];
		reference22 = new Rect(30f, 235f, 150f, 50f);
		ref Rect reference23 = ref Box[20];
		reference23 = new Rect(30f, 280f, 150f, 50f);
		ref Rect reference24 = ref Box[21];
		reference24 = new Rect(30f, 310f, 150f, 50f);
		ref Rect reference25 = ref Box[22];
		reference25 = new Rect(30f, 340f, 150f, 50f);
		ref Rect reference26 = ref Box[23];
		reference26 = new Rect(30f, 380f, 150f, 50f);
		ref Rect reference27 = ref Box[24];
		reference27 = new Rect(30f, 410f, 150f, 50f);
		ref Rect reference28 = ref Box[25];
		reference28 = new Rect(30f, 440f, 150f, 50f);
		ref Rect reference29 = ref Box[26];
		reference29 = new Rect(30f, 470f, 150f, 50f);
		ref Rect reference30 = ref Box[28];
		reference30 = new Rect(520f, 200f, 150f, 50f);
		ref Rect reference31 = ref Box[29];
		reference31 = new Rect(520f, 275f, 150f, 50f);
		ref Rect reference32 = ref Box[30];
		reference32 = new Rect(520f, 350f, 150f, 50f);
		ref Rect reference33 = ref Box[31];
		reference33 = new Rect(520f, 425f, 150f, 50f);
		ref Rect reference34 = ref Box[32];
		reference34 = new Rect(40f, 170f, 200f, 50f);
		ref Rect reference35 = ref Box[33];
		reference35 = new Rect(520f, 160f, 200f, 50f);
		ref Rect reference36 = ref LProBox[0];
		reference36 = new Rect(200f, 185f, 40f, 40f);
		ref Rect reference37 = ref LProBox[1];
		reference37 = new Rect(230f, 202f, 170f, 16f);
		ref Rect reference38 = ref LProBox[2];
		reference38 = new Rect(230f, 197f, 170f, 16f);
		ref Rect reference39 = ref LProBox[3];
		reference39 = new Rect(405f, 186f, 40f, 40f);
		ref Rect reference40 = ref LProBox[4];
		reference40 = new Rect(200f, 225f, 40f, 40f);
		ref Rect reference41 = ref LProBox[5];
		reference41 = new Rect(230f, 242f, 170f, 16f);
		ref Rect reference42 = ref LProBox[6];
		reference42 = new Rect(230f, 237f, 170f, 16f);
		ref Rect reference43 = ref LProBox[7];
		reference43 = new Rect(405f, 226f, 40f, 40f);
		ref Rect reference44 = ref LRadioBox[0];
		reference44 = new Rect(200f, 277f, 22f, 21f);
		ref Rect reference45 = ref LRadioBox[1];
		reference45 = new Rect(260f, 277f, 22f, 21f);
		ref Rect reference46 = ref LRadioBox[2];
		reference46 = new Rect(200f, 310f, 22f, 21f);
		ref Rect reference47 = ref LRadioBox[3];
		reference47 = new Rect(260f, 310f, 22f, 21f);
		ref Rect reference48 = ref LRadioBox[4];
		reference48 = new Rect(200f, 345f, 22f, 21f);
		ref Rect reference49 = ref LRadioBox[5];
		reference49 = new Rect(260f, 345f, 22f, 21f);
		ref Rect reference50 = ref LRadioBox[6];
		reference50 = new Rect(200f, 377f, 22f, 21f);
		ref Rect reference51 = ref LRadioBox[7];
		reference51 = new Rect(260f, 377f, 22f, 21f);
		ref Rect reference52 = ref LRadioBox[8];
		reference52 = new Rect(200f, 408f, 22f, 21f);
		ref Rect reference53 = ref LRadioBox[9];
		reference53 = new Rect(260f, 408f, 22f, 21f);
		ref Rect reference54 = ref LPDownBox[0];
		reference54 = new Rect(200f, 82f, 223f, 21f);
		ref Rect reference55 = ref LPDownBox[1];
		reference55 = new Rect(200f, 115f, 223f, 21f);
		ref Rect reference56 = ref LPDownBox[2];
		reference56 = new Rect(200f, 437f, 223f, 21f);
		ref Rect reference57 = ref LPDownBox[3];
		reference57 = new Rect(200f, 468f, 223f, 21f);
		ref Rect padTitle = ref PadTitle;
		padTitle = new Rect(20f, 188f, 210f, 21f);
		ref Rect padBox = ref PadBox;
		padBox = new Rect(250f, 190f, 223f, 21f);
		ref Rect reference58 = ref RProBox[0];
		reference58 = new Rect(695f, 105f, 40f, 40f);
		ref Rect reference59 = ref RProBox[1];
		reference59 = new Rect(723f, 122f, 170f, 16f);
		ref Rect reference60 = ref RProBox[2];
		reference60 = new Rect(723f, 117f, 170f, 16f);
		ref Rect reference61 = ref RProBox[3];
		reference61 = new Rect(900f, 105f, 40f, 40f);
		ref Rect reference62 = ref RProBox[4];
		reference62 = new Rect(723f, 225f, 170f, 16f);
		ref Rect reference63 = ref RProBox[5];
		reference63 = new Rect(695f, 210f, 40f, 40f);
		ref Rect reference64 = ref RProBox[6];
		reference64 = new Rect(723f, 220f, 170f, 16f);
		ref Rect reference65 = ref RProBox[7];
		reference65 = new Rect(900f, 210f, 40f, 40f);
		ref Rect reference66 = ref RProBox[8];
		reference66 = new Rect(723f, 315f, 170f, 16f);
		ref Rect reference67 = ref RProBox[9];
		reference67 = new Rect(695f, 300f, 40f, 40f);
		ref Rect reference68 = ref RProBox[10];
		reference68 = new Rect(723f, 310f, 170f, 16f);
		ref Rect reference69 = ref RProBox[11];
		reference69 = new Rect(900f, 300f, 40f, 40f);
		ref Rect reference70 = ref RProBox[12];
		reference70 = new Rect(723f, 395f, 170f, 16f);
		ref Rect reference71 = ref RProBox[13];
		reference71 = new Rect(695f, 380f, 40f, 40f);
		ref Rect reference72 = ref RProBox[14];
		reference72 = new Rect(723f, 390f, 170f, 16f);
		ref Rect reference73 = ref RProBox[15];
		reference73 = new Rect(900f, 380f, 40f, 40f);
		ref Rect reference74 = ref RProBox[16];
		reference74 = new Rect(723f, 465f, 170f, 16f);
		ref Rect reference75 = ref RProBox[17];
		reference75 = new Rect(695f, 450f, 40f, 40f);
		ref Rect reference76 = ref RProBox[18];
		reference76 = new Rect(723f, 460f, 170f, 16f);
		ref Rect reference77 = ref RProBox[19];
		reference77 = new Rect(900f, 450f, 40f, 40f);
		ref Rect reference78 = ref RRadioBox[0];
		reference78 = new Rect(700f, 90f, 22f, 21f);
		ref Rect reference79 = ref RRadioBox[1];
		reference79 = new Rect(760f, 90f, 22f, 21f);
		ref Rect reference80 = ref RRadioBox[2];
		reference80 = new Rect(700f, 195f, 22f, 21f);
		ref Rect reference81 = ref RRadioBox[3];
		reference81 = new Rect(760f, 195f, 22f, 21f);
		ref Rect reference82 = ref RRadioBox[4];
		reference82 = new Rect(700f, 285f, 22f, 21f);
		ref Rect reference83 = ref RRadioBox[5];
		reference83 = new Rect(760f, 285f, 22f, 21f);
		ref Rect reference84 = ref RRadioBox[6];
		reference84 = new Rect(700f, 365f, 22f, 21f);
		ref Rect reference85 = ref RRadioBox[7];
		reference85 = new Rect(760f, 365f, 22f, 21f);
		ref Rect reference86 = ref RRadioBox[8];
		reference86 = new Rect(700f, 435f, 22f, 21f);
		ref Rect reference87 = ref RRadioBox[9];
		reference87 = new Rect(760f, 435f, 22f, 21f);
		ref Rect reference88 = ref SocialBox[0];
		reference88 = new Rect(10f, 20f, 450f, 45f);
		ref Rect reference89 = ref SocialBox[1];
		reference89 = new Rect(10f, 50f, 240f, 460f);
		ref Rect reference90 = ref SocialBox[2];
		reference90 = new Rect(250f, 47f, 26f, 27f);
		ref Rect reference91 = ref SocialBox[3];
		reference91 = new Rect(100f, 64f, 360f, 446f);
		ref Rect reference92 = ref SocialBox[4];
		reference92 = new Rect(80f, 120f, 300f, 80f);
		ref Rect reference93 = ref SocialBox[5];
		reference93 = new Rect(80f, 240f, 300f, 80f);
		ref Rect reference94 = ref SocialBox[6];
		reference94 = new Rect(80f, 360f, 300f, 80f);
		ref Rect reference95 = ref SocialBox[7];
		reference95 = new Rect(90f, 150f, 150f, 40f);
		ref Rect reference96 = ref SocialBox[8];
		reference96 = new Rect(90f, 270f, 150f, 40f);
		ref Rect reference97 = ref SocialBox[9];
		reference97 = new Rect(90f, 390f, 150f, 40f);
		ref Rect reference98 = ref SocialBox[10];
		reference98 = new Rect(20f, 28f, 200f, 50f);
		ref Rect reference99 = ref SocialBox[11];
		reference99 = new Rect(275f, 30f, 180f, 25f);
		ref Rect reference100 = ref SocialRRadioBox[0];
		reference100 = new Rect(260f, 150f, 22f, 21f);
		ref Rect reference101 = ref SocialRRadioBox[1];
		reference101 = new Rect(320f, 150f, 22f, 21f);
		ref Rect reference102 = ref SocialRRadioBox[2];
		reference102 = new Rect(260f, 270f, 22f, 21f);
		ref Rect reference103 = ref SocialRRadioBox[3];
		reference103 = new Rect(320f, 270f, 22f, 21f);
		ref Rect reference104 = ref SocialRRadioBox[4];
		reference104 = new Rect(260f, 390f, 22f, 21f);
		ref Rect reference105 = ref SocialRRadioBox[5];
		reference105 = new Rect(320f, 390f, 22f, 21f);
		ref Rect reference106 = ref BlockBox[0];
		reference106 = new Rect(490f, 20f, 450f, 45f);
		ref Rect reference107 = ref BlockBox[1];
		reference107 = new Rect(490f, 50f, 450f, 460f);
		ref Rect reference108 = ref BlockBox[2];
		reference108 = new Rect(500f, 28f, 200f, 50f);
		ref Rect reference109 = ref BlockBox[3];
		reference109 = new Rect(510f, 40f, 368f, 50f);
		ref Rect reference110 = ref BlockBox[4];
		reference110 = new Rect(565f, 100f, 300f, 300f);
		ref Rect reference111 = ref BlockBox[5];
		reference111 = new Rect(570f, 415f, 290f, 25f);
		ref Rect reference112 = ref DisplayBox[0];
		reference112 = new Rect(10f, 20f, 935f, 45f);
		ref Rect reference113 = ref DisplayBox[1];
		reference113 = new Rect(10f, 50f, 650f, 230f);
		ref Rect reference114 = ref DisplayBox[2];
		reference114 = new Rect(660f, 47f, 26f, 27f);
		ref Rect reference115 = ref DisplayBox[3];
		reference115 = new Rect(560f, 64f, 385f, 216f);
		ref Rect reference116 = ref DisplayBox[4];
		reference116 = new Rect(70f, 60f, 200f, 200f);
		ref Rect reference117 = ref DisplayBox[5];
		reference117 = new Rect(70f, 60f, 239f, 36f);
		ref Rect reference118 = ref DisplayBox[6];
		reference118 = new Rect(70f, 81f, 370f, 179f);
		ref Rect reference119 = ref DisplayBox[7];
		reference119 = new Rect(690f, 30f, 250f, 25f);
		ref Rect reference120 = ref DisplayBox[8];
		reference120 = new Rect(100f, 70f, 150f, 50f);
		ref Rect reference121 = ref DisplayRadioBox[0];
		reference121 = new Rect(310f, 95f, 22f, 21f);
		ref Rect reference122 = ref DisplayRadioBox[1];
		reference122 = new Rect(370f, 95f, 22f, 21f);
		offset_x = 450;
		offset_y = 5;
		ref Rect reference123 = ref DisplayName[0];
		reference123 = new Rect(0f, 100f, 300f, 5f);
		for (int i = 1; i <= 5; i++)
		{
			ref Rect reference124 = ref DisplayName[i];
			reference124 = DisplayName[0];
			DisplayName[i].y = DisplayName[0].y + DisplayName[0].height * (float)offset_y * (float)i;
		}
		for (int j = 6; j < 12; j++)
		{
			ref Rect reference125 = ref DisplayName[j];
			reference125 = DisplayName[0];
			DisplayName[j].x = DisplayName[0].x + (float)offset_x;
			DisplayName[j].y = DisplayName[0].y + DisplayName[0].height * (float)offset_y * (float)(j - 6);
		}
		int num = 2;
		int num2 = 1;
		while (num <= 10)
		{
			ref Rect reference126 = ref DisplayRadioBox[num];
			reference126 = DisplayRadioBox[0];
			DisplayRadioBox[num].y = DisplayRadioBox[0].y + (DisplayRadioBox[0].height + (float)offset_y) * (float)num2;
			ref Rect reference127 = ref DisplayRadioBox[num + 1];
			reference127 = DisplayRadioBox[1];
			DisplayRadioBox[num + 1].y = DisplayRadioBox[1].y + (DisplayRadioBox[1].height + (float)offset_y) * (float)num2;
			num += 2;
			num2++;
		}
		int num3 = 12;
		int num4 = 0;
		while (num3 <= 22)
		{
			ref Rect reference128 = ref DisplayRadioBox[num3];
			reference128 = DisplayRadioBox[0];
			DisplayRadioBox[num3].x = DisplayRadioBox[0].x + (float)offset_x;
			DisplayRadioBox[num3].y = DisplayRadioBox[0].y + (DisplayRadioBox[0].height + (float)offset_y) * (float)num4;
			ref Rect reference129 = ref DisplayRadioBox[num3 + 1];
			reference129 = DisplayRadioBox[1];
			DisplayRadioBox[num3 + 1].x = DisplayRadioBox[1].x + (float)offset_x;
			DisplayRadioBox[num3 + 1].y = DisplayRadioBox[1].y + (DisplayRadioBox[1].height + (float)offset_y) * (float)num4;
			num3 += 2;
			num4++;
		}
		ref Rect reference130 = ref ChatBox[0];
		reference130 = new Rect(10f, 300f, 935f, 45f);
		ref Rect reference131 = ref ChatBox[1];
		reference131 = new Rect(10f, 330f, 650f, 180f);
		ref Rect reference132 = ref ChatBox[2];
		reference132 = new Rect(660f, 327f, 26f, 27f);
		ref Rect reference133 = ref ChatBox[3];
		reference133 = new Rect(560f, 344f, 385f, 166f);
		ref Rect reference134 = ref ChatBox[4];
		reference134 = new Rect(20f, 308f, 200f, 50f);
		ref Rect reference135 = ref ChatBox[5];
		reference135 = new Rect(690f, 310f, 250f, 25f);
		ref Rect reference136 = ref ChatBox[6];
		reference136 = new Rect(90f, 360f, 194f, 120f);
		ref Rect reference137 = ref ChatBox[7];
		reference137 = new Rect(380f, 360f, 194f, 120f);
		ref Rect reference138 = ref ChatBox[8];
		reference138 = new Rect(670f, 360f, 194f, 120f);
		ref Rect reference139 = ref ChatBox[9];
		reference139 = new Rect(100f, 365f, 150f, 50f);
		ref Rect reference140 = ref ChatBox[10];
		reference140 = ChatBox[9];
		ChatBox[10].x = 390f;
		ref Rect reference141 = ref ChatBox[11];
		reference141 = ChatBox[9];
		ChatBox[11].x = 680f;
		offset_x2 = 10;
		offset_y2 = 10;
		offset_dist = 290;
		iDiff = 140;
		iDiff2 = 260;
		iDiff3 = 50;
		ref Rect colorBox = ref ColorBox;
		colorBox = new Rect(100f, 390f, 20f, 20f);
		ref Rect reference142 = ref InputBox[0];
		reference142 = new Rect(30f, 90f, 200f, 50f);
		ref Rect reference143 = ref InputBox[1];
		reference143 = new Rect(450f, 90f, 200f, 50f);
		ref Rect reference144 = ref InputBox[2];
		reference144 = new Rect(250f, 88f, 22f, 21f);
		ref Rect reference145 = ref InputBox[3];
		reference145 = new Rect(310f, 88f, 22f, 21f);
		ref Rect reference146 = ref InputBox[4];
		reference146 = new Rect(680f, 90f, 170f, 16f);
		ref Rect reference147 = ref InputBox[5];
		reference147 = new Rect(655f, 70f, 50f, 50f);
		ref Rect reference148 = ref InputBox[6];
		reference148 = new Rect(680f, 85f, 170f, 16f);
		ref Rect reference149 = ref InputBox[7];
		reference149 = new Rect(855f, 70f, 50f, 50f);
		ref Rect reference150 = ref KeyMapBox[0];
		reference150 = new Rect(30f, 210f, 800f, 50f);
		ref Rect reference151 = ref KeyMapBox[1];
		reference151 = new Rect(25f, 230f, 900f, 260f);
		ref Rect reference152 = ref KeyWrapBox[0];
		reference152 = new Rect(10f, 12f, 130f, 303f);
		ref Rect reference153 = ref KeyWrapBox[1];
		reference153 = new Rect(10f, 340f, 130f, 203f);
		ref Rect reference154 = ref KeyWrapBox[2];
		reference154 = new Rect(10f, 575f, 100f, 240f);
		ref Rect reference155 = ref KeyWrapBox[3];
		reference155 = new Rect(10f, 835f, 100f, 270f);
		ref Rect reference156 = ref KeyWrapBox[4];
		reference156 = new Rect(10f, 12f, 169f, 36f);
		ref Rect reference157 = ref KeyWrapBox[5];
		reference157 = new Rect(10f, 340f, 169f, 36f);
		ref Rect reference158 = ref KeyWrapBox[6];
		reference158 = new Rect(10f, 575f, 139f, 36f);
		ref Rect reference159 = ref KeyWrapBox[7];
		reference159 = new Rect(10f, 835f, 139f, 36f);
		ref Rect reference160 = ref KeyWrapBox[8];
		reference160 = new Rect(10f, 35f, 900f, 280f);
		ref Rect reference161 = ref KeyWrapBox[9];
		reference161 = new Rect(10f, 363f, 900f, 180f);
		ref Rect reference162 = ref KeyWrapBox[10];
		reference162 = new Rect(10f, 595f, 870f, 220f);
		ref Rect reference163 = ref KeyWrapBox[11];
		reference163 = new Rect(10f, 855f, 870f, 280f);
		arrayFrameFunc[0] = OnGraphic;
		arrayFrameFunc[1] = OnGameUI;
		arrayFrameFunc[2] = OnSocial;
		arrayFrameFunc[3] = OnKeyMapping;
		KeyWrapTitleStr[0] = TextManager.GetStr("MOVEMENT");
		KeyWrapTitleStr[1] = TextManager.GetStr("INTERFACE");
		KeyWrapTitleStr[2] = TextManager.GetStr("CAMERA");
		KeyWrapTitleStr[3] = TextManager.GetStr("COMBAT");
		tabName[0] = "   " + TextManager.GetStr("GRAPHICS & SOUND");
		tabName[1] = TextManager.GetStr("GAME UI");
		tabName[2] = TextManager.GetStr("SOCIAL");
		tabName[3] = TextManager.GetStr("CONTROLS") + "   ";
		ref Rect reference164 = ref KeyWrapTitle[0];
		reference164 = new Rect(20f, 20f, 200f, 50f);
		ref Rect reference165 = ref KeyWrapTitle[1];
		reference165 = new Rect(20f, 349f, 200f, 50f);
		ref Rect reference166 = ref KeyWrapTitle[2];
		reference166 = new Rect(20f, 584f, 200f, 50f);
		ref Rect reference167 = ref KeyWrapTitle[3];
		reference167 = new Rect(20f, 844f, 200f, 50f);
		m_iBlockedIndex = -1;
		KeyMapStr = TextManager.GetStr("DYNAMIC FEEDBACK FPO  Select the key or button to map to") + " ";
	}

	private void InitMode(cnEvent myevent)
	{
		cnOption.graphicOption.bWindow = !Screen.fullScreen;
		cnOption.Save();
		bApply = true;
		bCursor = Screen.lockCursor;
		Screen.lockCursor = false;
		cnOption.Push();
		if (backFillImage == null)
		{
			backFillImage = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
	}

	public void FreeAssets()
	{
		if (backFillImage != null)
		{
			backFillImage = null;
		}
		DongLoader.GabageCollect();
		Logger.Log("cnOptionMode Gabage Collect");
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	public void ReceivePacket(cnEvent myevent)
	{
		csSocketData csSocketData2 = (csSocketData)myevent[0];
		if (csSocketData2 != null)
		{
		}
	}

	private void Exit()
	{
		Screen.lockCursor = bCursor;
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		FreeAssets();
	}

	private void OnCancel()
	{
		if (bApply)
		{
			OnSave();
			return;
		}
		cnOption.Pop();
		cnOption.Apply();
		ConfigurableInput.LoadMappings();
		Exit();
	}

	private void OnApply()
	{
		bApply = true;
		ConfigurableInput.WriteMappings();
		cnOption.Apply();
		SoundUtil.Playsound("Action_Sucess");
	}

	private void OnSave()
	{
		ConfigurableInput.WriteMappings();
		cnOption.Apply();
		Exit();
		SoundUtil.Playsound("Action_Sucess");
	}

	private void OnGUI()
	{
		Vector2 scale = new Vector2(Mathf.Clamp01((float)Screen.width / 1020f), Mathf.Clamp01((float)Screen.height / 638f));
		Vector2 vector = new Vector2(Screen.width, Screen.height);
		Vector2 pivotPoint = vector * 0.5f;
		GUIUtility.ScaleAroundPivot(scale, pivotPoint);
		GUI.skin = pMenuSkin;
		GUI.depth = 9;
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, backFillImage, ScaleMode.ScaleToFit);
		bool flag = true;
		if (cnSystemMessageManager.IsSysPopUp() || LPDownFlag[0] || LPDownFlag[1] || LPDownFlag[2] || LPDownFlag[3] || GameFrame.bHelp || PadFlag)
		{
			GUI.enabled = false;
			flag = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.depth = 12;
		GUI.skin = pMenuSkin;
		Rect windowRect = WindowRect;
		windowRect.x = ((float)Screen.width - windowRect.width) / 2f;
		windowRect.y = ((float)Screen.height - windowRect.height) / 2f;
		GUI.BeginGroup(windowRect);
		GUI.Box(WindowRect, "", GUI.skin.GetStyle("Window"));
		for (int i = 0; i < 4; i++)
		{
			if (GUIToggle(NameRect[i], bTabEnable[i], tabName[i], GUI.skin.GetStyle(Names[i])))
			{
				iSelectTab = i;
				for (int j = 0; j < 4; j++)
				{
					bTabEnable[j] = false;
				}
				bTabEnable[i] = true;
			}
		}
		GUI.changed = false;
		GUI.Box(FrameRect, "");
		windowRect = FrameRect;
		windowRect.x += 10f;
		windowRect.width -= 20f;
		windowRect.y += 10f;
		windowRect.height -= 20f;
		GUI.BeginGroup(windowRect);
		arrayFrameFunc[iSelectTab]();
		GUI.EndGroup();
		if (cnSystemMessageManager.IsSysPopUp() || LPDownFlag[0] || LPDownFlag[1] || LPDownFlag[2] || LPDownFlag[3] || GameFrame.bHelp || PadFlag)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		for (int k = 0; k < 4; k++)
		{
			if (bTabEnable[k])
			{
				GUI.Box(SelRect[k], tabName[k], GUI.skin.GetStyle(Names[k] + "_sel"));
			}
		}
		if (GUI.changed && bApply)
		{
			bApply = false;
		}
		if (GUI.Button(ExitButton, "", mInventoryManagerScript.FFGuiSkin.GetStyle("closebut")))
		{
			OnCancel();
			SoundUtil.ButtonSound();
		}
		bool flag2 = GUI.enabled;
		if (bApply)
		{
			GUI.enabled = false;
		}
		if (GUI.Button(ApplyRect, TextManager.GetStr("APPLY CHANGE"), "keybutton"))
		{
			OnApply();
			SoundUtil.ButtonSound();
		}
		GUI.enabled = flag2;
		if (GUI.Button(SaveRect, TextManager.GetStr("SAVE AND EXIT"), "keybutton"))
		{
			OnSave();
			SoundUtil.ButtonSound();
		}
		if (iSelectTab == 4 && GUI.Button(ResetRect, TextManager.GetStr("RESET TO DEFAULT")))
		{
			ConfigurableInput.ResetMappings();
			SoundUtil.ButtonSound();
		}
		GUI.EndGroup();
	}

	private bool GUILayoutToggle(bool bFlag, string name)
	{
		bool flag = GUILayout.Toggle(bFlag, name);
		if (flag != bFlag)
		{
			SoundUtil.ButtonSound();
		}
		return flag;
	}

	private bool GUILayoutToggle(bool bFlag, string name, params GUILayoutOption[] options)
	{
		bool flag = GUILayout.Toggle(bFlag, name, options);
		if (flag != bFlag)
		{
			SoundUtil.ButtonSound();
		}
		return flag;
	}

	private bool GUIToggle(Rect rt, bool bFlag, string str, GUIStyle style)
	{
		bool flag = GUI.Toggle(rt, bFlag, str, style);
		if (flag != bFlag)
		{
			SoundUtil.ButtonSound();
		}
		return flag;
	}

	private int RadioButton(Rect r1, Rect r2, bool bFlag, string str1, string str2)
	{
		int num = -1;
		int num2 = -1;
		if (GUI.Button(r1, "", pMenuSkin.GetStyle("toggle")))
		{
			num = 1;
			num2 = 1;
		}
		if (GUI.Button(r2, "", pMenuSkin.GetStyle("toggle")))
		{
			num = 0;
			num2 = 0;
		}
		num = (bFlag ? 1 : 0);
		Rect position = r1;
		Rect position2 = r2;
		position.x += 30f;
		GUI.Label(position, str1);
		position2.x += 30f;
		GUI.Label(position2, str2);
		switch (num)
		{
		case 1:
			GUI.Label(position, str1, pMenuSkin.GetStyle("whitelabel"));
			GUI.DrawTexture(r1, ChkTex2);
			GUI.DrawTexture(r2, ChkTex1);
			break;
		case 0:
			GUI.Label(position2, str2, pMenuSkin.GetStyle("whitelabel"));
			GUI.DrawTexture(r2, ChkTex2);
			GUI.DrawTexture(r1, ChkTex1);
			break;
		}
		if (num2 > -1 && num2 != num)
		{
			bApply = false;
		}
		return num2;
	}

	private int RadioButton(Rect r1, Rect r2, bool bFlag)
	{
		return RadioButton(r1, r2, bFlag, TextManager.GetStr("On"), TextManager.GetStr("Off"));
	}

	private void OnKeyMapping()
	{
		m_iBlockedIndex = -1;
		if (config != -1)
		{
			GUI.enabled = false;
		}
		GUI.DrawTexture(DisplayBox[0], SkyTex);
		for (int i = 1; i < 4; i += 2)
		{
			DisplayBox[i].height -= iDiff;
		}
		GUI.Label(DisplayBox[3], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(DisplayBox[1], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(DisplayBox[2], "", pMenuSkin.GetStyle("darkbox2_inter"));
		for (int j = 1; j < 4; j += 2)
		{
			DisplayBox[j].height += iDiff;
		}
		Rect position = Box[12];
		position.width = 200f;
		GUI.Label(position, TextManager.GetStr("INPUT CONTROLS"), pMenuSkin.GetStyle("titlefont"));
		if (GUI.Button(DisplayBox[7], TextManager.GetStr("DEFAULT INPUT CONTROLS")))
		{
			ConfigurableInput.ResetInputControl();
			SoundUtil.ButtonSound();
		}
		GUI.Label(InputBox[0], TextManager.GetStr("INVERT CAMERA Y-AXIS") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(InputBox[1], TextManager.GetStr("CAMERA SENSITIVITY") + ":", pMenuSkin.GetStyle("smallfont"));
		bool axisFlip = ConfigurableInput.GetAxisFlip(ConfigurableInput.Axis.CameraY);
		int num = RadioButton(InputBox[2], InputBox[3], axisFlip, TextManager.GetStr("Yes"), TextManager.GetStr("No"));
		if (num != -1)
		{
			ConfigurableInput.SetAxisFlip(ConfigurableInput.Axis.CameraY, num > 0);
		}
		GUI.DrawTexture(InputBox[4], ProTex);
		GUI.Label(InputBox[5], TextManager.GetStr("Low"));
		ConfigurableInput.CameraSensitivity = GUI.HorizontalSlider(InputBox[6], ConfigurableInput.CameraSensitivity, 1f, 10f);
		GUI.Label(InputBox[7], TextManager.GetStr("High"));
		Rect[] array = new Rect[6];
		for (int k = 0; k < 6; k++)
		{
			ref Rect reference = ref array[k];
			reference = ChatBox[k];
			array[k].y -= iDiff;
			if (k % 2 > 0 && k != 5)
			{
				array[k].height += iDiff;
			}
		}
		GUI.DrawTexture(array[0], SkyTex);
		array[3].x -= 100f;
		array[3].width += 100f;
		GUI.Label(array[3], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(array[1], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(array[2], "", pMenuSkin.GetStyle("darkbox2_inter"));
		GUI.Label(array[4], TextManager.GetStr("KEY MAPPING"), pMenuSkin.GetStyle("titlefont"));
		if (GUI.Button(array[5], TextManager.GetStr("DEFAULT KEY MAPPING")))
		{
			ConfigurableInput.ResetMappings();
			SoundUtil.ButtonSound();
		}
		GUI.color = Color.yellow;
		GUI.Label(KeyMapBox[0], KeyMapTmp, pMenuSkin.GetStyle("warnlabel"));
		GUI.color = Color.white;
		GUI.Label(KeyMapBox[1], "", pMenuSkin.GetStyle("textfield"));
		Rect screenRect = KeyMapBox[1];
		screenRect.x += 5f;
		screenRect.width -= 10f;
		screenRect.y += 5f;
		screenRect.height -= 10f;
		GUILayout.BeginArea(screenRect);
		scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Width(screenRect.width - 5f), GUILayout.Height(screenRect.height));
		OnKeyMapping2();
		GUILayout.EndScrollView();
		GUILayout.EndArea();
		if (GUI.Button(PadBox, ConfigurableInput.PadName[ConfigurableInput.iJoyType], pMenuSkin.GetStyle("pulldown")))
		{
			PadFlag = true;
			SoundUtil.ButtonSound();
		}
		if (cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.Label(PadTitle, TextManager.GetStr("Choice Gamepad") + " :", pMenuSkin.GetStyle("bigfont14"));
		if (PadFlag)
		{
			Rect position2 = new Rect(PadBox.x, PadBox.y, 200f, 100f);
			GUI.Box(position2, "", pMenuSkin.GetStyle("downbox"));
			Rect position3 = new Rect(PadBox.x, PadBox.y + 30f, 200f, 20f);
			if (GUI.Button(position3, ConfigurableInput.PadName[0], pMenuSkin.GetStyle("itemsel")))
			{
				ConfigurableInput.iJoyType = 0;
				PadFlag = false;
			}
			Rect position4 = new Rect(PadBox.x, PadBox.y + 50f, 200f, 20f);
			if (GUI.Button(position4, ConfigurableInput.PadName[1], pMenuSkin.GetStyle("itemsel")))
			{
				ConfigurableInput.iJoyType = 1;
				PadFlag = false;
			}
			Rect position5 = new Rect(PadBox.x, PadBox.y + 70f, 200f, 20f);
			if (GUI.Button(position5, ConfigurableInput.PadName[2], pMenuSkin.GetStyle("itemsel")))
			{
				ConfigurableInput.iJoyType = 2;
				PadFlag = false;
			}
			GUI.Box(PadBox, ConfigurableInput.PadName[ConfigurableInput.iJoyType], pMenuSkin.GetStyle("pulldown"));
			if (!PadFlag)
			{
				bApply = false;
				ConfigurableInput.ResetPadMap();
				SoundUtil.ButtonSound();
			}
		}
	}

	private void OnKeyMapping2()
	{
		for (int i = 0; i < 4; i++)
		{
			GUI.Label(KeyWrapBox[i + 4], "", pMenuSkin.GetStyle("darkbox_inter"));
			GUI.Label(KeyWrapBox[i + 8], "", pMenuSkin.GetStyle("darkboxside"));
			Color color = new Color(0.2f, 0.6f, 0.8f);
			GUI.color = color;
			GUI.Label(KeyWrapTitle[i], KeyWrapTitleStr[i], pMenuSkin.GetStyle("titlefont"));
			GUI.color = Color.white;
		}
		GUILayout.Space(15f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(iDiff2);
		GUILayout.Label(TextManager.GetStr("Setting") + " 1");
		GUILayout.Space(iDiff3);
		GUILayout.Label(TextManager.GetStr("Setting") + " 2");
		GUILayout.Space(iDiff3);
		GUILayout.Label(TextManager.GetStr("Setting") + " 3");
		GUILayout.EndHorizontal();
		GUILayout.Space(15f);
		DrawInputLine(TextManager.GetStr("Forward"), ConfigurableInput.Key.Up);
		DrawInputLine(TextManager.GetStr("Backward"), ConfigurableInput.Key.Down);
		DrawInputLine(TextManager.GetStr("Turn Right"), ConfigurableInput.Key.RightTurn);
		DrawInputLine(TextManager.GetStr("Turn Left"), ConfigurableInput.Key.LeftTurn);
		DrawInputLine(TextManager.GetStr("Sidestep Right"), ConfigurableInput.Key.Right);
		DrawInputLine(TextManager.GetStr("Sidestep Left"), ConfigurableInput.Key.Left);
		DrawInputLine(TextManager.GetStr("Jump"), ConfigurableInput.Key.Jump);
		DrawInputLine(TextManager.GetStr("Autorun"), ConfigurableInput.Key.AutoRun);
		GUILayout.Space(25f);
		Rect position = new Rect(0f, 320f, WindowRect.width - 70f, 260f);
		GUI.Box(position, "", GUI.skin.GetStyle("Window"));
		GUILayout.Space(15f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(iDiff2);
		GUILayout.Label(TextManager.GetStr("Setting") + " 1");
		GUILayout.Space(iDiff3);
		GUILayout.Label(TextManager.GetStr("Setting") + " 2");
		GUILayout.Space(iDiff3);
		GUILayout.Label(TextManager.GetStr("Setting") + " 3");
		GUILayout.EndHorizontal();
		GUILayout.Space(15f);
		DrawInputLine(TextManager.GetStr("Nano Com"), ConfigurableInput.Key.Menu);
		DrawInputLine(TextManager.GetStr("My Stuff"), ConfigurableInput.Key.Inventory);
		DrawInputLine(TextManager.GetStr("Journal"), ConfigurableInput.Key.Journal);
		DrawInputLine(TextManager.GetStr("E-Mail"), ConfigurableInput.Key.QEmailBox);
		DrawInputLine(TextManager.GetStr("Map"), ConfigurableInput.Key.WorldMap);
		GUILayout.Space(25f);
		Rect position2 = new Rect(0f, 600f, WindowRect.width - 70f, 260f);
		GUI.Box(position2, "", GUI.skin.GetStyle("Window"));
		GUILayout.Space(15f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(iDiff2);
		GUILayout.Label(TextManager.GetStr("Setting") + " 1");
		GUILayout.Space(iDiff3);
		GUILayout.Label(TextManager.GetStr("Setting") + " 2");
		GUILayout.Space(iDiff3);
		GUILayout.Label(TextManager.GetStr("Setting") + " 3");
		GUILayout.EndHorizontal();
		GUILayout.Space(15f);
		DrawInputLine(TextManager.GetStr("Camera Up"), ConfigurableInput.Key.CameraUp);
		DrawInputLine(TextManager.GetStr("Camera Down"), ConfigurableInput.Key.CameraDown);
		DrawInputLine(TextManager.GetStr("Camera Left"), ConfigurableInput.Key.CameraLeft);
		DrawInputLine(TextManager.GetStr("Camera Right"), ConfigurableInput.Key.CameraRight);
		DrawInputLine(TextManager.GetStr("Zoom In"), ConfigurableInput.Key.ZoomIn);
		DrawInputLine(TextManager.GetStr("Zoom Out"), ConfigurableInput.Key.ZoomOut);
		GUILayout.Space(25f);
		Rect position3 = new Rect(0f, 880f, WindowRect.width - 70f, 260f);
		GUI.Box(position3, "", GUI.skin.GetStyle("Window"));
		GUILayout.Space(15f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(iDiff2);
		GUILayout.Label(TextManager.GetStr("Setting") + " 1");
		GUILayout.Space(iDiff3);
		GUILayout.Label(TextManager.GetStr("Setting") + " 2");
		GUILayout.Space(iDiff3);
		GUILayout.Label(TextManager.GetStr("Setting") + " 3");
		GUILayout.EndHorizontal();
		GUILayout.Space(15f);
		DrawInputLine(TextManager.GetStr("Attack/Use Target"), ConfigurableInput.Key.Fire1);
		DrawInputLine(TextManager.GetStr("Switch Weapon"), ConfigurableInput.Key.WpnChange);
		DrawInputLine(TextManager.GetStr("Nano Power"), ConfigurableInput.Key.Fire2);
		DrawInputLine(TextManager.GetStr("Nano Boost"), ConfigurableInput.Key.NanoCharge);
		DrawInputLine(TextManager.GetStr("Summon Nano") + " #1", ConfigurableInput.Key.Nano1);
		DrawInputLine(TextManager.GetStr("Summon Nano") + " #2", ConfigurableInput.Key.Nano2);
		DrawInputLine(TextManager.GetStr("Summon Nano") + " #3", ConfigurableInput.Key.Nano3);
		DrawInputLine(TextManager.GetStr("Vehicle"), ConfigurableInput.Key.VehicleToggle);
		GUILayout.Space(25f);
		if (GUI.changed)
		{
			changeTime = Time.time;
		}
		if (config != -1)
		{
			GUI.enabled = true;
		}
	}

	private void OnGameUI()
	{
		m_iBlockedIndex = -1;
		GUI.DrawTexture(DisplayBox[0], SkyTex);
		GUI.Label(DisplayBox[3], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(DisplayBox[1], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(DisplayBox[2], "", pMenuSkin.GetStyle("darkbox2_inter"));
		GUI.Label(DisplayBox[5], "", pMenuSkin.GetStyle("darkbox_inter"));
		GUI.Label(DisplayBox[6], "", pMenuSkin.GetStyle("darkboxside"));
		Rect position = Box[12];
		position.width = 200f;
		GUI.Label(position, TextManager.GetStr("DISPLAY ELEMENTS"), pMenuSkin.GetStyle("titlefont"));
		int num = RadioButton(DisplayRadioBox[0], DisplayRadioBox[1], cnOption.displayOption.bMyName);
		if (num != -1)
		{
			cnOption.displayOption.bMyName = num > 0;
		}
		num = RadioButton(DisplayRadioBox[2], DisplayRadioBox[3], cnOption.displayOption.bOtherName);
		if (num != -1)
		{
			cnOption.displayOption.bOtherName = num > 0;
		}
		num = RadioButton(DisplayRadioBox[4], DisplayRadioBox[5], cnOption.displayOption.bGroupName);
		if (num != -1)
		{
			cnOption.displayOption.bGroupName = num > 0;
		}
		num = RadioButton(DisplayRadioBox[6], DisplayRadioBox[7], cnOption.displayOption.bNpcName);
		if (num != -1)
		{
			cnOption.displayOption.bNpcName = num > 0;
		}
		num = RadioButton(DisplayRadioBox[8], DisplayRadioBox[9], cnOption.displayOption.bMonsterName);
		if (num != -1)
		{
			cnOption.displayOption.bMonsterName = num > 0;
		}
		num = RadioButton(DisplayRadioBox[10], DisplayRadioBox[11], cnOption.displayOption.bFloatNumber);
		if (num != -1)
		{
			cnOption.displayOption.bFloatNumber = num > 0;
		}
		num = RadioButton(DisplayRadioBox[12], DisplayRadioBox[13], cnOption.displayOption.bBaloonChat);
		if (num != -1)
		{
			cnOption.displayOption.bBaloonChat = num > 0;
		}
		num = RadioButton(DisplayRadioBox[14], DisplayRadioBox[15], cnOption.displayOption.bCurrentObjective);
		if (num != -1)
		{
			cnOption.displayOption.bCurrentObjective = num > 0;
		}
		num = RadioButton(DisplayRadioBox[16], DisplayRadioBox[17], cnOption.displayOption.bWayPoint);
		if (num != -1)
		{
			cnOption.displayOption.bWayPoint = num > 0;
		}
		num = RadioButton(DisplayRadioBox[18], DisplayRadioBox[19], cnOption.displayOption.bGameHint);
		if (num != -1)
		{
			cnOption.displayOption.bGameHint = num > 0;
		}
		num = RadioButton(DisplayRadioBox[20], DisplayRadioBox[21], cnOption.displayOption.bEventMessage1);
		if (num != -1)
		{
			cnOption.displayOption.bEventMessage1 = num > 0;
		}
		num = RadioButton(DisplayRadioBox[22], DisplayRadioBox[23], cnOption.displayOption.bEventMessage2);
		if (num != -1)
		{
			cnOption.displayOption.bEventMessage2 = num > 0;
		}
		GUI.Label(DisplayName[0], TextManager.GetStr("MY NAME") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[1], TextManager.GetStr("OTHER PLAYER NAMES") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[2], TextManager.GetStr("GROUP MEMBER NAMES") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[3], TextManager.GetStr("NPC NAMES") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[4], TextManager.GetStr("MONSTER NAMES") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[5], TextManager.GetStr("DAMAGE NUMBERS") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[6], TextManager.GetStr("BALLOON CHAT") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[7], TextManager.GetStr("CURRENT TASK DISPLAY") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[8], TextManager.GetStr("IN-GAME WAYPOINTS") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[9], TextManager.GetStr("COMPUTRESS HINTS") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[10], TextManager.GetStr("NPC MESSAGES IN CHAT WINDOW") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(DisplayName[11], TextManager.GetStr("COMBAT IN CHAT WINDOW") + ":", pMenuSkin.GetStyle("smallfont"));
		if (GUI.Button(DisplayBox[7], TextManager.GetStr("DEFAULT DISPLAY ELEMENTS")))
		{
			cnOption.displayOption.Default();
			SoundUtil.ButtonSound();
		}
		GUI.Label(DisplayBox[8], TextManager.GetStr("FLOATING DISPLAY"), pMenuSkin.GetStyle("smallcyan"));
		GUI.DrawTexture(ChatBox[0], SkyTex);
		GUI.Label(ChatBox[3], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(ChatBox[1], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(ChatBox[2], "", pMenuSkin.GetStyle("darkbox2_inter"));
		GUI.Label(ChatBox[4], TextManager.GetStr("CHAT TEXT COLORS"), pMenuSkin.GetStyle("titlefont"));
		if (GUI.Button(ChatBox[5], TextManager.GetStr("DEFAULT TEXT COLORS")))
		{
			cnOption.textOption.Default();
			SoundUtil.ButtonSound();
		}
		GUI.DrawTexture(ChatBox[6], ChatColorBox);
		GUI.DrawTexture(ChatBox[7], ChatColorBox);
		GUI.DrawTexture(ChatBox[8], ChatColorBox);
		GUI.Label(ChatBox[9], TextManager.GetStr("GENERAL CHAT"), pMenuSkin.GetStyle("smallcyan"));
		GUI.Label(ChatBox[10], TextManager.GetStr("GROUP CHAT"), pMenuSkin.GetStyle("smallcyan"));
		GUI.Label(ChatBox[11], TextManager.GetStr("BUDDY CHAT"), pMenuSkin.GetStyle("smallcyan"));
		for (int i = 0; i < 3; i++)
		{
			Rect colorBox = ColorBox;
			colorBox.y += (colorBox.height + (float)offset_y2) * (float)i;
			for (int j = 0; j < 6; j++)
			{
				Rect position2 = colorBox;
				position2.x += (position2.width + (float)offset_x2) * (float)j;
				GUI.color = cnOption.arrayColor[i * 6 + j];
				GUI.DrawTexture(position2, ChatColorBox2);
				Rect position3 = new Rect(position2.x + 3f, position2.y - 3f, position2.width, position2.height);
				if (GUI.Button(position3, "Aa", "whitelabel"))
				{
					cnOption.textOption.iGeneral = i * 6 + j;
				}
			}
		}
		for (int k = 0; k < 3; k++)
		{
			Rect colorBox2 = ColorBox;
			colorBox2.x += offset_dist;
			colorBox2.y += (colorBox2.height + (float)offset_y2) * (float)k;
			for (int l = 0; l < 6; l++)
			{
				Rect position4 = colorBox2;
				position4.x += (position4.width + (float)offset_x2) * (float)l;
				GUI.color = cnOption.arrayColor[k * 6 + l];
				GUI.DrawTexture(position4, ChatColorBox2);
				Rect position5 = new Rect(position4.x + 3f, position4.y - 3f, position4.width, position4.height);
				if (GUI.Button(position5, "Aa", "whitelabel"))
				{
					cnOption.textOption.iGroup = k * 6 + l;
				}
			}
		}
		for (int m = 0; m < 3; m++)
		{
			Rect colorBox3 = ColorBox;
			colorBox3.x += offset_dist * 2;
			colorBox3.y += (colorBox3.height + (float)offset_y2) * (float)m;
			for (int n = 0; n < 6; n++)
			{
				Rect position6 = colorBox3;
				position6.x += (position6.width + (float)offset_x2) * (float)n;
				GUI.color = cnOption.arrayColor[m * 6 + n];
				GUI.DrawTexture(position6, ChatColorBox2);
				Rect position7 = new Rect(position6.x + 3f, position6.y - 3f, position6.width, position6.height);
				if (GUI.Button(position7, "Aa", "whitelabel"))
				{
					cnOption.textOption.iBuddy = m * 6 + n;
				}
			}
		}
		GUI.color = Color.white;
		int num2 = cnOption.textOption.iGeneral / 6;
		int num3 = cnOption.textOption.iGeneral % 6;
		Rect colorBox4 = ColorBox;
		colorBox4.y += (colorBox4.height + (float)offset_y2) * (float)num2;
		Rect rect = colorBox4;
		rect.x += (rect.width + (float)offset_x2) * (float)num3;
		CBoxSel[0] = rect;
		int num4 = cnOption.textOption.iGroup / 6;
		int num5 = cnOption.textOption.iGroup % 6;
		Rect colorBox5 = ColorBox;
		colorBox5.x += offset_dist;
		colorBox5.y += (colorBox5.height + (float)offset_y2) * (float)num4;
		Rect rect2 = colorBox5;
		rect2.x += (rect2.width + (float)offset_x2) * (float)num5;
		CBoxSel[1] = rect2;
		int num6 = cnOption.textOption.iBuddy / 6;
		int num7 = cnOption.textOption.iBuddy % 6;
		Rect colorBox6 = ColorBox;
		colorBox6.x += offset_dist * 2;
		colorBox6.y += (colorBox6.height + (float)offset_y2) * (float)num6;
		Rect rect3 = colorBox6;
		rect3.x += (rect3.width + (float)offset_x2) * (float)num7;
		CBoxSel[2] = rect3;
		for (int num8 = 0; num8 < 3; num8++)
		{
			Rect position8 = CBoxSel[num8];
			float width = (position8.height = 24f);
			position8.width = width;
			position8.x -= 2f;
			position8.y -= 2f;
			GUI.DrawTexture(position8, ChatColorSel);
		}
	}

	private void OnGraphic()
	{
		m_iBlockedIndex = -1;
		bool changed = GUI.changed;
		GUI.changed = false;
		GUI.DrawTexture(LeftSky, SkyTex);
		GUI.Label(Box[5], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(Box[3], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(Box[4], "", pMenuSkin.GetStyle("darkbox2_inter"));
		GUI.Label(Box[1], "", pMenuSkin.GetStyle("darkbox_inter"));
		GUI.Label(Box[2], "", pMenuSkin.GetStyle("darkboxside"));
		GUI.Label(Box[12], TextManager.GetStr("GRAPHICS"), pMenuSkin.GetStyle("titlefont"));
		GUI.Label(Box[16], TextManager.GetStr("SCREEN MODE") + ":", pMenuSkin.GetStyle("bigfont14"));
		GUI.Label(Box[17], TextManager.GetStr("DETAIL LEVEL") + ":", pMenuSkin.GetStyle("bigfont14"));
		GUI.Label(Box[18], TextManager.GetStr("VISIBILITY") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(Box[19], TextManager.GetStr("PARTICLE EFFECT DENSITY") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(LProBox[0], TextManager.GetStr("Near"));
		GUI.DrawTexture(LProBox[1], ProTex);
		cnOption.graphicOption.SetVisibility(GUI.HorizontalSlider(LProBox[2], cnOption.graphicOption.fVisibility, 0f, 1f));
		GUI.Label(LProBox[3], TextManager.GetStr("Far"));
		GUI.Label(LProBox[4], TextManager.GetStr("Low"));
		GUI.DrawTexture(LProBox[5], ProTex);
		cnOption.graphicOption.SetParticleEffectDensity(Mathf.RoundToInt(GUI.HorizontalSlider(LProBox[6], cnOption.graphicOption.iParticleEffect, 0f, 3f)));
		GUI.Label(LProBox[7], TextManager.GetStr("High"));
		GUI.Label(Box[20], TextManager.GetStr("TOON SHADING") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(Box[21], TextManager.GetStr("GLOW") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(Box[22], TextManager.GetStr("ANISOTROPIC FILTERING") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(Box[23], TextManager.GetStr("SOFT VEGETATION") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(Box[24], TextManager.GetStr("OBJECT FADING") + ":", pMenuSkin.GetStyle("smallfont"));
		int num = RadioButton(LRadioBox[0], LRadioBox[1], cnOption.graphicOption.bToonShading);
		if (num != -1)
		{
			cnOption.graphicOption.SetToonShading(num > 0);
		}
		num = RadioButton(LRadioBox[2], LRadioBox[3], cnOption.graphicOption.bGlow);
		if (num != -1)
		{
			cnOption.graphicOption.SetGlow(num > 0);
		}
		num = RadioButton(LRadioBox[4], LRadioBox[5], cnOption.graphicOption.bAnisotropicFiltering);
		if (num != -1)
		{
			cnOption.graphicOption.SetAnisotropicFiltering(num > 0);
		}
		num = RadioButton(LRadioBox[6], LRadioBox[7], cnOption.graphicOption.bSoftVegetation);
		if (num != -1)
		{
			cnOption.graphicOption.SetSoftVegetation(num > 0);
		}
		num = RadioButton(LRadioBox[8], LRadioBox[9], cnOption.graphicOption.bFade);
		if (num != -1)
		{
			cnOption.graphicOption.SetFade(num > 0);
		}
		GUI.Label(Box[25], TextManager.GetStr("SHADOWS") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(Box[26], TextManager.GetStr("TEXTURE QUALITY") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(Box[32], TextManager.GetStr("CUSTOM DETAIL LEVEL"), pMenuSkin.GetStyle("smallcyan"));
		if (GUI.Button(Box[14], TextManager.GetStr("DEFAULT GRAPHICS")))
		{
			cnOption.graphicOption.Default();
			SoundUtil.ButtonSound();
		}
		string text = ((!cnOption.graphicOption.bWindow) ? (cnOption.graphicOption.iScreenWidth + "X" + cnOption.graphicOption.iScreenHeight) : TextManager.GetStr("Browser"));
		if (GUI.Button(LPDownBox[0], text, pMenuSkin.GetStyle("pulldown")))
		{
			for (int i = 0; i < 4; i++)
			{
				LPDownFlag[i] = false;
			}
			LPDownFlag[0] = true;
			SoundUtil.ButtonSound();
		}
		if (GUI.Button(LPDownBox[1], cnOption.graphicOption.eDetailLevel.ToString(), pMenuSkin.GetStyle("pulldown")))
		{
			for (int j = 0; j < 4; j++)
			{
				LPDownFlag[j] = false;
			}
			LPDownFlag[1] = true;
			SoundUtil.ButtonSound();
		}
		if (GUI.Button(LPDownBox[2], cnOption.graphicOption.eShadowDetail.ToString(), pMenuSkin.GetStyle("pulldown")))
		{
			for (int k = 0; k < 4; k++)
			{
				LPDownFlag[k] = false;
			}
			LPDownFlag[2] = true;
			SoundUtil.ButtonSound();
		}
		if (GUI.Button(LPDownBox[3], cnOption.graphicOption.eTextureQuality.ToString(), pMenuSkin.GetStyle("pulldown")))
		{
			for (int l = 0; l < 4; l++)
			{
				LPDownFlag[l] = false;
			}
			LPDownFlag[3] = true;
			SoundUtil.ButtonSound();
		}
		GUI.DrawTexture(RightSky, SkyTex);
		GUI.Label(Box[11], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(Box[9], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(Box[10], "", pMenuSkin.GetStyle("darkbox2_inter"));
		GUI.Label(Box[7], "", pMenuSkin.GetStyle("darkbox_inter"));
		GUI.Label(Box[8], "", pMenuSkin.GetStyle("darkboxside"));
		GUI.Label(Box[13], TextManager.GetStr("SOUND"), pMenuSkin.GetStyle("titlefont"));
		GUI.Label(Box[27], TextManager.GetStr("MASTER VOLUME") + ":", pMenuSkin.GetStyle("bigfont14"));
		GUI.Label(Box[28], TextManager.GetStr("SOUND EFFECT VOLUME") + ":", pMenuSkin.GetStyle("bigfont14"));
		GUI.Label(Box[29], TextManager.GetStr("VOICE VOLUME") + ":", pMenuSkin.GetStyle("bigfont14"));
		GUI.Label(Box[30], TextManager.GetStr("AMBIENT VOLUME") + ":", pMenuSkin.GetStyle("bigfont14"));
		GUI.Label(Box[31], TextManager.GetStr("MUSIC VOLUME") + ":", pMenuSkin.GetStyle("bigfont14"));
		GUI.Label(Box[33], TextManager.GetStr("CUSTOM VOLUME"), pMenuSkin.GetStyle("smallcyan"));
		if (GUI.Button(Box[15], TextManager.GetStr("DEFAULT SOUND")))
		{
			cnOption.soundOption.Default();
			SoundUtil.ButtonSound();
		}
		num = RadioButton(RRadioBox[0], RRadioBox[1], cnOption.soundOption.bMasterVolume);
		if (num != -1)
		{
			cnOption.soundOption.bMasterVolume = num > 0;
		}
		num = RadioButton(RRadioBox[2], RRadioBox[3], cnOption.soundOption.bSFXVolume);
		if (num != -1)
		{
			cnOption.soundOption.bSFXVolume = num > 0;
		}
		num = RadioButton(RRadioBox[4], RRadioBox[5], cnOption.soundOption.bVOVolume);
		if (num != -1)
		{
			cnOption.soundOption.bVOVolume = num > 0;
		}
		num = RadioButton(RRadioBox[6], RRadioBox[7], cnOption.soundOption.bAmbientVolume);
		if (num != -1)
		{
			cnOption.soundOption.bAmbientVolume = num > 0;
		}
		num = RadioButton(RRadioBox[8], RRadioBox[9], cnOption.soundOption.bMusicVolume);
		if (num != -1)
		{
			cnOption.soundOption.bMusicVolume = num > 0;
		}
		GUI.Label(RProBox[0], TextManager.GetStr("Low"));
		GUI.DrawTexture(RProBox[1], ProTex);
		cnOption.soundOption.fMasterVolume = GUI.HorizontalSlider(RProBox[2], cnOption.soundOption.fMasterVolume, 0f, 1f);
		GUI.Label(RProBox[3], TextManager.GetStr("High"));
		GUI.DrawTexture(RProBox[4], ProTex);
		GUI.Label(RProBox[5], TextManager.GetStr("Low"));
		cnOption.soundOption.fSFXVolume = GUI.HorizontalSlider(RProBox[6], cnOption.soundOption.fSFXVolume, 0f, 1f);
		GUI.Label(RProBox[7], TextManager.GetStr("High"));
		GUI.DrawTexture(RProBox[8], ProTex);
		GUI.Label(RProBox[9], TextManager.GetStr("Low"));
		cnOption.soundOption.fVOVolume = GUI.HorizontalSlider(RProBox[10], cnOption.soundOption.fVOVolume, 0f, 1f);
		GUI.Label(RProBox[11], TextManager.GetStr("High"));
		GUI.DrawTexture(RProBox[12], ProTex);
		GUI.Label(RProBox[13], TextManager.GetStr("Low"));
		cnOption.soundOption.fAmbientVolume = GUI.HorizontalSlider(RProBox[14], cnOption.soundOption.fAmbientVolume, 0f, 1f);
		GUI.Label(RProBox[15], TextManager.GetStr("High"));
		GUI.DrawTexture(RProBox[16], ProTex);
		GUI.Label(RProBox[17], TextManager.GetStr("Low"));
		cnOption.soundOption.fMusicVolume = GUI.HorizontalSlider(RProBox[18], cnOption.soundOption.fMusicVolume, 0f, 1f);
		GUI.Label(RProBox[19], TextManager.GetStr("High"));
		if (cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		if (LPDownFlag[0])
		{
			Resolution[] resolutions = Screen.resolutions;
			int num2 = 1;
			Rect position = new Rect(LPDownBox[0].x, LPDownBox[0].y, 200f, 30 + resolutions.Length * 20 + 20 * num2);
			GUI.Box(position, "", pMenuSkin.GetStyle("downbox"));
			int num3 = 0;
			Resolution[] array = resolutions;
			int num4 = array.Length;
			for (int m = 0; m < num4; m++)
			{
				Resolution r = array[m];
				Rect position2 = new Rect(LPDownBox[0].x, LPDownBox[0].y + 20f + (float)(num3 * 20), 200f, 20f);
				if (GUI.Button(position2, r.width + "X" + r.height, pMenuSkin.GetStyle("itemsel")))
				{
					LPDownFlag[0] = false;
					cnOption.graphicOption.SetResolution(r, windowed: false);
				}
				num3++;
			}
			Rect position3 = new Rect(LPDownBox[0].x, LPDownBox[0].y + 20f + (float)(num3 * 20), 200f, 20f);
			if (GUI.Button(position3, TextManager.GetStr("Browser"), pMenuSkin.GetStyle("itemsel")))
			{
				LPDownFlag[0] = false;
				Resolution r2 = new Resolution
				{
					width = 1024,
					height = 768
				};
				cnOption.graphicOption.SetResolution(r2, windowed: true);
			}
			GUI.Box(LPDownBox[0], text, pMenuSkin.GetStyle("pulldown"));
			if (!LPDownFlag[0])
			{
				bApply = false;
				SoundUtil.ButtonSound();
			}
		}
		if (LPDownFlag[1])
		{
			Rect position4 = new Rect(LPDownBox[1].x, LPDownBox[1].y, 200f, 150f);
			GUI.Box(position4, "", pMenuSkin.GetStyle("downbox"));
			Rect position5 = new Rect(LPDownBox[1].x, LPDownBox[1].y + 30f, 200f, 20f);
			if (GUI.Button(position5, TextManager.GetStr("BEST QUALITY"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.BestQuality);
				LPDownFlag[1] = false;
			}
			Rect position6 = new Rect(LPDownBox[1].x, LPDownBox[1].y + 50f, 200f, 20f);
			if (GUI.Button(position6, TextManager.GetStr("GOOD QUALITY"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.GoodQuality);
				LPDownFlag[1] = false;
			}
			Rect position7 = new Rect(LPDownBox[1].x, LPDownBox[1].y + 70f, 200f, 20f);
			if (GUI.Button(position7, TextManager.GetStr("BALANCED"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.Balanced);
				LPDownFlag[1] = false;
			}
			Rect position8 = new Rect(LPDownBox[1].x, LPDownBox[1].y + 90f, 200f, 20f);
			if (GUI.Button(position8, TextManager.GetStr("GOOD PERFORMANCE"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.GoodPerformance);
				LPDownFlag[1] = false;
			}
			Rect position9 = new Rect(LPDownBox[1].x, LPDownBox[1].y + 110f, 200f, 20f);
			if (GUI.Button(position9, TextManager.GetStr("BEST PERFORMANCE"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.BestPerformance);
				LPDownFlag[1] = false;
			}
			GUI.Box(LPDownBox[1], cnOption.graphicOption.eDetailLevel.ToString(), pMenuSkin.GetStyle("pulldown"));
			if (!LPDownFlag[1])
			{
				bApply = false;
				SoundUtil.ButtonSound();
			}
		}
		if (LPDownFlag[2])
		{
			Rect position10 = new Rect(LPDownBox[2].x, LPDownBox[2].y, 200f, 80f);
			GUI.Box(position10, "", pMenuSkin.GetStyle("downbox"));
			Rect position11 = new Rect(LPDownBox[2].x, LPDownBox[2].y + 30f, 200f, 20f);
			if (GUI.Button(position11, TextManager.GetStr("All Characters"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetShadowLevel(cnOption.ShadowDetail.AllCharacters);
				LPDownFlag[2] = false;
			}
			Rect position12 = new Rect(LPDownBox[2].x, LPDownBox[2].y + 50f, 200f, 20f);
			if (GUI.Button(position12, TextManager.GetStr("Own Player Only"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetShadowLevel(cnOption.ShadowDetail.PlayerOnly);
				LPDownFlag[2] = false;
			}
			GUI.Box(LPDownBox[2], cnOption.graphicOption.eShadowDetail.ToString(), pMenuSkin.GetStyle("pulldown"));
			if (!LPDownFlag[2])
			{
				bApply = false;
				SoundUtil.ButtonSound();
			}
		}
		if (LPDownFlag[3])
		{
			Rect position13 = new Rect(LPDownBox[3].x, LPDownBox[3].y - 78f, 200f, 100f);
			GUI.Box(position13, "", pMenuSkin.GetStyle("downbox"));
			Rect position14 = new Rect(LPDownBox[3].x, LPDownBox[3].y - 70f, 200f, 20f);
			if (GUI.Button(position14, TextManager.GetStr("High"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetTextureQuality(cnOption.TextureQuality.High);
				LPDownFlag[3] = false;
			}
			Rect position15 = new Rect(LPDownBox[3].x, LPDownBox[3].y - 50f, 200f, 20f);
			if (GUI.Button(position15, TextManager.GetStr("Medium"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetTextureQuality(cnOption.TextureQuality.Medium);
				LPDownFlag[3] = false;
			}
			Rect position16 = new Rect(LPDownBox[3].x, LPDownBox[3].y - 30f, 200f, 20f);
			if (GUI.Button(position16, TextManager.GetStr("Low"), pMenuSkin.GetStyle("itemsel")))
			{
				cnOption.graphicOption.SetTextureQuality(cnOption.TextureQuality.Low);
				LPDownFlag[3] = false;
			}
			GUI.Box(LPDownBox[3], cnOption.graphicOption.eTextureQuality.ToString(), pMenuSkin.GetStyle("pulldown"));
			if (!LPDownFlag[3])
			{
				bApply = false;
				SoundUtil.ButtonSound();
			}
		}
	}

	private void OnSocial()
	{
		GUI.DrawTexture(SocialBox[0], SkyTex);
		GUI.Label(SocialBox[3], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(SocialBox[1], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(SocialBox[2], "", pMenuSkin.GetStyle("darkbox2_inter"));
		GUI.Label(SocialBox[4], "", pMenuSkin.GetStyle("darkbox"));
		GUI.Label(SocialBox[5], "", pMenuSkin.GetStyle("darkbox"));
		GUI.Label(SocialBox[6], "", pMenuSkin.GetStyle("darkbox"));
		GUI.Label(SocialBox[7], TextManager.GetStr("GROUP REQUESTS") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(SocialBox[8], TextManager.GetStr("BUDDY REQUESTS") + ":", pMenuSkin.GetStyle("smallfont"));
		GUI.Label(SocialBox[9], TextManager.GetStr("TRADE REQUESTS") + ":", pMenuSkin.GetStyle("smallfont"));
		int num = RadioButton(SocialRRadioBox[0], SocialRRadioBox[1], cnOption.socialOption.bGroup, TextManager.GetStr("Yes"), TextManager.GetStr("No"));
		if (num != -1)
		{
			cnOption.socialOption.bGroup = num > 0;
		}
		num = RadioButton(SocialRRadioBox[2], SocialRRadioBox[3], cnOption.socialOption.bBuddy, TextManager.GetStr("Yes"), TextManager.GetStr("No"));
		if (num != -1)
		{
			cnOption.socialOption.bBuddy = num > 0;
		}
		num = RadioButton(SocialRRadioBox[4], SocialRRadioBox[5], cnOption.socialOption.bTrade, TextManager.GetStr("Yes"), TextManager.GetStr("No"));
		if (num != -1)
		{
			cnOption.socialOption.bTrade = num > 0;
		}
		GUI.Label(SocialBox[10], TextManager.GetStr("ALLOW REQUESTS"), pMenuSkin.GetStyle("titlefont"));
		if (GUI.Button(SocialBox[11], TextManager.GetStr("DEFAULT REQUESTS")))
		{
			cnOption.socialOption.Default();
			SoundUtil.ButtonSound();
		}
		GUI.DrawTexture(BlockBox[0], SkyTex);
		GUI.Label(BlockBox[1], "", pMenuSkin.GetStyle("darkbox2"));
		GUI.Label(BlockBox[2], TextManager.GetStr("BLOCKED PLAYERS"), pMenuSkin.GetStyle("titlefont"));
		GUI.Label(BlockBox[3], TextManager.GetStr("Select a name below to remove it from your Blocked Players list. Reminder: Unblocked players can send you requests and chat messages."), pMenuSkin.GetStyle("whitelabel"));
		GUI.Label(BlockBox[4], "", pMenuSkin.GetStyle("textfield"));
		Rect screenRect = BlockBox[4];
		screenRect.x += 5f;
		screenRect.width -= 10f;
		screenRect.y += 5f;
		screenRect.height -= 10f;
		GUILayout.BeginArea(screenRect);
		cnBuddySystemManager cnBuddySystemManager2 = Object.FindObjectOfType(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		float num2 = 0f;
		scrollpos2 = GUILayout.BeginScrollView(scrollpos2, GUILayout.Width(screenRect.width), GUILayout.Height(screenRect.height));
		int i = 0;
		int num3 = 0;
		for (; i < 50; i++)
		{
			if (m_iBlockedIndex != -1 && cnBuddySystemManager2.m_sBuddyList[m_iBlockedIndex].iPCUID > 0 && fBuddyListHeight * (float)iDraw >= scrollpos2.y && fBuddyListHeight * (float)iDraw + fBuddyListHeight <= scrollpos2.y + screenRect.height)
			{
				Rect position = new Rect(0f, fBuddyListHeight * (float)iDraw, screenRect.width, fBuddyListHeight - 0.5f);
				GUI.DrawTexture(position, BlkSel);
				string text = cnBuddySystemManager2.m_sBuddyList[m_iBlockedIndex].szFirstName + " " + cnBuddySystemManager2.m_sBuddyList[m_iBlockedIndex].szLastName;
				if (cnBuddySystemManager2.m_sBuddyList[m_iBlockedIndex].iNameCheckFlag != 1)
				{
					text = TextManager.GetStr("Player") + " " + cnBuddySystemManager2.m_sBuddyList[m_iBlockedIndex].iPCUID;
				}
				GUI.color = Color.black;
				Rect position2 = new Rect(0f, fBuddyListHeight * (float)iDraw - 3f, screenRect.width, fBuddyListHeight - 0.5f);
				GUI.Label(position2, text, "whitelabel");
				GUI.color = Color.white;
			}
			if (cnBuddySystemManager2.m_sBuddyList[i].iPCUID != 0L && cnBuddySystemManager2.m_sBuddyList[i].bBlocked != 0)
			{
				string text2 = cnBuddySystemManager2.m_sBuddyList[i].szFirstName + " " + cnBuddySystemManager2.m_sBuddyList[i].szLastName;
				if (cnBuddySystemManager2.m_sBuddyList[i].iNameCheckFlag != 1)
				{
					text2 = TextManager.GetStr("Player") + " " + cnBuddySystemManager2.m_sBuddyList[i].iPCUID;
				}
				GUI.color = Color.yellow;
				if (GUILayout.Button(text2, "whitelabel"))
				{
					m_iBlockedIndex = i;
					iDraw = num3;
				}
				num3++;
			}
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
		GUI.color = Color.white;
		if (GUI.Button(BlockBox[5], TextManager.GetStr("UNIGNORE")) && m_iBlockedIndex != -1)
		{
			sP_CL2FE_REQ_REMOVE_BUDDY sP_CL2FE_REQ_REMOVE_BUDDY2 = new sP_CL2FE_REQ_REMOVE_BUDDY
			{
				iBuddyPCUID = cnBuddySystemManager2.m_sBuddyList[m_iBlockedIndex].iPCUID,
				iBuddySlot = (sbyte)m_iBlockedIndex
			};
			if (sP_CL2FE_REQ_REMOVE_BUDDY2.iBuddySlot >= 0)
			{
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_REMOVE_BUDDY)), 318767163, sP_CL2FE_REQ_REMOVE_BUDDY2);
			}
			SoundUtil.ButtonSound();
		}
	}

	private void OnGraphic2()
	{
		bool changed = GUI.changed;
		GUI.changed = false;
		GUILayout.BeginVertical();
		GUILayout.Box(TextManager.GetStr("Graphics"), GUI.skin.GetStyle("BigLabel"));
		GUILayout.BeginHorizontal();
		GUILayout.Label(TextManager.GetStr("Resolution"), GUI.skin.GetStyle("BigFont14"), GUILayout.Width(200f));
		if (cnOption.graphicOption.bWindow)
		{
			if (GUILayout.Button(TextManager.GetStr("Browser mode"), GUILayout.Width(200f)))
			{
				bSelectResolution = true;
				SoundUtil.ButtonSound();
			}
		}
		else if (GUILayout.Button(cnOption.graphicOption.iScreenWidth + "X" + cnOption.graphicOption.iScreenHeight, GUILayout.Width(200f)))
		{
			bSelectResolution = true;
			SoundUtil.ButtonSound();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(TextManager.GetStr("Detail Level"), GUI.skin.GetStyle("BigFont14"), GUILayout.Width(200f));
		if (GUILayout.Button(cnOption.graphicOption.eDetailLevel.ToString(), GUILayout.Width(200f)))
		{
			bSelectDetailSetting = true;
			SoundUtil.ButtonSound();
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(35f);
		GUILayout.Box(TextManager.GetStr("Advanced"), GUI.skin.GetStyle("BigLabel"));
		Rect position = new Rect(0f, 150f, 960f, 370f);
		GUI.Box(position, "", GUI.skin.GetStyle("Window"));
		GUILayout.Space(25f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(35f);
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		GUILayout.Label(TextManager.GetStr("Visibility"), GUI.skin.GetStyle("BigFont14"), GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("Near"), GUILayout.Width(30f));
		cnOption.graphicOption.SetVisibility(GUILayout.HorizontalSlider(cnOption.graphicOption.fVisibility, 0f, 1f, GUILayout.Width(200f)));
		GUILayout.Label(TextManager.GetStr("Far"), GUILayout.Width(30f));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(TextManager.GetStr("Particle Effect Density"), GUI.skin.GetStyle("BigFont14"), GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("low"), GUILayout.Width(30f));
		cnOption.graphicOption.SetParticleEffectDensity(Mathf.RoundToInt(GUILayout.HorizontalSlider(cnOption.graphicOption.iParticleEffect, 0f, 3f, GUILayout.Width(200f))));
		GUILayout.Label(TextManager.GetStr("high"), GUILayout.Width(30f));
		GUILayout.EndHorizontal();
		GUILayout.Space(25f);
		cnOption.graphicOption.SetToonShading(GUILayoutToggle(cnOption.graphicOption.bToonShading, TextManager.GetStr("Toon Shading")));
		cnOption.graphicOption.SetGlow(GUILayoutToggle(cnOption.graphicOption.bGlow, TextManager.GetStr("Glow")));
		cnOption.graphicOption.SetAnisotropicFiltering(GUILayoutToggle(cnOption.graphicOption.bAnisotropicFiltering, TextManager.GetStr("Anisotropic Filtering")));
		cnOption.graphicOption.SetSoftVegetation(GUILayoutToggle(cnOption.graphicOption.bSoftVegetation, TextManager.GetStr("Soft vegetation")));
		cnOption.graphicOption.SetFade(GUILayoutToggle(cnOption.graphicOption.bFade, TextManager.GetStr("Object fading")));
		GUILayout.Space(25f);
		GUILayout.BeginHorizontal();
		GUILayout.Label(TextManager.GetStr("Shadows"), GUI.skin.GetStyle("BigFont14"), GUILayout.Width(200f));
		if (GUILayout.Button(cnOption.graphicOption.eShadowDetail.ToString(), GUILayout.Width(200f)))
		{
			bSelectShadowLevel = true;
			SoundUtil.ButtonSound();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(TextManager.GetStr("Texture Quality"), GUI.skin.GetStyle("BigFont14"), GUILayout.Width(200f));
		if (GUILayout.Button(cnOption.graphicOption.eTextureQuality.ToString(), GUILayout.Width(200f)))
		{
			bSelectTextureQuality = true;
			SoundUtil.ButtonSound();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUILayout.Space(20f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(500f);
		GUILayout.EndHorizontal();
		if (cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		if (bSelectResolution)
		{
			Resolution[] resolutions = Screen.resolutions;
			int num = 1;
			Rect position2 = new Rect(200f, 53f, 200f, 80 + resolutions.Length * 20 + 20 * num);
			GUI.Box(position2, "");
			int num2 = 0;
			Resolution[] array = resolutions;
			int num3 = array.Length;
			for (int i = 0; i < num3; i++)
			{
				Resolution r = array[i];
				Rect position3 = new Rect(200f, 80 + num2 * 20, 200f, 20f);
				if (GUI.Button(position3, r.width + "X" + r.height))
				{
					bSelectResolution = false;
					cnOption.graphicOption.SetResolution(r, windowed: false);
				}
				num2++;
			}
			Rect position4 = new Rect(200f, 80 + num2 * 20 + 20, 200f, 20f);
			if (GUI.Button(position4, TextManager.GetStr("Browser mode")))
			{
				bSelectResolution = false;
				Resolution r2 = new Resolution
				{
					width = 1024,
					height = 768
				};
				cnOption.graphicOption.SetResolution(r2, windowed: true);
			}
			if (!bSelectResolution)
			{
				bApply = false;
				SoundUtil.ButtonSound();
			}
		}
		if (bSelectDetailSetting)
		{
			Rect position5 = new Rect(200f, 80f, 200f, 140f);
			GUI.Box(position5, "");
			Rect position6 = new Rect(200f, 100f, 200f, 20f);
			if (GUI.Button(position6, TextManager.GetStr("BEST QUALITY")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.BestQuality);
				bSelectDetailSetting = false;
			}
			Rect position7 = new Rect(200f, 120f, 200f, 20f);
			if (GUI.Button(position7, TextManager.GetStr("GOOD QUALITY")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.GoodQuality);
				bSelectDetailSetting = false;
			}
			Rect position8 = new Rect(200f, 140f, 200f, 20f);
			if (GUI.Button(position8, TextManager.GetStr("BALANCED")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.Balanced);
				bSelectDetailSetting = false;
			}
			Rect position9 = new Rect(200f, 160f, 200f, 20f);
			if (GUI.Button(position9, TextManager.GetStr("GOOD Performance")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.GoodPerformance);
				bSelectDetailSetting = false;
			}
			Rect position10 = new Rect(200f, 180f, 200f, 20f);
			if (GUI.Button(position10, TextManager.GetStr("BEST Performance")))
			{
				cnOption.graphicOption.SetDetailLevel(cnOption.DetailLevel.BestPerformance);
				bSelectDetailSetting = false;
			}
			if (!bSelectDetailSetting)
			{
				bApply = false;
				SoundUtil.ButtonSound();
			}
		}
		if (bSelectShadowLevel)
		{
			Rect position11 = new Rect(240f, 355f, 200f, 80f);
			GUI.Box(position11, "");
			Rect position12 = new Rect(240f, 375f, 200f, 20f);
			if (GUI.Button(position12, TextManager.GetStr("All Characters")))
			{
				cnOption.graphicOption.SetShadowLevel(cnOption.ShadowDetail.AllCharacters);
				bSelectShadowLevel = false;
			}
			Rect position13 = new Rect(240f, 395f, 200f, 20f);
			if (GUI.Button(position13, TextManager.GetStr("Own Player Only")))
			{
				cnOption.graphicOption.SetShadowLevel(cnOption.ShadowDetail.PlayerOnly);
				bSelectShadowLevel = false;
			}
			if (!bSelectShadowLevel)
			{
				bApply = false;
				SoundUtil.ButtonSound();
			}
		}
		if (bSelectTextureQuality)
		{
			Rect position14 = new Rect(240f, 380f, 200f, 100f);
			GUI.Box(position14, "");
			Rect position15 = new Rect(240f, 400f, 200f, 20f);
			if (GUI.Button(position15, TextManager.GetStr("High")))
			{
				cnOption.graphicOption.SetTextureQuality(cnOption.TextureQuality.High);
				bSelectTextureQuality = false;
			}
			Rect position16 = new Rect(240f, 420f, 200f, 20f);
			if (GUI.Button(position16, TextManager.GetStr("Medium")))
			{
				cnOption.graphicOption.SetTextureQuality(cnOption.TextureQuality.Medium);
				bSelectTextureQuality = false;
			}
			Rect position17 = new Rect(240f, 440f, 200f, 20f);
			if (GUI.Button(position17, TextManager.GetStr("Low")))
			{
				cnOption.graphicOption.SetTextureQuality(cnOption.TextureQuality.Low);
				bSelectTextureQuality = false;
			}
			if (!bSelectTextureQuality)
			{
				bApply = false;
				SoundUtil.ButtonSound();
			}
		}
	}

	private void OnSound()
	{
		GUILayout.Box("Sound", GUI.skin.GetStyle("BigLabel"));
		bool changed = GUI.changed;
		GUI.changed = false;
		GUILayout.BeginHorizontal();
		cnOption.soundOption.bMasterVolume = GUILayoutToggle(cnOption.soundOption.bMasterVolume, TextManager.GetStr("Master Volume"), GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("Low"), GUILayout.Width(30f));
		cnOption.soundOption.fMasterVolume = GUILayout.HorizontalSlider(cnOption.soundOption.fMasterVolume, 0f, 1f, GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("High"), GUILayout.Width(30f));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		cnOption.soundOption.bSFXVolume = GUILayoutToggle(cnOption.soundOption.bSFXVolume, TextManager.GetStr("SFX Volume"), GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("Low"), GUILayout.Width(30f));
		cnOption.soundOption.fSFXVolume = GUILayout.HorizontalSlider(cnOption.soundOption.fSFXVolume, 0f, 1f, GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("High"), GUILayout.Width(30f));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		cnOption.soundOption.bVOVolume = GUILayoutToggle(cnOption.soundOption.bVOVolume, TextManager.GetStr("Voice Volume"), GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("Low"), GUILayout.Width(30f));
		cnOption.soundOption.fVOVolume = GUILayout.HorizontalSlider(cnOption.soundOption.fVOVolume, 0f, 1f, GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("High"), GUILayout.Width(30f));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		cnOption.soundOption.bAmbientVolume = GUILayoutToggle(cnOption.soundOption.bAmbientVolume, TextManager.GetStr("Ambient Volume"), GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("Low"), GUILayout.Width(30f));
		cnOption.soundOption.fAmbientVolume = GUILayout.HorizontalSlider(cnOption.soundOption.fAmbientVolume, 0f, 1f, GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("High"), GUILayout.Width(30f));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		cnOption.soundOption.bMusicVolume = GUILayoutToggle(cnOption.soundOption.bMusicVolume, TextManager.GetStr("Music Volume"), GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("Low"), GUILayout.Width(30f));
		cnOption.soundOption.fMusicVolume = GUILayout.HorizontalSlider(cnOption.soundOption.fMusicVolume, 0f, 1f, GUILayout.Width(200f));
		GUILayout.Label(TextManager.GetStr("High"), GUILayout.Width(30f));
		GUILayout.EndHorizontal();
		if (GUI.changed)
		{
			cnOption.soundOption.Save();
			cnOption.soundOption.Apply();
		}
		else
		{
			GUI.changed = changed;
		}
		GUILayout.BeginHorizontal();
		GUILayout.Space(500f);
		GUILayout.EndHorizontal();
	}

	private void DrawInputLine(string sName, ConfigurableInput.Key key)
	{
		GUILayout.Space(5f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(10f);
		GUILayout.Label(sName, GUI.skin.GetStyle("smallfont"), GUILayout.Width(150f), GUILayout.Height(20f));
		GUILayout.Space(20f);
		if (GUILayout.Toggle(config == 0 && selection == key, "" + ConfigurableInput.GetKeyName(key), GUI.skin.GetStyle("keybutton"), GUILayout.Width(180f)))
		{
			config = 0;
			selection = key;
			KeyMapTmp = KeyMapStr + "" + sName;
		}
		GUILayout.Space(40f);
		if (GUILayout.Toggle(config == 1 && selection == key, "" + ConfigurableInput.GetAltKeyName(key), GUI.skin.GetStyle("keybutton"), GUILayout.Width(180f)))
		{
			config = 1;
			selection = key;
			KeyMapTmp = KeyMapStr + "" + sName;
		}
		GUILayout.Space(40f);
		if (GUILayout.Toggle(config == 2 && selection == key, "" + ConfigurableInput.GetPadKeyName(key), GUI.skin.GetStyle("keybutton"), GUILayout.Width(180f)))
		{
			config = 2;
			selection = key;
			KeyMapTmp = KeyMapStr + "" + sName;
		}
		GUILayout.EndHorizontal();
	}

	private void Update()
	{
		if (config != -1)
		{
			if (config == 0)
			{
				if (ConfigurableInput.RemapKey(selection))
				{
					selection = ConfigurableInput.Key.None;
					config = -1;
				}
				else if (ConfigurableInput.bSameKey)
				{
					ConfigurableInput.bSameKey = false;
					config = -1;
					selection = ConfigurableInput.Key.None;
					cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 224, "", "", (string[])null);
				}
			}
			else if (config == 1)
			{
				if (ConfigurableInput.RemapAltKey(selection))
				{
					selection = ConfigurableInput.Key.None;
					config = -1;
				}
				else if (ConfigurableInput.bSameKey)
				{
					ConfigurableInput.bSameKey = false;
					config = -1;
					selection = ConfigurableInput.Key.None;
					cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 224, "", "", (string[])null);
				}
			}
			else if (config == 2)
			{
				if (ConfigurableInput.RemapPadKey(selection))
				{
					selection = ConfigurableInput.Key.None;
					config = -1;
				}
				else if (ConfigurableInput.bSameKey)
				{
					ConfigurableInput.bSameKey = false;
					config = -1;
					selection = ConfigurableInput.Key.None;
					cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 224, "", "", (string[])null);
				}
			}
			if (changeTime + 8f < Time.time)
			{
				selection = ConfigurableInput.Key.None;
				config = -1;
			}
		}
		else
		{
			KeyMapTmp = "";
			scrollPos.y -= Mathf.Clamp(ConfigurableInput.GetAxis(ConfigurableInput.Axis.CameraZoom), -1f, 1f) * 75f;
		}
		if ((!ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc) && !ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Option)) || cnSystemMessageManager.IsSysPopUp())
		{
			return;
		}
		if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Esc))
		{
			cnEvent cnEvent2 = new cnEvent(2, 24);
			cnEvent.SendEvent(cnEvent2);
			if (cnEvent2.iReturn == 1)
			{
				OnCancel();
			}
		}
		else
		{
			OnCancel();
		}
	}
}
