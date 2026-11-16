using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class cnGuiFirstUse : MonoBehaviour
{
	public struct sIconInfo
	{
		public int iTableID;

		public int iLinkHelpPageMain;

		public int iLinkHelpPageSub;

		public float fTimeToDisappear;
	}

	public struct sCompInfo
	{
		public int iTableID;

		public float fTimeToStay;

		public string strName;

		public string strDesc;

		public string strSoundFile;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated32 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated285
		{
			internal AssetLoader.ResultHolder _003C249_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated286
		{
			internal SoundShotManager _003C250_003Asm_003E;
		}

		internal string _003C33_003Aname_003E;

		internal cnGuiFirstUse _003C33_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated286 _003C33_003Ascope250_003E;

		internal _003C_003Ec__CompilerGenerated285 _003C33_003Ascope249_003E;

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

		public _003C_003Ec__CompilerGenerated32(int _0024PC, cnGuiFirstUse parent)
		{
			this._0024PC = _0024PC;
			_003C33_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
				case 1:
					if (!AssetLoader.IsReadyFor(AssetLoader.Mode.FreeZone))
					{
						_0024current = 0;
						_0024PC = 1;
					}
					else
					{
						_ = 124;
						_003C33_003Ascope249_003E = new _003C_003Ec__CompilerGenerated285();
						_003C33_003Ascope249_003E._003C249_003Arh_003E = new AssetLoader.ResultHolder();
						_0024current = AssetLoader.RequestLoad(_003C33_003Aname_003E, typeof(AudioClip), _003C33_003Ascope249_003E._003C249_003Arh_003E);
						_0024PC = 2;
					}
					return true;
				case 2:
					if (_003C33_003Ascope249_003E._003C249_003Arh_003E.result == null)
					{
						_0024PC = -1;
						break;
					}
					Logger.Log("Firstuse sound loaded : " + _003C33_003Aname_003E);
					if ((bool)_003C33_003A_003C_003ETHIS_003E.SoundObject)
					{
						UnityEngine.Object.Destroy(_003C33_003A_003C_003ETHIS_003E.SoundObject);
					}
					_003C33_003A_003C_003ETHIS_003E.SoundObject = null;
					_003C33_003A_003C_003ETHIS_003E.SoundObject = new GameObject("FirstUseSoundObject");
					_003C33_003A_003C_003ETHIS_003E.SoundObject.AddComponent(typeof(AudioSource));
					_003C33_003A_003C_003ETHIS_003E.SoundObject.GetComponent<AudioSource>().playOnAwake = false;
					_003C33_003A_003C_003ETHIS_003E.SoundObject.GetComponent<AudioSource>().loop = false;
					_003C33_003A_003C_003ETHIS_003E.SoundObject.AddComponent(typeof(SoundShotManager));
					_003C33_003A_003C_003ETHIS_003E.SoundObject.GetComponent<AudioSource>().volume = cnOption.soundOption.GetMasterVolume();
					Compat25.SetRolloffFactor(_003C33_003A_003C_003ETHIS_003E.SoundObject.GetComponent<AudioSource>(), 0f);
					_003C33_003A_003C_003ETHIS_003E.SoundObject.GetComponent<AudioSource>().clip = (AudioClip)_003C33_003Ascope249_003E._003C249_003Arh_003E.result;
					_003C33_003A_003C_003ETHIS_003E.SoundObject.GetComponent<AudioSource>().Play();
					_ = 125;
					_003C33_003Ascope250_003E = new _003C_003Ec__CompilerGenerated286();
					_003C33_003Ascope250_003E._003C250_003Asm_003E = _003C33_003A_003C_003ETHIS_003E.SoundObject.GetComponent(typeof(SoundShotManager)) as SoundShotManager;
					if ((bool)_003C33_003Ascope250_003E._003C250_003Asm_003E)
					{
						_003C33_003Ascope250_003E._003C250_003Asm_003E.bUISound = true;
						_003C33_003Ascope250_003E._003C250_003Asm_003E.bPlay = true;
					}
					SoundUtil.IncSndCount(_003C33_003A_003C_003ETHIS_003E.SoundObject);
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

	private bool bHelpMode;

	public Queue<sIconInfo> queHelpIcons = new Queue<sIconInfo>();

	public Queue<sCompInfo> queCompuHelp = new Queue<sCompInfo>();

	public int iCount;

	public Texture texComputress;

	public Texture2D texIcon;

	public Texture2D texIconSelected;

	public bool bComputress;

	public GUISkin BubbleSkin;

	public GUIStyle BubbleStyle;

	public GUIStyle ButtonStyle;

	private GUIStyle BubbleClose;

	public Rect rectBubble;

	private sCompInfo sCurInfo;

	private GameObject SoundObject;

	public cnGuiFirstUse()
	{
		ref Rect reference = ref rectBubble;
		reference = new Rect(0f, 0f, 0f, 0f);
		rectBubble = rectBubble;
		sCurInfo = default;
		sCurInfo = sCurInfo;
	}

	public void ClearFirstUse()
	{
		queHelpIcons.Clear();
		queCompuHelp.Clear();
	}

	public void Populate()
	{
		sIconInfo item = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 500000f
		};
		queHelpIcons.Enqueue(item);
		sIconInfo item2 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 1000000f
		};
		queHelpIcons.Enqueue(item2);
		sIconInfo item3 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 150000f
		};
		queHelpIcons.Enqueue(item3);
		sIconInfo item4 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 2000000f
		};
		queHelpIcons.Enqueue(item4);
		sIconInfo item5 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 200005f
		};
		queHelpIcons.Enqueue(item5);
		sIconInfo item6 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 300000f
		};
		queHelpIcons.Enqueue(item6);
		sIconInfo item7 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 300000f
		};
		queHelpIcons.Enqueue(item7);
		sIconInfo item8 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 350000000f
		};
		queHelpIcons.Enqueue(item8);
		sIconInfo item9 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 400000f
		};
		queHelpIcons.Enqueue(item9);
		sIconInfo item10 = new sIconInfo
		{
			iTableID = 0,
			fTimeToDisappear = Time.time + 4500000f
		};
		queHelpIcons.Enqueue(item10);
	}

	private void Start()
	{
		ButtonStyle = new GUIStyle();
		ButtonStyle.normal.background = texIcon;
		ButtonStyle.active.background = texIcon;
		ButtonStyle.hover.background = texIconSelected;
		BubbleClose = BubbleSkin.GetStyle("close");
	}

	public void OnFirstUseGUI()
	{
		GUI.depth = 5;
		if (bComputress)
		{
			GUI.Box(rectBubble, sCurInfo.strDesc, BubbleStyle);
			Rect position = new Rect(163f, Screen.height - 400, 23f, 23f);
			if (GUI.Button(position, "", BubbleClose))
			{
				OnComputressExitPressed();
			}
			Rect position2 = new Rect(0f, Screen.height - 434, 244f, 380f);
			GUI.Label(position2, texComputress);
		}
		if (!bHelpMode)
		{
			if (queHelpIcons.Count > 5)
			{
				for (int i = 0; i < 5; i++)
				{
					GUI.depth = 5;
					Rect position3 = new Rect(Screen.width - 45 * (5 - i), Screen.height - 190, 38f, 38f);
					if (GUI.Button(position3, "", ButtonStyle))
					{
						OnButtonPressed(i);
					}
				}
				for (int j = 5; j < queHelpIcons.Count; j++)
				{
					GUI.depth = 5;
					Rect position4 = new Rect(Screen.width - 45 * (queHelpIcons.Count - j), Screen.height - 235, 38f, 38f);
					if (GUI.Button(position4, "", ButtonStyle))
					{
						OnButtonPressed(j);
					}
				}
				return;
			}
			for (int k = 0; k < queHelpIcons.Count; k++)
			{
				Rect position5 = new Rect(Screen.width - 45 * (queHelpIcons.Count - k), Screen.height - 190, 38f, 38f);
				if (GUI.Button(position5, "", ButtonStyle))
				{
					OnButtonPressed(k);
				}
			}
			return;
		}
		Rect position6 = new Rect(Screen.width / 2 - 510, Screen.height / 2 - 319, 1020f, 638f);
		GUI.BeginGroup(position6);
		for (int l = 0; l < queHelpIcons.Count; l++)
		{
			Rect position7 = new Rect(943 - 45 * (queHelpIcons.Count - l), 7f, 35f, 35f);
			if (GUI.Button(position7, "", ButtonStyle))
			{
				OnButtonPressed(l);
			}
		}
		GUI.EndGroup();
	}

	public void AddToIconArray(int iTableID)
	{
		if (BubbleStyle.name == "")
		{
			BubbleStyle = new GUIStyle(BubbleSkin.box);
			BubbleStyle.wordWrap = true;
		}
		sIconInfo item = new sIconInfo
		{
			iTableID = iTableID
		};
		FirstUseTableElement firstUseTableElement = (FirstUseTableElement)TableContainer.GetTableData(31, 0, iTableID);
		item.fTimeToDisappear = Time.time + (float)firstUseTableElement.m_iIconDuration;
		item.iLinkHelpPageMain = firstUseTableElement.m_iHelpMain;
		item.iLinkHelpPageSub = firstUseTableElement.m_iHelpSub;
		sCompInfo item2 = new sCompInfo
		{
			iTableID = iTableID,
			fTimeToStay = firstUseTableElement.m_iCompDuration
		};
		StringTableElement stringTableElement = (StringTableElement)TableContainer.GetTableData(31, 1, firstUseTableElement.m_iString);
		item2.strName = stringTableElement.m_strName;
		item2.strDesc = stringTableElement.m_strComment;
		item2.strSoundFile = stringTableElement.m_strComment1;
		if (queHelpIcons.Count == 10)
		{
			queHelpIcons.Dequeue();
		}
		queHelpIcons.Enqueue(item);
		if (bComputress)
		{
			queCompuHelp.Enqueue(item2);
			return;
		}
		cnEvent cnEvent2 = new cnEvent(2, 2);
		cnEvent.SendEvent(cnEvent2);
		int num = (int)cnEvent2[0];
		if (num != 5 && (iTableID == 2 || iTableID == 62 || iTableID == 63 || iTableID == 11 || iTableID == 15))
		{
			queCompuHelp.Enqueue(item2);
			return;
		}
		bComputress = true;
		sCurInfo.iTableID = iTableID;
		sCurInfo.strDesc = stringTableElement.m_strComment;
		sCurInfo.strName = stringTableElement.m_strName;
		sCurInfo.fTimeToStay = Time.time + (float)firstUseTableElement.m_iCompDuration;
		StartCoroutine(FirstUseSoundLoad("FU Sound/" + item2.strSoundFile + ".wav"));
		BubbleStyle.CalcMinMaxWidth(new GUIContent(sCurInfo.strDesc), out var _, out var maxWidth);
		rectBubble.width = Mathf.Max(100f, Mathf.Min(300f, maxWidth));
		rectBubble.height = BubbleSkin.box.CalcHeight(new GUIContent(sCurInfo.strDesc), rectBubble.width - 10f);
		rectBubble.x = 10f;
		rectBubble.y = (float)(Screen.height - 405) - rectBubble.height;
	}

	public void OnButtonPressed(int iSelected)
	{
		Queue<sIconInfo> queue = new Queue<sIconInfo>(queHelpIcons.ToArray());
		int count = queue.Count;
		queHelpIcons.Clear();
		bComputress = false;
		queCompuHelp.Clear();
		StopFirstUseSound();
		for (int i = 0; i < count; i++)
		{
			sIconInfo item = queue.Dequeue();
			if (i != iSelected)
			{
				queHelpIcons.Enqueue(item);
				continue;
			}
			Logger.Log("OnButtonPressed");
			cnEvent cnEvent2 = new cnEvent(2, 20);
			cnEvent2[0] = item.iLinkHelpPageMain;
			cnEvent2[1] = item.iLinkHelpPageSub;
			cnEvent.SendEvent(cnEvent2);
		}
	}

	public void UpdateFirstUse()
	{
		iCount = queHelpIcons.Count;
		int num = 0;
		Queue<sIconInfo>.Enumerator enumerator = queHelpIcons.GetEnumerator();
		try
		{
			while (enumerator.MoveNext() && !(enumerator.Current.fTimeToDisappear > Time.time))
			{
				num++;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		for (int i = 0; i < num; i++)
		{
			queHelpIcons.Dequeue();
		}
		if (sCurInfo.fTimeToStay < Time.time)
		{
			if (queCompuHelp.Count > 0)
			{
				sCurInfo = queCompuHelp.Dequeue();
				cnEvent cnEvent2 = new cnEvent(2, 2);
				cnEvent.SendEvent(cnEvent2);
				int num2 = (int)cnEvent2[0];
				if (num2 != 5 && (sCurInfo.iTableID == 2 || sCurInfo.iTableID == 62 || sCurInfo.iTableID == 63 || sCurInfo.iTableID == 11 || sCurInfo.iTableID == 15))
				{
					bComputress = false;
					queCompuHelp.Enqueue(sCurInfo);
				}
				else
				{
					bComputress = true;
					sCurInfo.fTimeToStay = Time.time + sCurInfo.fTimeToStay;
					StartCoroutine(FirstUseSoundLoad("FU Sound/" + sCurInfo.strSoundFile + ".wav"));
					BubbleStyle.CalcMinMaxWidth(new GUIContent(sCurInfo.strDesc), out var _, out var maxWidth);
					rectBubble.width = Mathf.Max(100f, Mathf.Min(300f, maxWidth));
					rectBubble.height = BubbleSkin.box.CalcHeight(new GUIContent(sCurInfo.strDesc), rectBubble.width - 10f);
					rectBubble.x = 10f;
					rectBubble.y = (float)(Screen.height - 405) - rectBubble.height;
				}
			}
			else
			{
				bComputress = false;
			}
		}
		cnEvent cnEvent3 = new cnEvent(2, 23);
		cnEvent.SendEvent(cnEvent3);
		bHelpMode = (bool)cnEvent3[0];
	}

	public void OnGameGuidePressed()
	{
		int num = 0;
		if (bComputress)
		{
			Queue<sIconInfo>.Enumerator enumerator = queHelpIcons.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.iTableID == sCurInfo.iTableID)
					{
						OnButtonPressed(num);
						break;
					}
					num++;
				}
				return;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
		cnEvent cnEvent2 = new cnEvent(2, 19);
		cnEvent2[0] = 1;
		cnEvent2[1] = 0;
		cnEvent.SendEvent(cnEvent2);
	}

	public bool OnComputressExitPressed()
	{
		bool result = false;
		if (bComputress)
		{
			result = true;
		}
		bComputress = false;
		if (queCompuHelp.Count > 0)
		{
			sCurInfo = queCompuHelp.Dequeue();
			cnEvent cnEvent2 = new cnEvent(2, 2);
			cnEvent.SendEvent(cnEvent2);
			int num = (int)cnEvent2[0];
			if (num != 5 && (sCurInfo.iTableID == 2 || sCurInfo.iTableID == 62 || sCurInfo.iTableID == 63 || sCurInfo.iTableID == 11 || sCurInfo.iTableID == 15))
			{
				queCompuHelp.Enqueue(sCurInfo);
			}
			else
			{
				bComputress = true;
				sCurInfo.fTimeToStay = Time.time + sCurInfo.fTimeToStay;
				StartCoroutine(FirstUseSoundLoad("FU Sound/" + sCurInfo.strSoundFile + ".wav"));
				BubbleStyle.CalcMinMaxWidth(new GUIContent(sCurInfo.strDesc), out var _, out var maxWidth);
				rectBubble.width = Mathf.Max(100f, Mathf.Min(300f, maxWidth));
				rectBubble.height = BubbleSkin.box.CalcHeight(new GUIContent(sCurInfo.strDesc), rectBubble.width - 10f);
				rectBubble.x = 10f;
				rectBubble.y = (float)(Screen.height - 405) - rectBubble.height;
				result = true;
			}
		}
		else
		{
			StopFirstUseSound();
		}
		return result;
	}

	private IEnumerator FirstUseSoundLoad(string name)
	{
		_ = 123;
		_003C_003Ec__CompilerGenerated32 obj = new _003C_003Ec__CompilerGenerated32(0, this);
		obj._003C33_003Aname_003E = name;
		return obj;
	}

	public void StopFirstUseSound()
	{
		if ((bool)SoundObject)
		{
			UnityEngine.Object.Destroy(SoundObject);
		}
	}
}
