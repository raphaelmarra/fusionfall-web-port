using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

internal class cnRaceRankMode : MonoBehaviour
{
	private enum eTab
	{
		eTab_Today,
		eTab_Week,
		eTab_Month,
		eTab_All,
		eTab_Max
	}

	public enum NumDef
	{
		EP_Number_Max = 100,
		Future_EP_Num = 5
	}

	public struct _RankStruct
	{
		public int iPCUID;

		public int Rank;

		public string szPlayer;

		public int score;
	}

	public struct _EPInfo
	{
		public int EP_ID;

		public string szEPName;

		public string szAreaName;

		public Texture EP_BigImage;

		public Texture EP_SmallImage;
	}

	public enum FuncType
	{
		InitMode,
		ReceivePacket,
		Max
	}

	public class OrderInst : IComparer
	{
		int IComparer.Compare(object item1, object item2)
		{
			if (((InstanceElement)item1).m_iIsEP > ((InstanceElement)item2).m_iIsEP)
			{
				return 1;
			}
			if (((InstanceElement)item1).m_iIsEP < ((InstanceElement)item2).m_iIsEP)
			{
				return -1;
			}
			return 0;
		}
	}

	public class OrderInst2 : IComparer
	{
		int IComparer.Compare(object item1, object item2)
		{
			if (((InstanceElement)item1).m_SortIndex > ((InstanceElement)item2).m_SortIndex)
			{
				return 1;
			}
			if (((InstanceElement)item1).m_SortIndex < ((InstanceElement)item2).m_SortIndex)
			{
				return -1;
			}
			return 0;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated87 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated425
		{
			internal int _003C319_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated426
		{
			internal int _003C320_003Aj_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated427
		{
			internal int _003C321_003AiIndex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated428
		{
			internal int _003C322_003AiTmp_003E;

			internal int _003C322_003AiTmp2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated429
		{
			internal string[] _003C323_003Astr1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated430
		{
			internal string[] _003C324_003Astr2_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated431
		{
			internal int _003C325_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated432
		{
			internal int _003C326_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated433
		{
			internal int _003C327_003Ax_003E;
		}

		internal cnRaceRankMode _003C88_003A_003C_003ETHIS_003E;

		internal string _003C88_003Aurl_003E;

		internal WWWForm _003C88_003Apostdata_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated430 _003C88_003Ascope324_003E;

		internal _003C_003Ec__CompilerGenerated427 _003C88_003Ascope321_003E;

		internal _003C_003Ec__CompilerGenerated433 _003C88_003Ascope327_003E;

		internal _003C_003Ec__CompilerGenerated431 _003C88_003Ascope325_003E;

		internal _003C_003Ec__CompilerGenerated425 _003C88_003Ascope319_003E;

		internal _003C_003Ec__CompilerGenerated428 _003C88_003Ascope322_003E;

		internal _003C_003Ec__CompilerGenerated432 _003C88_003Ascope326_003E;

		internal _003C_003Ec__CompilerGenerated426 _003C88_003Ascope320_003E;

		internal _003C_003Ec__CompilerGenerated429 _003C88_003Ascope323_003E;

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

		public _003C_003Ec__CompilerGenerated87(int _0024PC, cnRaceRankMode parent)
		{
			this._0024PC = _0024PC;
			_003C88_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C88_003A_003C_003ETHIS_003E.bWwwLoadEnd = true;
					_003C88_003A_003C_003ETHIS_003E.www = new WWW(_003C88_003Aurl_003E, _003C88_003Apostdata_003E);
					goto case 1;
				case 1:
					if (!_003C88_003A_003C_003ETHIS_003E.www.isDone)
					{
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 1;
						return true;
					}
					_003C88_003A_003C_003ETHIS_003E.data = _003C88_003A_003C_003ETHIS_003E.www.data;
					if (_003C88_003A_003C_003ETHIS_003E.www.isDone)
					{
						_003C88_003A_003C_003ETHIS_003E.data = _003C88_003A_003C_003ETHIS_003E.www.data;
						_ = 249;
						_003C88_003Ascope319_003E = new _003C_003Ec__CompilerGenerated425();
						_003C88_003Ascope319_003E._003C319_003Ai_003E = 0;
						while (_003C88_003Ascope319_003E._003C319_003Ai_003E < 4)
						{
							_ = 250;
							_003C88_003Ascope320_003E = new _003C_003Ec__CompilerGenerated426();
							_003C88_003Ascope320_003E._003C320_003Aj_003E = 0;
							while (_003C88_003Ascope320_003E._003C320_003Aj_003E < 10)
							{
								_003C88_003A_003C_003ETHIS_003E.topScores[_003C88_003Ascope319_003E._003C319_003Ai_003E, _003C88_003Ascope320_003E._003C320_003Aj_003E].iPCUID = 0;
								_003C88_003Ascope320_003E._003C320_003Aj_003E++;
							}
							_003C88_003A_003C_003ETHIS_003E.myScores[_003C88_003Ascope319_003E._003C319_003Ai_003E].iPCUID = 0;
							_003C88_003Ascope319_003E._003C319_003Ai_003E++;
						}
						if (_003C88_003A_003C_003ETHIS_003E.data.Contains("SUCCESS"))
						{
							_ = 251;
							_003C88_003Ascope321_003E = new _003C_003Ec__CompilerGenerated427();
							_003C88_003Ascope321_003E._003C321_003AiIndex_003E = 0;
							_ = 252;
							_003C88_003Ascope322_003E = new _003C_003Ec__CompilerGenerated428();
							_003C88_003Ascope322_003E._003C322_003AiTmp_003E = 0;
							_003C88_003Ascope322_003E._003C322_003AiTmp2_003E = 0;
							_ = 253;
							_003C88_003Ascope323_003E = new _003C_003Ec__CompilerGenerated429();
							_003C88_003Ascope323_003E._003C323_003Astr1_003E = new string[4] { "</myday", "</myweek", "</mymonth", "</myalltime" };
							_ = 254;
							_003C88_003Ascope324_003E = new _003C_003Ec__CompilerGenerated430();
							_003C88_003Ascope324_003E._003C324_003Astr2_003E = new string[4] { "/day", "/week", "/month", "/alltime" };
							_ = 255;
							_003C88_003Ascope325_003E = new _003C_003Ec__CompilerGenerated431();
							_003C88_003Ascope325_003E._003C325_003Ai_003E = 0;
							while (_003C88_003Ascope325_003E._003C325_003Ai_003E < 5 && _003C88_003A_003C_003ETHIS_003E.data.Substring(_003C88_003Ascope321_003E._003C321_003AiIndex_003E, 6).Contains("myday"))
							{
								_003C88_003Ascope321_003E._003C321_003AiIndex_003E = _003C88_003A_003C_003ETHIS_003E.data.IndexOf('<', _003C88_003Ascope321_003E._003C321_003AiIndex_003E);
								_003C88_003Ascope325_003E._003C325_003Ai_003E++;
							}
							_ = 256;
							_003C88_003Ascope326_003E = new _003C_003Ec__CompilerGenerated432();
							_003C88_003Ascope326_003E._003C326_003Ai_003E = 0;
							while (_003C88_003Ascope326_003E._003C326_003Ai_003E < 4)
							{
								_003C88_003Ascope322_003E._003C322_003AiTmp_003E = _003C88_003A_003C_003ETHIS_003E.data.IndexOf("<score", _003C88_003Ascope321_003E._003C321_003AiIndex_003E);
								_003C88_003Ascope322_003E._003C322_003AiTmp2_003E = _003C88_003A_003C_003ETHIS_003E.data.IndexOf(_003C88_003Ascope323_003E._003C323_003Astr1_003E[_003C88_003Ascope326_003E._003C326_003Ai_003E], _003C88_003Ascope321_003E._003C321_003AiIndex_003E);
								if (_003C88_003Ascope322_003E._003C322_003AiTmp_003E == -1)
								{
									break;
								}
								if (_003C88_003Ascope322_003E._003C322_003AiTmp2_003E > _003C88_003Ascope322_003E._003C322_003AiTmp_003E)
								{
									_003C88_003Ascope321_003E._003C321_003AiIndex_003E = _003C88_003Ascope322_003E._003C322_003AiTmp_003E;
									_003C88_003A_003C_003ETHIS_003E.GetScoreData(_003C88_003A_003C_003ETHIS_003E.data, ref _003C88_003Ascope321_003E._003C321_003AiIndex_003E, ref _003C88_003A_003C_003ETHIS_003E.myScores[_003C88_003Ascope326_003E._003C326_003Ai_003E]);
								}
								_003C88_003Ascope321_003E._003C321_003AiIndex_003E = _003C88_003A_003C_003ETHIS_003E.data.IndexOf('<', _003C88_003Ascope321_003E._003C321_003AiIndex_003E);
								_ = 257;
								_003C88_003Ascope327_003E = new _003C_003Ec__CompilerGenerated433();
								_003C88_003Ascope327_003E._003C327_003Ax_003E = 0;
								while (_003C88_003Ascope327_003E._003C327_003Ax_003E < 10)
								{
									_003C88_003Ascope322_003E._003C322_003AiTmp_003E = _003C88_003A_003C_003ETHIS_003E.data.IndexOf("<score", _003C88_003Ascope321_003E._003C321_003AiIndex_003E);
									_003C88_003Ascope322_003E._003C322_003AiTmp2_003E = _003C88_003A_003C_003ETHIS_003E.data.IndexOf(_003C88_003Ascope324_003E._003C324_003Astr2_003E[_003C88_003Ascope326_003E._003C326_003Ai_003E], _003C88_003Ascope321_003E._003C321_003AiIndex_003E);
									if (_003C88_003Ascope322_003E._003C322_003AiTmp_003E == -1 || _003C88_003Ascope322_003E._003C322_003AiTmp2_003E < _003C88_003Ascope322_003E._003C322_003AiTmp_003E)
									{
										break;
									}
									_003C88_003Ascope321_003E._003C321_003AiIndex_003E = _003C88_003A_003C_003ETHIS_003E.data.IndexOf('<', _003C88_003Ascope321_003E._003C321_003AiIndex_003E);
									if (_003C88_003A_003C_003ETHIS_003E.data.Substring(_003C88_003Ascope321_003E._003C321_003AiIndex_003E, 6).Contains(_003C88_003Ascope324_003E._003C324_003Astr2_003E[_003C88_003Ascope326_003E._003C326_003Ai_003E]))
									{
										_003C88_003A_003C_003ETHIS_003E.topScores[_003C88_003Ascope326_003E._003C326_003Ai_003E, _003C88_003Ascope327_003E._003C327_003Ax_003E].iPCUID = 0;
										_003C88_003Ascope321_003E._003C321_003AiIndex_003E = _003C88_003A_003C_003ETHIS_003E.data.IndexOf(_003C88_003Ascope324_003E._003C324_003Astr2_003E[_003C88_003Ascope326_003E._003C326_003Ai_003E], _003C88_003Ascope321_003E._003C321_003AiIndex_003E) + _003C88_003Ascope324_003E._003C324_003Astr2_003E[_003C88_003Ascope326_003E._003C326_003Ai_003E].Length;
										break;
									}
									_003C88_003A_003C_003ETHIS_003E.GetScoreData(_003C88_003A_003C_003ETHIS_003E.data, ref _003C88_003Ascope321_003E._003C321_003AiIndex_003E, ref _003C88_003A_003C_003ETHIS_003E.topScores[_003C88_003Ascope326_003E._003C326_003Ai_003E, _003C88_003Ascope327_003E._003C327_003Ax_003E]);
									_003C88_003Ascope327_003E._003C327_003Ax_003E++;
								}
								_003C88_003Ascope326_003E._003C326_003Ai_003E++;
							}
						}
					}
					_003C88_003A_003C_003ETHIS_003E.bWwwLoadEnd = false;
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

	public _RankStruct[] myScores = new _RankStruct[4];

	public _RankStruct[,] topScores = new _RankStruct[4, 10];

	private _EPInfo[] EpInfo = new _EPInfo[100];

	public GameObject mInventoryManager;

	private InventoryManagerScript mInventoryManagerScript;

	private Texture BackPannel;

	public Camera cNPC;

	public Rect rectRankMode;

	public Rect rectBeginLeftBox;

	public Rect rectBeginRightBox;

	public Rect rectBeginLocation;

	public Rect rectBeginTabButton;

	public Rect rectBeginRankBox;

	public Rect rectClose;

	public Rect rectTitleBox;

	public Rect rectRankStr;

	public Rect rectNpcName;

	public Rect rectNpcIcon;

	public Rect rectLocationBox;

	public Rect rectLocationStr;

	public Rect rectPrevBut;

	public Rect rectNextBut;

	public Rect rectPage;

	public Rect rectFirstLoc;

	public Rect rectLeftBack;

	public string strRank = "RANKINGS";

	public string strNpcname;

	public string strLocation;

	public string strPage;

	private string url = "http://www.fusionfall.com/tools/scripts/client_get.php";

	public Rect rectLocationBar;

	public Rect rectLocationIcon;

	public Rect rectLocationName;

	public Rect rectArea;

	public Rect rectRightBox;

	public Rect rectRightLocation;

	public Rect rectRightLocationName;

	public Rect rectLocationFuture;

	public Rect rectMybest;

	public Rect rectRank;

	public Rect rectPlayer;

	public Rect rectScore;

	public Rect rectMyRank;

	public Rect rectMyPlayer;

	public Rect rectMyScore;

	public Vector2 vecTobpStrPos;

	public Rect rectTop;

	public string strBest = "MY BEST SCORE TODAY:";

	public string strTop = " TODAY'S TOP 10:";

	public string strAreaName;

	public Rect rectTabBox;

	public Rect rectTodayTab;

	public Rect rectWeekTab;

	public Rect rectMonthTab;

	public Rect rectAllTab;

	public Rect rectTodayBut;

	public Rect rectWeekBut;

	public Rect rectMonthBut;

	public Rect rectAllBut;

	public Rect rectTabBar;

	public Rect rectRankBack;

	public Rect rectTopRank;

	public Rect rectTopPlayer;

	public Rect rectTopScore;

	public Vector2 vecBoxSize;

	public GUISkin mSkin;

	private GUIStyle titleback;

	private GUIStyle leftLabel;

	private GUIStyle leftBigLabel;

	private GUIStyle centerLabel;

	private GUIStyle centerSmallLabel;

	private GUIStyle leftSmallLabel;

	private GUIStyle locationBack;

	private GUIStyle prevBut;

	private GUIStyle nextBut;

	private GUIStyle centerBut;

	private GUIStyle locationBar;

	private GUIStyle locationSelBar;

	private GUIStyle tabBar;

	private GUIStyle rightBack;

	private GUIStyle today;

	private GUIStyle todayTab;

	private GUIStyle todayTabOver;

	private GUIStyle week;

	private GUIStyle weekTab;

	private GUIStyle weekTabOver;

	private GUIStyle myrankback;

	public int iEpSize;

	private Status ms;

	public int dist;

	private WWW www;

	public Texture PointTex;

	public Texture npcTex;

	public Texture BlackTex;

	public Texture TabTex;

	public Rect TabBox;

	public Rect LocRectBlack;

	public int iCurPage;

	private int iCurEp;

	private int iCurTab;

	private int iCurRank;

	private float fWindowScroll;

	private float fScrollFos = 1f;

	public static string OwnName = "RaceRankMode";

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[2];

	public Quaternion tSa;

	public string data;

	public bool bWwwLoadEnd;

	public int ret;

	private WWWForm postdata;

	public string tft;

	private float fTimer;

	private Rect ownposition;

	private Rect l_arrow_box;

	private Rect r_arrow_box;

	public Texture l_arrow_tex;

	public Texture r_arrow_tex;

	public Texture l_arrow_tex2;

	public Texture r_arrow_tex2;

	public Texture rankclicked;

	private Texture l_tmp_tex;

	private Texture r_tmp_tex;

	private Rect MyRankRect;

	private Rect TopRankRect;

	private Rect MyRankRectBlack;

	private Rect TopRankRectBlack;

	public Texture SkyTex;

	private Rect MyRankRectSky;

	private Rect TopRankRectSky;

	private Rect WarnWords;

	private Rect HelpButRect;

	private Rect HighliteRect;

	private Rect RectEPBigImg;

	public int ihighlite;

	public bool bHigh = true;

	private void Awake()
	{
		transform.name = OwnName;
		arrayCallFunc[0] = InitMode;
		arrayCallFunc[1] = ReceivePacket;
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
			uint packetType = csSocketData2.GetPacketType();
		}
	}

	private void Start()
	{
		strRank = TextManager.GetStr("RANKINGS");
		strBest = TextManager.GetStr("MY BEST SCORE TODAY") + ":";
		strTop = " " + TextManager.GetStr("TODAY'S TOP 10") + ":";
		mInventoryManager = GlobalManager.GetManager(11);
		mInventoryManagerScript = (InventoryManagerScript)mInventoryManager.GetComponent(typeof(InventoryManagerScript));
		if (CnLoginMode.rankUrl.Length > 0)
		{
			url = CnLoginMode.rankUrl;
		}
		strRank = TextManager.GetStr("RANKINGS");
		titleback = mSkin.GetStyle("titleback");
		leftLabel = mSkin.GetStyle("leftlabel");
		leftBigLabel = mSkin.GetStyle("leftbiglabel");
		centerLabel = mSkin.GetStyle("centerlabel");
		centerSmallLabel = mSkin.GetStyle("centersmalllabel");
		locationBack = mSkin.GetStyle("locationback");
		prevBut = mSkin.GetStyle("prevbut");
		nextBut = mSkin.GetStyle("nextbut");
		centerBut = mSkin.GetStyle("centerbut");
		locationBar = mSkin.GetStyle("locationbar");
		locationSelBar = mSkin.GetStyle("locationselbar");
		tabBar = mSkin.GetStyle("tabbar");
		rightBack = mSkin.GetStyle("rightback");
		today = mSkin.GetStyle("today");
		todayTab = mSkin.GetStyle("todaytab");
		todayTabOver = mSkin.GetStyle("ranktodaytabover");
		week = mSkin.GetStyle("week");
		weekTab = mSkin.GetStyle("weektab");
		weekTabOver = mSkin.GetStyle("weektabover");
		myrankback = mSkin.GetStyle("myrankback");
		ref Rect reference = ref rectRankMode;
		reference = new Rect(0f, 0f, 1020f, 638f);
		ref Rect reference2 = ref rectBeginLeftBox;
		reference2 = new Rect(0f, 0f, 490f, 632f);
		ref Rect reference3 = ref rectBeginRightBox;
		reference3 = new Rect(0f, 0f, 472f, 632f);
		ref Rect reference4 = ref rectBeginLocation;
		reference4 = new Rect(8f, 177f, 420f, 466f);
		ref Rect reference5 = ref rectBeginTabButton;
		reference5 = new Rect(0f, 110f, 474f, 40f);
		ref Rect reference6 = ref rectBeginRankBox;
		reference6 = new Rect(3f, 305f, 470f, 303f);
		ref Rect helpButRect = ref HelpButRect;
		helpButRect = new Rect(1000f, 620f, 30f, 30f);
		ref Rect highliteRect = ref HighliteRect;
		highliteRect = new Rect(2f, 305f, 500f, 30f);
		ref Rect reference7 = ref rectLeftBack;
		reference7 = new Rect(5f, 10f, 500f, 653f);
		ref Rect reference8 = ref r_arrow_box;
		reference8 = new Rect(460f, 611f, 6f, 11f);
		ref Rect reference9 = ref l_arrow_box;
		reference9 = new Rect(11f, 611f, 6f, 11f);
		ref Rect reference10 = ref rectTitleBox;
		reference10 = new Rect(0f, 0f, 481f, 87f);
		ref Rect reference11 = ref ownposition;
		reference11 = new Rect(230f, 0f, 200f, 150f);
		ref Rect reference12 = ref rectRightLocation;
		reference12 = new Rect(8f, 8f, 220f, 15f);
		ref Rect reference13 = ref rectRightLocationName;
		reference13 = new Rect(8f, 23f, 200f, 40f);
		ref Rect reference14 = ref rectLocationFuture;
		reference14 = new Rect(8f, 63f, 220f, 15f);
		ref Rect reference15 = ref rectRankStr;
		reference15 = new Rect(10f, 7f, 164f, 20f);
		ref Rect reference16 = ref rectNpcName;
		reference16 = new Rect(10f, 26f, 164f, 20f);
		ref Rect reference17 = ref rectNpcIcon;
		reference17 = new Rect(350f, 10f, 32f, 32f);
		ref Rect reference18 = ref rectLocationBox;
		reference18 = new Rect(0f, 137f, 477f, 492f);
		ref Rect reference19 = ref rectPrevBut;
		reference19 = new Rect(1f, 603f, 130f, 25f);
		ref Rect reference20 = ref rectNextBut;
		reference20 = new Rect(346f, 603f, 130f, 25f);
		ref Rect reference21 = ref rectPage;
		reference21 = new Rect(133f, 605f, 213f, 20f);
		ref Rect reference22 = ref rectFirstLoc;
		reference22 = new Rect(7f, 172f, 460f, 80f);
		ref Rect reference23 = ref rectLocationStr;
		reference23 = new Rect(10f, 150f, 0f, 0f);
		ref Rect locRectBlack = ref LocRectBlack;
		locRectBlack = new Rect(2f, 168f, 473f, 434f);
		ref Rect reference24 = ref rectLocationBar;
		reference24 = new Rect(0f, 0f, 461f, 75f);
		ref Rect reference25 = ref rectLocationIcon;
		reference25 = new Rect(10f, 5f, 32f, 32f);
		ref Rect reference26 = ref rectLocationName;
		reference26 = new Rect(80f, 10f, 300f, 20f);
		ref Rect reference27 = ref rectArea;
		reference27 = new Rect(80f, 35f, 300f, 20f);
		ref Rect reference28 = ref rectMybest;
		reference28 = new Rect(10f, 154f, 400f, 30f);
		ref Rect reference29 = ref rectRank;
		reference29 = new Rect(15f, 178f, 89f, 20f);
		ref Rect reference30 = ref rectPlayer;
		reference30 = new Rect(165f, 178f, 275f, 20f);
		ref Rect reference31 = ref rectScore;
		reference31 = new Rect(367f, 178f, 107f, 20f);
		ref Rect reference32 = ref rectMyRank;
		reference32 = new Rect(3f, 196f, 89f, 60f);
		ref Rect reference33 = ref rectMyPlayer;
		reference33 = new Rect(92f, 196f, 275f, 60f);
		ref Rect reference34 = ref rectMyScore;
		reference34 = new Rect(367f, 196f, 107f, 60f);
		ref Vector2 reference35 = ref vecTobpStrPos;
		reference35 = new Vector2(0f, 100f);
		ref Rect reference36 = ref rectTop;
		reference36 = new Rect(3f, 264f, 470f, 30f);
		ref Rect myRankRect = ref MyRankRect;
		myRankRect = new Rect(35f, 230f, 0f, 0f);
		ref Rect topRankRect = ref TopRankRect;
		topRankRect = new Rect(35f, 320f, 0f, 0f);
		ref Rect myRankRectBlack = ref MyRankRectBlack;
		myRankRectBlack = new Rect(2f, 200f, 468f, 60f);
		ref Rect topRankRectBlack = ref TopRankRectBlack;
		topRankRectBlack = new Rect(2f, 310f, 468f, 300f);
		ref Rect tabBox = ref TabBox;
		tabBox = new Rect(0f, 19f, 484f, 22f);
		ref Rect myRankRectSky = ref MyRankRectSky;
		myRankRectSky = new Rect(2f, 40f, 468f, 25f);
		ref Rect topRankRectSky = ref TopRankRectSky;
		topRankRectSky = new Rect(2f, 150f, 468f, 25f);
		ref Rect reference37 = ref rectTodayTab;
		reference37 = new Rect(0f, 0f, 100f, 29f);
		ref Rect reference38 = ref rectWeekTab;
		reference38 = new Rect(68f, 0f, 153f, 29f);
		ref Rect reference39 = ref rectMonthTab;
		reference39 = new Rect(188f, 0f, 153f, 29f);
		ref Rect reference40 = ref rectAllTab;
		reference40 = new Rect(310f, 0f, 153f, 29f);
		ref Rect reference41 = ref rectTodayBut;
		reference41 = new Rect(16f, 2f, 62f, 15f);
		ref Rect reference42 = ref rectWeekBut;
		reference42 = new Rect(103f, 2f, 92f, 13f);
		ref Rect reference43 = ref rectMonthBut;
		reference43 = new Rect(214f, 2f, 92f, 13f);
		ref Rect reference44 = ref rectAllBut;
		reference44 = new Rect(350f, 2f, 92f, 13f);
		ref Rect reference45 = ref rectTabBar;
		reference45 = new Rect(0f, 20f, 472f, 20f);
		ref Rect reference46 = ref rectRankBack;
		reference46 = new Rect(10f, 320f, 458f, 300f);
		ref Rect reference47 = ref rectTopRank;
		reference47 = new Rect(0f, 0f, 80f, 26f);
		ref Rect reference48 = ref rectTopPlayer;
		reference48 = new Rect(80f, 0f, 290f, 26f);
		ref Rect reference49 = ref rectTopScore;
		reference49 = new Rect(370f, 0f, 107f, 26f);
		ref Vector2 reference50 = ref vecBoxSize;
		reference50 = new Vector2(0f, 28f);
		ref Rect warnWords = ref WarnWords;
		warnWords = new Rect(150f, 220f, 100f, 5f);
		ref Rect rectEPBigImg = ref RectEPBigImg;
		rectEPBigImg = new Rect(230f, 3f, 239f, 127f);
	}

	private string GetAreaName(int x, int y)
	{
		Vector2 vector = new Vector2
		{
			x = x,
			y = y
		};
		cnEvent cnEvent2 = new cnEvent(9, 5);
		cnEvent2[0] = vector;
		cnEvent.SendEvent(cnEvent2);
		return (string)cnEvent2[1];
	}

	private void ScrollWindow()
	{
		int num = 0;
		int num2 = 0;
		num = (Screen.width - InventoryManagerScript.iWidth) / 2;
		num2 = (Screen.height - InventoryManagerScript.iHeight) / 2;
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (fWindowScroll < 1f)
		{
			fWindowScroll += Time.deltaTime * fScrollFos;
			if (fWindowScroll > 1f)
			{
				fWindowScroll = 1f;
			}
			float num3 = 1f - Mathf.Sin((float)Math.PI / 2f * fWindowScroll);
			num -= (int)(((float)num + rectBeginLeftBox.width) * num3);
			GUI.enabled = false;
		}
		rectBeginLeftBox.x = num;
		rectBeginLeftBox.y = num2;
		int num4;
		if (Screen.width <= InventoryManagerScript.iWidth)
		{
			num4 = InventoryManagerScript.iWidth - 517;
		}
		else
		{
			num4 = InventoryManagerScript.iWidth - 517;
			num4 += (Screen.width - InventoryManagerScript.iWidth) / 2;
		}
		if (fWindowScroll < 1f)
		{
			fWindowScroll += Time.deltaTime * fScrollFos;
			if (fWindowScroll > 1f)
			{
				fWindowScroll = 1f;
			}
			float num5 = 1f - Mathf.Sin((float)Math.PI / 2f * fWindowScroll);
			num4 += (int)((float)(InventoryManagerScript.iWidth - num4) * num5);
			GUI.enabled = false;
		}
		ref Rect reference = ref rectBeginRightBox;
		reference = new Rect(num4, num2, rectBeginRightBox.width, rectBeginRightBox.height);
		ref Rect reference2 = ref rectLeftBack;
		reference2 = new Rect(rectBeginLeftBox.x - 8f, rectBeginLeftBox.y - 7f, 500f, 653f);
		ref Rect reference3 = ref rectClose;
		reference3 = new Rect(rectBeginRightBox.x + rectBeginRightBox.width + 5f, rectBeginRightBox.y, 30f, 30f);
		ref Rect helpButRect = ref HelpButRect;
		helpButRect = new Rect(rectBeginRightBox.x + rectBeginRightBox.width + 10f, rectBeginRightBox.y + rectBeginRightBox.height - 40f, 30f, 30f);
	}

	private void Exit()
	{
		cnEvent sendevent = new cnEvent(2, 1);
		cnEvent.SendEvent(sendevent);
		FreeAssets();
	}

	private void OnGUI()
	{
		if (cnSystemMessageManager.IsSysPopUp() || bWwwLoadEnd)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		Rect position = new Rect((Screen.width - 1920) / 2, (Screen.height - 1440) / 2, 1920f, 1440f);
		GUI.DrawTexture(position, BackPannel, ScaleMode.ScaleToFit);
		ScrollWindow();
		RankLeft();
		RankRight();
		if (GUI.Button(rectClose, "", mInventoryManagerScript.FFGuiSkin.GetStyle("closebut")))
		{
			SoundUtil.ButtonSound();
			Exit();
		}
	}

	private void InitMode(cnEvent myevent)
	{
		if (CnLoginMode.rankUrl.Length > 0)
		{
			url = CnLoginMode.rankUrl;
		}
		if (BackPannel == null)
		{
			BackPannel = AssetLoader.Load("TutorialAssets/panelback.png", typeof(Texture)) as Texture;
		}
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
		InstanceTableScript instanceTableScript = (InstanceTableScript)cnEvent2[0];
		iEpSize = 0;
		iCurPage = 0;
		IComparer comparer = new OrderInst();
		IComparer comparer2 = new OrderInst2();
		Array.Sort(instanceTableScript.m_pInstanceData, comparer2);
		Array.Sort(instanceTableScript.m_pInstanceData, comparer);
		InstanceElement[] pInstanceData = instanceTableScript.m_pInstanceData;
		int num = pInstanceData.Length;
		for (int i = 0; i < num; i++)
		{
			InstanceElement instanceElement = pInstanceData[i];
			if (0 < instanceElement.m_iIsEP)
			{
				NameStringElement nameStringElement = instanceTableScript.m_pWarpNameData[instanceElement.m_iInstanceNameID];
				if (nameStringElement.m_pstrNameString.Length > 0)
				{
					EpInfo[iEpSize].szEPName = nameStringElement.m_pstrNameString;
					EpInfo[iEpSize].szAreaName = GetAreaName(instanceElement.m_iZoneX, instanceElement.m_iZoneY);
					EpInfo[iEpSize].EP_ID = instanceElement.m_iIsEP;
					EpInfo[iEpSize].EP_BigImage = AssetLoader.Load("CharacterCreationAssets/EP_Big_" + EpInfo[iEpSize].EP_ID.ToString("00") + ".png", typeof(Texture)) as Texture;
					EpInfo[iEpSize].EP_SmallImage = AssetLoader.Load("CharacterCreationAssets/EP_Small_" + EpInfo[iEpSize].EP_ID.ToString("00") + ".png", typeof(Texture)) as Texture;
					iEpSize++;
				}
			}
		}
		iCurRank = 0;
		iCurTab = 0;
		iCurEp = 0;
		cnEvent cnEvent3 = new cnEvent(5, 10);
		cnEvent.SendEvent(cnEvent3);
		Transform transform = (Transform)cnEvent3[0];
		ms = transform.GetComponent(typeof(Status)) as Status;
		cnOwnAvatarStatus cnOwnAvatarStatus2 = transform.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		bool flag = true;
		int num2 = 0;
		while (flag)
		{
			for (int j = 0; j < 5; j++)
			{
				if (!flag)
				{
					break;
				}
				if (num2 * 5 + j >= iEpSize)
				{
					flag = false;
				}
				if (cnOwnAvatarStatus2.iEp_ID == EpInfo[num2 * 5 + j].EP_ID)
				{
					iCurPage = num2;
					iCurEp = j + 1;
					flag = false;
				}
			}
			num2++;
		}
		for (int k = 0; k < 4; k++)
		{
			for (int l = 0; l < 10; l++)
			{
				topScores[k, l].iPCUID = 0;
			}
			myScores[k].iPCUID = 0;
		}
		NpcIconMode npcIconMode = UnityEngine.Object.FindObjectOfType(typeof(NpcIconMode)) as NpcIconMode;
		strNpcname = npcIconMode.strName;
		cNPC.SendMessage("SetAvatar", npcIconMode.pTarget);
		iCurTab = 0;
		strBest = TextManager.GetStr("MY BEST SCORE TODAY") + ":";
		strTop = " " + TextManager.GetStr("TODAY'S TOP 10") + ":";
		bHigh = true;
		postdata = new WWWForm();
		postdata.AddField("PCUID", (int)ms.iUniqueID);
		postdata.AddField("EP_ID", EpInfo[iCurPage * 5 + iCurEp - 1].EP_ID);
		strLocation = EpInfo[iCurPage * 5 + iCurEp - 1].szEPName;
		strAreaName = EpInfo[iCurPage * 5 + iCurEp - 1].szAreaName;
		StartCoroutine(LoadWww(url, postdata));
	}

	public void FreeAssets()
	{
		if (BackPannel != null)
		{
			BackPannel = null;
		}
		DongLoader.GabageCollect();
	}

	private void GetScoreData(string data, ref int iIndex, ref _RankStruct tRank)
	{
		int num = 0;
		iIndex = data.IndexOf("PCUID", iIndex);
		iIndex += 7;
		num = data.IndexOf('"', iIndex);
		tRank.iPCUID = int.Parse(data.Substring(iIndex, num - iIndex));
		iIndex = data.IndexOf("Score", iIndex);
		iIndex += 7;
		num = data.IndexOf('"', iIndex);
		tRank.score = int.Parse(data.Substring(iIndex, num - iIndex));
		iIndex = data.IndexOf("Rank", iIndex);
		iIndex += 6;
		num = data.IndexOf('"', iIndex);
		tRank.Rank = int.Parse(data.Substring(iIndex, num - iIndex));
		iIndex = data.IndexOf("FirstName", iIndex);
		iIndex += 11;
		num = data.IndexOf('"', iIndex);
		tRank.szPlayer = data.Substring(iIndex, num - iIndex);
		iIndex = data.IndexOf("LastName", iIndex);
		iIndex += 10;
		num = data.IndexOf('"', iIndex);
		tRank.szPlayer += " " + data.Substring(iIndex, num - iIndex);
	}

	private IEnumerator LoadWww(string url, WWWForm postdata)
	{
		_ = 248;
		_003C_003Ec__CompilerGenerated87 obj = new _003C_003Ec__CompilerGenerated87(0, this);
		obj._003C88_003Aurl_003E = url;
		obj._003C88_003Apostdata_003E = postdata;
		return obj;
	}

	private void Update()
	{
	}

	private void RankLeft()
	{
		GUI.Label(rectLeftBack, "", mSkin.GetStyle("leftback"));
		GUI.BeginGroup(rectBeginLeftBox);
		GUI.Label(rectTitleBox, "", titleback);
		AvatarUtil.DrawCamera(ownposition, cNPC);
		GUI.Label(rectRankStr, strRank, leftBigLabel);
		Color color = new Color(1f, 1f, 0f);
		GUI.color = color;
		GUI.Label(rectNpcName, strNpcname, leftLabel);
		GUI.color = Color.white;
		GUI.Label(rectLocationBox, "", locationBack);
		GUI.Label(rectLocationStr, TextManager.GetStr("locations"), leftBigLabel);
		dist = 6;
		GUI.DrawTexture(LocRectBlack, BlackTex);
		for (int i = 0; i < 5; i++)
		{
			Rect position = new Rect(rectFirstLoc);
			position.y += (float)i * position.height;
			position.y += i * dist;
			if (iCurPage * 5 + i >= iEpSize)
			{
				break;
			}
			if (GUI.Button(position, "", mSkin.button))
			{
				GUI.enabled = false;
				fTimer = Time.time;
				iCurEp = i + 1;
				postdata = new WWWForm();
				postdata.AddField("PCUID", (int)ms.iUniqueID);
				postdata.AddField("EP_ID", EpInfo[iCurPage * 5 + i].EP_ID);
				strLocation = EpInfo[iCurPage * 5 + i].szEPName;
				strAreaName = EpInfo[iCurPage * 5 + i].szAreaName;
				bHigh = true;
				StartCoroutine(LoadWww(url, postdata));
			}
			if (iCurEp == i + 1)
			{
				GUI.DrawTexture(position, rankclicked);
			}
			Rect screenRect = new Rect(position.x + 75f, position.y - 20f, 350f, 100f);
			GUILayout.BeginArea(screenRect);
			GUILayout.FlexibleSpace();
			GUILayout.BeginVertical();
			GUILayout.FlexibleSpace();
			Color color2 = GUI.color;
			if (iCurEp == i + 1)
			{
				Color color3 = new Color(0f, 0.2f, 0.4f);
				GUI.color = color3;
			}
			GUILayout.Label(EpInfo[iCurPage * 5 + i].szEPName, leftBigLabel);
			GUILayout.Label(EpInfo[iCurPage * 5 + i].szAreaName, leftLabel);
			GUI.color = color2;
			GUILayout.FlexibleSpace();
			GUILayout.EndVertical();
			GUILayout.FlexibleSpace();
			GUILayout.EndArea();
			Rect position2 = new Rect(position.x + 5f, position.y + 5f, 68f, 68f);
			GUI.Label(position2, EpInfo[iCurPage * 5 + i].EP_SmallImage, mSkin.GetStyle("npcicon"));
			if (iCurEp == i + 1)
			{
				Rect position3 = new Rect(position.x - 3f, position.y - 3f, position.width + 6f, position.height + 6f);
				GUI.Label(position3, "", mSkin.GetStyle("TextArea"));
				Rect position4 = new Rect(position.x + position.width, position.y + 30f, 30f, 22f);
				GUI.DrawTexture(position4, PointTex);
			}
		}
		int num = iEpSize / 5;
		if (GUI.Button(rectPrevBut, TextManager.GetStr("previous") + " 5", prevBut))
		{
			iCurPage = ((iCurPage - 1 >= 0) ? (iCurPage - 1) : 0);
			iCurEp = 0;
			strLocation = "";
			strAreaName = "";
			for (int j = 0; j < 4; j++)
			{
				topScores[j, 0].iPCUID = 0;
				myScores[j].iPCUID = 0;
			}
		}
		if (GUI.Button(rectNextBut, TextManager.GetStr("next") + " 5", nextBut))
		{
			iCurPage = ((iCurPage + 1 > num) ? num : (iCurPage + 1));
			iCurEp = 0;
			strLocation = "";
			strAreaName = "";
			for (int k = 0; k < 4; k++)
			{
				topScores[k, 0].iPCUID = 0;
				myScores[k].iPCUID = 0;
			}
		}
		if (rectNextBut.Contains(Event.current.mousePosition))
		{
			r_tmp_tex = r_arrow_tex2;
		}
		else
		{
			r_tmp_tex = r_arrow_tex;
		}
		if (rectPrevBut.Contains(Event.current.mousePosition))
		{
			l_tmp_tex = l_arrow_tex2;
		}
		else
		{
			l_tmp_tex = l_arrow_tex;
		}
		GUI.DrawTexture(l_arrow_box, l_tmp_tex);
		GUI.DrawTexture(r_arrow_box, r_tmp_tex);
		int num2 = iCurPage * 5 + 1;
		int num3 = ((num2 + 4 <= iEpSize) ? (num2 + 4) : iEpSize);
		strPage = num2 + " - " + num3;
		Rect rect = rectPage;
		GUILayout.BeginArea(rectPage);
		GUILayout.FlexibleSpace();
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		Color color4 = GUI.color;
		GUI.color = Color.yellow;
		GUILayout.Label(num2 + " - " + num3, centerSmallLabel);
		GUI.color = color4;
		GUILayout.Label(" " + TextManager.GetStr("of"), centerSmallLabel);
		GUI.color = Color.yellow;
		GUILayout.Label(" " + iEpSize, centerSmallLabel);
		GUI.color = color4;
		GUILayout.Label(" " + TextManager.GetStr("Locations"), centerSmallLabel);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.EndArea();
		GUI.BeginGroup(rectBeginLocation);
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private void RankRight()
	{
		GUI.BeginGroup(rectBeginRightBox, rightBack);
		GUI.DrawTexture(MyRankRectBlack, BlackTex);
		GUI.DrawTexture(TopRankRectBlack, BlackTex);
		GUI.Label(rectRightLocation, TextManager.GetStr("location") + ":", leftBigLabel);
		Color color = new Color(1f, 1f, 0f);
		GUI.color = color;
		GUI.Label(rectRightLocationName, strLocation, leftBigLabel);
		GUI.color = Color.white;
		Color color2 = GUI.color;
		GUI.Label(rectLocationFuture, strAreaName, leftLabel);
		if (iCurEp > 0 && EpInfo[iCurPage * 5 + iCurEp - 1].EP_BigImage != null)
		{
			GUI.DrawTexture(RectEPBigImg, EpInfo[iCurPage * 5 + iCurEp - 1].EP_BigImage);
		}
		Color color3 = new Color(0.6f, 0.85f, 0.9f);
		GUI.color = color3;
		GUI.Label(rectRank, "    ", centerLabel);
		GUI.Label(rectPlayer, TextManager.GetStr("PLAYER"), centerLabel);
		GUI.Label(rectScore, TextManager.GetStr("TOP SCORE"), centerLabel);
		GUI.color = color2;
		if (myScores[iCurTab].iPCUID != 0)
		{
			Rect myRankRect = MyRankRect;
			myRankRect.x += 70f;
			myRankRect.width += 200f;
			GUI.Label(myRankRect, myScores[iCurTab].szPlayer, mSkin.GetStyle("rightlabel_s_y"));
			myRankRect.x += 270f;
			myRankRect.width -= 200f;
			GUI.Label(myRankRect, myScores[iCurTab].score.ToString(), mSkin.GetStyle("rightlabel_s_y"));
		}
		else
		{
			color2 = GUI.color;
			GUI.color = Color.yellow;
			GUI.Label(WarnWords, TextManager.GetStr("No score registered yet."), mSkin.GetStyle("rightlabel_s_y"));
			GUI.color = color2;
		}
		Color color4 = new Color(0.6f, 0.85f, 0.9f);
		GUI.color = color4;
		Rect position = new Rect(rectRank.x, rectRank.y + vecTobpStrPos.y + 10f, rectRank.width, rectRank.height);
		GUI.Label(position, TextManager.GetStr("RANK"), centerLabel);
		Rect position2 = new Rect(rectPlayer.x, rectPlayer.y + vecTobpStrPos.y + 10f, rectPlayer.width, rectPlayer.height);
		GUI.Label(position2, TextManager.GetStr("PLAYER"), centerLabel);
		Rect position3 = new Rect(rectScore.x, rectScore.y + vecTobpStrPos.y + 10f, rectScore.width, rectScore.height);
		GUI.Label(position3, TextManager.GetStr("TOP SCORE"), centerLabel);
		GUI.color = color2;
		for (int i = 0; i < 10; i++)
		{
			GUIStyle gUIStyle = leftLabel;
			if (topScores[iCurTab, i].iPCUID == 0)
			{
				break;
			}
			if (bHigh && myScores[iCurTab].iPCUID == topScores[iCurTab, i].iPCUID)
			{
				bHigh = false;
				ihighlite = i;
			}
			Rect topRankRect = TopRankRect;
			topRankRect.y += (float)i * (topRankRect.height + 30f);
			GUI.Label(topRankRect, topScores[iCurTab, i].Rank.ToString(), mSkin.GetStyle("rightlabel_s_y"));
			topRankRect.x += 70f;
			topRankRect.width += 200f;
			GUI.Label(topRankRect, topScores[iCurTab, i].szPlayer, mSkin.GetStyle("rightlabel_s_y"));
			topRankRect.x += 270f;
			topRankRect.width -= 200f;
			GUI.Label(topRankRect, topScores[iCurTab, i].score.ToString(), mSkin.GetStyle("rightlabel_s_y"));
		}
		if (!bHigh)
		{
			HighliteRect.y += 30 * ihighlite;
			GUI.Label(HighliteRect, "", mSkin.GetStyle("rankhighlight"));
			HighliteRect.y -= 30 * ihighlite;
			GUIStyle style = mSkin.GetStyle("righthighlabel");
			Rect topRankRect2 = TopRankRect;
			topRankRect2.y += (float)ihighlite * (topRankRect2.height + 30f);
			GUI.Label(topRankRect2, topScores[iCurTab, ihighlite].Rank.ToString(), style);
			topRankRect2.x += 70f;
			topRankRect2.width += 200f;
			GUI.Label(topRankRect2, topScores[iCurTab, ihighlite].szPlayer, style);
			topRankRect2.x += 270f;
			topRankRect2.width -= 200f;
			GUI.Label(topRankRect2, topScores[iCurTab, ihighlite].score.ToString(), style);
		}
		GUI.BeginGroup(rectBeginTabButton);
		GUI.Label(rectTabBar, "", tabBar);
		if (rectAllBut.Contains(Event.current.mousePosition))
		{
			GUI.Label(rectAllTab, "", weekTabOver);
		}
		else
		{
			GUI.Label(rectAllTab, "", weekTab);
		}
		if (GUI.Button(rectAllBut, TextManager.GetStr("all time"), centerBut))
		{
			iCurTab = 3;
			strBest = TextManager.GetStr("MY ALL TIME BEST SCORE") + ":";
			strTop = " " + TextManager.GetStr("ALL TIME TOP 10") + ":";
			bHigh = true;
		}
		if (rectMonthBut.Contains(Event.current.mousePosition))
		{
			GUI.Label(rectMonthTab, "", weekTabOver);
		}
		else
		{
			GUI.Label(rectMonthTab, "", weekTab);
		}
		if (GUI.Button(rectMonthBut, TextManager.GetStr("this month"), centerBut))
		{
			iCurTab = 2;
			strBest = TextManager.GetStr("MY BEST SCORE THIS MONTH") + ":";
			strTop = " " + TextManager.GetStr("THIS MONTH'S TOP 10") + ":";
			bHigh = true;
		}
		if (rectWeekBut.Contains(Event.current.mousePosition))
		{
			GUI.Label(rectWeekTab, "", weekTabOver);
		}
		else
		{
			GUI.Label(rectWeekTab, "", weekTab);
		}
		if (GUI.Button(rectWeekBut, TextManager.GetStr("this week"), centerBut))
		{
			iCurTab = 1;
			strBest = TextManager.GetStr("MY BEST SCORE THIS WEEK") + ":";
			strTop = " " + TextManager.GetStr("THIS WEEK'S TOP 10") + ":";
			bHigh = true;
		}
		if (rectTodayBut.Contains(Event.current.mousePosition))
		{
			GUI.Label(rectTodayTab, "", todayTabOver);
		}
		else
		{
			GUI.Label(rectTodayTab, "", todayTab);
		}
		if (GUI.Button(rectTodayBut, TextManager.GetStr("today"), centerBut))
		{
			iCurTab = 0;
			strBest = TextManager.GetStr("MY BEST SCORE TODAY") + ":";
			strTop = " " + TextManager.GetStr("TODAY'S TOP 10") + ":";
			bHigh = true;
		}
		GUI.Label(TabBox, "", mSkin.GetStyle("tabbackbox"));
		if (iCurTab == 0)
		{
			GUI.Label(rectTodayTab, "", today);
		}
		else if (iCurTab == 1)
		{
			GUI.Label(rectWeekTab, "", week);
		}
		else if (iCurTab == 2)
		{
			GUI.Label(rectMonthTab, "", week);
		}
		else if (iCurTab == 3)
		{
			GUI.Label(rectAllTab, "", week);
		}
		GUI.Label(rectMonthBut, TextManager.GetStr("this month"), centerBut);
		GUI.Label(rectWeekBut, TextManager.GetStr("this week"), centerBut);
		GUI.Label(rectTodayBut, TextManager.GetStr("today"), centerBut);
		GUI.Label(rectAllBut, TextManager.GetStr("all time"), centerBut);
		GUI.DrawTexture(MyRankRectSky, SkyTex);
		GUI.DrawTexture(TopRankRectSky, SkyTex);
		GUI.EndGroup();
		GUI.Label(rectMybest, strBest, mSkin.GetStyle("rightbiglabel"));
		GUI.Label(rectTop, strTop, mSkin.GetStyle("rightbiglabel"));
		GUI.EndGroup();
		GUI.Button(HelpButRect, "", mSkin.GetStyle("helpbut"));
	}
}
