using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

public class CnLoginMode : MonoBehaviour
{
	public enum FuncType
	{
		Login,
		ReceivePacket,
		Help,
		Register,
		ManageAccount,
		Community,
		Setup,
		Quit,
		InitLoginMode,
		AutoLogin,
		GetSelectedServer,
		SetSelectedServer,
		ResetIDPW,
		WarpShard,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated167
		{
			internal cnEvent _003C168_003Amyevent_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated168
		{
			internal CnGuiLogin _003C169_003Alog_003E;
		}

		internal CnLoginMode _003C4_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated168 _003C4_003Ascope169_003E;

		internal _003C_003Ec__CompilerGenerated167 _003C4_003Ascope168_003E;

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

		public _003C_003Ec__CompilerGenerated3(int _0024PC, CnLoginMode parent)
		{
			this._0024PC = _0024PC;
			_003C4_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C4_003A_003C_003ETHIS_003E.loginUI = _003C4_003A_003C_003ETHIS_003E.GetComponent(typeof(CnGuiLogin)) as CnGuiLogin;
					_003C4_003A_003C_003ETHIS_003E.eualaUI = _003C4_003A_003C_003ETHIS_003E.GetComponent(typeof(CnGuiEUALA)) as CnGuiEUALA;
					if ((bool)_003C4_003A_003C_003ETHIS_003E.eualaUI)
					{
						_003C4_003A_003C_003ETHIS_003E.eualaUI.enabled = false;
					}
					_0024current = _003C4_003A_003C_003ETHIS_003E.StartCoroutine(SetLoginServerAddress());
					_0024PC = 1;
					break;
				case 1:
					_0024current = _003C4_003A_003C_003ETHIS_003E.StartCoroutine(SetRankUrl());
					_0024PC = 2;
					break;
				case 2:
					_0024current = _003C4_003A_003C_003ETHIS_003E.StartCoroutine(AssetLoader.DoBaseUrlLookup());
					_0024PC = 3;
					break;
				case 3:
					_ = 16;
					_003C4_003Ascope168_003E = new _003C_003Ec__CompilerGenerated167();
					_003C4_003Ascope168_003E._003C168_003Amyevent_003E = new cnEvent(9, 7);
					cnEvent.SendEvent(_003C4_003Ascope168_003E._003C168_003Amyevent_003E);
					_ = 17;
					_003C4_003Ascope169_003E = new _003C_003Ec__CompilerGenerated168();
					_003C4_003Ascope169_003E._003C169_003Alog_003E = _003C4_003A_003C_003ETHIS_003E.GetComponent(typeof(CnGuiLogin)) as CnGuiLogin;
					if (!Application.isEditor)
					{
						_003C4_003Ascope169_003E._003C169_003Alog_003E.bLogInput = false;
						_003C4_003A_003C_003ETHIS_003E.fDelayTime = 3f;
						Application.ExternalCall("authDoCallback", _003C4_003A_003C_003ETHIS_003E.gameObject);
					}
					else
					{
						_003C4_003Ascope169_003E._003C169_003Alog_003E.bLogInput = true;
					}
					GameFrame.bSaveResolution = true;
					_0024PC = -1;
					goto default;
				default:
					return false;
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

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated169
		{
			internal WWW _003C170_003Awww_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated170
		{
			internal int _003C171_003AiCount_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated171
		{
			internal int _003C172_003AstartIndex_003E;
		}

		internal string _003C5_003AourURL_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated171 _003C5_003Ascope172_003E;

		internal _003C_003Ec__CompilerGenerated170 _003C5_003Ascope171_003E;

		internal _003C_003Ec__CompilerGenerated169 _003C5_003Ascope170_003E;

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

		public _003C_003Ec__CompilerGenerated4(int _0024PC)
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
					if (Application.platform == RuntimePlatform.WindowsWebPlayer || Application.platform == RuntimePlatform.OSXWebPlayer)
					{
						_003C5_003AourURL_003E = "rankurl.txt";
						Logger.Log("Connecting to " + _003C5_003AourURL_003E);
						_ = 18;
						_003C5_003Ascope170_003E = new _003C_003Ec__CompilerGenerated169();
						_003C5_003Ascope170_003E._003C170_003Awww_003E = new WWW(_003C5_003AourURL_003E);
						_0024current = _003C5_003Ascope170_003E._003C170_003Awww_003E;
						_0024PC = 1;
						break;
					}
					rankUrl = "http://ffadmin.turner.com/eprecord/get_highscores.php";
					_0024PC = -1;
					goto default;
				case 1:
					_ = 19;
					_003C5_003Ascope171_003E = new _003C_003Ec__CompilerGenerated170();
					_003C5_003Ascope171_003E._003C171_003AiCount_003E = 0;
					goto case 2;
				case 2:
					if (_003C5_003Ascope170_003E._003C170_003Awww_003E.error != null)
					{
						_003C5_003Ascope171_003E._003C171_003AiCount_003E++;
						_003C5_003Ascope170_003E._003C170_003Awww_003E = new WWW(_003C5_003AourURL_003E);
						if (_003C5_003Ascope171_003E._003C171_003AiCount_003E <= 5)
						{
							_0024current = new WaitForSeconds(0.5f);
							_0024PC = 2;
							break;
						}
						_0024PC = -1;
					}
					else if (_003C5_003Ascope170_003E._003C170_003Awww_003E.data.Length == 0 || _003C5_003Ascope170_003E._003C170_003Awww_003E.error != null)
					{
						Debug.LogError("rankurl.txt has a zero length.  Using default login server info");
						_0024PC = -1;
					}
					else
					{
						_ = 20;
						_003C5_003Ascope172_003E = new _003C_003Ec__CompilerGenerated171();
						_003C5_003Ascope172_003E._003C172_003AstartIndex_003E = _003C5_003Ascope170_003E._003C170_003Awww_003E.data.IndexOf("\n");
						if (_003C5_003Ascope172_003E._003C172_003AstartIndex_003E > 0)
						{
							rankUrl = _003C5_003Ascope170_003E._003C170_003Awww_003E.data.Substring(0, _003C5_003Ascope172_003E._003C172_003AstartIndex_003E);
						}
						else
						{
							rankUrl = _003C5_003Ascope170_003E._003C170_003Awww_003E.data;
						}
						Logger.Log("Connecting to " + rankUrl);
						_0024PC = -1;
					}
					goto default;
				default:
					return false;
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
	private class _003C_003Ec__CompilerGenerated5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated172
		{
			internal WWW _003C173_003Awww_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated173
		{
			internal int _003C174_003AiCount_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated174
		{
			internal int _003C175_003AstartIndex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated175
		{
			internal int _003C176_003AstopIndex_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated176
		{
			internal string _003C177_003AloginServerIP_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated177
		{
			internal int _003C178_003AloginServerPort_003E;
		}

		internal string _003C6_003AourURL_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated174 _003C6_003Ascope175_003E;

		internal _003C_003Ec__CompilerGenerated172 _003C6_003Ascope173_003E;

		internal _003C_003Ec__CompilerGenerated173 _003C6_003Ascope174_003E;

		internal _003C_003Ec__CompilerGenerated176 _003C6_003Ascope177_003E;

		internal _003C_003Ec__CompilerGenerated175 _003C6_003Ascope176_003E;

		internal _003C_003Ec__CompilerGenerated177 _003C6_003Ascope178_003E;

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

		public _003C_003Ec__CompilerGenerated5(int _0024PC)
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
					if (Application.platform == RuntimePlatform.WindowsWebPlayer || Application.platform == RuntimePlatform.OSXWebPlayer)
					{
						_003C6_003AourURL_003E = "loginInfo.php";
					}
					else
					{
						_003C6_003AourURL_003E = "file:///" + Application.dataPath + "/WWW/loginInfo.txt";
						strLoginServerAddress = "10.189.141.92";
						nLoginServerPort = 23000;
					}
					Logger.Log("Connecting to " + _003C6_003AourURL_003E);
					_ = 21;
					_003C6_003Ascope173_003E = new _003C_003Ec__CompilerGenerated172();
					_003C6_003Ascope173_003E._003C173_003Awww_003E = new WWW(_003C6_003AourURL_003E);
					_0024current = _003C6_003Ascope173_003E._003C173_003Awww_003E;
					_0024PC = 1;
					break;
				case 1:
					_ = 22;
					_003C6_003Ascope174_003E = new _003C_003Ec__CompilerGenerated173();
					_003C6_003Ascope174_003E._003C174_003AiCount_003E = 0;
					goto case 2;
				case 2:
					if (_003C6_003Ascope173_003E._003C173_003Awww_003E.error != null)
					{
						Debug.LogError("Error loading login info from " + _003C6_003AourURL_003E + ": " + _003C6_003Ascope173_003E._003C173_003Awww_003E.error);
						_003C6_003Ascope174_003E._003C174_003AiCount_003E++;
						_003C6_003Ascope173_003E._003C173_003Awww_003E = new WWW(_003C6_003AourURL_003E);
						if (_003C6_003Ascope174_003E._003C174_003AiCount_003E <= 5)
						{
							_0024current = new WaitForSeconds(0.5f);
							_0024PC = 2;
							break;
						}
						Debug.LogError("Failed login " + (_003C6_003Ascope174_003E._003C174_003AiCount_003E - 1) + " times, falling back to default login info");
						_0024PC = -1;
					}
					else if (_003C6_003Ascope173_003E._003C173_003Awww_003E.data.Length == 0)
					{
						Debug.LogError(_003C6_003AourURL_003E + " has a zero length.  Using default login server info");
						_0024PC = -1;
					}
					else
					{
						_ = 23;
						_003C6_003Ascope175_003E = new _003C_003Ec__CompilerGenerated174();
						_003C6_003Ascope175_003E._003C175_003AstartIndex_003E = _003C6_003Ascope173_003E._003C173_003Awww_003E.data.IndexOf(":");
						_ = 24;
						_003C6_003Ascope176_003E = new _003C_003Ec__CompilerGenerated175();
						_003C6_003Ascope176_003E._003C176_003AstopIndex_003E = _003C6_003Ascope173_003E._003C173_003Awww_003E.data.Length;
						_ = 25;
						_003C6_003Ascope177_003E = new _003C_003Ec__CompilerGenerated176();
						_003C6_003Ascope177_003E._003C177_003AloginServerIP_003E = _003C6_003Ascope173_003E._003C173_003Awww_003E.data.Substring(0, _003C6_003Ascope175_003E._003C175_003AstartIndex_003E);
						_ = 26;
						_003C6_003Ascope178_003E = new _003C_003Ec__CompilerGenerated177();
						_003C6_003Ascope178_003E._003C178_003AloginServerPort_003E = Convert.ToInt32(_003C6_003Ascope173_003E._003C173_003Awww_003E.data.Substring(_003C6_003Ascope175_003E._003C175_003AstartIndex_003E + 1, _003C6_003Ascope176_003E._003C176_003AstopIndex_003E - _003C6_003Ascope175_003E._003C175_003AstartIndex_003E - 1));
						Logger.Log("Login server located at " + _003C6_003Ascope177_003E._003C177_003AloginServerIP_003E + ":" + _003C6_003Ascope178_003E._003C178_003AloginServerPort_003E);
						strLoginServerAddress = _003C6_003Ascope177_003E._003C177_003AloginServerIP_003E;
						nLoginServerPort = _003C6_003Ascope178_003E._003C178_003AloginServerPort_003E;
						_0024PC = -1;
					}
					goto default;
				default:
					return false;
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

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[14];

	private CnGuiLogin loginUI;

	private CnGuiEUALA eualaUI;

	private int iServerSelected;

	private int iServerPortSelected;

	public static string strLoginServerAddress = "10.189.141.92";

	public static int nLoginServerPort = 23000;

	public static string rankUrl = "";

	public int iLoginVerA = 1;

	public int iLoginVerB;

	public int iLoginVerC = 44;

	public static int logVer;

	public bool bAutoLogin;

	public bool bWebLogin;

	private bool bWebLoginSend;

	public string strRegistrationURL = "https://audience.fusionfall.com/ff/regWizard.do?_flowId=fusionfall-registration-flow";

	public string strHelpURL = "http://help.fusionfall.com";

	public string strManageAccountURL = "https://audience.fusionfall.com/ff/login.do";

	public string strForumsURL = "http://forums.fusionfall.com";

	public string strQuitURL = "http://fusionfall.com";

	private float fDelayTime;

	private bool bWarpShard;

	private string TEGid;

	private string authid;

	private string info;

	private string url;

	private string szID;

	private IEnumerator Start()
	{
		_ = 13;
		_003C_003Ec__CompilerGenerated3 obj = new _003C_003Ec__CompilerGenerated3(0, this);
		return obj;
	}

	private static IEnumerator SetRankUrl()
	{
		_ = 14;
		_003C_003Ec__CompilerGenerated4 obj = new _003C_003Ec__CompilerGenerated4(0);
		return obj;
	}

	private static IEnumerator SetLoginServerAddress()
	{
		_ = 15;
		_003C_003Ec__CompilerGenerated5 obj = new _003C_003Ec__CompilerGenerated5(0);
		return obj;
	}

	private void DelayWebLogin()
	{
		fDelayTime -= Time.deltaTime;
		if (fDelayTime < 0f)
		{
			CnGuiLogin cnGuiLogin = GetComponent(typeof(CnGuiLogin)) as CnGuiLogin;
			cnGuiLogin.bLogInput = true;
		}
		if (bWebLogin)
		{
			if (AssetLoader.IsReadyFor(AssetLoader.Mode.CharacterSelection) && !bWebLoginSend)
			{
				cnEvent sendevent = new cnEvent(18, 2);
				cnEvent.SendEvent(sendevent);
				SendLogin(TEGid, authid);
			}
		}
		else if (AssetLoader.IsReadyFor(AssetLoader.Mode.CharacterSelection) && !localized.bIsFontLoad)
		{
			cnEvent sendevent2 = new cnEvent(18, 2);
			cnEvent.SendEvent(sendevent2);
		}
	}

	private void Awake()
	{
		arrayCallFunc[0] = Login;
		arrayCallFunc[1] = ReceivePacket;
		arrayCallFunc[2] = Help;
		arrayCallFunc[3] = Register;
		arrayCallFunc[4] = ManageAccount;
		arrayCallFunc[5] = Community;
		arrayCallFunc[6] = Setup;
		arrayCallFunc[7] = Quit;
		arrayCallFunc[8] = InitLoginMode;
		arrayCallFunc[9] = AutoLogin;
		arrayCallFunc[10] = GetSelectedServer;
		arrayCallFunc[11] = SetSelectedServer;
		arrayCallFunc[12] = ResetIDPW;
		arrayCallFunc[13] = ReceiveWarpShard;
	}

	private void GetSelectedServer(cnEvent myevent)
	{
		myevent[0] = iServerSelected;
	}

	private void SetSelectedServer(cnEvent myevent)
	{
		iServerSelected = (sbyte)myevent[0];
		Logger.Log("SetSelectedServer : " + iServerSelected);
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void Update()
	{
		DelayWebLogin();
	}

	private void Login(cnEvent myEvent)
	{
		bAutoLogin = false;
		string strName = (string)myEvent[0];
		string strPassword = (string)myEvent[1];
		iServerSelected = (int)myEvent[2];
		iServerPortSelected = (int)myEvent[3];
		bWebLogin = false;
		SendLogin(strName, strPassword);
	}

	private void AutoLogin(cnEvent myEvent)
	{
		bAutoLogin = true;
		loginUI.bWarpShard = false;
		if (!bWebLogin)
		{
			SendLogin(loginUI.textString1, loginUI.textString2);
		}
		else
		{
			DoAuth(0);
		}
	}

	private void SendLogin(string strName, string strPassword)
	{
		if ((strName.Length > 0 && strPassword.Length > 0) || bWebLogin)
		{
			cnEvent cnEvent2 = new cnEvent(3, 0);
			cnEvent2[0] = strLoginServerAddress;
			cnEvent2[1] = nLoginServerPort;
			Logger.Log(strLoginServerAddress);
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(3, 2);
			sP_CL2LS_REQ_LOGIN sP_CL2LS_REQ_LOGIN2 = default;
			Debug.Log("loginid : " + strName);
			Logger.Log("password : " + strPassword);
			sP_CL2LS_REQ_LOGIN2.iClientVerA = iLoginVerA;
			sP_CL2LS_REQ_LOGIN2.iClientVerB = iLoginVerB;
			sP_CL2LS_REQ_LOGIN2.iClientVerC = iLoginVerC;
			logVer = iLoginVerC;
			if (bWebLogin)
			{
				sP_CL2LS_REQ_LOGIN2.szCookie_TEGid = new byte[64];
				sP_CL2LS_REQ_LOGIN2.szCookie_authid = new byte[64];
				IntPtr source = Marshal.StringToCoTaskMemAnsi(strName);
				Marshal.Copy(source, sP_CL2LS_REQ_LOGIN2.szCookie_TEGid, 0, strName.Length);
				source = Marshal.StringToCoTaskMemAnsi(strPassword);
				Marshal.Copy(source, sP_CL2LS_REQ_LOGIN2.szCookie_authid, 0, strPassword.Length);
				sP_CL2LS_REQ_LOGIN2.iLoginType = 2;
				string text = "WebLogin " + strLoginServerAddress + " " + sP_CL2LS_REQ_LOGIN2.iLoginType;
			}
			else
			{
				sP_CL2LS_REQ_LOGIN2.szID = strName;
				sP_CL2LS_REQ_LOGIN2.szPassword = strPassword;
				sP_CL2LS_REQ_LOGIN2.iLoginType = 1;
			}
			bWebLoginSend = true;
			csSocketData csSocketData2 = new csSocketData();
			csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_LOGIN)), 301989889);
			csSocketData2.SetStruct(sP_CL2LS_REQ_LOGIN2, 0);
			cnEvent2[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent2);
		}
		else
		{
			loginUI.bButtonLogin = false;
		}
	}

	private void tokenLogin(string strName, string strPassword)
	{
		if (bWebLogin)
		{
			cnEvent cnEvent2 = new cnEvent(3, 0);
			cnEvent2[0] = strLoginServerAddress;
			cnEvent2[1] = nLoginServerPort;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(3, 2);
			sP_CL2LS_REQ_LOGIN sP_CL2LS_REQ_LOGIN2 = default;
			Logger.Log("loginid : " + strName);
			Logger.Log("password : " + strPassword);
			sP_CL2LS_REQ_LOGIN2.iClientVerA = iLoginVerA;
			sP_CL2LS_REQ_LOGIN2.iClientVerB = iLoginVerB;
			sP_CL2LS_REQ_LOGIN2.iClientVerC = iLoginVerC;
			logVer = iLoginVerC;
			sP_CL2LS_REQ_LOGIN2.szCookie_TEGid = new byte[64];
			sP_CL2LS_REQ_LOGIN2.szCookie_authid = new byte[64];
			IntPtr source = Marshal.StringToCoTaskMemAnsi(strName);
			Marshal.Copy(source, sP_CL2LS_REQ_LOGIN2.szCookie_TEGid, 0, strName.Length);
			source = Marshal.StringToCoTaskMemAnsi(strPassword);
			Marshal.Copy(source, sP_CL2LS_REQ_LOGIN2.szCookie_authid, 0, strPassword.Length);
			sP_CL2LS_REQ_LOGIN2.iLoginType = 2;
			sP_CL2LS_REQ_LOGIN2.szID = " ";
			sP_CL2LS_REQ_LOGIN2.szPassword = " ";
			csSocketData csSocketData2 = new csSocketData();
			csSocketData2.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_LOGIN)), 301989889);
			csSocketData2.SetStruct(sP_CL2LS_REQ_LOGIN2, 0);
			cnEvent2[0] = csSocketData2;
			cnEvent.SendEvent(cnEvent2);
		}
		else
		{
			loginUI.bButtonLogin = false;
		}
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		switch (csSocketData2.GetPacketType())
		{
		case 553648129u:
		{
			sP_LS2CL_REP_LOGIN_SUCC structT2 = csSocketData2.GetStructT<sP_LS2CL_REP_LOGIN_SUCC>(0);
			Logger.Log("sP_LS2CL_REP_LOGIN_SUCC Creat_64Bit_Key");
			csSocketManager.EKey = csSocketManager.Creat_64Bit_Key(structT2.uiSvrTime, structT2.iCharCount + 1, structT2.iSlotNum + 1);
			csSocketManager.FEKey = csSocketManager.Creat_64Bit_Key(csSocketManager.Get_DefaultKey(), logVer, 1);
			if (localized.local == eLocal.US)
			{
				Debug.Log("Us_sP_LS2CL_REP_LOGIN_SUCC: " + structT2.szID);
				if (structT2.iCharCount > 0)
				{
					cnEvent sendevent = new cnEvent(18, 1);
					cnEvent.SendEvent(sendevent);
					sendevent = new cnEvent(2, 0);
					sendevent[0] = 2;
					cnEvent.SendEvent(sendevent);
					szID = structT2.szID;
					sendevent = new cnEvent(2, 3, 1);
					sendevent[0] = structT2;
					sendevent[1] = structT2.szID;
					sendevent[2] = iServerSelected;
					sendevent[3] = iServerPortSelected;
					sendevent[4] = !bAutoLogin;
					sendevent[5] = bWarpShard;
					bWarpShard = false;
					loginUI.bWarpShard = false;
					cnEvent.SendEvent(sendevent);
				}
				else
				{
					int num = 1;
					cnEvent sendevent2 = new cnEvent(18, 1);
					cnEvent.SendEvent(sendevent2);
					szID = structT2.szID;
					sendevent2 = new cnEvent(2, 4, 1);
					sendevent2[0] = 2;
					sendevent2[1] = structT2;
					sendevent2[2] = structT2.szID;
					sendevent2[3] = iServerSelected;
					sendevent2[4] = iServerPortSelected;
					sendevent2[5] = !bAutoLogin;
					sendevent2[6] = false;
					cnEvent.SendEvent(sendevent2);
					cnOption.soundOption.Apply();
					sendevent2 = new cnEvent(2, 0);
					sendevent2[0] = 21;
					cnEvent.SendEvent(sendevent2);
					sendevent2 = new cnEvent(2, 3, 1);
					sendevent2[0] = 0L;
					sendevent2[1] = cnDexterShipEventScene.eEventScene.NameCreate;
					sendevent2[2] = num;
					sendevent2[3] = null;
					cnEvent.SendEvent(sendevent2);
					sendevent2 = new cnEvent(9, 6);
					cnEvent.SendEvent(sendevent2);
				}
			}
			else if (localized.local == eLocal.KOREA)
			{
				if (loginUI.bToggleSave)
				{
					PlayerPrefs.SetInt("IDSaved", 1);
					PlayerPrefs.SetString("UserID", structT2.szID);
				}
				else
				{
					PlayerPrefs.SetInt("IDSaved", 0);
				}
				bAutoLogin = false;
				cnEvent sendevent3 = new cnEvent(18, 1);
				cnEvent.SendEvent(sendevent3);
				sendevent3 = new cnEvent(2, 0);
				sendevent3[0] = 26;
				cnEvent.SendEvent(sendevent3);
				szID = structT2.szID;
				sendevent3 = new cnEvent(2, 3, 1);
				sendevent3[0] = structT2;
				sendevent3[1] = structT2.szID;
				sendevent3[2] = iServerSelected;
				sendevent3[3] = iServerPortSelected;
				sendevent3[4] = !bAutoLogin;
				sendevent3[5] = bWarpShard;
				bWarpShard = false;
				loginUI.bWarpShard = false;
				cnEvent.SendEvent(sendevent3);
			}
			GameObject gameObject = GameObject.FindGameObjectWithTag("GlobalManager");
			SlangChecker slangChecker = gameObject.GetComponent("SlangChecker") as SlangChecker;
			slangChecker.Init();
			break;
		}
		case 553648130u:
		{
			sP_LS2CL_REP_LOGIN_FAIL structT = csSocketData2.GetStructT<sP_LS2CL_REP_LOGIN_FAIL>(0);
			szID = structT.szID;
			Logger.Log(structT.szID);
			switch (structT.iErrorCode)
			{
			case 0:
				Logger.Log("Login fail: DB Connection Error");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, base.gameObject, "", "", "DB connection error");
				break;
			case 1:
				Logger.Log("Login fail: login ID error");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, base.gameObject, "", "", "Sorry, the ID you have entered does not exist. Please try again.");
				break;
			case 2:
				Logger.Log("Login fail: login password error");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, base.gameObject, "", "", "Sorry, the ID and Password you have entered do not match. Please try again.");
				break;
			case 3:
				Logger.Log("Login fail: already logged in");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_OkCancel, base.gameObject, "DisconnectConnection", "", "ID already in use. Disconnect existing connection?");
				break;
			case 4:
				Logger.Log("Login fail: login ID error");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, base.gameObject, "", "", "Login error");
				break;
			case 5:
				Logger.Log("Login fail: login password error");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, base.gameObject, "", "", "Login error");
				break;
			case 6:
				Logger.Log("Login fail: version error");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_OkCancel, base.gameObject, "", "", "Client version outdated");
				break;
			case 7:
				Logger.Log("Login fail: not a authorized beta user");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_OkCancel, base.gameObject, "", "", "You are not an authorized beta tester");
				break;
			case 8:
				Logger.Log("Login fail: CN member services connection error");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_OkCancel, base.gameObject, "", "", "Authentication connection error");
				break;
			case 9:
				Logger.Log("Login fail: EUALA error");
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_OkCancel, base.gameObject, "", "", "Updated EUALA acceptance required");
				break;
			}
			loginUI.bButtonLogin = false;
			break;
		}
		}
	}

	private void DisconnectConnection()
	{
		cnEvent.SendPacket(Packet: new sP_CL2LS_REQ_PC_EXIT_DUPLICATE
		{
			szID = szID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REQ_PC_EXIT_DUPLICATE)), iPackID: 301989899);
		if (bWebLogin)
		{
			Thread.Sleep(1500);
			SendLogin(TEGid, authid);
		}
	}

	private void Help(cnEvent myEvent)
	{
		Application.OpenURL(strHelpURL);
	}

	private void Register(cnEvent myEvent)
	{
		Application.OpenURL(strRegistrationURL);
	}

	private void ManageAccount(cnEvent myEvent)
	{
		Application.OpenURL(strManageAccountURL);
	}

	private void Community(cnEvent myEvent)
	{
		Application.OpenURL(strForumsURL);
	}

	private void Setup(cnEvent myEvent)
	{
	}

	private void Quit(cnEvent myEvent)
	{
		Application.OpenURL(strQuitURL);
		Application.Quit();
	}

	private void InitLoginMode(cnEvent myEvent)
	{
		eualaUI.enabled = false;
		loginUI.enabled = true;
		loginUI.bButtonLogin = false;
		cnEvent sendevent = new cnEvent(9, 7);
		cnEvent.SendEvent(sendevent);
	}

	private void ResetIDPW(cnEvent myEvent)
	{
		loginUI.textString1 = "";
		loginUI.textString2 = "";
		int num = PlayerPrefs.GetInt("IDSaved", 0);
		if (num == 1)
		{
			loginUI.bToggleSave = true;
			loginUI.textString1 = PlayerPrefs.GetString("UserID", "");
		}
	}

	public void SetTEGid(string tegid)
	{
		TEGid = tegid;
	}

	public void SetAuthid(string authID)
	{
		authid = authID;
	}

	public void DoAuth(int param)
	{
		CnGuiLogin cnGuiLogin = GetComponent(typeof(CnGuiLogin)) as CnGuiLogin;
		bWebLoginSend = false;
		if (TEGid != null && authid != null)
		{
			cnGuiLogin.bLogInput = false;
			bWebLogin = true;
			fDelayTime = 65000f;
			if (AssetLoader.IsReadyFor(AssetLoader.Mode.CharacterSelection))
			{
				SendLogin(TEGid, authid);
			}
		}
		else
		{
			cnGuiLogin.bLogInput = true;
			NotCookie(param);
		}
	}

	public void NotCookie(int param)
	{
		CnGuiLogin cnGuiLogin = GetComponent(typeof(CnGuiLogin)) as CnGuiLogin;
		cnGuiLogin.bLogInput = true;
	}

	public void SelectLogServer(int iServer)
	{
		switch (iServer)
		{
		case 0:
			strLoginServerAddress = "192.168.2.155";
			break;
		case 1:
			strLoginServerAddress = "192.168.2.160";
			break;
		case 2:
			strLoginServerAddress = "192.168.2.160";
			break;
		}
	}

	private void ReceiveWarpShard(cnEvent myevent)
	{
		bWarpShard = true;
		loginUI.bWarpShard = bWarpShard;
		bAutoLogin = true;
		if (!bWebLogin)
		{
			SendLogin(loginUI.textString1, loginUI.textString2);
		}
		else
		{
			DoAuth(0);
		}
	}

	private void LateUpdate()
	{
	}
}
