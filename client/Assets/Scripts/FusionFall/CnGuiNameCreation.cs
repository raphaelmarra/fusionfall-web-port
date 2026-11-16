using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CnGuiNameCreation : MonoBehaviour
{
	public enum eNameType
	{
		eFirstName,
		eMiddleName,
		eLastName
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated161
		{
			internal int _003C162_003AiLen_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated162
		{
			internal float _003C163_003AStartTime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated163
		{
			internal int _003C164_003AiTemp2_003E;
		}

		internal eNameType _003C2_003AnameType_003E;

		internal int _003C2_003AiID_003E;

		internal CnGuiNameCreation _003C2_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated163 _003C2_003Ascope164_003E;

		internal _003C_003Ec__CompilerGenerated162 _003C2_003Ascope163_003E;

		internal _003C_003Ec__CompilerGenerated161 _003C2_003Ascope162_003E;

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

		public _003C_003Ec__CompilerGenerated1(int _0024PC, CnGuiNameCreation parent)
		{
			this._0024PC = _0024PC;
			_003C2_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C2_003AiID_003E = (int)_003C2_003AnameType_003E;
					_ = 7;
					_003C2_003Ascope162_003E = new _003C_003Ec__CompilerGenerated161();
					if (_003C2_003AiID_003E == 0)
					{
						_003C2_003Ascope162_003E._003C162_003AiLen_003E = _003C2_003A_003C_003ETHIS_003E.arrFirstName.Length - 1;
					}
					else if (_003C2_003AiID_003E == 1)
					{
						_003C2_003Ascope162_003E._003C162_003AiLen_003E = _003C2_003A_003C_003ETHIS_003E.arrMiddleName.Length - 1;
					}
					else
					{
						_003C2_003Ascope162_003E._003C162_003AiLen_003E = _003C2_003A_003C_003ETHIS_003E.arrLastName.Length - 1;
					}
					_003C2_003A_003C_003ETHIS_003E.bAnimScrollUp[_003C2_003AiID_003E] = true;
					_ = 8;
					_003C2_003Ascope163_003E = new _003C_003Ec__CompilerGenerated162();
					_003C2_003Ascope163_003E._003C163_003AStartTime_003E = Time.realtimeSinceStartup;
					goto IL_02a3;
				case 1:
					{
						if (!(_003C2_003A_003C_003ETHIS_003E.fScrollAmount[_003C2_003AiID_003E] >= (float)_003C2_003A_003C_003ETHIS_003E.iListItemHeight))
						{
							_003C2_003A_003C_003ETHIS_003E.fScrollAmount[_003C2_003AiID_003E] += Mathf.RoundToInt(Time.deltaTime * Mathf.Clamp(Time.realtimeSinceStartup - _003C2_003Ascope163_003E._003C163_003AStartTime_003E, 1f, _003C2_003A_003C_003ETHIS_003E.fMaxScrollSpeed) * (_003C2_003A_003C_003ETHIS_003E.fScrollSpeed * 100f));
							_0024current = new WaitForEndOfFrame();
							_0024PC = 1;
							return true;
						}
						_003C2_003A_003C_003ETHIS_003E.fScrollAmount[_003C2_003AiID_003E] = 0f;
						_003C2_003A_003C_003ETHIS_003E.iListOffset[_003C2_003AiID_003E]--;
						if (_003C2_003A_003C_003ETHIS_003E.iListOffset[_003C2_003AiID_003E] < 0)
						{
							_003C2_003A_003C_003ETHIS_003E.iListOffset[_003C2_003AiID_003E] = _003C2_003Ascope162_003E._003C162_003AiLen_003E - 1;
						}
						if (_003C2_003A_003C_003ETHIS_003E.iFlipped[_003C2_003AiID_003E] == 1 || _003C2_003A_003C_003ETHIS_003E.iFlipped[_003C2_003AiID_003E] == -1)
						{
							_003C2_003A_003C_003ETHIS_003E.iReplaceIndex[_003C2_003AiID_003E]--;
							if (_003C2_003A_003C_003ETHIS_003E.iReplaceIndex[_003C2_003AiID_003E] < 0)
							{
								_003C2_003A_003C_003ETHIS_003E.iReplaceIndex[_003C2_003AiID_003E] = _003C2_003A_003C_003ETHIS_003E.iListItemCount + 1;
							}
						}
						_003C2_003A_003C_003ETHIS_003E.arrButtonItem[_003C2_003AiID_003E, _003C2_003A_003C_003ETHIS_003E.iReplaceIndex[_003C2_003AiID_003E]] = _003C2_003A_003C_003ETHIS_003E.iListOffset[_003C2_003AiID_003E];
						_003C2_003A_003C_003ETHIS_003E.iFlipped[_003C2_003AiID_003E] = 1;
						goto IL_02a3;
					}
					IL_02a3:
					if (_003C2_003A_003C_003ETHIS_003E.bButtonUp[_003C2_003AiID_003E])
					{
						goto case 1;
					}
					_003C2_003A_003C_003ETHIS_003E.bAnimScrollUp[_003C2_003AiID_003E] = false;
					_ = 9;
					_003C2_003Ascope164_003E = new _003C_003Ec__CompilerGenerated163();
					_003C2_003Ascope164_003E._003C164_003AiTemp2_003E = _003C2_003A_003C_003ETHIS_003E.iReplaceIndex[_003C2_003AiID_003E] + 3;
					_003C2_003Ascope164_003E._003C164_003AiTemp2_003E %= 7;
					if (_003C2_003AiID_003E == 0)
					{
						_003C2_003A_003C_003ETHIS_003E.iCurFirstNameIndex = _003C2_003A_003C_003ETHIS_003E.arrButtonItem[_003C2_003AiID_003E, _003C2_003Ascope164_003E._003C164_003AiTemp2_003E] + 1;
					}
					else if (_003C2_003AiID_003E == 1)
					{
						_003C2_003A_003C_003ETHIS_003E.iCurMiddleNameIndex = _003C2_003A_003C_003ETHIS_003E.arrButtonItem[_003C2_003AiID_003E, _003C2_003Ascope164_003E._003C164_003AiTemp2_003E] + 1;
					}
					else if (_003C2_003AiID_003E == 2)
					{
						_003C2_003A_003C_003ETHIS_003E.iCurLastNameIndex = _003C2_003A_003C_003ETHIS_003E.arrButtonItem[_003C2_003AiID_003E, _003C2_003Ascope164_003E._003C164_003AiTemp2_003E] + 1;
					}
					_003C2_003A_003C_003ETHIS_003E.SetCompleteName(_003C2_003AnameType_003E);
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
	private class _003C_003Ec__CompilerGenerated2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated164
		{
			internal float _003C165_003AStartTime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated165
		{
			internal int _003C166_003AiTemp_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated166
		{
			internal int _003C167_003AiTemp2_003E;
		}

		internal eNameType _003C3_003AnameType_003E;

		internal int _003C3_003AiID_003E;

		internal CnGuiNameCreation _003C3_003A_003C_003ETHIS_003E;

		internal int _003C3_003AiLen_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated166 _003C3_003Ascope167_003E;

		internal _003C_003Ec__CompilerGenerated165 _003C3_003Ascope166_003E;

		internal _003C_003Ec__CompilerGenerated164 _003C3_003Ascope165_003E;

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

		public _003C_003Ec__CompilerGenerated2(int _0024PC, CnGuiNameCreation parent)
		{
			this._0024PC = _0024PC;
			_003C3_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C3_003AiID_003E = (int)_003C3_003AnameType_003E;
					if (_003C3_003AiID_003E == 0)
					{
						_003C3_003AiLen_003E = _003C3_003A_003C_003ETHIS_003E.arrFirstName.Length - 1;
					}
					else if (_003C3_003AiID_003E == 1)
					{
						_003C3_003AiLen_003E = _003C3_003A_003C_003ETHIS_003E.arrMiddleName.Length - 1;
					}
					else
					{
						_003C3_003AiLen_003E = _003C3_003A_003C_003ETHIS_003E.arrLastName.Length - 1;
					}
					_003C3_003A_003C_003ETHIS_003E.bAnimScrollDown[_003C3_003AiID_003E] = true;
					_ = 10;
					_003C3_003Ascope165_003E = new _003C_003Ec__CompilerGenerated164();
					_003C3_003Ascope165_003E._003C165_003AStartTime_003E = Time.realtimeSinceStartup;
					goto IL_02d8;
				case 1:
					{
						if (!(_003C3_003A_003C_003ETHIS_003E.fScrollAmount[_003C3_003AiID_003E] <= (float)(-_003C3_003A_003C_003ETHIS_003E.iListItemHeight)))
						{
							_003C3_003A_003C_003ETHIS_003E.fScrollAmount[_003C3_003AiID_003E] -= Mathf.RoundToInt(Time.deltaTime * Mathf.Clamp(Time.realtimeSinceStartup - _003C3_003Ascope165_003E._003C165_003AStartTime_003E, 1f, _003C3_003A_003C_003ETHIS_003E.fMaxScrollSpeed) * (_003C3_003A_003C_003ETHIS_003E.fScrollSpeed * 100f));
							_0024current = new WaitForEndOfFrame();
							_0024PC = 1;
							return true;
						}
						_003C3_003A_003C_003ETHIS_003E.fScrollAmount[_003C3_003AiID_003E] = 0f;
						_003C3_003A_003C_003ETHIS_003E.iListOffset[_003C3_003AiID_003E]++;
						if (_003C3_003A_003C_003ETHIS_003E.iListOffset[_003C3_003AiID_003E] == _003C3_003AiLen_003E)
						{
							_003C3_003A_003C_003ETHIS_003E.iListOffset[_003C3_003AiID_003E] = 0;
						}
						if (_003C3_003A_003C_003ETHIS_003E.iFlipped[_003C3_003AiID_003E] == 0 || _003C3_003A_003C_003ETHIS_003E.iFlipped[_003C3_003AiID_003E] == -1)
						{
							_003C3_003A_003C_003ETHIS_003E.iReplaceIndex[_003C3_003AiID_003E]++;
							if (_003C3_003A_003C_003ETHIS_003E.iReplaceIndex[_003C3_003AiID_003E] >= _003C3_003A_003C_003ETHIS_003E.iListItemCount + 2)
							{
								_003C3_003A_003C_003ETHIS_003E.iReplaceIndex[_003C3_003AiID_003E] = 0;
							}
						}
						_003C3_003A_003C_003ETHIS_003E.iFlipped[_003C3_003AiID_003E] = 0;
						_ = 11;
						_003C3_003Ascope166_003E = new _003C_003Ec__CompilerGenerated165();
						_003C3_003Ascope166_003E._003C166_003AiTemp_003E = _003C3_003A_003C_003ETHIS_003E.iListOffset[_003C3_003AiID_003E] + 6;
						if (_003C3_003Ascope166_003E._003C166_003AiTemp_003E >= _003C3_003AiLen_003E)
						{
							_003C3_003Ascope166_003E._003C166_003AiTemp_003E -= _003C3_003AiLen_003E;
						}
						_003C3_003A_003C_003ETHIS_003E.arrButtonItem[_003C3_003AiID_003E, _003C3_003A_003C_003ETHIS_003E.iReplaceIndex[_003C3_003AiID_003E]] = _003C3_003Ascope166_003E._003C166_003AiTemp_003E;
						goto IL_02d8;
					}
					IL_02d8:
					if (_003C3_003A_003C_003ETHIS_003E.bButtonDown[_003C3_003AiID_003E])
					{
						goto case 1;
					}
					_003C3_003A_003C_003ETHIS_003E.bAnimScrollDown[_003C3_003AiID_003E] = false;
					_ = 12;
					_003C3_003Ascope167_003E = new _003C_003Ec__CompilerGenerated166();
					_003C3_003Ascope167_003E._003C167_003AiTemp2_003E = _003C3_003A_003C_003ETHIS_003E.iReplaceIndex[_003C3_003AiID_003E] + 4;
					_003C3_003Ascope167_003E._003C167_003AiTemp2_003E %= 7;
					if (_003C3_003AiID_003E == 0)
					{
						_003C3_003A_003C_003ETHIS_003E.iCurFirstNameIndex = _003C3_003A_003C_003ETHIS_003E.arrButtonItem[_003C3_003AiID_003E, _003C3_003Ascope167_003E._003C167_003AiTemp2_003E] + 1;
					}
					else if (_003C3_003AiID_003E == 1)
					{
						_003C3_003A_003C_003ETHIS_003E.iCurMiddleNameIndex = _003C3_003A_003C_003ETHIS_003E.arrButtonItem[_003C3_003AiID_003E, _003C3_003Ascope167_003E._003C167_003AiTemp2_003E] + 1;
					}
					else if (_003C3_003AiID_003E == 2)
					{
						_003C3_003A_003C_003ETHIS_003E.iCurLastNameIndex = _003C3_003A_003C_003ETHIS_003E.arrButtonItem[_003C3_003AiID_003E, _003C3_003Ascope167_003E._003C167_003AiTemp2_003E] + 1;
					}
					_003C3_003A_003C_003ETHIS_003E.SetCompleteName(_003C3_003AnameType_003E);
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

	public Rect rectFullWindow;

	private Texture texBG;

	public Rect rectBigWindow;

	public GUISkin skinThis;

	public Rect rectFirstName;

	public Rect rectMiddleName;

	public Rect rectLastName;

	public Rect rectButtonUp1;

	public Rect rectButtonDown1;

	public Rect rectButtonUp2;

	public Rect rectButtonDown2;

	public Rect rectButtonUp3;

	public Rect rectButtonDown3;

	public Rect rectBox1;

	public Rect rectBox2;

	public Rect rectBox3;

	public Rect rectLabel;

	public Rect rectTextField;

	public Rect rectTextField2;

	public Rect rectButtonRand;

	public Rect rectButtonExit;

	public Rect rectButtonTypeIn;

	public Rect rectButtonSave;

	public string[] arrFirstName;

	public string[] arrMiddleName;

	public string[] arrLastName;

	public string strCurFirstName;

	public string strCurLastName;

	public int iCurFirstNameIndex = 1;

	public int iCurMiddleNameIndex = 1;

	public int iCurLastNameIndex = 1;

	public string strCompleteName = "";

	public string strOwnCompleteName = "";

	public GUIStyle style;

	public GUIStyle style2;

	public CnCharNameCreationMode nameCreationMode;

	public bool bGUIEnabled = true;

	public bool bRandomName;

	public bool bGenerate = true;

	public bool bCheckSucc;

	public bool bCheckOnly = true;

	public bool bPressed;

	public int iListItemCount;

	public int iListItemHeight;

	public float fScrollSpeed;

	public float fMaxScrollSpeed;

	public int[,] arrButtonItem;

	public int[] iListOffset;

	public float[] fScrollAmount;

	public bool[] bButtonUp;

	public bool[] bButtonDown;

	public bool[] bAnimScrollDown;

	public bool[] bAnimScrollUp;

	public int[] iReplaceIndex;

	public int[] iFlipped;

	private int iWidth = 145;

	private void Start()
	{
		UnityEngine.Random.seed = (int)DateTime.Now.Ticks;
		ref Rect reference = ref rectFullWindow;
		reference = new Rect(0f, 0f, 1920f, 1440f);
		ref Rect reference2 = ref rectBigWindow;
		reference2 = new Rect(0f, 0f, 672f, 365f);
		ref Rect reference3 = ref rectFirstName;
		reference3 = new Rect(119f, 112f, 146f, 180f);
		ref Rect reference4 = ref rectMiddleName;
		reference4 = new Rect(264f, 112f, 146f, 180f);
		ref Rect reference5 = ref rectLastName;
		reference5 = new Rect(408f, 112f, 146f, 180f);
		iCurLastNameIndex = 0;
		iCurMiddleNameIndex = 0;
		iCurFirstNameIndex = 0;
		strCurFirstName = "";
		strCurLastName = "";
		ref Rect reference6 = ref rectLabel;
		reference6 = new Rect(20f, 20f, 600f, 30f);
		ref Rect reference7 = ref rectTextField;
		reference7 = new Rect(100f, rectBigWindow.height - 60f, 300f, 35f);
		ref Rect reference8 = ref rectButtonRand;
		reference8 = new Rect(567f, 192f, 92f, 20f);
		ref Rect reference9 = ref rectButtonExit;
		reference9 = new Rect(9f, 323f, 68f, 29f);
		ref Rect reference10 = ref rectButtonTypeIn;
		reference10 = new Rect(Screen.width / 2 - 60, Screen.height - 100, 230f, 40f);
		ref Rect reference11 = ref rectButtonSave;
		reference11 = new Rect(525f, 322f, 135f, 29f);
		style = new GUIStyle();
		iCurLastNameIndex = 1;
		iCurMiddleNameIndex = 1;
		iCurFirstNameIndex = 1;
		InitNameList();
		nameCreationMode = GetComponent(typeof(CnCharNameCreationMode)) as CnCharNameCreationMode;
		iListItemCount = 5;
		iListItemHeight = 30;
		fScrollSpeed = 1.5f;
		fMaxScrollSpeed = 3f;
		arrButtonItem = new int[3, iListItemCount + 2];
		iListOffset = new int[3];
		fScrollAmount = new float[3];
		bButtonUp = new bool[3];
		bButtonDown = new bool[3];
		bAnimScrollDown = new bool[3];
		bAnimScrollUp = new bool[3];
		iReplaceIndex = new int[3];
		iFlipped = new int[3];
		iListOffset[0] = arrFirstName.Length - 4;
		iListOffset[1] = arrMiddleName.Length - 4;
		iListOffset[2] = arrLastName.Length - 4;
		for (int i = 0; i < 3; i++)
		{
			fScrollAmount[i] = 0f;
			bButtonUp[i] = false;
			bButtonDown[i] = false;
			bAnimScrollDown[i] = false;
			bAnimScrollUp[i] = false;
			arrButtonItem[i, 0] = iListOffset[i];
			arrButtonItem[i, 1] = iListOffset[i] + 1;
			arrButtonItem[i, 2] = iListOffset[i] + 2;
			arrButtonItem[i, 3] = 0;
			arrButtonItem[i, 4] = 1;
			arrButtonItem[i, 5] = 2;
			arrButtonItem[i, 6] = 3;
			iReplaceIndex[i] = iListItemCount + 2;
			iFlipped[i] = -1;
		}
	}

	public void LoadAssets()
	{
		if (texBG == null)
		{
			texBG = AssetLoader.Load("CharacterCreationAssets/charcreationBG.png", typeof(Texture)) as Texture;
		}
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		GUI.skin = skinThis;
		rectFullWindow.x = (Screen.width - 1920) / 2;
		rectFullWindow.y = (Screen.height - 1440) / 2;
		GUI.DrawTexture(rectFullWindow, texBG);
		GUI.depth = 8;
		if (!bGUIEnabled || cnSystemMessageManager.IsSysPopUp())
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		rectBigWindow.x = ((float)Screen.width - rectBigWindow.width) / 2f;
		rectBigWindow.y = ((float)Screen.height - rectBigWindow.height) / 2f;
		GUI.BeginGroup(rectBigWindow, "", "CCNameBG");
		Rect position = new Rect(5f, 5f, 250f, 20f);
		GUI.Label(position, TextManager.GetStr("CHARACTER CREATION"));
		if (localized.local == eLocal.US)
		{
			bCheckOnly = false;
			if (!bGenerate)
			{
				Rect position2 = new Rect(90f, 33f, 231f, 26f);
				if (GUI.Button(position2, TextManager.GetStr("GENERATE A NAME"), "TabButton"))
				{
					bGenerate = true;
					SoundUtil.Playsound("Tab_Click01");
				}
			}
			else
			{
				Rect position3 = new Rect(354f, 31f, 231f, 26f);
				if (GUI.Button(position3, TextManager.GetStr("CREATE YOUR OWN"), "TabButton"))
				{
					bGenerate = false;
					SoundUtil.Playsound("Tab_Click01");
				}
			}
			Rect position4 = new Rect(220f, 30f, 231f, 26f);
			GUI.Label(position4, "-" + TextManager.GetStr("OR") + "-", "OrText");
			if (bGenerate)
			{
				DoNameGenerateTab();
			}
			else
			{
				DoCreateOwnTab();
			}
			if (bGenerate)
			{
				Rect position5 = new Rect(200f, 316f, 270f, 40f);
				GUI.Label(position5, TextManager.GetStr("Names must have at least two parts.") + "\n" + TextManager.GetStr("Single-word names will not be accepted."), "Transparent4");
			}
			else
			{
				Rect position6 = new Rect(100f, 316f, 420f, 40f);
				GUI.Label(position6, TextManager.GetStr("Names must have at least two parts.") + "\n" + TextManager.GetStr("Custom first names cannot exceed 8 characters.") + "\n" + TextManager.GetStr("Custom last names cannot exceed 16 characters."), "Transparent4");
			}
		}
		else if (localized.local == eLocal.KOREA)
		{
			Rect position7 = new Rect(354f, 33f, 231f, 26f);
			if (GUI.Button(position7, TextManager.GetStr("CREATE YOUR OWN"), "TabButton"))
			{
				bGenerate = false;
				SoundUtil.Playsound("Tab_Click01");
			}
			DoCreateOwnTab();
			Rect position8 = new Rect(100f, 316f, 420f, 40f);
			GUI.Label(position8, TextManager.GetStr("Names must have at least two parts.") + "\n" + TextManager.GetStr("Custom first names cannot exceed 8 characters.") + "\n" + TextManager.GetStr("Custom last names cannot exceed 16 characters."), "Transparent4");
		}
		if (GUI.Button(rectButtonExit, TextManager.GetStr("EXIT"), "ExitButton"))
		{
			cnSystemMessageManager.SendSystemMessageBox(gameObject, 198, "ExitNameCreation", "", (string[])null);
		}
		if (GUI.Button(rectButtonSave, TextManager.GetStr("CONTINUE")))
		{
			SoundUtil.Playsound("Continue_01");
			if (localized.local == eLocal.US)
			{
				if (bGenerate)
				{
					Logger.Log(strCurLastName);
					if (strCompleteName == "")
					{
						cnSystemMessageManager.SendSystemMessageBox(gameObject, 199, "", "", (string[])null);
					}
					else if (strCurLastName == "")
					{
						cnSystemMessageManager.SendSystemMessageBox(gameObject, 200, "", "", (string[])null);
					}
					else
					{
						cnEvent cnEvent2 = new cnEvent();
						cnEvent2[0] = strCurFirstName;
						cnEvent2[1] = strCurLastName;
						cnEvent2[2] = iCurFirstNameIndex;
						cnEvent2[3] = iCurMiddleNameIndex;
						cnEvent2[4] = iCurLastNameIndex;
						nameCreationMode.FinalNameCheck(cnEvent2);
					}
				}
				else
				{
					string text = "";
					string text2 = "";
					string[] array = strOwnCompleteName.Split(new char[1] { ' ' });
					if (strOwnCompleteName == "")
					{
						cnSystemMessageManager.SendSystemMessageBox(gameObject, 199, "", "", (string[])null);
					}
					else if (array.Length == 1)
					{
						cnSystemMessageManager.SendSystemMessageBox(gameObject, 202, "", "", (string[])null);
					}
					else if (array[0].Length > 8)
					{
						cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, gameObject, "", "", "Custom first names cannot exceed eight characters.");
					}
					else if (array[1].Length > 16)
					{
						cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, gameObject, "", "", "Custom last names cannot exceed sixteen characters.");
					}
					else
					{
						text = array[0];
						for (int i = 1; i < array.Length; i++)
						{
							text2 += array[i];
							if (i != array.Length - 1)
							{
								text2 += " ";
							}
						}
					}
					Logger.Log(text + " " + text2);
					cnEvent cnEvent3 = new cnEvent();
					cnEvent3[0] = text;
					cnEvent3[1] = text2;
					nameCreationMode.SubmitName(cnEvent3);
				}
			}
			else if (localized.local == eLocal.KOREA)
			{
				if (bCheckSucc)
				{
					if (nameCreationMode.strFinalLastName != strOwnCompleteName)
					{
						bCheckSucc = false;
						cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, gameObject, "", "", "Name changed.Name Check First!!");
					}
					else
					{
						cnEvent cnEvent4 = new cnEvent();
						cnEvent4[0] = "";
						cnEvent4[1] = strOwnCompleteName;
						cnEvent4[2] = 0;
						cnEvent4[3] = 0;
						cnEvent4[4] = 0;
						nameCreationMode.FinalNameCheck(cnEvent4);
					}
				}
				else
				{
					cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, gameObject, "", "", "Name Check First!!");
				}
			}
		}
		GUI.EndGroup();
		if (cnOption.graphicOption.bWindow)
		{
			Rect position9 = new Rect(Screen.width - 45, Screen.height - 35, 35f, 31f);
			if (GUI.Button(position9, "", "FullscreenToggleF"))
			{
				goto IL_07de;
			}
		}
		if (!cnOption.graphicOption.bWindow)
		{
			Rect position10 = new Rect(Screen.width - 45, Screen.height - 35, 35f, 31f);
			if (!GUI.Button(position10, "", "FullscreenToggleW"))
			{
				return;
			}
			goto IL_07de;
		}
		return;
		IL_07de:
		cnOption.ToggleScreen();
	}

	private void DoNameGenerateTab()
	{
		Rect position = new Rect(0f, 32f, 671f, 285f);
		GUI.Box(position, "", "TabArea1");
		Rect position2 = new Rect(90f, 31f, 231f, 26f);
		GUI.Label(position2, TextManager.GetStr("GENERATE A NAME"), "TabText");
		Rect position3 = new Rect(76f, 65f, 524f, 30f);
		GUI.Label(position3, strCompleteName, "NameDisplay");
		Rect position4 = new Rect(119f, 124f, 435f, 156f);
		GUI.Box(position4, "", "ScrollBG");
		Rect rectPos = new Rect(120f, 112f, 146f, 180f);
		DoScrollControl(rectPos, eNameType.eFirstName);
		Rect rectPos2 = new Rect(264f, 112f, 146f, 180f);
		DoScrollControl(rectPos2, eNameType.eMiddleName);
		Rect rectPos3 = new Rect(408f, 112f, 146f, 180f);
		DoScrollControl(rectPos3, eNameType.eLastName);
		Rect position5 = new Rect(121f, 127f, 432f, 150f);
		GUI.Box(position5, "", "NameShade");
		style2 = new GUIStyle("Button");
		style2.font = GUI.skin.GetStyle("TabButton").font;
		if (GUI.Button(rectButtonRand, TextManager.GetStr("RANDOM"), style2))
		{
			MakeRandomName();
			SoundUtil.Playsound("Randomize");
		}
	}

	private void DoCreateOwnTab()
	{
		Rect position = new Rect(0f, 30f, 671f, 286f);
		GUI.Box(position, "", "TabArea2");
		Rect position2 = new Rect(354f, 31f, 231f, 26f);
		GUI.Label(position2, TextManager.GetStr("CREATE YOUR OWN"), "TabText");
		if (localized.local == eLocal.US)
		{
			style.font = GUI.skin.GetStyle("TabButton").font;
			GUIStyleState normal = style.normal;
			Color textColor = new Color(204f, 255f, 255f);
			normal.textColor = textColor;
			style.alignment = TextAnchor.MiddleCenter;
			Rect position3 = new Rect(168f, 103f, 341f, 25f);
			GUI.Label(position3, TextManager.GetStr("WANT TO CREATE YOUR OWN NAME?"), style);
			Rect position4 = new Rect(142f, 139f, 396f, 58f);
			GUI.Label(position4, TextManager.GetStr("Type in the name you wish to use and \n click 'CONTINUE'. Your custom name\n will be submitted for review.", "\n", "\n"), "Transparent5");
			Rect position5 = new Rect(146f, 217f, 383f, 28f);
			strOwnCompleteName = GUI.TextField(position5, strOwnCompleteName, 26);
			if (GUI.changed)
			{
				strOwnCompleteName = CoordUtil.StringSplit(strOwnCompleteName, '\n');
			}
		}
		if (localized.local != eLocal.KOREA)
		{
			return;
		}
		Rect position6 = new Rect(130f, 150f, 383f, 28f);
		strOwnCompleteName = GUI.TextField(position6, strOwnCompleteName, 10);
		if (GUI.changed)
		{
			strOwnCompleteName = CoordUtil.StringSplit(strOwnCompleteName, '\n');
		}
		Rect position7 = new Rect(520f, 150f, 100f, 26f);
		if (GUI.Button(position7, "Check"))
		{
			if (strOwnCompleteName == "")
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 199, "", "", (string[])null);
			}
			else if (strOwnCompleteName.Length < 2)
			{
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 199, "", "", (string[])null);
			}
			else if (strOwnCompleteName.Length > 10)
			{
				cnSystemMessageManager.SendSystemMessageBox(cnSystemMessageElement.Type.eMsg_Ok, gameObject, "", "", "Name too long!");
			}
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2[0] = strOwnCompleteName;
			cnEvent2[1] = "";
			bCheckOnly = true;
			nameCreationMode.SubmitName2(cnEvent2);
		}
	}

	private void InitNameList()
	{
		cnEvent cnEvent2 = new cnEvent(1, 0);
		cnEvent2[0] = 8;
		cnEvent.SendEvent(cnEvent2);
		NameTableScript nameTableScript = (NameTableScript)cnEvent2[0];
		int num = nameTableScript.m_pFirstName.Length;
		arrFirstName = new string[num];
		for (int i = 0; i < num; i++)
		{
			arrFirstName[i] = ((NameStringElement)nameTableScript.GetAt(0, i)).m_pstrNameString;
		}
		num = nameTableScript.m_pMiddleName.Length;
		arrMiddleName = new string[num];
		for (int i = 0; i < num; i++)
		{
			arrMiddleName[i] = ((NameStringElement)nameTableScript.GetAt(1, i)).m_pstrNameString;
		}
		num = nameTableScript.m_pLastName.Length;
		arrLastName = new string[num];
		for (int i = 0; i < num; i++)
		{
			arrLastName[i] = ((NameStringElement)nameTableScript.GetAt(2, i)).m_pstrNameString;
		}
	}

	private void SetNameIndex(eNameType iType)
	{
		int num;
		int num2;
		switch (iType)
		{
		case eNameType.eFirstName:
			num = iCurFirstNameIndex;
			num2 = arrFirstName.Length;
			break;
		case eNameType.eMiddleName:
			num = iCurMiddleNameIndex;
			num2 = arrMiddleName.Length;
			break;
		default:
			num = iCurLastNameIndex;
			num2 = arrLastName.Length;
			break;
		}
		if (num == num2 - 3)
		{
			iListOffset[(int)iType] = num2 - 7;
			arrButtonItem[(int)iType, 0] = iListOffset[(int)iType];
			arrButtonItem[(int)iType, 1] = iListOffset[(int)iType] + 1;
			arrButtonItem[(int)iType, 2] = iListOffset[(int)iType] + 2;
			arrButtonItem[(int)iType, 3] = iListOffset[(int)iType] + 3;
			arrButtonItem[(int)iType, 4] = iListOffset[(int)iType] + 4;
			arrButtonItem[(int)iType, 5] = iListOffset[(int)iType] + 5;
			arrButtonItem[(int)iType, 6] = 0;
		}
		else if (num == num2 - 2)
		{
			iListOffset[(int)iType] = num2 - 6;
			arrButtonItem[(int)iType, 0] = iListOffset[(int)iType];
			arrButtonItem[(int)iType, 1] = iListOffset[(int)iType] + 1;
			arrButtonItem[(int)iType, 2] = iListOffset[(int)iType] + 2;
			arrButtonItem[(int)iType, 3] = iListOffset[(int)iType] + 3;
			arrButtonItem[(int)iType, 4] = iListOffset[(int)iType] + 4;
			arrButtonItem[(int)iType, 5] = 0;
			arrButtonItem[(int)iType, 6] = 1;
		}
		else if (num == num2 - 1)
		{
			iListOffset[(int)iType] = num2 - 5;
			arrButtonItem[(int)iType, 0] = iListOffset[(int)iType];
			arrButtonItem[(int)iType, 1] = iListOffset[(int)iType] + 1;
			arrButtonItem[(int)iType, 2] = iListOffset[(int)iType] + 2;
			arrButtonItem[(int)iType, 3] = iListOffset[(int)iType] + 3;
			arrButtonItem[(int)iType, 4] = 0;
			arrButtonItem[(int)iType, 5] = 1;
			arrButtonItem[(int)iType, 6] = 2;
		}
		else
		{
			switch (num)
			{
			case 1:
				iListOffset[(int)iType] = num2 - 4;
				arrButtonItem[(int)iType, 0] = iListOffset[(int)iType];
				arrButtonItem[(int)iType, 1] = iListOffset[(int)iType] + 1;
				arrButtonItem[(int)iType, 2] = iListOffset[(int)iType] + 2;
				arrButtonItem[(int)iType, 3] = 0;
				arrButtonItem[(int)iType, 4] = 1;
				arrButtonItem[(int)iType, 5] = 2;
				arrButtonItem[(int)iType, 6] = 3;
				break;
			case 2:
				iListOffset[(int)iType] = num2 - 3;
				arrButtonItem[(int)iType, 0] = iListOffset[(int)iType];
				arrButtonItem[(int)iType, 1] = iListOffset[(int)iType] + 1;
				arrButtonItem[(int)iType, 2] = 0;
				arrButtonItem[(int)iType, 3] = 1;
				arrButtonItem[(int)iType, 4] = 2;
				arrButtonItem[(int)iType, 5] = 3;
				arrButtonItem[(int)iType, 6] = 4;
				break;
			case 3:
				iListOffset[(int)iType] = num2 - 2;
				arrButtonItem[(int)iType, 0] = iListOffset[(int)iType];
				arrButtonItem[(int)iType, 1] = 0;
				arrButtonItem[(int)iType, 2] = 1;
				arrButtonItem[(int)iType, 3] = 2;
				arrButtonItem[(int)iType, 4] = 3;
				arrButtonItem[(int)iType, 5] = 4;
				arrButtonItem[(int)iType, 6] = 5;
				break;
			default:
				iListOffset[(int)iType] = num - 4;
				arrButtonItem[(int)iType, 0] = iListOffset[(int)iType];
				arrButtonItem[(int)iType, 1] = num - 3;
				arrButtonItem[(int)iType, 2] = num - 2;
				arrButtonItem[(int)iType, 3] = num - 1;
				arrButtonItem[(int)iType, 4] = num;
				arrButtonItem[(int)iType, 5] = num + 1;
				arrButtonItem[(int)iType, 6] = num + 2;
				break;
			}
		}
		fScrollAmount[(int)iType] = 0f;
		bButtonUp[(int)iType] = false;
		bButtonDown[(int)iType] = false;
		bAnimScrollDown[(int)iType] = false;
		bAnimScrollUp[(int)iType] = false;
		iReplaceIndex[(int)iType] = iListItemCount + 2;
		iFlipped[(int)iType] = -1;
	}

	public void SetCompleteName(eNameType iType)
	{
		strCurFirstName = arrFirstName[iCurFirstNameIndex];
		string text = arrMiddleName[iCurMiddleNameIndex];
		if (text == " ")
		{
			text = "";
		}
		string text2 = arrLastName[iCurLastNameIndex];
		if (text2 == " ")
		{
			text2 = "";
		}
		if (text.Contains(" ") || text == "")
		{
			string text3;
			if (text2.Length > 0)
			{
				char[] array = text2.ToCharArray();
				char c = array[0];
				array[0] = char.ToUpper(c);
				text3 = new string(array);
			}
			else
			{
				text3 = "";
			}
			strCurLastName = text + text3;
		}
		else
		{
			string text3;
			if (text2.Length > 0)
			{
				char[] array2 = text2.ToCharArray();
				char c2 = array2[0];
				array2[0] = char.ToLower(c2);
				text3 = new string(array2);
			}
			else
			{
				text3 = "";
			}
			strCurLastName = text + text3;
		}
		strCompleteName = strCurFirstName + " " + strCurLastName;
	}

	public void RandomNameSucc()
	{
		bGUIEnabled = true;
		SetNameIndex(eNameType.eFirstName);
		SetNameIndex(eNameType.eMiddleName);
		SetNameIndex(eNameType.eLastName);
		SetCompleteName(eNameType.eFirstName);
		bRandomName = false;
	}

	public void MakeRandomName()
	{
		bGUIEnabled = false;
		bRandomName = true;
		iCurFirstNameIndex = UnityEngine.Random.Range(1, arrFirstName.Length - 1);
		iCurMiddleNameIndex = UnityEngine.Random.Range(2, arrMiddleName.Length - 1);
		iCurLastNameIndex = UnityEngine.Random.Range(2, arrLastName.Length - 1);
		string text = arrFirstName[iCurFirstNameIndex];
		string text2 = arrMiddleName[iCurMiddleNameIndex];
		string text3 = arrLastName[iCurLastNameIndex];
		if (text.Length > 0 && text2.Length > 0 && text3.Length > 0)
		{
			if (text2.Contains(" "))
			{
				char[] array = text3.ToCharArray();
				char c = array[0];
				array[0] = char.ToUpper(c);
				string text4 = new string(array);
				text3 = text2 + text4;
			}
			else
			{
				char[] array2 = text3.ToCharArray();
				char c2 = array2[0];
				array2[0] = char.ToLower(c2);
				string text4 = new string(array2);
				text3 = text2 + text4;
			}
			cnEvent cnEvent2 = new cnEvent();
			cnEvent2[0] = text;
			cnEvent2[1] = text3;
			cnEvent2[2] = iCurFirstNameIndex;
			cnEvent2[3] = iCurMiddleNameIndex;
			cnEvent2[4] = iCurLastNameIndex;
			nameCreationMode.FinalNameCheck(cnEvent2);
		}
	}

	private void DoScrollControl(Rect rectPos, eNameType nameType)
	{
		string[] array = nameType switch
		{
			eNameType.eFirstName => arrFirstName, 
			eNameType.eMiddleName => arrMiddleName, 
			_ => arrLastName, 
		};
		int num = array.Length - 1;
		GUI.BeginGroup(rectPos);
		bool[] array2 = bButtonUp;
		Rect position = new Rect(0f, 0f, 147f, 16f);
		array2[(int)nameType] = GUI.RepeatButton(position, "", "ScrollUpButton");
		if (!bAnimScrollUp[(int)nameType] && bButtonUp[(int)nameType])
		{
			StartCoroutine(DoScrollUp(nameType));
		}
		Rect position2 = new Rect(0f, 16f, 146f, iListItemCount * iListItemHeight);
		GUI.BeginGroup(position2);
		for (int i = 0; i < iListItemCount + 2; i++)
		{
			int num2 = arrButtonItem[(int)nameType, i] - iListOffset[(int)nameType];
			string text = array[arrButtonItem[(int)nameType, i] + 1];
			if (text == " ")
			{
				text = "<" + TextManager.GetStr("BLANK") + ">";
			}
			if (Math.Abs(num2) < num - 6)
			{
				Rect position3 = new Rect(0f, (float)(num2 * iListItemHeight) + fScrollAmount[(int)nameType] - (float)iListItemHeight, 146f, iListItemHeight);
				GUI.Label(position3, text, "Transparent");
			}
			else if (num2 < 0)
			{
				Rect position4 = new Rect(0f, (float)((num + num2) * iListItemHeight) + fScrollAmount[(int)nameType] - (float)iListItemHeight, 146f, iListItemHeight);
				GUI.Label(position4, text, "Transparent");
			}
			else
			{
				Rect position5 = new Rect(0f, (float)((num - num2) * iListItemHeight) + fScrollAmount[(int)nameType] - (float)iListItemHeight, 146f, iListItemHeight);
				GUI.Label(position5, text, "Transparent");
			}
		}
		GUI.EndGroup();
		bool[] array3 = bButtonDown;
		Rect position6 = new Rect(0f, 164f, 147f, 16f);
		array3[(int)nameType] = GUI.RepeatButton(position6, "", "ScrollDownButton");
		if (!bAnimScrollDown[(int)nameType] && bButtonDown[(int)nameType])
		{
			StartCoroutine(DoScrollDown(nameType));
		}
		GUI.EndGroup();
	}

	private IEnumerator DoScrollUp(eNameType nameType)
	{
		_ = 5;
		_003C_003Ec__CompilerGenerated1 obj = new _003C_003Ec__CompilerGenerated1(0, this);
		obj._003C2_003AnameType_003E = nameType;
		return obj;
	}

	private IEnumerator DoScrollDown(eNameType nameType)
	{
		_ = 6;
		_003C_003Ec__CompilerGenerated2 obj = new _003C_003Ec__CompilerGenerated2(0, this);
		obj._003C3_003AnameType_003E = nameType;
		return obj;
	}
}
