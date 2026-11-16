using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MenuChatScript : MonoBehaviour
{
	private enum ChatMenuCondition
	{
		eCMC_Null,
		eCMC_NoCondition,
		eCMC_Place,
		eCMC_Mission,
		eCMC_EP,
		eCMC_SingleCombat,
		eCMC_GroupCombat,
		eCMC_OtherPlayer,
		eCMC_InfectedArea,
		eCMC_Combat,
		eCMC_MissionName,
		eCMC_P2P,
		eCMC_Max
	}

	public class MenuChatItem
	{
		public int iEmoteID;

		public int ItemID;

		public int ParentID;

		public string ItemText;

		public bool IsContainer;

		public bool Opened;

		public int Level;

		public MenuChatItem(int mItemID, string mItemText, bool mIsContainer)
		{
			ItemID = mItemID;
			ParentID = 0;
			ItemText = mItemText;
			IsContainer = mIsContainer;
			Level = 0;
			Opened = false;
		}

		public MenuChatItem(int mItemID, int mParentID, string mItemText, bool mIsContainer, int mLevel)
		{
			ItemID = mItemID;
			ParentID = mParentID;
			ItemText = mItemText;
			IsContainer = mIsContainer;
			Level = mLevel;
			Opened = false;
		}

		public MenuChatItem(int mItemID, string mItemText, int iEmote, bool mIsContainer)
		{
			ItemID = mItemID;
			ParentID = 0;
			ItemText = mItemText;
			IsContainer = mIsContainer;
			Level = 0;
			Opened = false;
			iEmoteID = iEmote;
		}

		public MenuChatItem(int mItemID, int mParentID, string mItemText, int iEmote, bool mIsContainer, int mLevel)
		{
			ItemID = mItemID;
			ParentID = mParentID;
			ItemText = mItemText;
			IsContainer = mIsContainer;
			Level = mLevel;
			Opened = false;
			iEmoteID = iEmote;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated103
	{
		internal MenuChatScript _003C104_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated103(MenuChatScript parent)
		{
			_003C104_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CUpdate_003Ec__512<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == 1;
		}

		[CompilerGenerated]
		internal bool _003CUpdate_003Ec__513<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == 0;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated104
	{
		internal MenuChatScript _003C105_003A_003C_003ETHIS_003E;

		internal int _003C105_003Alevel_003E;

		public _003C_003Ec__CompilerGenerated104(MenuChatScript parent)
		{
			_003C105_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDoCommonChat_003Ec__514<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == _003C105_003Alevel_003E;
		}

		[CompilerGenerated]
		internal bool _003CDoCommonChat_003Ec__515<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == _003C105_003Alevel_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated105
	{
		internal MenuChatScript _003C106_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated105(MenuChatScript parent)
		{
			_003C106_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDoMenuChat_003Ec__516<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == 0;
		}

		[CompilerGenerated]
		internal bool _003CDoMenuChat_003Ec__517<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == 1;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated106
	{
		internal MenuChatScript _003C107_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated106(MenuChatScript parent)
		{
			_003C107_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDoEmote_003Ec__518<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == 0;
		}

		[CompilerGenerated]
		internal bool _003CDoEmote_003Ec__519<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == 1;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated107 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated520
		{
			internal float _003C406_003Atime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated521
		{
			internal float _003C407_003AintialXPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated522
		{
			internal float _003C408_003AfinalXPos_003E;
		}

		internal MenuChatScript _003C108_003A_003C_003ETHIS_003E;

		internal bool _003C108_003AmVisible_003E;

		internal float _003C108_003AmTime_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated522 _003C108_003Ascope408_003E;

		internal _003C_003Ec__CompilerGenerated521 _003C108_003Ascope407_003E;

		internal _003C_003Ec__CompilerGenerated520 _003C108_003Ascope406_003E;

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

		public _003C_003Ec__CompilerGenerated107(int _0024PC, MenuChatScript parent)
		{
			this._0024PC = _0024PC;
			_003C108_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					SoundUtil.Playsound("Click_WindowSlideOut");
					Logger.Log("Click_WindowSlideOut");
					_003C108_003A_003C_003ETHIS_003E.AnimatingGUI = true;
					_ = 363;
					_003C108_003Ascope406_003E = new _003C_003Ec__CompilerGenerated520();
					_003C108_003Ascope406_003E._003C406_003Atime_003E = 0f;
					_ = 364;
					_003C108_003Ascope407_003E = new _003C_003Ec__CompilerGenerated521();
					_003C108_003Ascope407_003E._003C407_003AintialXPos_003E = _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos.x;
					_ = 365;
					_003C108_003Ascope408_003E = new _003C_003Ec__CompilerGenerated522();
					if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
					{
						_003C108_003Ascope407_003E._003C407_003AintialXPos_003E = ((!_003C108_003AmVisible_003E) ? (-13) : (-199));
						_003C108_003Ascope408_003E._003C408_003AfinalXPos_003E = ((!_003C108_003AmVisible_003E) ? (-199) : (-13));
					}
					else
					{
						_003C108_003Ascope408_003E._003C408_003AfinalXPos_003E = ((!_003C108_003AmVisible_003E) ? (-180) : (-8));
					}
					goto case 1;
				case 1:
					if (!(_003C108_003Ascope406_003E._003C406_003Atime_003E >= _003C108_003AmTime_003E))
					{
						if (_003C108_003AmVisible_003E)
						{
							ref Rect emoteMenuPos = ref _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos;
							emoteMenuPos = new Rect(Mathfx.Berp(_003C108_003Ascope407_003E._003C407_003AintialXPos_003E, _003C108_003Ascope408_003E._003C408_003AfinalXPos_003E, _003C108_003Ascope406_003E._003C406_003Atime_003E / _003C108_003AmTime_003E), _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos.y, _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos.width, _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos.height);
						}
						else
						{
							ref Rect emoteMenuPos2 = ref _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos;
							emoteMenuPos2 = new Rect(Mathfx.Lerp(_003C108_003Ascope407_003E._003C407_003AintialXPos_003E, _003C108_003Ascope408_003E._003C408_003AfinalXPos_003E, _003C108_003Ascope406_003E._003C406_003Atime_003E / _003C108_003AmTime_003E), _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos.y, _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos.width, _003C108_003A_003C_003ETHIS_003E.EmoteMenuPos.height);
						}
						_003C108_003A_003C_003ETHIS_003E.EmoteMenuAlpha = Mathf.Lerp(0f, 1f, _003C108_003Ascope406_003E._003C406_003Atime_003E / _003C108_003AmTime_003E);
						_003C108_003Ascope406_003E._003C406_003Atime_003E += Time.deltaTime;
						_0024current = new WaitForEndOfFrame();
						_0024PC = 1;
						return true;
					}
					_003C108_003A_003C_003ETHIS_003E.AnimatingGUI = false;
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
	private class _003C_003Ec__CompilerGenerated108 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated523
		{
			internal float _003C409_003Atime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated524
		{
			internal float _003C410_003Awidth_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated525
		{
			internal float _003C411_003AintialXPos_003E;

			internal float _003C411_003AfinalXPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated526
		{
			internal bool _003C412_003AbE_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated527
		{
			internal bool _003C413_003AbM_003E;
		}

		internal MenuChatScript _003C109_003A_003C_003ETHIS_003E;

		internal bool _003C109_003AmVisible_003E;

		internal float _003C109_003AmTime_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated526 _003C109_003Ascope412_003E;

		internal _003C_003Ec__CompilerGenerated524 _003C109_003Ascope410_003E;

		internal _003C_003Ec__CompilerGenerated523 _003C109_003Ascope409_003E;

		internal _003C_003Ec__CompilerGenerated525 _003C109_003Ascope411_003E;

		internal _003C_003Ec__CompilerGenerated527 _003C109_003Ascope413_003E;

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

		public _003C_003Ec__CompilerGenerated108(int _0024PC, MenuChatScript parent)
		{
			this._0024PC = _0024PC;
			_003C109_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C109_003A_003C_003ETHIS_003E.AnimatingGUI = true;
					_ = 366;
					_003C109_003Ascope409_003E = new _003C_003Ec__CompilerGenerated523();
					_003C109_003Ascope409_003E._003C409_003Atime_003E = 0f;
					_ = 367;
					_003C109_003Ascope410_003E = new _003C_003Ec__CompilerGenerated524();
					_003C109_003Ascope410_003E._003C410_003Awidth_003E = _003C109_003A_003C_003ETHIS_003E.EmoteBoxRect.width;
					if (_003C109_003A_003C_003ETHIS_003E.bMacroChat)
					{
						_003C109_003Ascope410_003E._003C410_003Awidth_003E = 0f;
					}
					_ = 368;
					_003C109_003Ascope411_003E = new _003C_003Ec__CompilerGenerated525();
					if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
					{
						if (_003C109_003A_003C_003ETHIS_003E.ShowMenuChat)
						{
							_003C109_003Ascope411_003E._003C411_003AintialXPos_003E = ((!_003C109_003AmVisible_003E) ? 40 : 0);
							_003C109_003Ascope411_003E._003C411_003AfinalXPos_003E = (_003C109_003AmVisible_003E ? 40 : 0);
						}
						else
						{
							_003C109_003Ascope411_003E._003C411_003AintialXPos_003E = ((!_003C109_003AmVisible_003E) ? 72 : 0);
							_003C109_003Ascope411_003E._003C411_003AfinalXPos_003E = (_003C109_003AmVisible_003E ? 72 : 0);
						}
					}
					else
					{
						_003C109_003Ascope411_003E._003C411_003AintialXPos_003E = ((!_003C109_003AmVisible_003E) ? (_003C109_003A_003C_003ETHIS_003E.EmoteMenuPos.x + _003C109_003Ascope410_003E._003C410_003Awidth_003E) : 0f);
						_003C109_003Ascope411_003E._003C411_003AfinalXPos_003E = ((!_003C109_003AmVisible_003E) ? 0f : (_003C109_003A_003C_003ETHIS_003E.EmoteMenuPos.x + _003C109_003Ascope410_003E._003C410_003Awidth_003E));
					}
					_ = 369;
					_003C109_003Ascope412_003E = new _003C_003Ec__CompilerGenerated526();
					_003C109_003Ascope412_003E._003C412_003AbE_003E = false;
					_ = 370;
					_003C109_003Ascope413_003E = new _003C_003Ec__CompilerGenerated527();
					_003C109_003Ascope413_003E._003C413_003AbM_003E = false;
					if (_003C109_003AmVisible_003E)
					{
						if (_003C109_003A_003C_003ETHIS_003E.EmoteButtonRect.width > _003C109_003A_003C_003ETHIS_003E.MChatWidth)
						{
							_003C109_003Ascope412_003E._003C412_003AbE_003E = true;
						}
						if (_003C109_003A_003C_003ETHIS_003E.MChatButtonRect.width > _003C109_003A_003C_003ETHIS_003E.MChatWidth)
						{
							_003C109_003Ascope413_003E._003C413_003AbM_003E = true;
						}
					}
					goto case 1;
				case 1:
					if (!(_003C109_003Ascope409_003E._003C409_003Atime_003E >= _003C109_003AmTime_003E))
					{
						if (_003C109_003AmVisible_003E)
						{
							_003C109_003A_003C_003ETHIS_003E.Level0ListPos.x = Mathfx.Berp(_003C109_003Ascope411_003E._003C411_003AintialXPos_003E, _003C109_003Ascope411_003E._003C411_003AfinalXPos_003E, _003C109_003Ascope409_003E._003C409_003Atime_003E / _003C109_003AmTime_003E);
							if (_003C109_003A_003C_003ETHIS_003E.ShowMenuChat)
							{
								_003C109_003A_003C_003ETHIS_003E.MChatButtonRect.width = Mathfx.Lerp(_003C109_003A_003C_003ETHIS_003E.MChatWidth, _003C109_003A_003C_003ETHIS_003E.MChatWidth + 10f, _003C109_003Ascope409_003E._003C409_003Atime_003E / _003C109_003AmTime_003E);
								if (_003C109_003Ascope412_003E._003C412_003AbE_003E)
								{
									_003C109_003A_003C_003ETHIS_003E.EmoteButtonRect.width = Mathfx.Lerp(_003C109_003A_003C_003ETHIS_003E.MChatWidth + 10f, _003C109_003A_003C_003ETHIS_003E.MChatWidth, _003C109_003Ascope409_003E._003C409_003Atime_003E / _003C109_003AmTime_003E);
								}
							}
							else if (_003C109_003A_003C_003ETHIS_003E.ShowEmotes)
							{
								_003C109_003A_003C_003ETHIS_003E.EmoteButtonRect.width = Mathfx.Lerp(_003C109_003A_003C_003ETHIS_003E.MChatWidth, _003C109_003A_003C_003ETHIS_003E.MChatWidth + 10f, _003C109_003Ascope409_003E._003C409_003Atime_003E / _003C109_003AmTime_003E);
								if (_003C109_003Ascope413_003E._003C413_003AbM_003E)
								{
									_003C109_003A_003C_003ETHIS_003E.MChatButtonRect.width = Mathfx.Lerp(_003C109_003A_003C_003ETHIS_003E.MChatWidth + 10f, _003C109_003A_003C_003ETHIS_003E.MChatWidth, _003C109_003Ascope409_003E._003C409_003Atime_003E / _003C109_003AmTime_003E);
								}
							}
						}
						else
						{
							_003C109_003A_003C_003ETHIS_003E.Level0ListPos.x = Mathfx.Lerp(_003C109_003Ascope411_003E._003C411_003AintialXPos_003E, _003C109_003Ascope411_003E._003C411_003AfinalXPos_003E, _003C109_003Ascope409_003E._003C409_003Atime_003E / _003C109_003AmTime_003E);
							if (_003C109_003A_003C_003ETHIS_003E.ShowMenuChat)
							{
								_003C109_003A_003C_003ETHIS_003E.MChatButtonRect.width = Mathfx.Lerp(_003C109_003A_003C_003ETHIS_003E.MChatWidth + 10f, _003C109_003A_003C_003ETHIS_003E.MChatWidth, _003C109_003Ascope409_003E._003C409_003Atime_003E / _003C109_003AmTime_003E);
							}
							else if (_003C109_003A_003C_003ETHIS_003E.ShowEmotes)
							{
								_003C109_003A_003C_003ETHIS_003E.EmoteButtonRect.width = Mathfx.Lerp(_003C109_003A_003C_003ETHIS_003E.MChatWidth + 10f, _003C109_003A_003C_003ETHIS_003E.MChatWidth, _003C109_003Ascope409_003E._003C409_003Atime_003E / _003C109_003AmTime_003E);
							}
						}
						_003C109_003Ascope409_003E._003C409_003Atime_003E += Time.deltaTime;
						_0024current = new WaitForEndOfFrame();
						_0024PC = 1;
						return true;
					}
					if (!_003C109_003AmVisible_003E)
					{
						_003C109_003A_003C_003ETHIS_003E.Level0ListPos.x = _003C109_003Ascope411_003E._003C411_003AfinalXPos_003E;
						_003C109_003A_003C_003ETHIS_003E.ShowMenuChat = false;
						_003C109_003A_003C_003ETHIS_003E.ShowEmotes = false;
						_003C109_003A_003C_003ETHIS_003E.EmoteButtonRect.width = _003C109_003A_003C_003ETHIS_003E.MChatWidth;
						_003C109_003A_003C_003ETHIS_003E.MChatButtonRect.width = _003C109_003A_003C_003ETHIS_003E.MChatWidth;
					}
					else
					{
						_003C109_003A_003C_003ETHIS_003E.Level0ListPos.x = _003C109_003Ascope411_003E._003C411_003AfinalXPos_003E;
						if (_003C109_003A_003C_003ETHIS_003E.ShowMenuChat)
						{
							_003C109_003A_003C_003ETHIS_003E.EmoteButtonRect.width = _003C109_003A_003C_003ETHIS_003E.MChatWidth;
							_003C109_003A_003C_003ETHIS_003E.MChatButtonRect.width = _003C109_003A_003C_003ETHIS_003E.MChatWidth + 10f;
						}
						else if (_003C109_003A_003C_003ETHIS_003E.ShowEmotes)
						{
							_003C109_003A_003C_003ETHIS_003E.EmoteButtonRect.width = _003C109_003A_003C_003ETHIS_003E.MChatWidth + 10f;
							_003C109_003A_003C_003ETHIS_003E.MChatButtonRect.width = _003C109_003A_003C_003ETHIS_003E.MChatWidth;
						}
					}
					_003C109_003A_003C_003ETHIS_003E.AnimatingGUI = false;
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
	private class _003C_003Ec__CompilerGenerated109 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated528
		{
			internal float _003C414_003Atime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated529
		{
			internal float _003C415_003AintialXPos_003E;

			internal float _003C415_003AfinalXPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated530
		{
			internal float _003C416_003AinitialAlpha_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated531
		{
			internal float _003C417_003AendAlpha_003E;
		}

		internal MenuChatScript _003C110_003A_003C_003ETHIS_003E;

		internal float _003C110_003Awidth_003E;

		internal bool _003C110_003AmVisible_003E;

		internal float _003C110_003AmTime_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated530 _003C110_003Ascope416_003E;

		internal _003C_003Ec__CompilerGenerated531 _003C110_003Ascope417_003E;

		internal _003C_003Ec__CompilerGenerated529 _003C110_003Ascope415_003E;

		internal _003C_003Ec__CompilerGenerated528 _003C110_003Ascope414_003E;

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

		public _003C_003Ec__CompilerGenerated109(int _0024PC, MenuChatScript parent)
		{
			this._0024PC = _0024PC;
			_003C110_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C110_003Awidth_003E = _003C110_003A_003C_003ETHIS_003E.EmoteBoxRect.width;
					if (_003C110_003A_003C_003ETHIS_003E.bMacroChat)
					{
						_003C110_003Awidth_003E = 0f;
					}
					_003C110_003A_003C_003ETHIS_003E.AnimatingGUI = true;
					_ = 371;
					_003C110_003Ascope414_003E = new _003C_003Ec__CompilerGenerated528();
					_003C110_003Ascope414_003E._003C414_003Atime_003E = 0f;
					_ = 372;
					_003C110_003Ascope415_003E = new _003C_003Ec__CompilerGenerated529();
					if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
					{
						if (_003C110_003A_003C_003ETHIS_003E.ShowMenuChat)
						{
							_003C110_003Ascope415_003E._003C415_003AintialXPos_003E = ((!_003C110_003AmVisible_003E) ? (60f + _003C110_003A_003C_003ETHIS_003E.Level0ListSize.x) : 60f);
							_003C110_003Ascope415_003E._003C415_003AfinalXPos_003E = ((!_003C110_003AmVisible_003E) ? 60f : (60f + _003C110_003A_003C_003ETHIS_003E.Level0ListSize.x));
						}
						else
						{
							_003C110_003Ascope415_003E._003C415_003AintialXPos_003E = ((!_003C110_003AmVisible_003E) ? (95f + _003C110_003A_003C_003ETHIS_003E.Level0ListSize.x) : 5f);
							_003C110_003Ascope415_003E._003C415_003AfinalXPos_003E = ((!_003C110_003AmVisible_003E) ? 95f : (95f + _003C110_003A_003C_003ETHIS_003E.Level0ListSize.x));
						}
					}
					else
					{
						_003C110_003Ascope415_003E._003C415_003AintialXPos_003E = ((!_003C110_003AmVisible_003E) ? (_003C110_003A_003C_003ETHIS_003E.EmoteMenuPos.x + _003C110_003Awidth_003E + _003C110_003A_003C_003ETHIS_003E.Level0ListSize.x) : (_003C110_003A_003C_003ETHIS_003E.EmoteMenuPos.x + _003C110_003Awidth_003E));
						_003C110_003Ascope415_003E._003C415_003AfinalXPos_003E = ((!_003C110_003AmVisible_003E) ? 0f : (_003C110_003A_003C_003ETHIS_003E.EmoteMenuPos.x + _003C110_003Awidth_003E + _003C110_003A_003C_003ETHIS_003E.Level0ListSize.x));
					}
					_ = 373;
					_003C110_003Ascope416_003E = new _003C_003Ec__CompilerGenerated530();
					_003C110_003Ascope416_003E._003C416_003AinitialAlpha_003E = ((!_003C110_003AmVisible_003E) ? 1 : 0);
					_ = 374;
					_003C110_003Ascope417_003E = new _003C_003Ec__CompilerGenerated531();
					_003C110_003Ascope417_003E._003C417_003AendAlpha_003E = (_003C110_003AmVisible_003E ? 1 : 0);
					goto case 1;
				case 1:
					if (!(_003C110_003Ascope414_003E._003C414_003Atime_003E >= _003C110_003AmTime_003E))
					{
						if (_003C110_003AmVisible_003E)
						{
							_003C110_003A_003C_003ETHIS_003E.Level1ListPos.x = Mathfx.Berp(_003C110_003Ascope415_003E._003C415_003AintialXPos_003E, _003C110_003Ascope415_003E._003C415_003AfinalXPos_003E, _003C110_003Ascope414_003E._003C414_003Atime_003E / _003C110_003AmTime_003E);
						}
						else
						{
							_003C110_003A_003C_003ETHIS_003E.Level1ListPos.x = Mathfx.Lerp(_003C110_003Ascope415_003E._003C415_003AintialXPos_003E, _003C110_003Ascope415_003E._003C415_003AfinalXPos_003E, _003C110_003Ascope414_003E._003C414_003Atime_003E / _003C110_003AmTime_003E);
						}
						_003C110_003A_003C_003ETHIS_003E.MenuChatLevel1Alpha = Mathf.Lerp(_003C110_003Ascope416_003E._003C416_003AinitialAlpha_003E, _003C110_003Ascope417_003E._003C417_003AendAlpha_003E, _003C110_003Ascope414_003E._003C414_003Atime_003E / _003C110_003AmTime_003E);
						_003C110_003Ascope414_003E._003C414_003Atime_003E += Time.deltaTime;
						_0024current = new WaitForEndOfFrame();
						_0024PC = 1;
						return true;
					}
					_003C110_003A_003C_003ETHIS_003E.Level1ListVisible = _003C110_003AmVisible_003E;
					_003C110_003A_003C_003ETHIS_003E.AnimatingGUI = false;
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
	private class _003C_003Ec__CompilerGenerated110 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated532
		{
			internal float _003C418_003Atime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated533
		{
			internal float _003C419_003Awidth_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated534
		{
			internal float _003C420_003AintialXPos_003E;

			internal float _003C420_003AfinalXPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated535
		{
			internal float _003C421_003AinitialAlpha_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated536
		{
			internal float _003C422_003AendAlpha_003E;
		}

		internal MenuChatScript _003C111_003A_003C_003ETHIS_003E;

		internal bool _003C111_003AmVisible_003E;

		internal float _003C111_003AmTime_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated533 _003C111_003Ascope419_003E;

		internal _003C_003Ec__CompilerGenerated532 _003C111_003Ascope418_003E;

		internal _003C_003Ec__CompilerGenerated536 _003C111_003Ascope422_003E;

		internal _003C_003Ec__CompilerGenerated534 _003C111_003Ascope420_003E;

		internal _003C_003Ec__CompilerGenerated535 _003C111_003Ascope421_003E;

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

		public _003C_003Ec__CompilerGenerated110(int _0024PC, MenuChatScript parent)
		{
			this._0024PC = _0024PC;
			_003C111_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C111_003A_003C_003ETHIS_003E.AnimatingGUI = true;
					_ = 375;
					_003C111_003Ascope418_003E = new _003C_003Ec__CompilerGenerated532();
					_003C111_003Ascope418_003E._003C418_003Atime_003E = 0f;
					_ = 376;
					_003C111_003Ascope419_003E = new _003C_003Ec__CompilerGenerated533();
					_003C111_003Ascope419_003E._003C419_003Awidth_003E = _003C111_003A_003C_003ETHIS_003E.EmoteBoxRect.width;
					if (_003C111_003A_003C_003ETHIS_003E.bMacroChat)
					{
						_003C111_003Ascope419_003E._003C419_003Awidth_003E = 0f;
					}
					_ = 377;
					_003C111_003Ascope420_003E = new _003C_003Ec__CompilerGenerated534();
					if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
					{
						if (_003C111_003A_003C_003ETHIS_003E.ShowMenuChat)
						{
							_003C111_003Ascope420_003E._003C420_003AintialXPos_003E = ((!_003C111_003AmVisible_003E) ? (60f + _003C111_003A_003C_003ETHIS_003E.Level0ListSize.x + _003C111_003A_003C_003ETHIS_003E.Level1ListSize.x) : 60f);
							_003C111_003Ascope420_003E._003C420_003AfinalXPos_003E = ((!_003C111_003AmVisible_003E) ? 60f : (60f + _003C111_003A_003C_003ETHIS_003E.Level0ListSize.x + _003C111_003A_003C_003ETHIS_003E.Level1ListSize.x));
						}
						else
						{
							_003C111_003Ascope420_003E._003C420_003AintialXPos_003E = ((!_003C111_003AmVisible_003E) ? (95f + _003C111_003A_003C_003ETHIS_003E.Level0ListSize.x + _003C111_003A_003C_003ETHIS_003E.Level1ListSize.x) : 95f);
							_003C111_003Ascope420_003E._003C420_003AfinalXPos_003E = ((!_003C111_003AmVisible_003E) ? 95f : (95f + _003C111_003A_003C_003ETHIS_003E.Level0ListSize.x + _003C111_003A_003C_003ETHIS_003E.Level1ListSize.x));
						}
					}
					else
					{
						_003C111_003Ascope420_003E._003C420_003AintialXPos_003E = ((!_003C111_003AmVisible_003E) ? (_003C111_003A_003C_003ETHIS_003E.EmoteMenuPos.x + _003C111_003Ascope419_003E._003C419_003Awidth_003E + _003C111_003A_003C_003ETHIS_003E.Level0ListSize.x + _003C111_003A_003C_003ETHIS_003E.Level1ListSize.x) : (_003C111_003A_003C_003ETHIS_003E.EmoteMenuPos.x + _003C111_003Ascope419_003E._003C419_003Awidth_003E + _003C111_003A_003C_003ETHIS_003E.Level0ListSize.x));
						_003C111_003Ascope420_003E._003C420_003AfinalXPos_003E = ((!_003C111_003AmVisible_003E) ? 0f : (_003C111_003A_003C_003ETHIS_003E.EmoteMenuPos.x + _003C111_003Ascope419_003E._003C419_003Awidth_003E + _003C111_003A_003C_003ETHIS_003E.Level0ListSize.x + _003C111_003A_003C_003ETHIS_003E.Level1ListSize.x));
					}
					_ = 378;
					_003C111_003Ascope421_003E = new _003C_003Ec__CompilerGenerated535();
					_003C111_003Ascope421_003E._003C421_003AinitialAlpha_003E = ((!_003C111_003AmVisible_003E) ? 1 : 0);
					_ = 379;
					_003C111_003Ascope422_003E = new _003C_003Ec__CompilerGenerated536();
					_003C111_003Ascope422_003E._003C422_003AendAlpha_003E = (_003C111_003AmVisible_003E ? 1 : 0);
					goto case 1;
				case 1:
					if (!(_003C111_003Ascope418_003E._003C418_003Atime_003E >= _003C111_003AmTime_003E))
					{
						if (_003C111_003AmVisible_003E)
						{
							_003C111_003A_003C_003ETHIS_003E.Level2ListPos.x = Mathfx.Berp(_003C111_003Ascope420_003E._003C420_003AintialXPos_003E, _003C111_003Ascope420_003E._003C420_003AfinalXPos_003E, _003C111_003Ascope418_003E._003C418_003Atime_003E / _003C111_003AmTime_003E);
						}
						else
						{
							_003C111_003A_003C_003ETHIS_003E.Level2ListPos.x = Mathfx.Lerp(_003C111_003Ascope420_003E._003C420_003AintialXPos_003E, _003C111_003Ascope420_003E._003C420_003AfinalXPos_003E, _003C111_003Ascope418_003E._003C418_003Atime_003E / _003C111_003AmTime_003E);
						}
						_003C111_003A_003C_003ETHIS_003E.MenuChatLevel2Alpha = Mathf.Lerp(_003C111_003Ascope421_003E._003C421_003AinitialAlpha_003E, _003C111_003Ascope422_003E._003C422_003AendAlpha_003E, _003C111_003Ascope418_003E._003C418_003Atime_003E / _003C111_003AmTime_003E);
						_003C111_003Ascope418_003E._003C418_003Atime_003E += Time.deltaTime;
						_0024current = new WaitForEndOfFrame();
						_0024PC = 1;
						return true;
					}
					_003C111_003A_003C_003ETHIS_003E.Level2ListVisible = _003C111_003AmVisible_003E;
					_003C111_003A_003C_003ETHIS_003E.AnimatingGUI = false;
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
	private class _003C_003Ec__CompilerGenerated111
	{
		internal MenuChatScript _003C112_003A_003C_003ETHIS_003E;

		internal int _003C112_003AmChatMenuItemID_003E;

		public _003C_003Ec__CompilerGenerated111(MenuChatScript parent)
		{
			_003C112_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CToggleSelection_003Ec__537<T>(MenuChatItem mMCI)
		{
			return mMCI.ItemID == _003C112_003AmChatMenuItemID_003E;
		}

		[CompilerGenerated]
		internal bool _003CToggleSelection_003Ec__538<T>(MenuChatItem mMCI)
		{
			return mMCI.ItemID == _003C112_003AmChatMenuItemID_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated112
	{
		internal MenuChatScript _003C113_003A_003C_003ETHIS_003E;

		internal int _003C113_003AmLevel_003E;

		public _003C_003Ec__CompilerGenerated112(MenuChatScript parent)
		{
			_003C113_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CCloseMenuChat_003Ec__539<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == _003C113_003AmLevel_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated113
	{
		internal MenuChatScript _003C114_003A_003C_003ETHIS_003E;

		internal int _003C114_003AmLevel_003E;

		public _003C_003Ec__CompilerGenerated113(MenuChatScript parent)
		{
			_003C114_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CCloseEmote_003Ec__540<T>(MenuChatItem mMCI)
		{
			return mMCI.Opened && mMCI.Level == _003C114_003AmLevel_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated114
	{
		internal MenuChatScript _003C115_003A_003C_003ETHIS_003E;

		internal int _003C115_003AmItemID_003E;

		public _003C_003Ec__CompilerGenerated114(MenuChatScript parent)
		{
			_003C115_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CUpdateMenuChatItem_003Ec__541<T>(MenuChatItem mMCI)
		{
			return mMCI.ItemID == _003C115_003AmItemID_003E;
		}
	}

	public bool bHold;

	public GUISkin ChatGUISkin;

	public bool bGroup;

	public List<MenuChatItem> MenuChatList = new List<MenuChatItem>();

	public List<MenuChatItem> EmoteList = new List<MenuChatItem>();

	public GUIStyle ActiveItem;

	private int MenuChatButtonHeight = 18;

	private Vector2 Level0ListPos;

	private Vector2 Level1ListPos;

	private Vector2 Level2ListPos;

	public Vector2 Level0ListSize;

	public Vector2 Level1ListSize;

	public Vector2 Level2ListSize;

	public bool ShowMenuChat;

	public bool ShowEmotes;

	public Rect EmoteMenuPos;

	private float EmoteMenuAlpha;

	private float MenuChatLevel0Alpha;

	private float MenuChatLevel1Alpha;

	private float MenuChatLevel2Alpha;

	public bool Level1ListVisible;

	public bool Level2ListVisible;

	public bool AnimatingGUI;

	public bool bShow;

	public float fSlideMenu;

	public bool bTransEmote;

	public Rect EmoteBoxRect;

	public Rect EmoteButtonRect;

	public Rect MChatButtonRect;

	public Rect VehicleButtonRect;

	public Rect RGroupButtonRect;

	public Rect AwayButtonRect;

	public Rect rectTradeBox;

	public float MChatWidth;

	private cnMissionManager missionManager;

	private cnBuddySystemManager buddyManager;

	public string emote_String;

	public string menu_chat_butString;

	public string lvgroup_String;

	public cnGUINanocom pNanocom;

	public bool bHide;

	public bool bMacroChat;

	public int overFlowModify;

	public int selMenuWidthModify;

	public Texture[] emoteIcon;

	public int h;

	private GUIStyle tempChatBoxStyle;

	public int x;

	public MenuChatScript()
	{
		ref Vector2 level0ListPos = ref Level0ListPos;
		level0ListPos = new Vector2(0f, 0f);
		Level0ListPos = Level0ListPos;
		ref Vector2 level1ListPos = ref Level1ListPos;
		level1ListPos = new Vector2(0f, 0f);
		Level1ListPos = Level1ListPos;
		ref Vector2 level2ListPos = ref Level2ListPos;
		level2ListPos = new Vector2(0f, 0f);
		Level2ListPos = Level2ListPos;
		ref Vector2 level0ListSize = ref Level0ListSize;
		level0ListSize = new Vector2(0f, 0f);
		Level0ListSize = Level0ListSize;
		ref Vector2 level1ListSize = ref Level1ListSize;
		level1ListSize = new Vector2(0f, 0f);
		Level1ListSize = Level1ListSize;
		ref Vector2 level2ListSize = ref Level2ListSize;
		level2ListSize = new Vector2(0f, 0f);
		Level2ListSize = Level2ListSize;
		ref Rect emoteMenuPos = ref EmoteMenuPos;
		emoteMenuPos = new Rect(-180f, Screen.height - 270, 180f, 238f);
		EmoteMenuPos = EmoteMenuPos;
		EmoteMenuAlpha = 1f;
		MenuChatLevel0Alpha = 1f;
		MenuChatLevel1Alpha = 1f;
		MenuChatLevel2Alpha = 1f;
		ref Rect emoteBoxRect = ref EmoteBoxRect;
		emoteBoxRect = new Rect(0f, 0f, 170f, 188f);
		EmoteBoxRect = EmoteBoxRect;
		ref Rect emoteButtonRect = ref EmoteButtonRect;
		emoteButtonRect = new Rect(10f, 142f, 155f, 25f);
		EmoteButtonRect = EmoteButtonRect;
		ref Rect mChatButtonRect = ref MChatButtonRect;
		mChatButtonRect = new Rect(10f, 112f, 155f, 25f);
		MChatButtonRect = MChatButtonRect;
		ref Rect vehicleButtonRect = ref VehicleButtonRect;
		vehicleButtonRect = new Rect(10f, 82f, 155f, 25f);
		VehicleButtonRect = VehicleButtonRect;
		ref Rect rGroupButtonRect = ref RGroupButtonRect;
		rGroupButtonRect = new Rect(10f, 52f, 155f, 25f);
		RGroupButtonRect = RGroupButtonRect;
		ref Rect awayButtonRect = ref AwayButtonRect;
		awayButtonRect = new Rect(10f, 22f, 136f, 25f);
		AwayButtonRect = AwayButtonRect;
		emote_String = "EMOTE";
		menu_chat_butString = "MENU CHAT";
		lvgroup_String = "LEAVE GROUP";
		emoteIcon = new Texture[16];
	}

	private void Start()
	{
		emote_String = TextManager.GetStr("EMOTE");
		menu_chat_butString = TextManager.GetStr("MENU CHAT");
		lvgroup_String = TextManager.GetStr("LEAVE GROUP");
		GameObject manager = GlobalManager.GetManager(12);
		missionManager = manager.GetComponent(typeof(cnMissionManager)) as cnMissionManager;
		buddyManager = manager.GetComponent(typeof(cnBuddySystemManager)) as cnBuddySystemManager;
		pNanocom = UnityEngine.Object.FindObjectOfType(typeof(cnGUINanocom)) as cnGUINanocom;
		MChatWidth = MChatButtonRect.width;
		bShow = false;
		if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
		{
			InitLargeChatEmoteList();
		}
		else
		{
			InitEmoteList();
		}
		StartCoroutine(AnimateEmoteMenu(0.4f, mVisible: true));
		if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
		{
			InitLargeChatStyle();
		}
	}

	public void InitLargeChatStyle()
	{
		ref Rect vehicleButtonRect = ref VehicleButtonRect;
		vehicleButtonRect = new Rect(10f, 82f, 155f, 25f);
		ref Rect rGroupButtonRect = ref RGroupButtonRect;
		rGroupButtonRect = new Rect(10f, 22f, 155f, 25f);
		ref Rect awayButtonRect = ref AwayButtonRect;
		awayButtonRect = new Rect(10f, 52f, 155f, 25f);
		ref Rect emoteBoxRect = ref EmoteBoxRect;
		emoteBoxRect = new Rect(0f, 1f, 170f, 127f);
		overFlowModify = 10;
	}

	public void SetTransEmote()
	{
		bTransEmote = true;
	}

	public void SetMacroChat(bool bFlag)
	{
		if (bFlag)
		{
			if (!bMacroChat)
			{
				bMacroChat = true;
				ClearMenuChat();
				SwapMenuChatEmotes(1);
			}
		}
		else
		{
			ClearMenuChat();
		}
		bMacroChat = bFlag;
	}

	private void Update()
	{
		_ = 351;
		_003C_003Ec__CompilerGenerated103 obj = new _003C_003Ec__CompilerGenerated103(this);
		if (!obj._003C104_003A_003C_003ETHIS_003E.bMacroChat)
		{
			return;
		}
		obj._003C104_003A_003C_003ETHIS_003E.ShowMenuChat = true;
		KeyCode[] array = new KeyCode[12]
		{
			KeyCode.Alpha1,
			KeyCode.Alpha2,
			KeyCode.Alpha3,
			KeyCode.Alpha4,
			KeyCode.Alpha5,
			KeyCode.Alpha6,
			KeyCode.Alpha7,
			KeyCode.Alpha8,
			KeyCode.Alpha9,
			KeyCode.Alpha0,
			KeyCode.Minus,
			KeyCode.Plus
		};
		MenuChatItem menuChatItem = obj._003C104_003A_003C_003ETHIS_003E.MenuChatList.Find(obj._003CUpdate_003Ec__512<MenuChatItem>);
		int num = 0;
		if (menuChatItem != null)
		{
			List<MenuChatItem>.Enumerator enumerator = obj._003C104_003A_003C_003ETHIS_003E.MenuChatList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					MenuChatItem current = enumerator.Current;
					if (current.ParentID == menuChatItem.ItemID)
					{
						if (Input.GetKeyDown(array[num]))
						{
							obj._003C104_003A_003C_003ETHIS_003E.SendMenuChat(current);
							obj._003C104_003A_003C_003ETHIS_003E.InitChatMenuList();
							break;
						}
						num++;
						if (num >= 12)
						{
							break;
						}
					}
				}
				return;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
		if (num > 0)
		{
			return;
		}
		num = 0;
		MenuChatItem menuChatItem2 = obj._003C104_003A_003C_003ETHIS_003E.MenuChatList.Find(obj._003CUpdate_003Ec__513<MenuChatItem>);
		if (menuChatItem2 != null && menuChatItem == null)
		{
			List<MenuChatItem>.Enumerator enumerator2 = obj._003C104_003A_003C_003ETHIS_003E.MenuChatList.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					MenuChatItem current2 = enumerator2.Current;
					if (current2.ParentID != menuChatItem2.ItemID)
					{
						continue;
					}
					if (Input.GetKeyDown(array[num]))
					{
						if (!current2.IsContainer)
						{
							obj._003C104_003A_003C_003ETHIS_003E.SendMenuChat(current2);
							obj._003C104_003A_003C_003ETHIS_003E.InitChatMenuList();
							break;
						}
						obj._003C104_003A_003C_003ETHIS_003E.ToggleSelection(current2.ItemID);
						obj._003C104_003A_003C_003ETHIS_003E.RefreshListSize();
						obj._003C104_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C104_003A_003C_003ETHIS_003E.AnimateMenuChatLevel2(0.4f, mVisible: true));
						SoundUtil.ButtonSound();
						SoundUtil.Playsound("Click_WindowSlideOut");
					}
					num++;
					if (num >= 12)
					{
						break;
					}
				}
				return;
			}
			finally
			{
				enumerator2.Dispose();
			}
		}
		if (num > 0)
		{
			return;
		}
		num = 0;
		List<MenuChatItem>.Enumerator enumerator3 = obj._003C104_003A_003C_003ETHIS_003E.MenuChatList.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				MenuChatItem current3 = enumerator3.Current;
				if (current3.ParentID != 0)
				{
					continue;
				}
				if (Input.GetKeyDown(array[num]))
				{
					if (!current3.IsContainer)
					{
						obj._003C104_003A_003C_003ETHIS_003E.SendMenuChat(current3);
						obj._003C104_003A_003C_003ETHIS_003E.InitChatMenuList();
						break;
					}
					obj._003C104_003A_003C_003ETHIS_003E.ToggleSelection(current3.ItemID);
					obj._003C104_003A_003C_003ETHIS_003E.RefreshListSize();
					obj._003C104_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C104_003A_003C_003ETHIS_003E.AnimateMenuChatLevel1(0.4f, mVisible: true));
					SoundUtil.ButtonSound();
					SoundUtil.Playsound("Click_WindowSlideOut");
				}
				num++;
				if (num >= 12)
				{
					break;
				}
			}
		}
		finally
		{
			enumerator3.Dispose();
		}
	}

	public void OnOwnGUI()
	{
		if (bHide)
		{
			return;
		}
		GUI.skin = ChatGUISkin;
		if (bMacroChat)
		{
			GUI.depth = 8;
			Rect emoteMenuPos = EmoteMenuPos;
			if (ShowMenuChat)
			{
				DoMenuChat();
			}
		}
		else if (bTransEmote)
		{
			GUI.depth = 8;
			Rect emoteMenuPos2 = EmoteMenuPos;
			if (ShowMenuChat)
			{
				DoMenuChat();
			}
			emoteMenuPos2.width = 155f;
			if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
			{
				emoteMenuPos2.width += 19f;
			}
			GUI.BeginGroup(emoteMenuPos2);
			if (GUI.Button(style: (!ShowMenuChat) ? "Button" : "ButtonLock", position: MChatButtonRect, text: menu_chat_butString) && !ShowMenuChat)
			{
				cnFirstUseSysManager.CheckCondition(32);
				SwapMenuChatEmotes(1);
			}
			GUI.EndGroup();
		}
		else if (bShow || fSlideMenu > 0f)
		{
			if (cnSystemMessageManager.IsSysPopUp() || !(fSlideMenu <= 0f) || pNanocom.bNanoComMsg)
			{
				GUI.enabled = false;
			}
			else
			{
				GUI.enabled = true;
			}
			if (fSlideMenu > 0f)
			{
				if (ShowMenuChat)
				{
					ClearMenuChat();
				}
				if (ShowEmotes)
				{
					ClearEmote();
				}
			}
			Rect emoteMenuPos3 = EmoteMenuPos;
			GUI.depth = 9;
			if (localized.chatWindowStyle == eChatWindowStyle.eSmall)
			{
				if (ShowMenuChat)
				{
					DoMenuChat();
				}
				if (ShowEmotes)
				{
					DoEmote();
				}
			}
			emoteMenuPos3.width = 153f;
			emoteMenuPos3.width += 19f;
			GUI.BeginGroup(emoteMenuPos3);
			GUI.Box(EmoteBoxRect, "", "EmoteBox");
			bool flag = GUI.enabled;
			GUI.enabled = !GameCondition.IsCoolTime(12) && flag && !cntutorialscript.bTutorial;
			if (bHold)
			{
				GUI.enabled = false;
			}
			cnEvent cnEvent2 = new cnEvent(5, 10);
			cnEvent.SendEvent(cnEvent2);
			Transform transform = (Transform)cnEvent2[0];
			cnAvatarAnimation cnAvatarAnimation2 = transform.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			if (cnAvatarAnimation2.IsSpecialAnimation())
			{
				GUI.enabled = false;
			}
			if (GUI.Button(AwayButtonRect, TextManager.GetStr("WARP AWAY"), "RedButton"))
			{
				SendMessage("WarpAway");
			}
			GUI.enabled = flag;
			GUI.enabled = bGroup && flag;
			if (bHold)
			{
				GUI.enabled = false;
			}
			if (GUI.Button(RGroupButtonRect, lvgroup_String, "RedButton"))
			{
				SendMessage("LeaveGroup");
			}
			GUI.enabled = flag;
			Transform player = UserContainer.GetPlayer();
			cnOwnAvatarStatus cnOwnAvatarStatus2 = player.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
			cnAvatarAnimation cnAvatarAnimation3 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
			cnAvatarStatus cnAvatarStatus2 = player.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
			GUI.enabled = cnAvatarStatus2.iEquipSlot[8] > 0;
			if (bHold)
			{
				GUI.enabled = false;
			}
			string str = ((cnAvatarAnimation3.iVehicle <= 0) ? "HOP ON VEHICLE" : "HOP OFF VEHICLE");
			if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
			{
				if ((ShowMenuChat || ShowEmotes) && !AnimatingGUI)
				{
					GUI.Label(VehicleButtonRect, TextManager.GetStr(str), "BlueButton");
				}
				else if (GUI.Button(VehicleButtonRect, TextManager.GetStr(str), "BlueButton"))
				{
					SendMessage("OnVehicle");
				}
			}
			else if (GUI.Button(VehicleButtonRect, TextManager.GetStr(str), "BlueButton"))
			{
				SendMessage("OnVehicle");
			}
			if (localized.chatWindowStyle == eChatWindowStyle.eSmall)
			{
				GUI.enabled = flag;
				if (bHold)
				{
					GUI.enabled = false;
				}
				if (GUI.Button(style: (!ShowMenuChat) ? "Button" : "ButtonLock", position: MChatButtonRect, text: menu_chat_butString) && !ShowMenuChat)
				{
					cnFirstUseSysManager.CheckCondition(32);
					SwapMenuChatEmotes(1);
					SoundUtil.ButtonSound();
					SoundUtil.Playsound("Click_WindowSlideOut");
				}
				if (bHold)
				{
					GUI.enabled = false;
				}
				if (GUI.Button(style: (!ShowEmotes) ? "Button" : "ButtonLock", position: EmoteButtonRect, text: emote_String) && !ShowEmotes)
				{
					cnFirstUseSysManager.CheckCondition(31);
					SwapMenuChatEmotes(0);
					SoundUtil.ButtonSound();
					SoundUtil.Playsound("Click_WindowSlideOut");
				}
			}
			GUI.EndGroup();
			GUI.enabled = flag;
			if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
			{
				if (ShowMenuChat)
				{
					DoMenuChat();
					Rect position = new Rect(10f, 611f, 37f, 18f);
					GUI.Label(position, "", "MenuChatLock");
				}
				if (ShowEmotes)
				{
					DoEmote();
					Rect position2 = new Rect(45f, 611f, 37f, 18f);
					GUI.Label(position2, "", "EmoteChatLock");
				}
			}
		}
		else
		{
			ShowEmotes = false;
			ShowMenuChat = false;
		}
	}

	public void SwapMenuChatEmotes(int mMenuToShow)
	{
		Level0ListSize.x = 0f;
		Level1ListSize.x = 0f;
		Level2ListSize.x = 0f;
		if (mMenuToShow == 1)
		{
			if (ShowMenuChat)
			{
				CloseMenuChat();
			}
			if (ShowEmotes)
			{
				CloseEmote();
			}
			ShowMenuChat = true;
			ShowEmotes = false;
			Logger.Log("Start MChat");
			InitChatMenuList();
			StartCoroutine(AnimateMenuChatLevel0(0.4f, mVisible: true));
		}
		else
		{
			if (ShowMenuChat)
			{
				CloseMenuChat();
			}
			if (ShowEmotes)
			{
				CloseEmote();
			}
			ShowEmotes = true;
			ShowMenuChat = false;
			Logger.Log("Start Emote");
			StartCoroutine(AnimateMenuChatLevel0(0.4f, mVisible: true));
		}
	}

	private void ClearMenuChat()
	{
		List<MenuChatItem>.Enumerator enumerator = MenuChatList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MenuChatItem current = enumerator.Current;
				current.Opened = false;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		StartCoroutine(AnimateMenuChatLevel0(0.3f, mVisible: false));
		StartCoroutine(AnimateMenuChatLevel1(0.3f, mVisible: false));
		StartCoroutine(AnimateMenuChatLevel2(0.3f, mVisible: false));
	}

	private void ClearEmote()
	{
		List<MenuChatItem>.Enumerator enumerator = EmoteList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MenuChatItem current = enumerator.Current;
				current.Opened = false;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		StartCoroutine(AnimateMenuChatLevel0(0.3f, mVisible: false));
		StartCoroutine(AnimateMenuChatLevel1(0.3f, mVisible: false));
		StartCoroutine(AnimateMenuChatLevel2(0.3f, mVisible: false));
	}

	private void SendMenuChat(MenuChatItem mMenuChatItem)
	{
		cnEvent cnEvent2 = new cnEvent();
		cnEvent2[0] = mMenuChatItem.ItemText;
		cnEvent2[1] = mMenuChatItem.iEmoteID;
		SendMessage("MenuChat", cnEvent2);
		SoundUtil.ButtonSound();
	}

	private void SendEmote(MenuChatItem mMenuChatItem)
	{
		SendMessage("EmoteChat", mMenuChatItem.iEmoteID);
		SoundUtil.ButtonSound();
	}

	public void DoCommonChat(Rect areaRect, int level)
	{
		_ = 352;
		_003C_003Ec__CompilerGenerated104 obj = new _003C_003Ec__CompilerGenerated104(this);
		obj._003C105_003Alevel_003E = level;
		int num = 1;
		float num2 = 0f;
		if (localized.chatWindowStyle != eChatWindowStyle.eSmall)
		{
			num2 = areaRect.width - 20f;
		}
		else if (obj._003C105_003Alevel_003E == 1)
		{
			num2 = obj._003C105_003A_003C_003ETHIS_003E.Level2ListSize.x;
		}
		else
		{
			num2 = ((obj._003C105_003Alevel_003E != 0) ? obj._003C105_003A_003C_003ETHIS_003E.Level0ListSize.x : obj._003C105_003A_003C_003ETHIS_003E.Level1ListSize.x);
		}
		bool flag = false;
		bool flag2 = false;
		MenuChatItem menuChatItem = obj._003C105_003A_003C_003ETHIS_003E.MenuChatList.Find(obj._003CDoCommonChat_003Ec__514<MenuChatItem>);
		if (obj._003C105_003A_003C_003ETHIS_003E.ShowEmotes)
		{
			menuChatItem = obj._003C105_003A_003C_003ETHIS_003E.EmoteList.Find(obj._003CDoCommonChat_003Ec__515<MenuChatItem>);
		}
		flag = obj._003C105_003Alevel_003E < 0 || menuChatItem != null;
		bool flag3 = false;
		if (!flag)
		{
			return;
		}
		Rect screenRect = new Rect(areaRect.x, areaRect.y, areaRect.width, areaRect.height);
		GUILayout.BeginArea(screenRect, "", obj._003C105_003A_003C_003ETHIS_003E.tempChatBoxStyle);
		for (int i = 0; (obj._003C105_003A_003C_003ETHIS_003E.ShowMenuChat && i < obj._003C105_003A_003C_003ETHIS_003E.MenuChatList.Count) || (obj._003C105_003A_003C_003ETHIS_003E.ShowEmotes && i < obj._003C105_003A_003C_003ETHIS_003E.EmoteList.Count); i++)
		{
			MenuChatItem menuChatItem2 = ((!obj._003C105_003A_003C_003ETHIS_003E.ShowMenuChat) ? obj._003C105_003A_003C_003ETHIS_003E.EmoteList[i] : obj._003C105_003A_003C_003ETHIS_003E.MenuChatList[i]);
			if (!((obj._003C105_003Alevel_003E >= 0) ? (menuChatItem2.ParentID == menuChatItem.ItemID) : (menuChatItem2.ParentID == 0)))
			{
				continue;
			}
			GUIStyle style;
			if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
			{
				if (obj._003C105_003Alevel_003E < 1)
				{
					style = GUI.skin.GetStyle("ChatButton");
					style = ((!menuChatItem2.Opened) ? style : GUI.skin.GetStyle("ChatLock2"));
				}
				else
				{
					style = ((!menuChatItem2.Opened) ? GUI.skin.GetStyle("ChatButton") : GUI.skin.GetStyle("ChatLock2"));
				}
				if (menuChatItem2.Opened)
				{
					obj._003C105_003A_003C_003ETHIS_003E.selMenuWidthModify = obj._003C105_003A_003C_003ETHIS_003E.overFlowModify + 7;
				}
				else
				{
					obj._003C105_003A_003C_003ETHIS_003E.selMenuWidthModify = 0;
				}
			}
			else
			{
				if (obj._003C105_003Alevel_003E < 1)
				{
					style = ((!menuChatItem2.IsContainer) ? GUI.skin.GetStyle("ChatButton") : GUI.skin.GetStyle("NextChatButton"));
					style = ((!menuChatItem2.Opened) ? style : GUI.skin.GetStyle("ChatLock"));
				}
				else
				{
					style = ((!menuChatItem2.Opened) ? GUI.skin.GetStyle("ChatButton") : GUI.skin.GetStyle("ChatLock"));
				}
				obj._003C105_003A_003C_003ETHIS_003E.selMenuWidthModify = 0;
			}
			string text = menuChatItem2.ItemText;
			if (obj._003C105_003A_003C_003ETHIS_003E.bMacroChat)
			{
				text = num + ". " + menuChatItem2.ItemText;
			}
			if (obj._003C105_003Alevel_003E < 0)
			{
				flag3 = menuChatItem2.Opened;
				if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
				{
					if (obj._003C105_003A_003C_003ETHIS_003E.ShowEmotes && i < obj._003C105_003A_003C_003ETHIS_003E.emoteIcon.Length + 1)
					{
						text = "    " + text;
					}
					if (menuChatItem2.IsContainer)
					{
						text += "...";
					}
				}
			}
			else
			{
				flag3 = false;
			}
			if (GUILayout.Button(text, style, GUILayout.Width(num2 + (float)obj._003C105_003A_003C_003ETHIS_003E.selMenuWidthModify)) && !obj._003C105_003A_003C_003ETHIS_003E.AnimatingGUI && !flag3)
			{
				if (obj._003C105_003Alevel_003E <= 0)
				{
					if (menuChatItem2.IsContainer)
					{
						obj._003C105_003A_003C_003ETHIS_003E.ToggleSelection(menuChatItem2.ItemID);
						if (obj._003C105_003A_003C_003ETHIS_003E.ShowMenuChat)
						{
							obj._003C105_003A_003C_003ETHIS_003E.RefreshListSize();
						}
						else if (obj._003C105_003A_003C_003ETHIS_003E.ShowEmotes)
						{
							obj._003C105_003A_003C_003ETHIS_003E.RefreshEmoteListSize();
						}
						if (obj._003C105_003Alevel_003E == 0)
						{
							obj._003C105_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C105_003A_003C_003ETHIS_003E.AnimateMenuChatLevel2(0.4f, mVisible: true));
						}
						else if (obj._003C105_003Alevel_003E == -1)
						{
							obj._003C105_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C105_003A_003C_003ETHIS_003E.AnimateMenuChatLevel1(0.4f, mVisible: true));
						}
						SoundUtil.ButtonSound();
						SoundUtil.Playsound("Click_WindowSlideOut");
					}
					else if (obj._003C105_003A_003C_003ETHIS_003E.ShowMenuChat)
					{
						obj._003C105_003A_003C_003ETHIS_003E.SendMenuChat(menuChatItem2);
						obj._003C105_003A_003C_003ETHIS_003E.ClearMenuChat();
					}
					else if (obj._003C105_003A_003C_003ETHIS_003E.ShowEmotes)
					{
						obj._003C105_003A_003C_003ETHIS_003E.SendEmote(menuChatItem2);
						obj._003C105_003A_003C_003ETHIS_003E.ClearEmote();
					}
				}
				else if (obj._003C105_003A_003C_003ETHIS_003E.ShowMenuChat)
				{
					obj._003C105_003A_003C_003ETHIS_003E.SendMenuChat(menuChatItem2);
					obj._003C105_003A_003C_003ETHIS_003E.ClearMenuChat();
				}
				else if (obj._003C105_003A_003C_003ETHIS_003E.ShowEmotes)
				{
					obj._003C105_003A_003C_003ETHIS_003E.SendEmote(menuChatItem2);
					obj._003C105_003A_003C_003ETHIS_003E.ClearEmote();
				}
			}
			num++;
			if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
			{
				if (obj._003C105_003Alevel_003E < 0 && obj._003C105_003A_003C_003ETHIS_003E.ShowEmotes && i < obj._003C105_003A_003C_003ETHIS_003E.emoteIcon.Length && null != obj._003C105_003A_003C_003ETHIS_003E.emoteIcon[i])
				{
					Rect position = new Rect(3 + (26 - obj._003C105_003A_003C_003ETHIS_003E.emoteIcon[i].width) / 2, 6 + (num - 2) * 18, obj._003C105_003A_003C_003ETHIS_003E.emoteIcon[i].width, obj._003C105_003A_003C_003ETHIS_003E.emoteIcon[i].height);
					GUI.Label(position, obj._003C105_003A_003C_003ETHIS_003E.emoteIcon[i]);
				}
				if (menuChatItem2.IsContainer && !flag3)
				{
					Rect position2 = new Rect(areaRect.width - 25f, 3 + (num - 2) * 18, 8f, 14f);
					GUI.Label(position2, "", "nextArrow");
				}
			}
		}
		GUILayout.EndArea();
	}

	public void DoMenuChat()
	{
		_ = 353;
		_003C_003Ec__CompilerGenerated105 obj = new _003C_003Ec__CompilerGenerated105(this);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
		{
			num = 164;
			num2 = 28;
			num3 = 6;
			obj._003C106_003A_003C_003ETHIS_003E.tempChatBoxStyle = GUI.skin.GetStyle("newEmoteMenuBox");
			obj._003C106_003A_003C_003ETHIS_003E.tempChatBoxStyle.overflow.right = -obj._003C106_003A_003C_003ETHIS_003E.overFlowModify;
			ref Vector2 level2ListPos = ref obj._003C106_003A_003C_003ETHIS_003E.Level2ListPos;
			level2ListPos = new Vector2(obj._003C106_003A_003C_003ETHIS_003E.Level2ListPos.x, obj._003C106_003A_003C_003ETHIS_003E.Level2ListPos.y + (float)num - (float)num3);
		}
		else
		{
			num2 = 8;
			obj._003C106_003A_003C_003ETHIS_003E.tempChatBoxStyle = GUI.skin.GetStyle("chatBox");
			obj._003C106_003A_003C_003ETHIS_003E.tempChatBoxStyle.overflow.right = -obj._003C106_003A_003C_003ETHIS_003E.overFlowModify;
		}
		Color color = new Color(1f, 1f, 1f, obj._003C106_003A_003C_003ETHIS_003E.MenuChatLevel2Alpha);
		GUI.color = color;
		MenuChatScript menuChatScript = obj._003C106_003A_003C_003ETHIS_003E;
		Rect areaRect = new Rect(obj._003C106_003A_003C_003ETHIS_003E.Level2ListPos.x, obj._003C106_003A_003C_003ETHIS_003E.Level2ListPos.y + (float)num - (float)num3, obj._003C106_003A_003C_003ETHIS_003E.Level2ListSize.x + (float)num2 + (float)obj._003C106_003A_003C_003ETHIS_003E.overFlowModify, obj._003C106_003A_003C_003ETHIS_003E.Level2ListSize.y + (float)num3);
		menuChatScript.DoCommonChat(areaRect, 1);
		Color color2 = new Color(1f, 1f, 1f, obj._003C106_003A_003C_003ETHIS_003E.MenuChatLevel1Alpha);
		GUI.color = color2;
		MenuChatScript menuChatScript2 = obj._003C106_003A_003C_003ETHIS_003E;
		Rect areaRect2 = new Rect(obj._003C106_003A_003C_003ETHIS_003E.Level1ListPos.x, obj._003C106_003A_003C_003ETHIS_003E.Level1ListPos.y + (float)num - (float)num3, obj._003C106_003A_003C_003ETHIS_003E.Level1ListSize.x + (float)num2 + (float)obj._003C106_003A_003C_003ETHIS_003E.overFlowModify, obj._003C106_003A_003C_003ETHIS_003E.Level1ListSize.y + (float)num3);
		menuChatScript2.DoCommonChat(areaRect2, 0);
		Color color3 = new Color(1f, 1f, 1f, obj._003C106_003A_003C_003ETHIS_003E.MenuChatLevel0Alpha);
		GUI.color = color3;
		MenuChatScript menuChatScript3 = obj._003C106_003A_003C_003ETHIS_003E;
		Rect areaRect3 = new Rect(obj._003C106_003A_003C_003ETHIS_003E.Level0ListPos.x, obj._003C106_003A_003C_003ETHIS_003E.Level0ListPos.y + (float)num - (float)num3, obj._003C106_003A_003C_003ETHIS_003E.Level0ListSize.x + (float)num2 + (float)obj._003C106_003A_003C_003ETHIS_003E.overFlowModify, obj._003C106_003A_003C_003ETHIS_003E.Level0ListSize.y + (float)num3);
		menuChatScript3.DoCommonChat(areaRect3, -1);
		if (obj._003C106_003A_003C_003ETHIS_003E.Level0ListSize.x == 0f)
		{
			obj._003C106_003A_003C_003ETHIS_003E.RefreshListSize();
		}
		if (Event.current.type == EventType.MouseUp && !obj._003C106_003A_003C_003ETHIS_003E.bMacroChat)
		{
			Rect rect = new Rect(obj._003C106_003A_003C_003ETHIS_003E.Level0ListPos.x, obj._003C106_003A_003C_003ETHIS_003E.Level0ListPos.y, obj._003C106_003A_003C_003ETHIS_003E.Level0ListSize.x, obj._003C106_003A_003C_003ETHIS_003E.Level0ListSize.y);
			Rect rect2 = new Rect(obj._003C106_003A_003C_003ETHIS_003E.Level1ListPos.x, obj._003C106_003A_003C_003ETHIS_003E.Level1ListPos.y, obj._003C106_003A_003C_003ETHIS_003E.Level1ListSize.x, obj._003C106_003A_003C_003ETHIS_003E.Level1ListSize.y);
			Rect rect3 = new Rect(obj._003C106_003A_003C_003ETHIS_003E.Level2ListPos.x, obj._003C106_003A_003C_003ETHIS_003E.Level2ListPos.y, obj._003C106_003A_003C_003ETHIS_003E.Level2ListSize.x, obj._003C106_003A_003C_003ETHIS_003E.Level2ListSize.y);
			MenuChatItem menuChatItem = obj._003C106_003A_003C_003ETHIS_003E.MenuChatList.Find(obj._003CDoMenuChat_003Ec__516<MenuChatItem>);
			MenuChatItem menuChatItem2 = obj._003C106_003A_003C_003ETHIS_003E.MenuChatList.Find(obj._003CDoMenuChat_003Ec__517<MenuChatItem>);
			bool flag = true;
			if (obj._003C106_003A_003C_003ETHIS_003E.EmoteMenuPos.Contains(Event.current.mousePosition))
			{
				flag = false;
			}
			if (rect.Contains(Event.current.mousePosition))
			{
				flag = false;
			}
			if (rect2.Contains(Event.current.mousePosition) && menuChatItem != null)
			{
				flag = false;
			}
			if (rect3.Contains(Event.current.mousePosition) && menuChatItem2 != null)
			{
				flag = false;
			}
			if (flag && !obj._003C106_003A_003C_003ETHIS_003E.AnimatingGUI)
			{
				obj._003C106_003A_003C_003ETHIS_003E.ClearMenuChat();
			}
		}
	}

	public void DoEmote()
	{
		_ = 354;
		_003C_003Ec__CompilerGenerated106 obj = new _003C_003Ec__CompilerGenerated106(this);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (localized.chatWindowStyle == eChatWindowStyle.eLarge)
		{
			num = 164;
			num2 = 28;
			num3 = 6;
			obj._003C107_003A_003C_003ETHIS_003E.tempChatBoxStyle = GUI.skin.GetStyle("newEmoteMenuBox");
			obj._003C107_003A_003C_003ETHIS_003E.tempChatBoxStyle.overflow.right = -obj._003C107_003A_003C_003ETHIS_003E.overFlowModify;
		}
		else
		{
			num2 = 8;
			num3 = 0;
			obj._003C107_003A_003C_003ETHIS_003E.tempChatBoxStyle = GUI.skin.GetStyle("chatBox");
			obj._003C107_003A_003C_003ETHIS_003E.tempChatBoxStyle.overflow.right = -obj._003C107_003A_003C_003ETHIS_003E.overFlowModify;
		}
		Color color = new Color(1f, 1f, 1f, obj._003C107_003A_003C_003ETHIS_003E.MenuChatLevel2Alpha);
		GUI.color = color;
		MenuChatScript menuChatScript = obj._003C107_003A_003C_003ETHIS_003E;
		Rect areaRect = new Rect(obj._003C107_003A_003C_003ETHIS_003E.Level2ListPos.x, obj._003C107_003A_003C_003ETHIS_003E.Level2ListPos.y + (float)num - (float)num3, obj._003C107_003A_003C_003ETHIS_003E.Level2ListSize.x + (float)num2 + (float)obj._003C107_003A_003C_003ETHIS_003E.overFlowModify, obj._003C107_003A_003C_003ETHIS_003E.Level2ListSize.y + (float)num3);
		menuChatScript.DoCommonChat(areaRect, 1);
		Color color2 = new Color(1f, 1f, 1f, obj._003C107_003A_003C_003ETHIS_003E.MenuChatLevel1Alpha);
		GUI.color = color2;
		MenuChatScript menuChatScript2 = obj._003C107_003A_003C_003ETHIS_003E;
		Rect areaRect2 = new Rect(obj._003C107_003A_003C_003ETHIS_003E.Level1ListPos.x, obj._003C107_003A_003C_003ETHIS_003E.Level1ListPos.y + (float)num - (float)num3 + 50f, obj._003C107_003A_003C_003ETHIS_003E.Level1ListSize.x + (float)num2 + (float)obj._003C107_003A_003C_003ETHIS_003E.overFlowModify, obj._003C107_003A_003C_003ETHIS_003E.Level1ListSize.y + (float)num3);
		menuChatScript2.DoCommonChat(areaRect2, 0);
		Color color3 = new Color(1f, 1f, 1f, obj._003C107_003A_003C_003ETHIS_003E.MenuChatLevel0Alpha);
		GUI.color = color3;
		MenuChatScript menuChatScript3 = obj._003C107_003A_003C_003ETHIS_003E;
		Rect areaRect3 = new Rect(obj._003C107_003A_003C_003ETHIS_003E.Level0ListPos.x, obj._003C107_003A_003C_003ETHIS_003E.Level0ListPos.y + (float)num - (float)num3, obj._003C107_003A_003C_003ETHIS_003E.Level0ListSize.x + (float)num2 + (float)obj._003C107_003A_003C_003ETHIS_003E.overFlowModify, obj._003C107_003A_003C_003ETHIS_003E.Level0ListSize.y + (float)num3);
		menuChatScript3.DoCommonChat(areaRect3, -1);
		if (obj._003C107_003A_003C_003ETHIS_003E.Level0ListSize.x == 0f)
		{
			obj._003C107_003A_003C_003ETHIS_003E.RefreshEmoteListSize();
		}
		if (Event.current.type == EventType.MouseUp)
		{
			Rect rect = new Rect(obj._003C107_003A_003C_003ETHIS_003E.Level0ListPos.x, obj._003C107_003A_003C_003ETHIS_003E.Level0ListPos.y, obj._003C107_003A_003C_003ETHIS_003E.Level0ListSize.x, obj._003C107_003A_003C_003ETHIS_003E.Level0ListSize.y);
			Rect rect2 = new Rect(obj._003C107_003A_003C_003ETHIS_003E.Level1ListPos.x, obj._003C107_003A_003C_003ETHIS_003E.Level1ListPos.y, obj._003C107_003A_003C_003ETHIS_003E.Level1ListSize.x, obj._003C107_003A_003C_003ETHIS_003E.Level1ListSize.y);
			Rect rect3 = new Rect(obj._003C107_003A_003C_003ETHIS_003E.Level2ListPos.x, obj._003C107_003A_003C_003ETHIS_003E.Level2ListPos.y, obj._003C107_003A_003C_003ETHIS_003E.Level2ListSize.x, obj._003C107_003A_003C_003ETHIS_003E.Level2ListSize.y);
			MenuChatItem menuChatItem = obj._003C107_003A_003C_003ETHIS_003E.EmoteList.Find(obj._003CDoEmote_003Ec__518<MenuChatItem>);
			MenuChatItem menuChatItem2 = obj._003C107_003A_003C_003ETHIS_003E.EmoteList.Find(obj._003CDoEmote_003Ec__519<MenuChatItem>);
			bool flag = true;
			if (obj._003C107_003A_003C_003ETHIS_003E.EmoteMenuPos.Contains(Event.current.mousePosition))
			{
				flag = false;
			}
			if (rect.Contains(Event.current.mousePosition))
			{
				flag = false;
			}
			if (rect2.Contains(Event.current.mousePosition) && menuChatItem != null)
			{
				flag = false;
			}
			if (rect3.Contains(Event.current.mousePosition) && menuChatItem2 != null)
			{
				flag = false;
			}
			if (flag && !obj._003C107_003A_003C_003ETHIS_003E.AnimatingGUI)
			{
				obj._003C107_003A_003C_003ETHIS_003E.ClearEmote();
			}
		}
	}

	private IEnumerator AnimateEmoteMenu(float mTime, bool mVisible)
	{
		_ = 355;
		_003C_003Ec__CompilerGenerated107 obj = new _003C_003Ec__CompilerGenerated107(0, this);
		obj._003C108_003AmTime_003E = mTime;
		obj._003C108_003AmVisible_003E = mVisible;
		return obj;
	}

	private IEnumerator AnimateMenuChatLevel0(float mTime, bool mVisible)
	{
		_ = 356;
		_003C_003Ec__CompilerGenerated108 obj = new _003C_003Ec__CompilerGenerated108(0, this);
		obj._003C109_003AmVisible_003E = mVisible;
		obj._003C109_003AmTime_003E = mTime;
		return obj;
	}

	private IEnumerator AnimateMenuChatLevel1(float mTime, bool mVisible)
	{
		_ = 357;
		_003C_003Ec__CompilerGenerated109 obj = new _003C_003Ec__CompilerGenerated109(0, this);
		obj._003C110_003AmTime_003E = mTime;
		obj._003C110_003AmVisible_003E = mVisible;
		return obj;
	}

	private IEnumerator AnimateMenuChatLevel2(float mTime, bool mVisible)
	{
		_ = 358;
		_003C_003Ec__CompilerGenerated110 obj = new _003C_003Ec__CompilerGenerated110(0, this);
		obj._003C111_003AmTime_003E = mTime;
		obj._003C111_003AmVisible_003E = mVisible;
		return obj;
	}

	private void ToggleSelection(int mChatMenuItemID)
	{
		_ = 359;
		_003C_003Ec__CompilerGenerated111 obj = new _003C_003Ec__CompilerGenerated111(this);
		obj._003C112_003AmChatMenuItemID_003E = mChatMenuItemID;
		if (obj._003C112_003A_003C_003ETHIS_003E.ShowMenuChat)
		{
			MenuChatItem menuChatItem = obj._003C112_003A_003C_003ETHIS_003E.MenuChatList.Find(obj._003CToggleSelection_003Ec__537<MenuChatItem>);
			obj._003C112_003A_003C_003ETHIS_003E.CloseMenuChat(obj._003C112_003AmChatMenuItemID_003E, menuChatItem.Level);
			menuChatItem.Opened = true;
			Logger.Log(menuChatItem.Level.ToString());
		}
		else if (obj._003C112_003A_003C_003ETHIS_003E.ShowEmotes)
		{
			MenuChatItem menuChatItem2 = obj._003C112_003A_003C_003ETHIS_003E.EmoteList.Find(obj._003CToggleSelection_003Ec__538<MenuChatItem>);
			obj._003C112_003A_003C_003ETHIS_003E.CloseEmote(obj._003C112_003AmChatMenuItemID_003E, menuChatItem2.Level);
			menuChatItem2.Opened = true;
			Logger.Log(menuChatItem2.Level.ToString());
		}
	}

	private void CloseMenuChat(int mChatMenuItemID, int mLevel)
	{
		_ = 360;
		_003C_003Ec__CompilerGenerated112 obj = new _003C_003Ec__CompilerGenerated112(this);
		obj._003C113_003AmLevel_003E = mLevel;
		MenuChatItem menuChatItem = obj._003C113_003A_003C_003ETHIS_003E.MenuChatList.Find(obj._003CCloseMenuChat_003Ec__539<MenuChatItem>);
		if (menuChatItem != null)
		{
			menuChatItem.Opened = false;
		}
		List<MenuChatItem>.Enumerator enumerator = obj._003C113_003A_003C_003ETHIS_003E.MenuChatList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MenuChatItem current = enumerator.Current;
				if (current.Level > obj._003C113_003AmLevel_003E)
				{
					current.Opened = false;
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	private void CloseMenuChat()
	{
		List<MenuChatItem>.Enumerator enumerator = MenuChatList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MenuChatItem current = enumerator.Current;
				current.Opened = false;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	private void CloseEmote()
	{
		List<MenuChatItem>.Enumerator enumerator = EmoteList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MenuChatItem current = enumerator.Current;
				current.Opened = false;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	private void CloseEmote(int mChatMenuItemID, int mLevel)
	{
		_ = 361;
		_003C_003Ec__CompilerGenerated113 obj = new _003C_003Ec__CompilerGenerated113(this);
		obj._003C114_003AmLevel_003E = mLevel;
		MenuChatItem menuChatItem = obj._003C114_003A_003C_003ETHIS_003E.EmoteList.Find(obj._003CCloseEmote_003Ec__540<MenuChatItem>);
		if (menuChatItem != null)
		{
			menuChatItem.Opened = false;
		}
		List<MenuChatItem>.Enumerator enumerator = obj._003C114_003A_003C_003ETHIS_003E.EmoteList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MenuChatItem current = enumerator.Current;
				if (current.Level > obj._003C114_003AmLevel_003E)
				{
					current.Opened = false;
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	private void RefreshEmoteListSize()
	{
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.button);
		Level0ListSize.y = 0f;
		Level1ListSize.y = 0f;
		Level2ListSize.y = 0f;
		Level0ListSize.x = 0f;
		Level1ListSize.x = 0f;
		Level2ListSize.x = 0f;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		List<MenuChatItem>.Enumerator enumerator = EmoteList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MenuChatItem current = enumerator.Current;
				if (current.ParentID != 0)
				{
					continue;
				}
				Vector2 vector = gUIStyle.CalcSize(new GUIContent(current.ItemText));
				if (vector.x + 20f > Level0ListSize.x)
				{
					Level0ListSize.x = vector.x + 20f;
				}
				Level0ListSize.y += MenuChatButtonHeight;
				if (current.Opened)
				{
					List<MenuChatItem>.Enumerator enumerator2 = EmoteList.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							MenuChatItem current2 = enumerator2.Current;
							if (current2.ParentID != current.ItemID)
							{
								continue;
							}
							vector = gUIStyle.CalcSize(new GUIContent(current2.ItemText));
							if (vector.x + 20f > Level1ListSize.x)
							{
								Level1ListSize.x = vector.x + 20f;
							}
							Level1ListSize.y += MenuChatButtonHeight;
							if (current2.Opened)
							{
								num3 = num;
								List<MenuChatItem>.Enumerator enumerator3 = MenuChatList.GetEnumerator();
								try
								{
									while (enumerator3.MoveNext())
									{
										MenuChatItem current3 = enumerator3.Current;
										if (current3.ParentID == current2.ItemID)
										{
											vector = gUIStyle.CalcSize(new GUIContent(current3.ItemText));
											if (vector.x + 20f > Level2ListSize.x)
											{
												Level2ListSize.x = vector.x + 20f;
											}
											Level2ListSize.y += MenuChatButtonHeight;
										}
									}
								}
								finally
								{
									enumerator3.Dispose();
								}
								num4 = num2;
								Logger.Log("L2Button is: " + num4);
							}
							num2++;
						}
					}
					finally
					{
						enumerator2.Dispose();
					}
					num3 = num;
					Logger.Log("L1Button is: " + num3);
				}
				num++;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		Level0ListSize.x = Mathf.Max(30f, Level0ListSize.x);
		Level1ListSize.x = Mathf.Max(30f, Level1ListSize.x);
		Level2ListSize.x = Mathf.Max(30f, Level2ListSize.x);
		Level0ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level0ListSize.y + 18f);
		if (Level1ListSize.y > Level0ListSize.y)
		{
			Level1ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level1ListSize.y + 18f);
		}
		else
		{
			Level1ListPos.y = Level0ListPos.y + (float)(num3 * MenuChatButtonHeight / 2 + 18);
			if (Level1ListPos.y + Level1ListSize.y > Level0ListPos.y + Level0ListSize.y)
			{
				Level1ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level1ListSize.y + 18f);
			}
		}
		if (Level2ListSize.y > Level1ListSize.y)
		{
			Level2ListPos.y = EmoteMenuPos.y + Level1ListSize.y - Level2ListSize.y - 18f;
			return;
		}
		Level2ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level1ListSize.y + (float)(num4 * MenuChatButtonHeight / 2) + 18f);
		if (Level2ListPos.y + Level1ListSize.y > Level1ListPos.y + Level1ListSize.y)
		{
			Level2ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level2ListSize.y + 18f);
		}
	}

	private void RefreshListSize()
	{
		GUIStyle gUIStyle = new GUIStyle(ChatGUISkin.button);
		Level0ListSize.y = 0f;
		Level1ListSize.y = 0f;
		Level2ListSize.y = 0f;
		Level0ListSize.x = 0f;
		Level1ListSize.x = 0f;
		Level2ListSize.x = 0f;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		string text = "";
		if (bMacroChat)
		{
			text = "10.";
		}
		List<MenuChatItem>.Enumerator enumerator = MenuChatList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MenuChatItem current = enumerator.Current;
				if (current.ParentID != 0)
				{
					continue;
				}
				Vector2 vector = gUIStyle.CalcSize(new GUIContent(text + current.ItemText));
				if (vector.x > Level0ListSize.x)
				{
					Level0ListSize.x = vector.x;
				}
				Level0ListSize.y += MenuChatButtonHeight;
				if (current.Opened)
				{
					List<MenuChatItem>.Enumerator enumerator2 = MenuChatList.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							MenuChatItem current2 = enumerator2.Current;
							if (current2.ParentID != current.ItemID)
							{
								continue;
							}
							vector = gUIStyle.CalcSize(new GUIContent(text + current2.ItemText));
							if (vector.x > Level1ListSize.x)
							{
								Level1ListSize.x = vector.x;
							}
							Level1ListSize.y += MenuChatButtonHeight;
							if (current2.Opened)
							{
								num3 = num;
								List<MenuChatItem>.Enumerator enumerator3 = MenuChatList.GetEnumerator();
								try
								{
									while (enumerator3.MoveNext())
									{
										MenuChatItem current3 = enumerator3.Current;
										if (current3.ParentID == current2.ItemID)
										{
											vector = gUIStyle.CalcSize(new GUIContent(text + current3.ItemText));
											if (vector.x > Level2ListSize.x)
											{
												Level2ListSize.x = vector.x;
											}
											Level2ListSize.y += MenuChatButtonHeight;
										}
									}
								}
								finally
								{
									enumerator3.Dispose();
								}
								num4 = num2;
								Logger.Log("L2Button is: " + num4);
							}
							num2++;
						}
					}
					finally
					{
						enumerator2.Dispose();
					}
					num3 = num;
					Logger.Log("L1Button is: " + num3);
				}
				num++;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		Level0ListSize.x = Mathf.Max(30f, Level0ListSize.x + 20f);
		Level1ListSize.x = Mathf.Max(30f, Level1ListSize.x + 20f);
		Level2ListSize.x = Mathf.Max(30f, Level2ListSize.x + 20f);
		Level0ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level0ListSize.y + 18f);
		if (Level1ListSize.y > Level0ListSize.y)
		{
			Level1ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level1ListSize.y + 18f);
		}
		else
		{
			Level1ListPos.y = Level0ListPos.y + (float)(num3 * MenuChatButtonHeight / 2 + 18);
			if (Level1ListPos.y + Level1ListSize.y > Level0ListPos.y + Level0ListSize.y)
			{
				Level1ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level1ListSize.y + 18f);
			}
		}
		if (Level2ListSize.y > Level1ListSize.y)
		{
			Level2ListPos.y = EmoteMenuPos.y + Level1ListSize.y - Level2ListSize.y - 18f;
			return;
		}
		Level2ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level1ListSize.y + (float)(num4 * MenuChatButtonHeight / 2) + 18f);
		if (Level2ListPos.y + Level2ListSize.y > Level1ListPos.y + Level1ListSize.y)
		{
			Level2ListPos.y = EmoteMenuPos.y + EmoteMenuPos.height - (Level2ListSize.y + 18f);
		}
	}

	private void UpdateMenuChatItem(int mItemID, string mText)
	{
		_ = 362;
		_003C_003Ec__CompilerGenerated114 obj = new _003C_003Ec__CompilerGenerated114(this);
		obj._003C115_003AmItemID_003E = mItemID;
		obj._003C115_003A_003C_003ETHIS_003E.MenuChatList.Find(obj._003CUpdateMenuChatItem_003Ec__541<MenuChatItem>)?.ItemText.Replace("&&", mText);
	}

	private void InitLargeChatEmoteList()
	{
		EmoteList.Clear();
		EmoteList.Add(new MenuChatItem(0, "Hello", 4, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(1, "Goodbye", 21, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(2, "Yes", 8, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(3, "No", 10, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(4, "Okay", 13, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(5, "Thanks", 5, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(6, "Happy", 16, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(7, "Sad", 1, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(8, "Angry", 2, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(9, "Scared", 3, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(10, "Love", 7, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(11, "Laugh", 9, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(12, "Taunt", 12, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(13, "Cheer", 15, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(14, "Clap", 14, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(15, "Flex", 11, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(16, "Dance", 6, mIsContainer: true));
		EmoteList.Add(new MenuChatItem(111, 16, "Hipshake", 6, mIsContainer: false, 1));
		EmoteList.Add(new MenuChatItem(112, 16, "Point and Shimmy", 17, mIsContainer: false, 1));
		EmoteList.Add(new MenuChatItem(113, 16, "Break it Down", 18, mIsContainer: false, 1));
		EmoteList.Add(new MenuChatItem(114, 16, "Rock it Out", 19, mIsContainer: false, 1));
		EmoteList.Add(new MenuChatItem(115, 16, "All Dances", 20, mIsContainer: false, 1));
		for (int i = 0; i < 16; i++)
		{
			emoteIcon[i] = AssetLoader.Load("TutorialAssets/emoteChatIcon/" + EmoteList[i].ItemText + "Icon.png", typeof(Texture)) as Texture;
		}
	}

	private void InitEmoteList()
	{
		EmoteList.Clear();
		EmoteList.Add(new MenuChatItem(0, "Sad", 1, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(1, "Angry", 2, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(2, "Scared", 3, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(3, "Hello", 4, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(4, "Thanks", 5, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(5, "Dance", 6, mIsContainer: true));
		EmoteList.Add(new MenuChatItem(6, "Love", 7, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(7, "Yes", 8, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(8, "Laugh", 9, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(9, "No", 10, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(10, "Can do", 11, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(11, "Tease", 12, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(12, "Okay", 13, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(13, "Applause", 14, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(14, "Good", 15, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(15, "Happy", 16, mIsContainer: false));
		EmoteList.Add(new MenuChatItem(111, 5, "Dance 1", 6, mIsContainer: false, 1));
		EmoteList.Add(new MenuChatItem(112, 5, "Dance 2", 17, mIsContainer: false, 1));
		EmoteList.Add(new MenuChatItem(113, 5, "Dance 3", 18, mIsContainer: false, 1));
		EmoteList.Add(new MenuChatItem(114, 5, "Dance 4", 19, mIsContainer: false, 1));
		EmoteList.Add(new MenuChatItem(115, 5, "Dance 5", 20, mIsContainer: false, 1));
	}

	private void InitChatMenuList()
	{
		MenuChatList.Clear();
		ChatTableScript chatTableScript = (ChatTableScript)TableContainer.GetTable(2);
		int num = 0;
		int num2 = 0;
		ChatTableElement[] pFirstChatData = chatTableScript.m_pFirstChatData;
		int num3 = pFirstChatData.Length;
		for (int i = 0; i < num3; i++)
		{
			ChatTableElement chatTableElement = pFirstChatData[i];
			if (num == 0)
			{
				num++;
				continue;
			}
			if (chatTableElement.m_iItemConditionNum > 0)
			{
				MeshNameElement meshNameElement = (MeshNameElement)TableContainer.GetTableData(2, 3, chatTableElement.m_iItemStringIndex);
				MenuChatEmoteElement menuChatEmoteElement = (MenuChatEmoteElement)TableContainer.GetTableData(2, 6, chatTableElement.m_iItemStringIndex);
				bool flag = 0 != chatTableElement.m_iNextItem[0];
				MenuChatList.Add(new MenuChatItem(num, meshNameElement.m_pstrMMeshModelString, menuChatEmoteElement.m_iLinkEmoteNum, flag));
				if (flag)
				{
					for (int j = 0; chatTableElement.m_iNextItem[j] > 0 && j < 30; j++)
					{
						ChatTableElement chatTableElement2 = (ChatTableElement)TableContainer.GetTableData(2, 1, chatTableElement.m_iNextItem[j]);
						flag = 0 != chatTableElement2.m_iNextItem[0];
						MenuChatEmoteElement menuChatEmoteElement2 = (MenuChatEmoteElement)TableContainer.GetTableData(2, 6, chatTableElement2.m_iItemStringIndex);
						MeshNameElement meshNameElement2 = (MeshNameElement)TableContainer.GetTableData(2, 3, chatTableElement2.m_iItemStringIndex);
						string pstrMMeshModelString = meshNameElement2.m_pstrMMeshModelString;
						MenuChatItem menuChatItem = new MenuChatItem(num * 100 + j, num, pstrMMeshModelString, menuChatEmoteElement2.m_iLinkEmoteNum, mIsContainer: false, 1);
						if (chatTableElement2.m_iItemConditionNum == 2)
						{
							menuChatItem.ItemText = menuChatItem.ItemText.Replace("&&", pNanocom.dongName);
						}
						else if (chatTableElement2.m_iItemConditionNum == 3)
						{
							if (missionManager.SelectMissionTask != null && missionManager.m_ActivateMissionList.Count > 0)
							{
								string pstrNameString = missionManager.missionscript.m_pMissionStringData[missionManager.SelectMissionTask.GetMe().m_iHMissionName].m_pstrNameString;
								menuChatItem.ItemText = menuChatItem.ItemText.Replace("&&", pstrNameString);
							}
							else
							{
								menuChatItem.ItemText = menuChatItem.ItemText.Replace("&&", "");
							}
							if (flag)
							{
								ChatTableElement chatTableElement3 = (ChatTableElement)TableContainer.GetTableData(2, 2, chatTableElement2.m_iNextItem[0]);
								MenuChatEmoteElement menuChatEmoteElement3 = (MenuChatEmoteElement)TableContainer.GetTableData(2, 6, chatTableElement3.m_iItemStringIndex);
								MeshNameElement meshNameElement3 = (MeshNameElement)TableContainer.GetTableData(2, 3, chatTableElement3.m_iItemStringIndex);
								pstrMMeshModelString += meshNameElement3.m_pstrMMeshModelString;
							}
						}
						MenuChatList.Add(menuChatItem);
					}
				}
			}
			num++;
		}
	}
}
