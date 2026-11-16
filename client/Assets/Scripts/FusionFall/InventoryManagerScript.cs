using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class InventoryManagerScript : MonoBehaviour
{
	public enum FuncType
	{
		StartGUIMode,
		ReceiveItemMove,
		DeleteItem,
		SellItem,
		ResBuyItem,
		DelRecent,
		InitSlot,
		RegisterItem,
		UnRegisterItem,
		DelTrade,
		DoCalculator,
		SetNpc,
		SetEmailItem,
		PopupExit,
		NanoPacket,
		SetAvatarClothes,
		UseQuick,
		SlotClear,
		CheckVehicleFirstuse,
		Max
	}

	public enum sWindowType
	{
		eWindowType_Help,
		eWindowType_Trash,
		eWindowType_Use,
		eWindowType_UseGen,
		eWindowType_Cacu,
		eWindowType_Nano,
		eWindowType_NextNano,
		eWindowType_Max
	}

	public enum sItemType
	{
		eItemType_Hand = 0,
		eItemType_UpperBody = 1,
		eItemType_LowerBody = 2,
		eItemType_Foot = 3,
		eItemType_Head = 4,
		eItemType_Face = 5,
		eItemType_Back = 6,
		eItemType_General = 7,
		eItemType_BackupWeapon = eItemType_General,
		eItemType_Quest = 8,
		eItemType_Chest = 9,
		eItemType_Vehicle = 10,
		eItemType_GMKey = 11,
		eItemType_FMatter = 12,
		eItemType_Hair = 13,
		eItemType_SkinFace = 14,
		eItemType_Nano = 19,
		eItemType_NanoTune = 24,
		eItemType_Skill = 27,
		eItemType_Npc = 30,
		eItemType_SkillBuffEffect = 138,
		eItemType_MissionItem = 139,
		eItemType_Cash = 140,
		eItemType_Trash = 141,
		eItemType_Help = 142,
		eItemType_Bank = 143,
		eItemType_Quick = 144,
		eItemType_CombiLookArea = 145,
		eItemType_CombiStatArea = 146,
		eItemType_Hammer = 147
	}

	public class PlayerInventoryItem
	{
		public int iSlotType;

		public int SlotID;

		public int BankSlotID;

		public string Name;

		public int IconID;

		public sItemType ItemType;

		public bool IsEquipped;

		public Texture2D icon;

		public int iID;

		public int iOpt;

		public int iQuickSlot;

		public int iQuickItemTableID;

		public int iTaros;

		public int iTimeLimit;

		public PlayerInventoryItem(int mSlotType, int mSlotID, string mName, int mTimeLimit, int mIconID, sItemType mType, bool mIsEquipped)
		{
			iSlotType = mSlotType;
			SlotID = mSlotID;
			BankSlotID = 0;
			Name = mName;
			IconID = mIconID;
			ItemType = mType;
			IsEquipped = mIsEquipped;
			iTimeLimit = mTimeLimit;
			iID = 0;
		}

		public PlayerInventoryItem(int mSlotType, int mSlotID, string mName, int mTimeLimit, Texture2D icon2, sItemType mType, int iItemID, int iopt, bool mIsEquipped)
		{
			iSlotType = mSlotType;
			SlotID = mSlotID;
			BankSlotID = 0;
			Name = mName;
			IconID = 0;
			ItemType = mType;
			IsEquipped = mIsEquipped;
			icon = icon2;
			iID = iItemID;
			iTimeLimit = mTimeLimit;
			iOpt = iopt;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated33
	{
		internal InventoryManagerScript _003C34_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated33(InventoryManagerScript parent)
		{
			_003C34_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated34 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated289
		{
			internal cnAvatarAnimation _003C252_003Aani_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated290
		{
			internal ItemElement _003C253_003Aelement_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated291
		{
			internal MeshNameElement _003C254_003Aielement_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated292
		{
			internal AssetLoader.ResultHolder _003C255_003Arh_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated293
		{
			internal AssetLoader.ResultHolder _003C256_003Atexture1_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated294
		{
			internal GameObject _003C257_003AGO_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated295
		{
			internal Texture _003C258_003Aappear_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated296
		{
			internal Transform _003C259_003ApLink_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated297
		{
			internal Component[] _003C260_003Arenders_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated298
		{
			internal Texture _003C261_003Amain_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated299
		{
			internal Texture _003C262_003Asub_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated300
		{
			internal Component[] _003C263_003A_0024s_60_003E;

			internal int _003C263_003A_0024s_61_003E;

			internal int _003C263_003A_0024s_62_003E;

			internal Renderer _003C263_003Ard_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated301
		{
			internal IEnumerator _003C264_003A_0024s_63_003E;

			internal AnimationState _003C264_003AaniState_003E;
		}

		internal InventoryManagerScript _003C35_003A_003C_003ETHIS_003E;

		internal cnAvatarStatus _003C35_003Ast_003E;

		internal Transform _003C35_003Auser_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated301 _003C35_003Ascope264_003E;

		internal _003C_003Ec__CompilerGenerated293 _003C35_003Ascope256_003E;

		internal _003C_003Ec__CompilerGenerated299 _003C35_003Ascope262_003E;

		internal _003C_003Ec__CompilerGenerated290 _003C35_003Ascope253_003E;

		internal _003C_003Ec__CompilerGenerated297 _003C35_003Ascope260_003E;

		internal _003C_003Ec__CompilerGenerated294 _003C35_003Ascope257_003E;

		internal _003C_003Ec__CompilerGenerated300 _003C35_003Ascope263_003E;

		internal _003C_003Ec__CompilerGenerated296 _003C35_003Ascope259_003E;

		internal _003C_003Ec__CompilerGenerated292 _003C35_003Ascope255_003E;

		internal _003C_003Ec__CompilerGenerated298 _003C35_003Ascope261_003E;

		internal _003C_003Ec__CompilerGenerated291 _003C35_003Ascope254_003E;

		internal _003C_003Ec__CompilerGenerated289 _003C35_003Ascope252_003E;

		internal _003C_003Ec__CompilerGenerated295 _003C35_003Ascope258_003E;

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

		public _003C_003Ec__CompilerGenerated34(int _0024PC, InventoryManagerScript parent)
		{
			this._0024PC = _0024PC;
			_003C35_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C35_003Ast_003E = _003C35_003A_003C_003ETHIS_003E.status;
					_ = 157;
					_003C35_003Ascope252_003E = new _003C_003Ec__CompilerGenerated289();
					_003C35_003Ascope252_003E._003C252_003Aani_003E = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
					_ = 158;
					_003C35_003Ascope253_003E = new _003C_003Ec__CompilerGenerated290();
					_003C35_003Ascope253_003E._003C253_003Aelement_003E = (ItemElement)TableContainer.GetTableData(26, 0, _003C35_003Ast_003E.iEquipSlot[8]);
					_ = 159;
					_003C35_003Ascope254_003E = new _003C_003Ec__CompilerGenerated291();
					_003C35_003Ascope254_003E._003C254_003Aielement_003E = (MeshNameElement)TableContainer.GetTableData(26, 3, _003C35_003Ascope253_003E._003C253_003Aelement_003E.m_iMesh);
					_0024current = new WaitForSeconds(0.2f);
					_0024PC = 1;
					break;
				case 1:
					_ = 160;
					_003C35_003Ascope255_003E = new _003C_003Ec__CompilerGenerated292();
					_003C35_003Ascope255_003E._003C255_003Arh_003E = new AssetLoader.ResultHolder();
					_0024current = AssetLoader.RequestLoad("wear/" + _003C35_003Ascope254_003E._003C254_003Aielement_003E.m_pstrMMeshModelString + ".nif", typeof(GameObject), _003C35_003Ascope255_003E._003C255_003Arh_003E);
					_0024PC = 2;
					break;
				case 2:
					if (_003C35_003Ascope255_003E._003C255_003Arh_003E.result == null || _003C35_003Ascope252_003E._003C252_003Aani_003E.iVehicle == 0)
					{
						_0024PC = -1;
						goto default;
					}
					_ = 161;
					_003C35_003Ascope256_003E = new _003C_003Ec__CompilerGenerated293();
					_003C35_003Ascope256_003E._003C256_003Atexture1_003E = new AssetLoader.ResultHolder();
					if (!_003C35_003Ascope254_003E._003C254_003Aielement_003E.m_pstrMTextureString.Equals("null"))
					{
						_0024current = AssetLoader.RequestLoad("texture/" + _003C35_003Ascope254_003E._003C254_003Aielement_003E.m_pstrMTextureString + ".dds", typeof(Texture), _003C35_003Ascope256_003E._003C256_003Atexture1_003E);
						_0024PC = 3;
						break;
					}
					goto case 3;
				case 3:
					_ = 162;
					_003C35_003Ascope257_003E = new _003C_003Ec__CompilerGenerated294();
					_003C35_003Ascope257_003E._003C257_003AGO_003E = (GameObject)_003C35_003Ascope255_003E._003C255_003Arh_003E.result;
					_ = 163;
					_003C35_003Ascope258_003E = new _003C_003Ec__CompilerGenerated295();
					_003C35_003Ascope258_003E._003C258_003Aappear_003E = (Texture)_003C35_003Ascope256_003E._003C256_003Atexture1_003E.result;
					_ = 164;
					_003C35_003Ascope259_003E = new _003C_003Ec__CompilerGenerated296();
					_003C35_003Ascope259_003E._003C259_003ApLink_003E = AvatarUtil.FindObjectByName(_003C35_003Auser_003E, "vehicle");
					if ((bool)_003C35_003Ascope259_003E._003C259_003ApLink_003E)
					{
						if ((bool)_003C35_003A_003C_003ETHIS_003E.VehicleObj)
						{
							UnityEngine.Object.Destroy(_003C35_003A_003C_003ETHIS_003E.VehicleObj);
						}
						_003C35_003A_003C_003ETHIS_003E.VehicleObj = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)_003C35_003Ascope257_003E._003C257_003AGO_003E, _003C35_003Ascope259_003E._003C259_003ApLink_003E.position, _003C35_003Ascope259_003E._003C259_003ApLink_003E.rotation * Quaternion.Euler(90f, 0f, 0f));
						_003C35_003A_003C_003ETHIS_003E.VehicleObj.transform.parent = _003C35_003Ascope259_003E._003C259_003ApLink_003E;
						_ = 165;
						_003C35_003Ascope260_003E = new _003C_003Ec__CompilerGenerated297();
						_003C35_003Ascope260_003E._003C260_003Arenders_003E = _003C35_003A_003C_003ETHIS_003E.VehicleObj.GetComponentsInChildren(typeof(Renderer));
						_ = 166;
						_003C35_003Ascope261_003E = new _003C_003Ec__CompilerGenerated298();
						_003C35_003Ascope261_003E._003C261_003Amain_003E = UserContainer.GetMainSpec();
						_ = 167;
						_003C35_003Ascope262_003E = new _003C_003Ec__CompilerGenerated299();
						_003C35_003Ascope262_003E._003C262_003Asub_003E = UserContainer.GetSubSpec();
						_ = 168;
						_003C35_003Ascope263_003E = new _003C_003Ec__CompilerGenerated300();
						_003C35_003Ascope263_003E._003C263_003A_0024s_60_003E = _003C35_003Ascope260_003E._003C260_003Arenders_003E;
						_003C35_003Ascope263_003E._003C263_003A_0024s_62_003E = _003C35_003Ascope263_003E._003C263_003A_0024s_60_003E.Length;
						_003C35_003Ascope263_003E._003C263_003A_0024s_61_003E = 0;
						while (_003C35_003Ascope263_003E._003C263_003A_0024s_61_003E < _003C35_003Ascope263_003E._003C263_003A_0024s_62_003E)
						{
							_003C35_003Ascope263_003E._003C263_003Ard_003E = (Renderer)_003C35_003Ascope263_003E._003C263_003A_0024s_60_003E[_003C35_003Ascope263_003E._003C263_003A_0024s_61_003E];
							if (_003C35_003Ascope263_003E._003C263_003Ard_003E.material.name.Contains("main") && _003C35_003Ascope261_003E._003C261_003Amain_003E != null)
							{
								_003C35_003Ascope263_003E._003C263_003Ard_003E.material.SetTexture("_MainTex", _003C35_003Ascope258_003E._003C258_003Aappear_003E);
								_003C35_003Ascope263_003E._003C263_003Ard_003E.material.SetTexture("_SpecMap", _003C35_003Ascope261_003E._003C261_003Amain_003E);
							}
							else if (_003C35_003Ascope263_003E._003C263_003Ard_003E.material.name.Contains("sub") && _003C35_003Ascope262_003E._003C262_003Asub_003E != null)
							{
								_003C35_003Ascope263_003E._003C263_003Ard_003E.material.SetTexture("_MainTex", _003C35_003Ascope258_003E._003C258_003Aappear_003E);
								_003C35_003Ascope263_003E._003C263_003Ard_003E.material.SetTexture("_SpecMap", _003C35_003Ascope262_003E._003C262_003Asub_003E);
							}
							_003C35_003Ascope263_003E._003C263_003A_0024s_61_003E++;
						}
					}
					_ = 169;
					_003C35_003Ascope264_003E = new _003C_003Ec__CompilerGenerated301();
					_003C35_003Ascope264_003E._003C264_003A_0024s_63_003E = _003C35_003A_003C_003ETHIS_003E.VehicleObj.GetComponent<Animation>().GetEnumerator();
					try
					{
						while (_003C35_003Ascope264_003E._003C264_003A_0024s_63_003E.MoveNext())
						{
							_003C35_003Ascope264_003E._003C264_003AaniState_003E = (AnimationState)_003C35_003Ascope264_003E._003C264_003A_0024s_63_003E.Current;
							_003C35_003Ascope264_003E._003C264_003AaniState_003E.wrapMode = WrapMode.Loop;
						}
					}
					finally
					{
						(_003C35_003Ascope264_003E._003C264_003A_0024s_63_003E as IDisposable)?.Dispose();
					}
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
	private class _003C_003Ec__CompilerGenerated35
	{
		internal InventoryManagerScript _003C36_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated35(InventoryManagerScript parent)
		{
			_003C36_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CReceiveSellItem_003Ec__302<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 12 && PII.SlotID == 0;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated36
	{
		internal InventoryManagerScript _003C37_003A_003C_003ETHIS_003E;

		internal sItemBase _003C37_003Aitembase_003E;

		public _003C_003Ec__CompilerGenerated36(InventoryManagerScript parent)
		{
			_003C37_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CReceiveRecentItem_003Ec__305<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 12 && PII.iID == _003C37_003Aitembase_003E.iID && (sItemType)_003C37_003Aitembase_003E.iType == PII.ItemType && _003C37_003Aitembase_003E.iOpt == PII.iOpt;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated37
	{
		internal InventoryManagerScript _003C38_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated37(InventoryManagerScript parent)
		{
			_003C38_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated38
	{
		internal InventoryManagerScript _003C39_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated38(InventoryManagerScript parent)
		{
			_003C39_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated39
	{
		internal InventoryManagerScript _003C40_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated39(InventoryManagerScript parent)
		{
			_003C40_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDoUse_003Ec__313<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.SlotID == 0;
		}

		[CompilerGenerated]
		internal bool _003CDoUse_003Ec__314<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.SlotID == 7;
		}

		[CompilerGenerated]
		internal bool _003CDoUse_003Ec__315<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.SlotID == (int)_003C40_003A_003C_003ETHIS_003E.mClickItem.ItemType;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated40 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated316
		{
			internal float _003C270_003Atime_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated317
		{
			internal float _003C271_003ADragScalePivotMultiplierX_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated318
		{
			internal float _003C272_003ADragScalePivotMultiplierY_003E;
		}

		internal InventoryManagerScript _003C41_003A_003C_003ETHIS_003E;

		internal float _003C41_003AmTime_003E;

		internal float _003C41_003AmStartAlpha_003E;

		internal float _003C41_003AmEndAlpha_003E;

		internal float _003C41_003AmStartZoom_003E;

		internal float _003C41_003AmEndZoom_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated317 _003C41_003Ascope271_003E;

		internal _003C_003Ec__CompilerGenerated316 _003C41_003Ascope270_003E;

		internal _003C_003Ec__CompilerGenerated318 _003C41_003Ascope272_003E;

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

		public _003C_003Ec__CompilerGenerated40(int _0024PC, InventoryManagerScript parent)
		{
			this._0024PC = _0024PC;
			_003C41_003A_003C_003ETHIS_003E = parent;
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
					_003C41_003A_003C_003ETHIS_003E.DragZoomAnimating = true;
					_ = 170;
					_003C41_003Ascope270_003E = new _003C_003Ec__CompilerGenerated316();
					_003C41_003Ascope270_003E._003C270_003Atime_003E = 0f;
					_ = 171;
					_003C41_003Ascope271_003E = new _003C_003Ec__CompilerGenerated317();
					_003C41_003Ascope271_003E._003C271_003ADragScalePivotMultiplierX_003E = 0f;
					_ = 172;
					_003C41_003Ascope272_003E = new _003C_003Ec__CompilerGenerated318();
					_003C41_003Ascope272_003E._003C272_003ADragScalePivotMultiplierY_003E = 0f;
					ref Vector2 dragScalePivot = ref _003C41_003A_003C_003ETHIS_003E.DragScalePivot;
					dragScalePivot = new Vector2(_003C41_003A_003C_003ETHIS_003E.mDraggedControlRect.xMin + 32f, _003C41_003A_003C_003ETHIS_003E.mDraggedControlRect.yMin + 32f);
					goto case 1;
				}
				case 1:
					if (!(_003C41_003Ascope270_003E._003C270_003Atime_003E >= _003C41_003AmTime_003E))
					{
						_003C41_003A_003C_003ETHIS_003E.AlphaValue = Mathf.Lerp(_003C41_003AmStartAlpha_003E, _003C41_003AmEndAlpha_003E, _003C41_003Ascope270_003E._003C270_003Atime_003E / _003C41_003AmTime_003E);
						_003C41_003A_003C_003ETHIS_003E.ZoomMultiplier = Mathfx.Berp(_003C41_003AmStartZoom_003E, _003C41_003AmEndZoom_003E, _003C41_003Ascope270_003E._003C270_003Atime_003E / _003C41_003AmTime_003E);
						_003C41_003Ascope271_003E._003C271_003ADragScalePivotMultiplierX_003E = Mathf.Lerp(_003C41_003A_003C_003ETHIS_003E.mDraggedControlRect.xMin + 32f, Input.mousePosition.x, _003C41_003Ascope270_003E._003C270_003Atime_003E / _003C41_003AmTime_003E);
						_003C41_003Ascope272_003E._003C272_003ADragScalePivotMultiplierY_003E = Mathf.Lerp(_003C41_003A_003C_003ETHIS_003E.mDraggedControlRect.yMin + 32f, (float)Screen.height - Input.mousePosition.y, _003C41_003Ascope270_003E._003C270_003Atime_003E / _003C41_003AmTime_003E);
						ref Vector2 dragScalePivot2 = ref _003C41_003A_003C_003ETHIS_003E.DragScalePivot;
						dragScalePivot2 = new Vector2(_003C41_003Ascope271_003E._003C271_003ADragScalePivotMultiplierX_003E, _003C41_003Ascope272_003E._003C272_003ADragScalePivotMultiplierY_003E);
						_003C41_003Ascope270_003E._003C270_003Atime_003E += Time.deltaTime;
						_0024current = new WaitForEndOfFrame();
						_0024PC = 1;
						return true;
					}
					_003C41_003A_003C_003ETHIS_003E.AlphaValue = _003C41_003AmEndAlpha_003E;
					_003C41_003A_003C_003ETHIS_003E.ZoomMultiplier = _003C41_003AmEndZoom_003E;
					_003C41_003A_003C_003ETHIS_003E.DragZoomAnimating = false;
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
	private class _003C_003Ec__CompilerGenerated41 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated319
		{
			internal float _003C273_003Atime_003E;
		}

		internal float _003C42_003AmTime_003E;

		internal float _003C42_003AmStartAlpha_003E;

		internal float _003C42_003AmEndAlpha_003E;

		internal InventoryManagerScript _003C42_003A_003C_003ETHIS_003E;

		internal float _003C42_003AmStartZoom_003E;

		internal float _003C42_003AmEndZoom_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated319 _003C42_003Ascope273_003E;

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

		public _003C_003Ec__CompilerGenerated41(int _0024PC, InventoryManagerScript parent)
		{
			this._0024PC = _0024PC;
			_003C42_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					DropZoomAnimating = true;
					_ = 173;
					_003C42_003Ascope273_003E = new _003C_003Ec__CompilerGenerated319();
					_003C42_003Ascope273_003E._003C273_003Atime_003E = 0f;
					goto case 1;
				case 1:
					if (!(_003C42_003Ascope273_003E._003C273_003Atime_003E >= _003C42_003AmTime_003E))
					{
						_003C42_003A_003C_003ETHIS_003E.AlphaValue = Mathf.Lerp(_003C42_003AmStartAlpha_003E, _003C42_003AmEndAlpha_003E, _003C42_003Ascope273_003E._003C273_003Atime_003E / _003C42_003AmTime_003E);
						_003C42_003A_003C_003ETHIS_003E.ZoomMultiplier = Mathfx.Berp(_003C42_003AmStartZoom_003E, _003C42_003AmEndZoom_003E, _003C42_003Ascope273_003E._003C273_003Atime_003E / _003C42_003AmTime_003E);
						_003C42_003Ascope273_003E._003C273_003Atime_003E += Time.deltaTime;
						_0024current = new WaitForEndOfFrame();
						_0024PC = 1;
						return true;
					}
					_003C42_003A_003C_003ETHIS_003E.AlphaValue = _003C42_003AmEndAlpha_003E;
					_003C42_003A_003C_003ETHIS_003E.ZoomMultiplier = _003C42_003AmEndZoom_003E;
					_003C42_003A_003C_003ETHIS_003E.mActiveDragItem = null;
					DropZoomAnimating = false;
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
	private class _003C_003Ec__CompilerGenerated42
	{
		internal InventoryManagerScript _003C43_003A_003C_003ETHIS_003E;

		internal int _003C43_003AmNewSlotID_003E;

		public _003C_003Ec__CompilerGenerated42(InventoryManagerScript parent)
		{
			_003C43_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInEquipmentSlot_003Ec__320<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 1 && PII.SlotID == _003C43_003AmNewSlotID_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated43
	{
		internal InventoryManagerScript _003C44_003A_003C_003ETHIS_003E;

		internal int _003C44_003AmNewBankSlotID_003E;

		public _003C_003Ec__CompilerGenerated43(InventoryManagerScript parent)
		{
			_003C44_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInBankSlot_003Ec__321<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 3 && PII.SlotID == _003C44_003AmNewBankSlotID_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated44
	{
		internal InventoryManagerScript _003C45_003A_003C_003ETHIS_003E;

		internal sItemType _003C45_003AmItemType_003E;

		public _003C_003Ec__CompilerGenerated44(InventoryManagerScript parent)
		{
			_003C45_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInEquipSlot_003Ec__322<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 0 && PII.IsEquipped && PII.SlotID == (int)_003C45_003AmItemType_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated45
	{
		internal InventoryManagerScript _003C46_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated45(InventoryManagerScript parent)
		{
			_003C46_003A_003C_003ETHIS_003E = parent;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated46
	{
		internal InventoryManagerScript _003C47_003A_003C_003ETHIS_003E;

		internal int _003C47_003AmNewSlotID_003E;

		public _003C_003Ec__CompilerGenerated46(InventoryManagerScript parent)
		{
			_003C47_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInEmailSlot_003Ec__325<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 15 && PII.SlotID == _003C47_003AmNewSlotID_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated47
	{
		internal InventoryManagerScript _003C48_003A_003C_003ETHIS_003E;

		internal int _003C48_003AmNewSlotID_003E;

		public _003C_003Ec__CompilerGenerated47(InventoryManagerScript parent)
		{
			_003C48_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInQuickSlot_003Ec__326<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 16 && PII.iQuickSlot == _003C48_003AmNewSlotID_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated48
	{
		internal InventoryManagerScript _003C49_003A_003C_003ETHIS_003E;

		internal PlayerInventoryItem _003C49_003AmPlayerInvItem_003E;

		public _003C_003Ec__CompilerGenerated48(InventoryManagerScript parent)
		{
			_003C49_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CAttachMailItem_003Ec__327<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 1 && PII.SlotID == _003C49_003AmPlayerInvItem_003E.SlotID;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated49
	{
		internal InventoryManagerScript _003C50_003A_003C_003ETHIS_003E;

		internal int _003C50_003AiInvSlot_003E;

		internal int _003C50_003AiStoreSlot_003E;

		public _003C_003Ec__CompilerGenerated49(InventoryManagerScript parent)
		{
			_003C50_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CAttachStoreItem_003Ec__328<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 1 && PII.SlotID == _003C50_003AiInvSlot_003E;
		}

		[CompilerGenerated]
		internal bool _003CAttachStoreItem_003Ec__329<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 1 && PII.SlotID == _003C50_003AiInvSlot_003E;
		}

		[CompilerGenerated]
		internal bool _003CAttachStoreItem_003Ec__330<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 17 && PII.BankSlotID == _003C50_003AiStoreSlot_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated50
	{
		internal InventoryManagerScript _003C51_003A_003C_003ETHIS_003E;

		internal int _003C51_003AiSlotType_003E;

		internal int _003C51_003AmNewSlotID_003E;

		public _003C_003Ec__CompilerGenerated50(InventoryManagerScript parent)
		{
			_003C51_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInCombiSlot_003Ec__333<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C51_003AiSlotType_003E && PII.SlotID == _003C51_003AmNewSlotID_003E;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInCombiSlot_003Ec__334<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C51_003AiSlotType_003E && PII.SlotID == _003C51_003AmNewSlotID_003E;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInCombiSlot_003Ec__335<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C51_003AiSlotType_003E && PII.SlotID == _003C51_003AmNewSlotID_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated51
	{
		internal InventoryManagerScript _003C52_003A_003C_003ETHIS_003E;

		internal int _003C52_003AiSlotType_003E;

		public _003C_003Ec__CompilerGenerated51(InventoryManagerScript parent)
		{
			_003C52_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CAttachCombiItem_003Ec__336<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C52_003AiSlotType_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated52
	{
		internal InventoryManagerScript _003C53_003A_003C_003ETHIS_003E;

		internal int _003C53_003AiSlotType_003E;

		internal int _003C53_003AmNewSlotID_003E;

		public _003C_003Ec__CompilerGenerated52(InventoryManagerScript parent)
		{
			_003C53_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CPutItemInEnchantSlot_003Ec__337<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C53_003AiSlotType_003E && PII.SlotID == _003C53_003AmNewSlotID_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated53
	{
		internal InventoryManagerScript _003C54_003A_003C_003ETHIS_003E;

		internal int _003C54_003AiSlotType_003E;

		public _003C_003Ec__CompilerGenerated53(InventoryManagerScript parent)
		{
			_003C54_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CAttachEnchantItem_003Ec__338<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C54_003AiSlotType_003E;
		}

		[CompilerGenerated]
		internal bool _003CAttachEnchantItem_003Ec__339<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C54_003AiSlotType_003E;
		}

		[CompilerGenerated]
		internal bool _003CAttachEnchantItem_003Ec__340<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C54_003AiSlotType_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated54
	{
		internal InventoryManagerScript _003C55_003A_003C_003ETHIS_003E;

		internal PlayerInventoryItem _003C55_003AmPlayerInvItem_003E;

		public _003C_003Ec__CompilerGenerated54(InventoryManagerScript parent)
		{
			_003C55_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CDetachEnchantItem_003Ec__341<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 1 && PII.SlotID == _003C55_003AmPlayerInvItem_003E.SlotID;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated55
	{
		internal InventoryManagerScript _003C56_003A_003C_003ETHIS_003E;

		public _003C_003Ec__CompilerGenerated55(InventoryManagerScript parent)
		{
			_003C56_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		internal bool _003CReceiveCheckVehicleFirstuse_003Ec__342<T>(PlayerInventoryItem PII)
		{
			return PII.ItemType == sItemType.eItemType_Vehicle;
		}
	}

	public delegate void ManagerFunc(cnEvent myevent);

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated287
	{
		internal int _003C251_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated33 _003C251_003Ascope34_003E;

		[CompilerGenerated]
		internal bool _003CGetEquipSlot_003Ec__288<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 16 && PII.SlotID == _003C251_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated303
	{
		internal int _003C265_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated35 _003C265_003Ascope36_003E;

		[CompilerGenerated]
		internal bool _003CReceiveSellItem_003Ec__304<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 12 && PII.SlotID == _003C265_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated306
	{
		internal int _003C266_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated36 _003C266_003Ascope37_003E;

		[CompilerGenerated]
		internal bool _003CReceiveRecentItem_003Ec__307<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 12 && PII.SlotID == _003C266_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated308
	{
		internal int _003C267_003AiSlotType_003E;

		internal _003C_003Ec__CompilerGenerated37 _003C267_003Ascope38_003E;

		internal _003C_003Ec__CompilerGenerated309 _003C267_003Ascope268_003E;

		[CompilerGenerated]
		internal bool _003CReceiveUnRegisterItem_003Ec__310<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == _003C267_003AiSlotType_003E && PII.SlotID == _003C267_003Ascope268_003E._003C268_003AiItemSlotNum_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated309
	{
		internal int _003C268_003AiItemSlotNum_003E;
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated311
	{
		internal int _003C269_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated38 _003C269_003Ascope39_003E;

		[CompilerGenerated]
		internal bool _003CDoButton_003Ec__312<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 8 && PII.SlotID == _003C269_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated323
	{
		internal int _003C274_003Ai_003E;

		internal _003C_003Ec__CompilerGenerated45 _003C274_003Ascope46_003E;

		[CompilerGenerated]
		internal bool _003CPutItemInPc2pcSlot_003Ec__324<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 8 && PII.SlotID == _003C274_003Ai_003E;
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated331
	{
		internal PlayerInventoryItem _003C275_003ATempStoreItem_003E;

		internal _003C_003Ec__CompilerGenerated49 _003C275_003Ascope50_003E;

		[CompilerGenerated]
		internal bool _003CAttachStoreItem_003Ec__332<T>(PlayerInventoryItem PII)
		{
			return PII.iSlotType == 1 && PII.SlotID == _003C275_003ATempStoreItem_003E.SlotID;
		}
	}

	public static string OwnName = "MissionManager";

	public GUISkin FFGuiSkin;

	public Texture2D[] ItemIcons;

	public GUIStyle FFInvBack;

	public GUIStyle FFBankBack;

	public GUIStyle FFNanoBack;

	public GUIStyle FFInvTab;

	public GUIStyle FFNanoTab;

	public GUIStyle FFSlot;

	public GUIStyle FFSlotEmpty;

	public GUIStyle redItemBox;

	private static int dragButtonHash = "Button".GetHashCode();

	public static int[] QuickItem = new int[8] { -1, -1, -1, -1, -1, -1, -1, -1 };

	public static qItemInfo[] QuickInfo = new qItemInfo[8];

	private bool DoDragZoom;

	private bool DragZoomAnimating;

	private bool DoDropZoom;

	public static bool DropZoomAnimating = false;

	private float ZoomMultiplier;

	private float AlphaValue;

	private Vector2 DragScalePivot;

	private Vector2 DropTargetPositon;

	private sItemBase[] mailArr;

	public bool ShowPopupWindow;

	public bool PopupWindowIsModal;

	public sWindowType PopupWindowType;

	private int iAddSlot;

	public Transform tOwnUser;

	public cnAvatarStatus status;

	public cnOwnAvatarStatus ownstatus;

	public Status baseStatus;

	public Transform userPref;

	public Transform nanoPref;

	public Texture PotionText;

	public Texture BoostText;

	public Texture FusionMatterBack;

	public Texture TarosBack;

	public Texture TarosIcon;

	public Texture TarosIconW;

	public Texture FreeChatIcon;

	public Texture dexlabsbut;

	public Texture rtTryOn;

	public Camera cmOwnAvatar;

	public Camera cmTryOn;

	public Camera cmInfo;

	public Camera[] cmNano;

	public Camera cmNpc;

	public GameObject OwnAvatar;

	public GameObject[] Nano;

	private int RECENT_MAX;

	public string Money;

	public long iOptCount;

	public int iItemPrice;

	public long iMaxOptCount;

	public long uiID;

	public long uiOldID;

	private bool bShowInfo1;

	private bool bShowInfo2;

	private bool bTryOn;

	public static int iWidth = 1020;

	public static int iHeight = 638;

	private int iInfoIndex;

	public GameObject calcCallObj;

	public string strCacuOk;

	public string strCacuCancel;

	public Rect rectCaculVal;

	public Rect rectCacuAction;

	public Rect DoCacu;

	public Rect rectCacu;

	public Rect rectDoUse;

	public GUIMode InvenMode;

	public int InvenSecondeMode;

	public Rect PopupSize;

	public Rect CloseRect;

	public Rect DoBuyRect00;

	public Rect DoBuyRect01;

	public Rect DoBuyRect02;

	public Rect DoBuyGen00;

	public Rect DoBuyGen01;

	public Rect DoBuyGen02;

	public Rect DoBuyGen03;

	public Rect DoGelCacu;

	public Rect DoBuyGen05;

	public Rect DoBuyGen06;

	private ManagerFunc[] arrayCallFunc;

	public List<PlayerInventoryItem> PlayerInventoryList;

	public PlayerInventoryItem mActiveDragItem;

	public PlayerInventoryItem mClickItem;

	private PlayerInventoryItem[] mInfo;

	private PlayerInventoryItem mInfo1;

	private PlayerInventoryItem mInfo2;

	public int mDraggedControlID;

	public Rect mDraggedControlRect;

	private PlayerInventoryItem ToSlotItem;

	public NanoMachineScript nanoMachine;

	private GameObject VehicleObj;

	public InventoryManagerScript()
	{
		ZoomMultiplier = 1f;
		AlphaValue = 1f;
		DragScalePivot = default;
		DragScalePivot = DragScalePivot;
		DropTargetPositon = default;
		DropTargetPositon = DropTargetPositon;
		cmNano = new Camera[3];
		Nano = new GameObject[3];
		RECENT_MAX = 5;
		Money = "0";
		iInfoIndex = 1;
		ref Rect reference = ref rectCaculVal;
		reference = new Rect(10f, 20f, 150f, 30f);
		rectCaculVal = rectCaculVal;
		ref Rect reference2 = ref rectCacuAction;
		reference2 = new Rect(0f, 160f, 100f, 30f);
		rectCacuAction = rectCacuAction;
		ref Rect doCacu = ref DoCacu;
		doCacu = new Rect(25f, 50f, 70f, 100f);
		DoCacu = DoCacu;
		ref Rect popupSize = ref PopupSize;
		popupSize = new Rect(0f, 0f, 200f, 400f);
		PopupSize = PopupSize;
		ref Rect doBuyRect = ref DoBuyRect00;
		doBuyRect = new Rect(5f, 15f, 64f, 64f);
		DoBuyRect00 = DoBuyRect00;
		ref Rect doBuyRect2 = ref DoBuyRect01;
		doBuyRect2 = new Rect(80f, 50f, 100f, 50f);
		DoBuyRect01 = DoBuyRect01;
		ref Rect doBuyGen = ref DoBuyGen00;
		doBuyGen = new Rect(5f, 5f, 64f, 64f);
		DoBuyGen00 = DoBuyGen00;
		ref Rect doBuyGen2 = ref DoBuyGen01;
		doBuyGen2 = new Rect(80f, 50f, 150f, 20f);
		DoBuyGen01 = DoBuyGen01;
		ref Rect doBuyGen3 = ref DoBuyGen03;
		doBuyGen3 = new Rect(20f, 150f, 150f, 20f);
		DoBuyGen03 = DoBuyGen03;
		ref Rect doGelCacu = ref DoGelCacu;
		doGelCacu = new Rect(60f, 220f, 70f, 100f);
		DoGelCacu = DoGelCacu;
		ref Rect doBuyGen4 = ref DoBuyGen05;
		doBuyGen4 = new Rect(20f, 340f, 160f, 70f);
		DoBuyGen05 = DoBuyGen05;
		ref Rect doBuyGen5 = ref DoBuyGen06;
		doBuyGen5 = new Rect(20f, 150f, 70f, 70f);
		DoBuyGen06 = DoBuyGen06;
		arrayCallFunc = new ManagerFunc[19];
		mInfo = new PlayerInventoryItem[2];
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	private void Awake()
	{
		arrayCallFunc[0] = ReceiveStartGUIMode;
		arrayCallFunc[1] = ReceiveItemMove;
		arrayCallFunc[2] = ReceiveDeleteItem;
		arrayCallFunc[3] = ReceiveSellItem;
		arrayCallFunc[4] = ReceiveRecentItem;
		arrayCallFunc[5] = ReceiveDelRecent;
		arrayCallFunc[6] = ReceiveInitSlot;
		arrayCallFunc[7] = ReceiveRegisterItem;
		arrayCallFunc[8] = ReceiveUnRegisterItem;
		arrayCallFunc[9] = ReceiveDelTrade;
		arrayCallFunc[10] = ReceiveDoCalculator;
		arrayCallFunc[11] = SetNpc;
		arrayCallFunc[13] = ReceivePopupExit;
		arrayCallFunc[14] = ReceiveNanoPacket;
		arrayCallFunc[12] = SetEmailItem;
		arrayCallFunc[15] = ReceiveSetAvatarClothes;
		arrayCallFunc[16] = ReceiveUseQuick;
		arrayCallFunc[17] = RecevieSlotClear;
		arrayCallFunc[18] = ReceiveCheckVehicleFirstuse;
		ref Rect closeRect = ref CloseRect;
		closeRect = new Rect(PopupSize.width - 25f, 5f, 20f, 20f);
		ref Rect doBuyRect = ref DoBuyRect02;
		doBuyRect = new Rect(20f, 100f, PopupSize.width - 40f, PopupSize.height - 55f);
		ref Rect doBuyGen = ref DoBuyGen02;
		doBuyGen = new Rect(20f, 100f, PopupSize.width - 40f, PopupSize.height - 250f);
		nanoMachine = GetComponentInChildren(typeof(NanoMachineScript)) as NanoMachineScript;
	}

	private void Start()
	{
		PlayerInventoryList = new List<PlayerInventoryItem>();
		ref Rect reference = ref rectCacu;
		reference = new Rect(Screen.width / 2 - 100, Screen.height / 2 - 200, 115f, 200f);
	}

	private void Update()
	{
		if (PopupControll.IsShowPopup())
		{
			PopupControll.Update();
		}
		if ((bool)nanoMachine)
		{
			nanoMachine.bShowPopupWindow = ShowPopupWindow;
			nanoMachine.PopupWindowType = PopupWindowType;
			if (ownstatus != null)
			{
				Panel_PCStuffScript.iTaros = ownstatus.iTaros;
				Panel_PCStuffScript.iFusionMatter = ownstatus.iFusionMatter;
			}
		}
	}

	public void PopupWindow(sWindowType type)
	{
		PopupWindowType = type;
		PopupWindowIsModal = true;
		ShowPopupWindow = true;
		bShowInfo2 = true;
		bShowInfo1 = true;
	}

	public bool EnableEquip(int iItemType, int iID, int iOpt)
	{
		int num = 0;
		if (iItemType >= 7 && iItemType != 10)
		{
			return false;
		}
		switch (iItemType)
		{
		case 0:
			num = 25;
			break;
		case 1:
			num = 23;
			break;
		case 2:
			num = 22;
			break;
		case 3:
			num = 24;
			break;
		case 4:
			num = 20;
			break;
		case 5:
			num = 19;
			break;
		case 6:
			num = 17;
			break;
		case 10:
			num = 26;
			break;
		}
		int num2 = (iOpt >> 16) & 0xFFFF;
		cnEvent cnEvent2;
		if (localized.combine == eCombine.eUse && num2 > 0)
		{
			cnEvent2 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent2, num);
			EquipmentItemTableScript equipmentItemTableScript = (EquipmentItemTableScript)cnEvent2[0];
			ItemElement itemElement = (ItemElement)equipmentItemTableScript.GetAt(0, iID);
			ItemElement itemElement2 = (ItemElement)equipmentItemTableScript.GetAt(0, num2);
			if (baseStatus.iLevel < itemElement.m_iMinReqLev || (itemElement2.m_iReqSex > 0 && itemElement2.m_iReqSex != status.iGender) || (itemElement2.m_iMentor > 0 && itemElement2.m_iMentor != ownstatus.iGuide))
			{
				return false;
			}
			return true;
		}
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, num);
		EquipmentItemTableScript equipmentItemTableScript2 = (EquipmentItemTableScript)cnEvent2[0];
		ItemElement itemElement3 = (ItemElement)equipmentItemTableScript2.GetAt(0, iID);
		if (baseStatus.iLevel < itemElement3.m_iMinReqLev || (itemElement3.m_iReqSex > 0 && itemElement3.m_iReqSex != status.iGender) || (itemElement3.m_iMentor > 0 && itemElement3.m_iMentor != ownstatus.iGuide))
		{
			return false;
		}
		return true;
	}

	public bool EnableTryEquip(int iItemType, int iID, int iOpt)
	{
		int num = 0;
		if (iItemType >= 7 && iItemType != 10)
		{
			return false;
		}
		switch (iItemType)
		{
		case 0:
			num = 25;
			break;
		case 1:
			num = 23;
			break;
		case 2:
			num = 22;
			break;
		case 3:
			num = 24;
			break;
		case 4:
			num = 20;
			break;
		case 5:
			num = 19;
			break;
		case 6:
			num = 17;
			break;
		case 10:
			num = 26;
			break;
		}
		int num2 = (iOpt >> 16) & 0xFFFF;
		cnEvent cnEvent2;
		if (localized.combine == eCombine.eUse && num2 > 0)
		{
			cnEvent2 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent2, num);
			EquipmentItemTableScript equipmentItemTableScript = (EquipmentItemTableScript)cnEvent2[0];
			ItemElement itemElement = (ItemElement)equipmentItemTableScript.GetAt(0, iID);
			ItemElement itemElement2 = (ItemElement)equipmentItemTableScript.GetAt(0, num2);
			if ((itemElement2.m_iReqSex > 0 && itemElement2.m_iReqSex != status.iGender) || (itemElement2.m_iMentor > 0 && itemElement2.m_iMentor != ownstatus.iGuide))
			{
				return false;
			}
			return true;
		}
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, num);
		EquipmentItemTableScript equipmentItemTableScript2 = (EquipmentItemTableScript)cnEvent2[0];
		ItemElement itemElement3 = (ItemElement)equipmentItemTableScript2.GetAt(0, iID);
		if ((itemElement3.m_iReqSex > 0 && itemElement3.m_iReqSex != status.iGender) || (itemElement3.m_iMentor > 0 && itemElement3.m_iMentor != ownstatus.iGuide))
		{
			return false;
		}
		return true;
	}

	private void GetInventorySlot()
	{
		OCSlotEntity[] array = null;
		cnEvent cnEvent2 = new cnEvent(5, 16, 1);
		cnEvent.SendEvent(cnEvent2, 1, 0);
		array = (OCSlotEntity[])cnEvent2[0];
		for (int i = 0; i < 50; i++)
		{
			if (array[i] != null && !array[i].Empty && array[i].pIconElement != null)
			{
				sItemType iItemType = (sItemType)array[i].Item.iItemType;
				if (array[i].pIconImage == null)
				{
					array[i].LoadIconImage();
				}
				PlayerInventoryList.Add(new PlayerInventoryItem(1, array[i].Colum, "", array[i].Item.iItemTimeLimit, (Texture2D)array[i].pIconImage, iItemType, array[i].Item.iItemTableID, array[i].Item.iItemOpt, mIsEquipped: false));
			}
		}
	}

	private void GetEquipSlot()
	{
		_ = 126;
		_003C_003Ec__CompilerGenerated33 obj = new _003C_003Ec__CompilerGenerated33(this);
		OCSlotEntity[] array = null;
		cnEvent cnEvent2 = new cnEvent(5, 16, 1);
		cnEvent.SendEvent(cnEvent2, 0, 0);
		array = (OCSlotEntity[])cnEvent2[0];
		for (int i = 0; i < 9; i++)
		{
			if (array[i] != null && !array[i].Empty)
			{
				sItemType iItemType = (sItemType)array[i].Item.iItemType;
				if (array[i].pIconImage == null)
				{
					array[i].LoadIconImage();
				}
				obj._003C34_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(new PlayerInventoryItem(0, array[i].Colum, "", array[i].Item.iItemTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(array[i].pIconElement), iItemType, array[i].Item.iItemTableID, array[i].Item.iItemOpt, mIsEquipped: true));
			}
		}
		if (localized.quickSlot != eQuickSlot.eQuick)
		{
			return;
		}
		_ = 127;
		_003C_003Ec__CompilerGenerated287 obj2 = new _003C_003Ec__CompilerGenerated287();
		obj2._003C251_003Ascope34_003E = obj;
		obj2._003C251_003Ai_003E = 0;
		while (obj2._003C251_003Ai_003E < 8)
		{
			if (obj._003C34_003A_003C_003ETHIS_003E.ownstatus.quickSlot[obj2._003C251_003Ai_003E].iID > 0)
			{
				QuickInfo[obj2._003C251_003Ai_003E].t = AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(7, obj._003C34_003A_003C_003ETHIS_003E.ownstatus.quickSlot[obj2._003C251_003Ai_003E].iID, 1));
				obj._003C34_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(new PlayerInventoryItem(16, obj2._003C251_003Ai_003E, "", 0, (Texture2D)QuickInfo[obj2._003C251_003Ai_003E].t, sItemType.eItemType_General, obj._003C34_003A_003C_003ETHIS_003E.ownstatus.quickSlot[obj2._003C251_003Ai_003E].iID, 0, mIsEquipped: true));
				PlayerInventoryItem playerInventoryItem = obj._003C34_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj2._003CGetEquipSlot_003Ec__288<PlayerInventoryItem>);
				if (playerInventoryItem != null)
				{
					playerInventoryItem.iQuickSlot = obj2._003C251_003Ai_003E;
				}
				QuickItem[obj2._003C251_003Ai_003E] = obj._003C34_003A_003C_003ETHIS_003E.ownstatus.quickSlot[obj2._003C251_003Ai_003E].iID;
				cnEvent cnEvent3 = new cnEvent(5, 16, 7);
				cnEvent.SendEvent(cnEvent3, 1, 0, (int)obj._003C34_003A_003C_003ETHIS_003E.ownstatus.quickSlot[obj2._003C251_003Ai_003E].iID, 7);
				int num = (int)cnEvent3[0];
				if (num == -1)
				{
					QuickInfo[obj2._003C251_003Ai_003E].bEmpty = true;
				}
				else
				{
					QuickInfo[obj2._003C251_003Ai_003E].bEmpty = false;
				}
			}
			else
			{
				QuickItem[obj2._003C251_003Ai_003E] = 0;
				QuickInfo[obj2._003C251_003Ai_003E].t = null;
				QuickInfo[obj2._003C251_003Ai_003E].bEmpty = false;
			}
			obj2._003C251_003Ai_003E++;
		}
	}

	private void GetNanoSlot()
	{
		OCSlotEntity[] array = null;
		cnEvent cnEvent2 = new cnEvent(5, 16, 1);
		cnEvent.SendEvent(cnEvent2, 5, 0);
		array = (OCSlotEntity[])cnEvent2[0];
		int num = 0;
		for (int i = 0; i < 37; i++)
		{
			if (array[i] == null || array[i].Empty || array[i].pIconElement == null)
			{
				continue;
			}
			sItemType iItemType = (sItemType)array[i].Item.iItemType;
			bool mIsEquipped = false;
			for (int j = 0; (long)j < 3L; j++)
			{
				if (ownstatus.iNanoSlot[j] == array[i].Item.iItemTableID)
				{
					mIsEquipped = true;
					break;
				}
			}
			if (array[i].pIconImage == null)
			{
				array[i].LoadIconImage();
			}
			PlayerInventoryList.Add(new PlayerInventoryItem(5, array[i].Colum, "", array[i].Item.iItemTimeLimit, (Texture2D)array[i].pIconImage, iItemType, array[i].Item.iItemTableID, array[i].Item.iItemOpt, mIsEquipped));
			num = array[i].Colum;
		}
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 9;
		cnEvent2[1] = 0;
		cnEvent2[2] = num + 2;
		cnEvent.SendEvent(cnEvent2);
		NanoElement nanoElement = (NanoElement)cnEvent2[0];
		cnEvent2 = new cnEvent(1, 1);
		cnEvent2[0] = 9;
		cnEvent2[1] = 3;
		cnEvent2[2] = nanoElement.m_iIcon1;
		cnEvent.SendEvent(cnEvent2);
		IconElement iconElement = new IconElement();
		iconElement.m_iIconNumber = ((IconElement)cnEvent2[0]).m_iIconNumber;
		iconElement.m_iIconType = 5;
		Texture iconTexture = AvatarUtil.GetIconTexture(iconElement);
		if ((bool)iconTexture)
		{
			PlayerInventoryList.Add(new PlayerInventoryItem(5, num + 1, "", 0, (Texture2D)iconTexture, sItemType.eItemType_Nano, num + 2, -1, mIsEquipped: false));
		}
	}

	private void GetBankSlot()
	{
		OCSlotEntity[] array = null;
		cnEvent cnEvent2 = new cnEvent(5, 16, 1);
		cnEvent.SendEvent(cnEvent2, 3, 0);
		array = (OCSlotEntity[])cnEvent2[0];
		OCSlotEntity[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			OCSlotEntity oCSlotEntity = array2[i];
			if (oCSlotEntity != null && !oCSlotEntity.Empty)
			{
				sItemType iItemType = (sItemType)oCSlotEntity.Item.iItemType;
				if (oCSlotEntity.pIconImage == null)
				{
					oCSlotEntity.LoadIconImage();
				}
				PlayerInventoryList.Add(new PlayerInventoryItem(3, oCSlotEntity.Colum, "", oCSlotEntity.Item.iItemTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(oCSlotEntity.pIconElement), iItemType, oCSlotEntity.Item.iItemTableID, oCSlotEntity.Item.iItemOpt, mIsEquipped: false));
			}
		}
	}

	private void SetVendorSlot(sP_FE2CL_REP_PC_VENDOR_TABLE_UPDATE_SUCC succ)
	{
		int num = 0;
		ArrayList arrayList = new ArrayList();
		List<PlayerInventoryItem>.Enumerator enumerator = PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 9)
				{
					arrayList.Add(current);
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		foreach (PlayerInventoryItem item3 in arrayList)
		{
			PlayerInventoryList.Remove(item3);
		}
		sItemVendor[] item2 = succ.item;
		int num2 = item2.Length;
		for (int i = 0; i < num2; i++)
		{
			sItemVendor sItemVendor2 = item2[i];
			if (sItemVendor2.item.iID > 0)
			{
				IconElement equipIconElement = AvatarUtil.GetEquipIconElement(sItemVendor2.item.iType, sItemVendor2.item.iID, sItemVendor2.item.iOpt);
				PlayerInventoryList.Add(new PlayerInventoryItem(9, num, "", sItemVendor2.item.iTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(equipIconElement), (sItemType)sItemVendor2.item.iType, sItemVendor2.item.iID, sItemVendor2.item.iOpt, mIsEquipped: false));
				Logger.Log($"vendor item type {sItemVendor2.item.iType} id {sItemVendor2.item.iID} opt {sItemVendor2.item.iOpt} timelimit {sItemVendor2.item.iTimeLimit}");
				num++;
			}
		}
	}

	private void AvatarClothes()
	{
		sPCStyle style = status.GetStyle();
		if (OwnAvatar == null)
		{
			OwnAvatar = new GameObject("OwnUserAvatar");
			OwnAvatar.AddComponent(typeof(cnAvatarStatus));
			OwnAvatar.layer = LayerMask.NameToLayer("OwnUser");
			Transform transform = OwnAvatar.transform;
			Vector3 position = new Vector3(0f, -1000f, 0f);
			transform.position = position;
			cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = cmOwnAvatar.GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
			cnSimpleCharRenderCamera2.Distance = 2.65f;
			cnSimpleCharRenderCamera2.fHeight = 1f;
			cnSimpleCharRenderCamera2.SetAvatar(OwnAvatar.transform);
			cmOwnAvatar.enabled = false;
		}
		cnAvatarStatus cnAvatarStatus2 = OwnAvatar.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnAvatarStatus2.iEquipSlot[2] = status.iEquipSlot[2];
		cnAvatarStatus2.iEquipSlot[1] = status.iEquipSlot[1];
		cnAvatarStatus2.iEquipSlot[3] = status.iEquipSlot[3];
		cnAvatarStatus2.iEquipSlot[0] = status.iEquipSlot[0];
		cnAvatarStatus2.iEquipSlot[6] = status.iEquipSlot[6];
		cnAvatarStatus2.iEquipSlot[5] = status.iEquipSlot[5];
		cnAvatarStatus2.iEquipSlot[4] = status.iEquipSlot[4];
		cnAvatarStatus2.SetLook(style);
	}

	private void NanoClothes()
	{
		for (int i = 0; i < 3; i++)
		{
			if (ownstatus.iNanoSlot[i] > 0)
			{
				sNanoInfo type = new sNanoInfo
				{
					iNanoID = ownstatus.iNanoSlot[i]
				};
				if (Nano[i] == null)
				{
					Nano[i] = new GameObject("ownNano" + i);
					Nano[i].AddComponent(typeof(NanoAnimation));
					Nano[i].AddComponent(typeof(NanoMoveControllerClone));
				}
				NanoAnimation nanoAnimation = Nano[i].GetComponent(typeof(NanoAnimation)) as NanoAnimation;
				NanoMoveControllerClone nanoMoveControllerClone = Nano[i].GetComponent(typeof(NanoMoveControllerClone)) as NanoMoveControllerClone;
				nanoMoveControllerClone.SetType(type);
				Transform transform = Nano[i].transform;
				Vector3 position = new Vector3(0f, 0f, -2000 + i * -100);
				transform.position = position;
				nanoAnimation.SetStandMotion();
				cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = cmNano[i].GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
				cmNano[i].gameObject.active = true;
				cnSimpleCharRenderCamera2.Distance = 0.8f;
				cnSimpleCharRenderCamera2.fHeight = 0.3f;
				cnSimpleCharRenderCamera2.SetAvatar(Nano[i].transform);
				cmNano[i].enabled = false;
			}
			else
			{
				cnSimpleCharRenderCamera cnSimpleCharRenderCamera3 = cmNano[i].GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
				cmNano[i].gameObject.active = false;
			}
		}
		cnEvent cnEvent2 = new cnEvent(2, 4, 3);
		cnEvent2[0] = 6;
		cnEvent.SendEvent(cnEvent2);
	}

	private void SetAvatarClothes()
	{
		AvatarClothes();
		NanoClothes();
		SetAnimation();
	}

	private IEnumerator LoadVehicle(Transform user)
	{
		_ = 128;
		_003C_003Ec__CompilerGenerated34 obj = new _003C_003Ec__CompilerGenerated34(0, this);
		obj._003C35_003Auser_003E = user;
		return obj;
	}

	private void ReturnGameAni()
	{
		Transform player = UserContainer.GetPlayer();
		cnAvatarAnimation cnAvatarAnimation2 = player.GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if ((bool)VehicleObj)
		{
			UnityEngine.Object.Destroy(VehicleObj);
		}
	}

	private void SetAnimation()
	{
		cnAvatarStatus cnAvatarStatus2 = OwnAvatar.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		cnAvatarAnimation cnAvatarAnimation2 = UserContainer.GetPlayer().GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		if (cnAvatarAnimation2.iVehicle == 1)
		{
			cnAvatarStatus2.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("board_stand1");
			StartCoroutine(LoadVehicle(cnAvatarStatus2.Model));
		}
		else if (cnAvatarAnimation2.iVehicle == 2)
		{
			cnAvatarStatus2.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: false);
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("scooter_stand1");
			StartCoroutine(LoadVehicle(cnAvatarStatus2.Model));
		}
		else if (cnAvatarStatus2.iAniStyle == 0)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
		}
		else if (cnAvatarStatus2.iAniStyle == 1)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
		}
		else if (cnAvatarStatus2.iAniStyle == 2)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("pistolstand1");
		}
		else if (cnAvatarStatus2.iAniStyle == 3)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("riflestand1");
		}
		else if (cnAvatarStatus2.iAniStyle == 4)
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("rocketstand1");
		}
		else
		{
			((Component)cnAvatarStatus2.Model).GetComponent<Animation>().Play("stand1");
		}
		if (cnAvatarAnimation2.iVehicle == 0)
		{
			cnAvatarStatus2.actorSkin.LinkObjectActive(ActorSkinCombiner.AttachName.RightPistol, bActive: true);
			if ((bool)VehicleObj)
			{
				UnityEngine.Object.Destroy(VehicleObj);
				VehicleObj = null;
			}
			else
			{
				StopCoroutine("LoadVehicle");
			}
		}
	}

	private void ReceiveSetAvatarClothes(cnEvent myevent)
	{
		tOwnUser = UserContainer.GetPlayer();
		ownstatus = tOwnUser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = tOwnUser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		baseStatus = tOwnUser.GetComponent(typeof(Status)) as Status;
		SetAvatarClothes();
	}

	private void ReceiveUseQuick(cnEvent myevent)
	{
		int num = (int)myevent[0];
		if (num < 0 || 9 <= num || ownstatus.quickSlot[num].iID <= 0)
		{
			return;
		}
		OCSlotEntity oCSlotEntity = null;
		cnEvent cnEvent2 = new cnEvent(5, 16, 7);
		cnEvent.SendEvent(cnEvent2, 1, 0, (int)ownstatus.quickSlot[num].iID, (int)ownstatus.quickSlot[num].iType);
		int num2 = (int)cnEvent2[0];
		if (num2 <= -1)
		{
			return;
		}
		cnEvent2 = new cnEvent(5, 16, 0);
		cnEvent2[0] = 1;
		cnEvent2[1] = 0;
		cnEvent2[2] = num2;
		cnEvent.SendEvent(cnEvent2);
		oCSlotEntity = (OCSlotEntity)cnEvent2[0];
		if (oCSlotEntity != null && oCSlotEntity.Item.iItemType == 7)
		{
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, 27, 0, oCSlotEntity.Item.iItemTableID);
			GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
			if (generalItemElement != null && !GameCondition.IsItemCoolTime(generalItemElement.m_iLinkSkill))
			{
				sP_CL2FE_REQ_ITEM_USE sP_CL2FE_REQ_ITEM_USE2 = default;
				sP_CL2FE_REQ_ITEM_USE2.eIL = 1;
				sP_CL2FE_REQ_ITEM_USE2.iSlotNum = num2;
				sP_CL2FE_REQ_ITEM_USE2.iNanoSlot = 0;
				cnEvent.SendPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_ITEM_USE)), 318767219, sP_CL2FE_REQ_ITEM_USE2);
			}
			else if (generalItemElement != null)
			{
				cnEvent2 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.MessageTable);
				MessageTableScript messageTableScript = (MessageTableScript)cnEvent2[0];
				CnGuiChat.AddEventString(4, ((MessageElement)messageTableScript.GetAt(0, 239)).m_szString);
			}
		}
	}

	private void RecevieSlotClear(cnEvent myevent)
	{
		PlayerInventoryList.Clear();
	}

	private void SlotInit()
	{
		tOwnUser = UserContainer.GetPlayer();
		ownstatus = tOwnUser.GetComponent(typeof(cnOwnAvatarStatus)) as cnOwnAvatarStatus;
		status = tOwnUser.GetComponent(typeof(cnAvatarStatus)) as cnAvatarStatus;
		baseStatus = tOwnUser.GetComponent(typeof(Status)) as Status;
		uiID = baseStatus.iUniqueID;
		if (PlayerInventoryList != null)
		{
			if (uiID != uiOldID)
			{
				PlayerInventoryList.Clear();
			}
			else
			{
				CopyTradeResentItem();
			}
			uiOldID = uiID;
		}
	}

	private int GetRecentItemNums()
	{
		int num = 0;
		List<PlayerInventoryItem>.Enumerator enumerator = PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 12)
				{
					num++;
				}
			}
			return num;
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	private void ReceiveStartGUIMode(cnEvent myevent)
	{
		SlotInit();
		if (OwnAvatar != null)
		{
			cnSimpleCharRenderCamera cnSimpleCharRenderCamera2 = cmOwnAvatar.GetComponent(typeof(cnSimpleCharRenderCamera)) as cnSimpleCharRenderCamera;
			cnSimpleCharRenderCamera2.SetAvatar(OwnAvatar.transform);
		}
		switch ((GUIMode)myevent[0])
		{
		case GUIMode.eGui_Equip:
			InvenMode = (GUIMode)myevent[0];
			SetAvatarClothes();
			GetInventorySlot();
			GetEquipSlot();
			GetNanoSlot();
			break;
		case GUIMode.eGui_Bank:
			InvenMode = (GUIMode)myevent[0];
			GetInventorySlot();
			GetEquipSlot();
			GetBankSlot();
			GetNanoSlot();
			break;
		case GUIMode.eGui_Trade:
			GetInventorySlot();
			GetEquipSlot();
			ReceiveDelTrade(null);
			GetNanoSlot();
			InvenMode = (GUIMode)myevent[0];
			break;
		case GUIMode.eGui_Vendor:
		{
			InvenMode = (GUIMode)myevent[0];
			GetInventorySlot();
			GetEquipSlot();
			GetNanoSlot();
			sP_FE2CL_REP_PC_VENDOR_TABLE_UPDATE_SUCC vendorSlot = (sP_FE2CL_REP_PC_VENDOR_TABLE_UPDATE_SUCC)myevent[1];
			SetVendorSlot(vendorSlot);
			break;
		}
		case GUIMode.eGui_Email:
			InvenMode = (GUIMode)myevent[0];
			GetInventorySlot();
			GetEquipSlot();
			ReEmailItem();
			break;
		case GUIMode.eGui_Exit:
			ReturnGameAni();
			break;
		case GUIMode.eGui_NanoMachine:
		{
			InvenMode = (GUIMode)myevent[0];
			NanoClothes();
			GetEquipSlot();
			GetNanoSlot();
			cnEvent cnEvent2 = new cnEvent();
			if (myevent[1] != null)
			{
				cnEvent2[0] = myevent[1];
				cnEvent2[1] = 8f;
				cnEvent2[2] = 1f;
				SetNpc(cnEvent2);
			}
			break;
		}
		case GUIMode.eGui_Store:
			InvenMode = (GUIMode)myevent[0];
			GetInventorySlot();
			GetEquipSlot();
			GetNanoSlot();
			break;
		case GUIMode.eGui_Combi:
		case GUIMode.eGui_Enchant:
			InvenMode = (GUIMode)myevent[0];
			GetEquipSlot();
			GetInventorySlot();
			break;
		case GUIMode.eGui_EnchantPreview:
			break;
		}
	}

	private void ReceiveInitSlot(cnEvent recEvent)
	{
		SlotInit();
		switch (InvenMode)
		{
		case GUIMode.eGui_Equip:
			GetInventorySlot();
			GetEquipSlot();
			GetNanoSlot();
			break;
		case GUIMode.eGui_Bank:
			GetInventorySlot();
			GetEquipSlot();
			GetBankSlot();
			break;
		case GUIMode.eGui_Trade:
			GetInventorySlot();
			GetEquipSlot();
			break;
		case GUIMode.eGui_Vendor:
			GetInventorySlot();
			GetEquipSlot();
			break;
		case GUIMode.eGui_Email:
			GetInventorySlot();
			GetEquipSlot();
			ReEmailItem();
			break;
		case GUIMode.eGui_Combi:
		case GUIMode.eGui_Enchant:
			GetInventorySlot();
			GetEquipSlot();
			break;
		}
		mClickItem = (mActiveDragItem = null);
	}

	private void ReceiveSellItem(cnEvent myevent)
	{
		_ = 129;
		_003C_003Ec__CompilerGenerated35 obj = new _003C_003Ec__CompilerGenerated35(this);
		sItemBase sItemBase2 = (sItemBase)myevent[0];
		int recentItemNums = obj._003C36_003A_003C_003ETHIS_003E.GetRecentItemNums();
		IconElement equipIconElement = AvatarUtil.GetEquipIconElement(sItemBase2.iType, sItemBase2.iID, sItemBase2.iOpt);
		if (equipIconElement == null)
		{
			Debug.Log("IconElement null " + sItemBase2.iType + " " + sItemBase2.iID);
		}
		if (recentItemNums < obj._003C36_003A_003C_003ETHIS_003E.RECENT_MAX)
		{
			obj._003C36_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(new PlayerInventoryItem(12, recentItemNums, "", sItemBase2.iTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(equipIconElement), (sItemType)sItemBase2.iType, sItemBase2.iID, sItemBase2.iOpt, mIsEquipped: false));
		}
		else
		{
			PlayerInventoryItem item = obj._003C36_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CReceiveSellItem_003Ec__302<PlayerInventoryItem>);
			obj._003C36_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(item);
			_ = 130;
			_003C_003Ec__CompilerGenerated303 obj2 = new _003C_003Ec__CompilerGenerated303();
			obj2._003C265_003Ascope36_003E = obj;
			obj2._003C265_003Ai_003E = 1;
			while (obj2._003C265_003Ai_003E < recentItemNums)
			{
				item = obj._003C36_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj2._003CReceiveSellItem_003Ec__304<PlayerInventoryItem>);
				item.SlotID = obj2._003C265_003Ai_003E - 1;
				obj2._003C265_003Ai_003E++;
			}
			obj._003C36_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(new PlayerInventoryItem(12, recentItemNums - 1, "", sItemBase2.iTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(equipIconElement), (sItemType)sItemBase2.iType, sItemBase2.iID, sItemBase2.iOpt, mIsEquipped: false));
		}
		obj._003C36_003A_003C_003ETHIS_003E.ReceiveInitSlot(null);
		PlayerInventoryItem playerInventoryItem = null;
		obj._003C36_003A_003C_003ETHIS_003E.mActiveDragItem = playerInventoryItem;
		obj._003C36_003A_003C_003ETHIS_003E.mClickItem = playerInventoryItem;
	}

	private void ReceiveRecentItem(cnEvent myevent)
	{
		_ = 131;
		_003C_003Ec__CompilerGenerated36 obj = new _003C_003Ec__CompilerGenerated36(this);
		obj._003C37_003Aitembase_003E = (sItemBase)myevent[0];
		PlayerInventoryItem playerInventoryItem = obj._003C37_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CReceiveRecentItem_003Ec__305<PlayerInventoryItem>);
		if (playerInventoryItem != null)
		{
			obj._003C37_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(playerInventoryItem);
			_ = 132;
			_003C_003Ec__CompilerGenerated306 obj2 = new _003C_003Ec__CompilerGenerated306();
			obj2._003C266_003Ascope37_003E = obj;
			obj2._003C266_003Ai_003E = playerInventoryItem.SlotID;
			while (obj2._003C266_003Ai_003E < obj._003C37_003A_003C_003ETHIS_003E.RECENT_MAX)
			{
				playerInventoryItem = obj._003C37_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj2._003CReceiveRecentItem_003Ec__307<PlayerInventoryItem>);
				if (playerInventoryItem != null)
				{
					playerInventoryItem.SlotID = obj2._003C266_003Ai_003E - 1;
				}
				obj2._003C266_003Ai_003E++;
			}
		}
		PlayerInventoryItem playerInventoryItem2 = null;
		obj._003C37_003A_003C_003ETHIS_003E.mActiveDragItem = playerInventoryItem2;
		obj._003C37_003A_003C_003ETHIS_003E.mClickItem = playerInventoryItem2;
	}

	private void ReceiveDelRecent(cnEvent recEvent)
	{
		List<PlayerInventoryItem>.Enumerator enumerator = PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 12)
				{
					PlayerInventoryList.Remove(current);
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	private void DelRecent()
	{
		ArrayList arrayList = new ArrayList();
		List<PlayerInventoryItem>.Enumerator enumerator = PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 12)
				{
					arrayList.Add(current);
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		foreach (PlayerInventoryItem item in arrayList)
		{
			PlayerInventoryList.Remove(item);
		}
		arrayList.Clear();
	}

	private void CopyTradeResentItem()
	{
		List<PlayerInventoryItem> list = new List<PlayerInventoryItem>();
		List<PlayerInventoryItem>.Enumerator enumerator = PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 8 || current.iSlotType == 13 || current.iSlotType == 12 || current.iSlotType == 9)
				{
					list.Add(current);
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		PlayerInventoryList = list;
	}

	private void ReceiveRegisterItem(cnEvent recEvent)
	{
		int num = (int)recEvent[0];
		int num2 = (int)recEvent[1];
		int num3 = (int)recEvent[2];
		int mSlotID = (int)recEvent[3];
		int num4 = (int)recEvent[4];
		int mTimeLimit = (int)recEvent[5];
		int num5 = 0;
		if (num == 0)
		{
			num5 = 8;
			mClickItem = (mActiveDragItem = null);
		}
		else
		{
			num5 = 13;
		}
		IconElement equipIconElement = AvatarUtil.GetEquipIconElement(num3, num2, num4);
		PlayerInventoryList.Add(new PlayerInventoryItem(num5, mSlotID, "", mTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(equipIconElement), (sItemType)num3, num2, num4, mIsEquipped: false));
	}

	private void ReceiveUnRegisterItem(cnEvent recEvent)
	{
		_ = 133;
		_003C_003Ec__CompilerGenerated37 obj = new _003C_003Ec__CompilerGenerated37(this);
		int num = (int)recEvent[0];
		int num2 = (int)recEvent[1];
		int num3 = (int)recEvent[2];
		_ = 134;
		_003C_003Ec__CompilerGenerated309 obj2 = new _003C_003Ec__CompilerGenerated309();
		obj2._003C268_003AiItemSlotNum_003E = (int)recEvent[3];
		int num4 = (int)recEvent[4];
		_ = 135;
		_003C_003Ec__CompilerGenerated308 obj3 = new _003C_003Ec__CompilerGenerated308();
		obj3._003C267_003Ascope38_003E = obj;
		obj3._003C267_003Ascope268_003E = obj2;
		obj3._003C267_003AiSlotType_003E = 0;
		if (num == 0)
		{
			obj3._003C267_003AiSlotType_003E = 8;
		}
		else
		{
			obj3._003C267_003AiSlotType_003E = 13;
		}
		PlayerInventoryItem item = obj._003C38_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj3._003CReceiveUnRegisterItem_003Ec__310<PlayerInventoryItem>);
		obj._003C38_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(item);
		PlayerInventoryItem playerInventoryItem = null;
		obj._003C38_003A_003C_003ETHIS_003E.mActiveDragItem = playerInventoryItem;
		obj._003C38_003A_003C_003ETHIS_003E.mClickItem = playerInventoryItem;
	}

	private void ReceiveDelTrade(cnEvent recEvent)
	{
		ArrayList arrayList = new ArrayList();
		List<PlayerInventoryItem>.Enumerator enumerator = PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 8 || current.iSlotType == 13)
				{
					arrayList.Add(current);
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		foreach (PlayerInventoryItem item in arrayList)
		{
			PlayerInventoryList.Remove(item);
		}
		arrayList.Clear();
		mClickItem = (mActiveDragItem = null);
	}

	private void ReceiveDoCalculator(cnEvent recEvent)
	{
		calcCallObj = (GameObject)recEvent[0];
		iMaxOptCount = (long)recEvent[1];
		strCacuOk = (string)recEvent[2];
		strCacuCancel = (string)recEvent[3];
		PopupWindow(sWindowType.eWindowType_Cacu);
	}

	private void ReceivePopupExit(cnEvent recEvent)
	{
		if (PopupWindowIsModal)
		{
			recEvent[0] = 1;
		}
		else
		{
			recEvent[0] = 0;
		}
		PopupWindowIsModal = false;
		ShowPopupWindow = false;
		SoundUtil.Playsound("Close_Screen");
		if (PopupControll.IsShowPopup())
		{
			recEvent[0] = 1;
			PopupControll.HideAll();
		}
	}

	private void OnGUI()
	{
		if (FFInvBack.name == "" && localized.bIsFontLoad)
		{
			FFInvBack = FFGuiSkin.GetStyle("invslotback");
			FFBankBack = FFGuiSkin.GetStyle("bankslotback");
			FFNanoBack = FFGuiSkin.GetStyle("nanoslotback");
			FFInvTab = FFGuiSkin.GetStyle("inventab");
			FFNanoTab = FFGuiSkin.GetStyle("nanotab");
			FFSlot = FFGuiSkin.GetStyle("slotbox");
			FFSlotEmpty = FFGuiSkin.GetStyle("slotboxempty");
			redItemBox = FFGuiSkin.GetStyle("redItemBox");
		}
		if (PopupControll.IsShowPopup())
		{
			PopupControll.DrawPopupDlg();
		}
		if (ShowPopupWindow)
		{
			switch (PopupWindowType)
			{
			case sWindowType.eWindowType_Use:
				GUI.Window(0, rectDoUse, DoUse, "");
				break;
			case sWindowType.eWindowType_UseGen:
				GUI.Window(0, rectDoUse, DoUseGen, "");
				break;
			case sWindowType.eWindowType_Cacu:
				GUI.Window(0, rectCacu, DoCaculate, "");
				break;
			}
		}
		DoDragControls();
	}

	private void DoDragControls()
	{
		if (Event.current.type == EventType.MouseUp)
		{
			mDraggedControlID = 0;
			DoDragZoom = false;
		}
		if (mDraggedControlID > 0)
		{
			if (!DoDragZoom)
			{
				DoDragZoom = true;
				StartCoroutine(DragZoom(0.3f, 1f, 1.25f, 0.1f, 0.4f));
				return;
			}
			if (!DragZoomAnimating)
			{
				ref Vector2 dragScalePivot = ref DragScalePivot;
				dragScalePivot = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
			}
			Vector2 scale = new Vector2(ZoomMultiplier, ZoomMultiplier);
			GUIUtility.ScaleAroundPivot(scale, DragScalePivot);
			Color backgroundColor = new Color(1f, 1f, 1f, AlphaValue);
			GUI.backgroundColor = backgroundColor;
			Rect position = new Rect(DragScalePivot.x - 32f, DragScalePivot.y - 32f, 64f, 64f);
			GUI.Button(position, mActiveDragItem.icon, FFGuiSkin.button);
		}
		else if (DropZoomAnimating && mActiveDragItem != null)
		{
			Color color = new Color(1f, 1f, 1f, AlphaValue);
			GUI.color = color;
			Rect position2 = new Rect(mDraggedControlRect.xMin, mDraggedControlRect.yMin, 64f, 64f);
			GUI.Button(position2, mActiveDragItem.icon, FFGuiSkin.button);
			Vector2 scale2 = new Vector2(ZoomMultiplier, ZoomMultiplier);
			Vector2 pivotPoint = new Vector2(DropTargetPositon.x + 32f, DropTargetPositon.y + 32f);
			GUIUtility.ScaleAroundPivot(scale2, pivotPoint);
			Rect position3 = new Rect(DropTargetPositon.x, DropTargetPositon.y, 64f, 64f);
			GUI.Button(position3, mActiveDragItem.icon, FFGuiSkin.button);
		}
	}

	private void SendEquip(bool bEquip, int iEquipOpt)
	{
		if (bEquip)
		{
			int num = (int)mClickItem.ItemType;
			if (mClickItem.ItemType == sItemType.eItemType_Vehicle)
			{
				num = 8;
			}
			if (iEquipOpt > 0)
			{
				num = 7;
			}
			cnEvent sendevent = new cnEvent(2, 3, 1);
			cnEvent.SendEvent(sendevent, 1, mClickItem.SlotID, 0, num, mClickItem);
		}
		else
		{
			cnEvent cnEvent2 = new cnEvent(5, 16, 6);
			cnEvent.SendEvent(cnEvent2, 1, 0);
			int num2 = (int)cnEvent2[0];
			if (num2 > -1)
			{
				cnEvent2 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(cnEvent2, 0, mClickItem.SlotID, 1, num2, mClickItem);
			}
		}
	}

	private void SendUse(int iUseOpt)
	{
		Logger.Log("SendUse slot " + mClickItem.SlotID);
		cnEvent sendevent = new cnEvent(2, 3, 2);
		cnEvent.SendEvent(sendevent, mClickItem.SlotID, iUseOpt);
	}

	private void SendBuy()
	{
		if (mClickItem == null)
		{
			return;
		}
		if (mClickItem.iSlotType == 9)
		{
			if (mClickItem.ItemType < sItemType.eItemType_General)
			{
				cnEvent sendevent = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent, mClickItem.iID, (int)mClickItem.ItemType, 0);
			}
			else
			{
				cnEvent sendevent2 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent2, mClickItem.iID, (int)mClickItem.ItemType, iOptCount);
			}
		}
		else if (mClickItem.ItemType < sItemType.eItemType_General && mClickItem.ItemType == sItemType.eItemType_Vehicle)
		{
			cnEvent sendevent3 = new cnEvent(2, 3, 3);
			cnEvent.SendEvent(sendevent3, mClickItem.SlotID, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.iOpt);
		}
		else
		{
			cnEvent sendevent4 = new cnEvent(2, 3, 3);
			cnEvent.SendEvent(sendevent4, mClickItem.SlotID, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.iOpt);
		}
		ShowPopupWindow = false;
		PopupWindowIsModal = false;
	}

	private void SendSell()
	{
		if (mClickItem != null)
		{
			if (mClickItem.ItemType < sItemType.eItemType_General)
			{
				cnEvent sendevent = new cnEvent(2, 3, 4);
				cnEvent.SendEvent(sendevent, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.SlotID, 1);
			}
			else if (iOptCount > 0)
			{
				cnEvent sendevent2 = new cnEvent(2, 3, 4);
				cnEvent.SendEvent(sendevent2, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.SlotID, iOptCount);
			}
			ShowPopupWindow = false;
			PopupWindowIsModal = false;
		}
	}

	private void SendBank()
	{
		if (mClickItem != null)
		{
			if (mClickItem.iSlotType == 3)
			{
				cnEvent cnEvent2 = new cnEvent(5, 16, 6);
				cnEvent.SendEvent(cnEvent2, 1, 0);
				int num = (int)cnEvent2[0];
				cnEvent2 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(cnEvent2, 3, mClickItem.SlotID, 1, num, mClickItem);
			}
			else
			{
				cnEvent cnEvent3 = new cnEvent(5, 16, 6);
				cnEvent.SendEvent(cnEvent3, 3, 0);
				int num2 = (int)cnEvent3[0];
				cnEvent3 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(cnEvent3, 1, mClickItem.SlotID, 3, num2, mClickItem);
			}
		}
		ShowPopupWindow = false;
		PopupWindowIsModal = false;
	}

	private void SendDel()
	{
		if (mClickItem != null && mClickItem.iSlotType == 1)
		{
			cnEvent sendevent = new cnEvent(2, 26);
			cnEvent.SendEvent(sendevent, "DeleteItem", mClickItem);
			ShowPopupWindow = false;
			PopupWindowIsModal = false;
		}
		if (mClickItem != null && mClickItem.iSlotType == 0 && InvenMode == GUIMode.eGui_Combi)
		{
			cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 258, "", "", (string[])null);
		}
	}

	private void SendHammer()
	{
		if (mClickItem != null && mClickItem.iSlotType == 1 && (mClickItem.ItemType == sItemType.eItemType_UpperBody || mClickItem.ItemType == sItemType.eItemType_LowerBody || mClickItem.ItemType == sItemType.eItemType_Foot || mClickItem.ItemType == sItemType.eItemType_General || mClickItem.ItemType == sItemType.eItemType_Hand))
		{
			cnEvent sendevent = new cnEvent(2, 26);
			cnEvent.SendEvent(sendevent, "HammerItem", mClickItem);
			ShowPopupWindow = false;
			PopupWindowIsModal = false;
		}
	}

	private void AddCacuNum(int num)
	{
		if (num < 0)
		{
			iOptCount = 0L;
		}
		else
		{
			iOptCount *= 10L;
			iOptCount += num;
			if (iMaxOptCount < iOptCount)
			{
				iOptCount = iMaxOptCount;
			}
		}
		Money = (iItemPrice * iOptCount).ToString();
		Logger.Log("Money " + Money + "iItemPrice " + iItemPrice);
	}

	private void DoHelpWindow(int mWindowID)
	{
		GUILayout.Button(TextManager.GetStr("Equip this item"));
		GUILayout.FlexibleSpace();
		if (GUILayout.Button(TextManager.GetStr("Close")))
		{
			ShowPopupWindow = false;
			PopupWindowIsModal = false;
		}
	}

	private void DoTrashWindow(int mWindowID)
	{
		GUILayout.Button(TextManager.GetStr("Delete this item?"));
		GUILayout.FlexibleSpace();
		if (GUILayout.Button(TextManager.GetStr("Close")))
		{
			ShowPopupWindow = false;
			PopupWindowIsModal = false;
		}
	}

	private void DoButton()
	{
		_ = 136;
		_003C_003Ec__CompilerGenerated38 obj = new _003C_003Ec__CompilerGenerated38(this);
		if (obj._003C39_003A_003C_003ETHIS_003E.InvenMode == GUIMode.eGui_Equip)
		{
			if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 1)
			{
				if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.ItemType == sItemType.eItemType_Hand)
				{
					string text = TextManager.GetStr("Equip") + " 1";
					if (GUILayout.Button(text))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendEquip(bEquip: true, 0);
						obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
						obj._003C39_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
					}
					text = TextManager.GetStr("Equip") + " 2";
					if (GUILayout.Button(text))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendEquip(bEquip: true, 1);
						obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
						obj._003C39_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
					}
					if (GUILayout.Button(TextManager.GetStr("Delete")))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendDel();
					}
				}
				else if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.ItemType < sItemType.eItemType_General)
				{
					string text = TextManager.GetStr("Equip");
					if (GUILayout.Button(text))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendEquip(bEquip: true, 0);
						obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
						obj._003C39_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
					}
					if (GUILayout.Button(TextManager.GetStr("Delete")))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendDel();
					}
				}
				else if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.ItemType == sItemType.eItemType_Chest)
				{
					string text = TextManager.GetStr("Use");
					if (GUILayout.Button(text))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendUse(0);
						obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
						obj._003C39_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
					}
					if (GUILayout.Button(TextManager.GetStr("Delete")))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendDel();
					}
				}
				else
				{
					if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.ItemType != sItemType.eItemType_General)
					{
						return;
					}
					cnEvent cnEvent2 = new cnEvent(5, 16, 0);
					cnEvent.SendEvent(cnEvent2, 1, 0, obj._003C39_003A_003C_003ETHIS_003E.mClickItem.SlotID);
					OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
					cnEvent2 = new cnEvent(1, 1);
					cnEvent.SendEvent(cnEvent2, 27, 0, oCSlotEntity.Item.iItemTableID);
					GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
					string text = TextManager.GetStr("Use");
					if (generalItemElement.m_iItemType == 3)
					{
						if (GUILayout.Button(text))
						{
							SoundUtil.ButtonSound();
							obj._003C39_003A_003C_003ETHIS_003E.SendUse(generalItemElement.m_iStimPackAttri);
							obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
							obj._003C39_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
						}
						if (GUILayout.Button(TextManager.GetStr("Delete")))
						{
							SoundUtil.ButtonSound();
							obj._003C39_003A_003C_003ETHIS_003E.SendDel();
						}
					}
					else if (generalItemElement.m_iItemType == 4 || generalItemElement.m_iItemType == 5)
					{
						if (GUILayout.Button(text))
						{
							SoundUtil.ButtonSound();
							obj._003C39_003A_003C_003ETHIS_003E.SendUse(0);
							obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
							obj._003C39_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
						}
						if (GUILayout.Button(TextManager.GetStr("Delete")))
						{
							SoundUtil.ButtonSound();
							obj._003C39_003A_003C_003ETHIS_003E.SendDel();
						}
					}
					else
					{
						if (GUILayout.Button(TextManager.GetStr("Cancel"), obj._003C39_003A_003C_003ETHIS_003E.FFGuiSkin.GetStyle("CancelButton")))
						{
							obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
						}
						if (GUILayout.Button(TextManager.GetStr("Delete")))
						{
							SoundUtil.ButtonSound();
							obj._003C39_003A_003C_003ETHIS_003E.SendDel();
						}
					}
				}
			}
			else if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 0)
			{
				string str = TextManager.GetStr("UnEquip");
				if (GUILayout.Button(str))
				{
					SoundUtil.ButtonSound();
					obj._003C39_003A_003C_003ETHIS_003E.SendEquip(bEquip: false, 0);
					obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
					obj._003C39_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
				}
			}
		}
		else if (obj._003C39_003A_003C_003ETHIS_003E.InvenMode == GUIMode.eGui_Vendor)
		{
			if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 9)
			{
				if (obj._003C39_003A_003C_003ETHIS_003E.EnableTryEquip((int)obj._003C39_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C39_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C39_003A_003C_003ETHIS_003E.mClickItem.iOpt) && obj._003C39_003A_003C_003ETHIS_003E.mClickItem.ItemType != sItemType.eItemType_Vehicle && GUILayout.Button(TextManager.GetStr("Try On")))
				{
					SoundUtil.ButtonSound();
					obj._003C39_003A_003C_003ETHIS_003E.bTryOn = true;
				}
				if (GUILayout.Button(TextManager.GetStr("Buy")))
				{
					SoundUtil.Playsound("Purchase0" + (UnityEngine.Random.Range(0, 2) + 1));
					obj._003C39_003A_003C_003ETHIS_003E.SendBuy();
				}
			}
			else if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 1)
			{
				if (GUILayout.Button(TextManager.GetStr("Delete")))
				{
					SoundUtil.ButtonSound();
					obj._003C39_003A_003C_003ETHIS_003E.SendDel();
				}
				if (GUILayout.Button(TextManager.GetStr("Sell")))
				{
					SoundUtil.MoneySound();
					obj._003C39_003A_003C_003ETHIS_003E.SendSell();
				}
			}
		}
		else if (obj._003C39_003A_003C_003ETHIS_003E.InvenMode == GUIMode.eGui_Trade)
		{
			if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.ItemType != sItemType.eItemType_General)
			{
				return;
			}
			if (GUILayout.Button(TextManager.GetStr("Add")))
			{
				SoundUtil.ButtonSound();
				_ = 137;
				_003C_003Ec__CompilerGenerated311 obj2 = new _003C_003Ec__CompilerGenerated311();
				obj2._003C269_003Ascope39_003E = obj;
				obj2._003C269_003Ai_003E = 0;
				PlayerInventoryItem playerInventoryItem = null;
				obj2._003C269_003Ai_003E = 0;
				while (obj2._003C269_003Ai_003E < 12)
				{
					playerInventoryItem = obj._003C39_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj2._003CDoButton_003Ec__312<PlayerInventoryItem>);
					if (playerInventoryItem == null)
					{
						break;
					}
					obj2._003C269_003Ai_003E++;
				}
				cnEvent sendevent = new cnEvent(2, 3, 0);
				if (playerInventoryItem == null)
				{
					cnEvent.SendEvent(sendevent, obj._003C39_003A_003C_003ETHIS_003E.mActiveDragItem.SlotID, obj._003C39_003A_003C_003ETHIS_003E.mActiveDragItem.iID, (int)obj._003C39_003A_003C_003ETHIS_003E.mActiveDragItem.ItemType, obj._003C39_003A_003C_003ETHIS_003E.iOptCount, obj2._003C269_003Ai_003E);
				}
				obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
				obj._003C39_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
			}
			if (GUILayout.Button(TextManager.GetStr("Cancel"), obj._003C39_003A_003C_003ETHIS_003E.FFGuiSkin.GetStyle("CancelButton")))
			{
				obj._003C39_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
			}
		}
		else
		{
			if (obj._003C39_003A_003C_003ETHIS_003E.InvenMode != GUIMode.eGui_Bank)
			{
				return;
			}
			if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 1)
			{
				if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.ItemType < sItemType.eItemType_General)
				{
					string str2 = TextManager.GetStr("Move Bank");
					if (GUILayout.Button(str2))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendBank();
					}
					if (GUILayout.Button(TextManager.GetStr("Delete")))
					{
						SoundUtil.ButtonSound();
						obj._003C39_003A_003C_003ETHIS_003E.SendDel();
					}
				}
			}
			else if (obj._003C39_003A_003C_003ETHIS_003E.mClickItem.iSlotType == 3)
			{
				string str3 = TextManager.GetStr("Move Stuff");
				if (GUILayout.Button(str3))
				{
					SoundUtil.ButtonSound();
					obj._003C39_003A_003C_003ETHIS_003E.SendBank();
				}
				if (GUILayout.Button(TextManager.GetStr("Delete")))
				{
					SoundUtil.ButtonSound();
					obj._003C39_003A_003C_003ETHIS_003E.SendDel();
				}
			}
		}
	}

	private void DoUse(int mWindowID)
	{
		_ = 138;
		_003C_003Ec__CompilerGenerated39 obj = new _003C_003Ec__CompilerGenerated39(this);
		GUI.depth = 9;
		if (GUI.Button(obj._003C40_003A_003C_003ETHIS_003E.CloseRect, "x"))
		{
			SoundUtil.ButtonSound();
			Logger.Log("mClickItem.ItemType == sItemType.eItemType_Hand");
			obj._003C40_003A_003C_003ETHIS_003E.ShowPopupWindow = false;
			obj._003C40_003A_003C_003ETHIS_003E.PopupWindowIsModal = false;
		}
		if (obj._003C40_003A_003C_003ETHIS_003E.mClickItem.icon != null)
		{
			GUI.Label(obj._003C40_003A_003C_003ETHIS_003E.DoBuyRect00, obj._003C40_003A_003C_003ETHIS_003E.mClickItem.icon);
		}
		string[] itemString = AvatarUtil.GetItemString((int)obj._003C40_003A_003C_003ETHIS_003E.mClickItem.ItemType, obj._003C40_003A_003C_003ETHIS_003E.mClickItem.iID, obj._003C40_003A_003C_003ETHIS_003E.mClickItem.iOpt);
		if (itemString != null)
		{
			GUI.Label(obj._003C40_003A_003C_003ETHIS_003E.DoBuyRect01, itemString[0]);
		}
		GUILayout.BeginArea(obj._003C40_003A_003C_003ETHIS_003E.DoBuyRect02);
		GUILayout.BeginVertical("box");
		string[] array = itemString;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			string text = array[i];
			if (text != null)
			{
				GUILayout.Label(text);
			}
		}
		GUILayout.EndVertical();
		GUILayout.BeginHorizontal(GUILayout.Height(32f));
		obj._003C40_003A_003C_003ETHIS_003E.DoButton();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		GUI.DragWindow();
		if (obj._003C40_003A_003C_003ETHIS_003E.mClickItem.iSlotType != 9 || obj._003C40_003A_003C_003ETHIS_003E.mClickItem.ItemType < sItemType.eItemType_Hand || obj._003C40_003A_003C_003ETHIS_003E.mClickItem.ItemType >= sItemType.eItemType_General)
		{
			return;
		}
		if (obj._003C40_003A_003C_003ETHIS_003E.mClickItem.ItemType == sItemType.eItemType_Hand)
		{
			int num2 = 230;
			obj._003C40_003A_003C_003ETHIS_003E.iInfoIndex = 1;
			Rect clientRect = new Rect(obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.xMin + (float)num2, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.yMin, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.width, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.height);
			PlayerInventoryItem playerInventoryItem = obj._003C40_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CDoUse_003Ec__313<PlayerInventoryItem>);
			if (playerInventoryItem != null && obj._003C40_003A_003C_003ETHIS_003E.bShowInfo1)
			{
				obj._003C40_003A_003C_003ETHIS_003E.mInfo[obj._003C40_003A_003C_003ETHIS_003E.iInfoIndex - 1] = playerInventoryItem;
				obj._003C40_003A_003C_003ETHIS_003E.mInfo1 = playerInventoryItem;
				GUI.Window(obj._003C40_003A_003C_003ETHIS_003E.iInfoIndex++, clientRect, obj._003C40_003A_003C_003ETHIS_003E.DoInfo, "");
				num2 += num2;
			}
			clientRect = new Rect(obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.xMin + (float)num2, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.yMin, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.width, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.height);
			playerInventoryItem = obj._003C40_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CDoUse_003Ec__314<PlayerInventoryItem>);
			if (playerInventoryItem != null && obj._003C40_003A_003C_003ETHIS_003E.bShowInfo2)
			{
				obj._003C40_003A_003C_003ETHIS_003E.mInfo[obj._003C40_003A_003C_003ETHIS_003E.iInfoIndex - 1] = playerInventoryItem;
				obj._003C40_003A_003C_003ETHIS_003E.mInfo2 = playerInventoryItem;
				GUI.Window(obj._003C40_003A_003C_003ETHIS_003E.iInfoIndex, clientRect, obj._003C40_003A_003C_003ETHIS_003E.DoInfo2, "");
			}
		}
		else
		{
			int num3 = 230;
			Rect clientRect2 = new Rect(obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.xMin + (float)num3, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.yMin, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.width, obj._003C40_003A_003C_003ETHIS_003E.rectDoUse.height);
			PlayerInventoryItem playerInventoryItem = obj._003C40_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CDoUse_003Ec__315<PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				obj._003C40_003A_003C_003ETHIS_003E.mClickItem = playerInventoryItem;
				GUI.Window(obj._003C40_003A_003C_003ETHIS_003E.iInfoIndex, clientRect2, obj._003C40_003A_003C_003ETHIS_003E.DoInfo, "");
			}
		}
	}

	private void DoInfo(int mWindowID)
	{
		GUI.depth = 9;
		if (GUI.Button(CloseRect, "x"))
		{
			SoundUtil.ButtonSound();
			bShowInfo1 = false;
		}
		if (mInfo1.icon != null)
		{
			GUI.Label(DoBuyRect00, mInfo1.icon);
		}
		string[] itemString = AvatarUtil.GetItemString((int)mInfo1.ItemType, mInfo1.iID, mInfo1.iOpt);
		if (itemString != null)
		{
			GUI.Label(DoBuyRect01, itemString[0]);
		}
		GUILayout.BeginArea(DoBuyRect02);
		GUILayout.BeginVertical("box");
		string[] array = itemString;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			string text = array[i];
			if (text != null)
			{
				GUILayout.Label(text);
			}
		}
		GUILayout.EndVertical();
		GUILayout.EndArea();
		GUI.DragWindow();
	}

	private void DoInfo2(int mWindowID)
	{
		GUI.depth = 9;
		if (GUI.Button(CloseRect, "x"))
		{
			SoundUtil.ButtonSound();
			bShowInfo2 = false;
		}
		if (mInfo2.icon != null)
		{
			GUI.Label(DoBuyRect00, mInfo2.icon);
		}
		string[] itemString = AvatarUtil.GetItemString((int)mInfo1.ItemType, mInfo2.iID, mInfo2.iOpt);
		if (itemString != null)
		{
			GUI.Label(DoBuyRect01, itemString[0]);
		}
		GUILayout.BeginArea(DoBuyRect02);
		GUILayout.BeginVertical("box");
		string[] array = itemString;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			string text = array[i];
			if (text != null)
			{
				GUILayout.Label(text);
			}
		}
		GUILayout.EndVertical();
		GUILayout.EndArea();
		GUI.DragWindow();
	}

	private void DoTryOn(int mWindowID)
	{
		if (mInfo2.icon != null)
		{
			GUI.Label(DoBuyRect00, mInfo2.icon);
		}
		string[] itemString = AvatarUtil.GetItemString((int)mInfo1.ItemType, mInfo2.iID, mInfo2.iOpt);
		if (itemString != null)
		{
			GUI.Label(DoBuyRect01, itemString[0]);
		}
		GUILayout.BeginArea(DoBuyRect02);
		GUILayout.BeginVertical("box");
		string[] array = itemString;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			string text = array[i];
			if (text != null)
			{
				GUILayout.Label(text);
			}
		}
		GUILayout.EndVertical();
		GUILayout.EndArea();
		GUI.DragWindow();
	}

	private void DoCaculateButton(int iStart, int iEnd)
	{
		GUILayout.FlexibleSpace();
		GUILayout.BeginHorizontal();
		for (int i = iStart; i < iEnd; i++)
		{
			if (GUILayout.Button(i.ToString(), GUILayout.Width(20f), GUILayout.Height(20f)))
			{
				SoundUtil.ButtonSound();
				AddCacuNum(i);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.FlexibleSpace();
	}

	private void DoCaculate()
	{
		DoCaculateButton(7, 10);
		DoCaculateButton(4, 7);
		DoCaculateButton(1, 4);
		GUILayout.FlexibleSpace();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("0", GUILayout.Width(20f), GUILayout.Height(20f)))
		{
			SoundUtil.ButtonSound();
			AddCacuNum(0);
		}
		if (GUILayout.Button(TextManager.GetStr("Clear")))
		{
			SoundUtil.ButtonSound();
			AddCacuNum(-1);
		}
		GUILayout.EndHorizontal();
		GUILayout.FlexibleSpace();
	}

	private void DoUseGen(int mWindowID)
	{
		int num = 0;
		if (GUI.Button(CloseRect, "x"))
		{
			ShowPopupWindow = false;
		}
		GUI.Label(DoBuyGen00, mClickItem.icon);
		iMaxOptCount = mClickItem.iOpt;
		string[] itemString = AvatarUtil.GetItemString((int)mClickItem.ItemType, mClickItem.iID, mClickItem.iOpt);
		if (itemString != null)
		{
			GUI.Label(DoBuyGen01, itemString[0]);
		}
		string[] array = itemString[2].Split(new char[1] { ' ' });
		iItemPrice = int.Parse(array[1]);
		if (InvenMode == GUIMode.eGui_Equip)
		{
			iMaxOptCount--;
		}
		GUILayout.BeginArea(DoBuyGen02);
		GUILayout.BeginVertical();
		for (num = 1; num < 20; num++)
		{
			if (itemString != null && itemString[num] != null)
			{
				GUILayout.Label(itemString[num]);
			}
		}
		GUILayout.EndVertical();
		GUILayout.Label(TextManager.GetStr("Amount to Sell"));
		GUILayout.Label(Money);
		GUILayout.Label(iOptCount.ToString());
		GUILayout.EndArea();
		GUILayout.BeginArea(DoGelCacu);
		DoCaculate();
		GUILayout.EndArea();
		GUILayout.BeginArea(DoBuyGen05);
		GUILayout.BeginHorizontal(GUILayout.Height(32f));
		DoButton();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		GUI.DragWindow();
	}

	private void DoCaculate(int mWindowID)
	{
		GUI.Label(rectCaculVal, iOptCount.ToString());
		GUILayout.BeginArea(DoCacu);
		DoCaculate();
		GUILayout.EndArea();
		GUILayout.BeginArea(rectCacuAction);
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.Space(10f);
		if (GUILayout.Button(TextManager.GetStr("OK")))
		{
			SoundUtil.ButtonSound();
			if (calcCallObj != null)
			{
				calcCallObj.SendMessage(strCacuOk);
			}
			ShowPopupWindow = false;
			PopupWindowIsModal = false;
		}
		if (GUILayout.Button(TextManager.GetStr("Cancel"), FFGuiSkin.GetStyle("CancelButton")))
		{
			SoundUtil.ButtonSound();
			if (calcCallObj != null)
			{
				calcCallObj.SendMessage(strCacuCancel);
			}
			ShowPopupWindow = false;
			PopupWindowIsModal = false;
		}
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}

	private IEnumerator DragZoom(float mTime, float mStartZoom, float mEndZoom, float mStartAlpha, float mEndAlpha)
	{
		_ = 139;
		_003C_003Ec__CompilerGenerated40 obj = new _003C_003Ec__CompilerGenerated40(0, this);
		obj._003C41_003AmEndAlpha_003E = mEndAlpha;
		obj._003C41_003AmEndZoom_003E = mEndZoom;
		obj._003C41_003AmTime_003E = mTime;
		obj._003C41_003AmStartAlpha_003E = mStartAlpha;
		obj._003C41_003AmStartZoom_003E = mStartZoom;
		return obj;
	}

	private IEnumerator DropZoom(float mTime, float mStartZoom, float mEndZoom, float mStartAlpha, float mEndAlpha)
	{
		_ = 140;
		_003C_003Ec__CompilerGenerated41 obj = new _003C_003Ec__CompilerGenerated41(0, this);
		obj._003C42_003AmEndZoom_003E = mEndZoom;
		obj._003C42_003AmTime_003E = mTime;
		obj._003C42_003AmStartAlpha_003E = mStartAlpha;
		obj._003C42_003AmStartZoom_003E = mStartZoom;
		obj._003C42_003AmEndAlpha_003E = mEndAlpha;
		return obj;
	}

	private void ToMove(cnEvent myevent, eSlotType toSlotType)
	{
		if (ToSlotItem != null)
		{
			int slotID = ToSlotItem.SlotID;
			ToSlotItem.SlotID = mActiveDragItem.SlotID;
			if ((int)myevent[0] != (int)toSlotType)
			{
				ToSlotItem.iSlotType = (int)myevent[0];
			}
			mActiveDragItem.SlotID = slotID;
			mActiveDragItem.BankSlotID = 0;
			mActiveDragItem.IsEquipped = false;
			StartCoroutine(DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
		}
		else
		{
			mActiveDragItem.iSlotType = (int)myevent[2];
			mActiveDragItem.SlotID = (int)myevent[3];
			mActiveDragItem.BankSlotID = 0;
			mActiveDragItem.IsEquipped = false;
			StartCoroutine(DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
		}
	}

	private void ToEquipMove(cnEvent myevent)
	{
		AvatarClothes();
		if (ToSlotItem != null)
		{
			Logger.Log("ToEquipMove mActiveDragItem.SlotID " + mActiveDragItem.SlotID);
			int slotID = ToSlotItem.SlotID;
			ToSlotItem.SlotID = mActiveDragItem.SlotID;
			if ((int)myevent[0] != 0)
			{
				ToSlotItem.iSlotType = (int)myevent[0];
				ToSlotItem.IsEquipped = false;
			}
			mActiveDragItem.SlotID = slotID;
			mActiveDragItem.BankSlotID = 0;
			mActiveDragItem.IsEquipped = true;
			mActiveDragItem.iSlotType = 0;
			StartCoroutine(DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
		}
		else
		{
			mActiveDragItem.SlotID = (int)myevent[3];
			mActiveDragItem.BankSlotID = 0;
			mActiveDragItem.IsEquipped = true;
			mActiveDragItem.iSlotType = 0;
			StartCoroutine(DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
		}
	}

	private void ReceiveItemMove(cnEvent myevent)
	{
		if ((int)myevent[0] == 0 || (int)myevent[2] == 0)
		{
			AvatarClothes();
			SetAnimation();
		}
		ReceiveInitSlot(null);
		mClickItem = (mActiveDragItem = null);
	}

	private void ReceiveDeleteItem(cnEvent myevent)
	{
		ReceiveInitSlot(null);
	}

	private void OneClickItem()
	{
		if (mClickItem.iQuickSlot > 0)
		{
			return;
		}
		if (InvenMode == GUIMode.eGui_Vendor)
		{
			if (mClickItem.iSlotType == 1)
			{
				cnEvent sendevent = new cnEvent(2, 3, 4);
				cnEvent.SendEvent(sendevent, mClickItem.iID, (int)mClickItem.ItemType, mClickItem.SlotID, 1);
			}
		}
		else if (InvenMode == GUIMode.eGui_Equip)
		{
			if (mClickItem.iSlotType != 1)
			{
				return;
			}
			int num = (int)mClickItem.ItemType;
			if (mClickItem.ItemType == sItemType.eItemType_Chest)
			{
				cnEvent sendevent2 = new cnEvent(2, 3, 2);
				cnEvent.SendEvent(sendevent2, mClickItem.SlotID, 0);
				return;
			}
			cnEvent cnEvent2 = new cnEvent(5, 16, 0);
			cnEvent.SendEvent(cnEvent2, 1, 0, mClickItem.SlotID);
			OCSlotEntity oCSlotEntity = (OCSlotEntity)cnEvent2[0];
			if (mClickItem.ItemType == sItemType.eItemType_General)
			{
				cnEvent2 = new cnEvent(1, 0);
				cnEvent.SendEvent(cnEvent2, TableContainer.TableObject.GeneralItemTable);
				GeneralItemTableScript generalItemTableScript = (GeneralItemTableScript)cnEvent2[0];
				GeneralItemElement generalItemElement = (GeneralItemElement)generalItemTableScript.GetAt(0, oCSlotEntity.Item.iItemTableID);
				if (generalItemElement.m_iItemType == 4 || generalItemElement.m_iItemType == 5 || generalItemElement.m_iItemType == 8 || generalItemElement.m_iItemType == 7 || generalItemElement.m_iItemType == 9)
				{
					cnEvent sendevent3 = new cnEvent(2, 3, 2);
					cnEvent.SendEvent(sendevent3, mClickItem.SlotID, 0);
				}
			}
			else
			{
				if (mClickItem.ItemType == sItemType.eItemType_Vehicle)
				{
					num = 8;
				}
				cnEvent sendevent4 = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent4, 1, mClickItem.SlotID, 0, num, mClickItem);
			}
		}
		else if (InvenMode == GUIMode.eGui_Store)
		{
			cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
			cnItemDisplayInfo2.SetData((int)mClickItem.ItemType, mClickItem.iID, mClickItem.iOpt);
			if (cnItemDisplayInfo2.Trade == "Not tradable")
			{
				cnSystemMessageElement cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 176, "", "", (string[])null);
				cnSystemMessageElement2.IconTexture = cnItemDisplayInfo2.Icon;
			}
			else if (mClickItem.iSlotType == 1)
			{
				int itemType = (int)mClickItem.ItemType;
				if (mClickItem.ItemType < sItemType.eItemType_General)
				{
					GUIMode invenMode = InvenMode;
					int iSlotType = mClickItem.iSlotType;
					Rect pos = new Rect(-1f, -1f, 0f, 0f);
					PopupControll.Popup((int)invenMode, iSlotType, pos, 7, mClickItem, ownstatus, this);
				}
				else if (mClickItem.ItemType == sItemType.eItemType_General)
				{
					GUIMode invenMode2 = InvenMode;
					int iSlotType2 = mClickItem.iSlotType;
					Rect pos2 = new Rect(-1f, -1f, 0f, 0f);
					PopupControll.Popup((int)invenMode2, iSlotType2, pos2, 7, mClickItem, ownstatus, this);
				}
			}
			else if (mClickItem.iSlotType == 17)
			{
				GUIMode invenMode3 = InvenMode;
				int iSlotType3 = mClickItem.iSlotType;
				Rect pos3 = new Rect(-1f, -1f, 0f, 0f);
				PopupControll.Popup((int)invenMode3, iSlotType3, pos3, 7, mClickItem, ownstatus, this);
			}
			else if (mClickItem.iSlotType == 18)
			{
				GUIMode invenMode4 = InvenMode;
				int iSlotType4 = mClickItem.iSlotType;
				Rect pos4 = new Rect(-1f, -1f, 0f, 0f);
				PopupControll.Popup((int)invenMode4, iSlotType4, pos4, 7, mClickItem, ownstatus, this);
			}
		}
		else if (InvenMode == GUIMode.eGui_Combi)
		{
			if (mClickItem.iSlotType == 19 || mClickItem.iSlotType == 20)
			{
				DetachCombiItem(mClickItem, mClickItem.iSlotType);
			}
			else if (mClickItem.iSlotType == 0)
			{
				GUIMode invenMode5 = InvenMode;
				int iSlotType5 = mClickItem.iSlotType;
				Rect pos5 = new Rect(-1f, -1f, 0f, 0f);
				PopupControll.Popup((int)invenMode5, iSlotType5, pos5, 7, mClickItem, ownstatus, this);
			}
			else if (mClickItem.iSlotType != 1)
			{
			}
		}
		else if (InvenMode == GUIMode.eGui_Enchant)
		{
			if (mClickItem.iSlotType == 21 || mClickItem.iSlotType == 22 || mClickItem.iSlotType == 23 || mClickItem.iSlotType == 24 || mClickItem.iSlotType == 25)
			{
				DetachEnchantItem(mClickItem, mClickItem.iSlotType);
			}
			else if (mClickItem.iSlotType == 1)
			{
				AttachEnchantItem(mClickItem, 21);
			}
		}
	}

	private void PutItemInEquipmentSlot(PlayerInventoryItem mPlayerInvItem, int mNewSlotID, Rect mDropSlotRect)
	{
		_ = 141;
		_003C_003Ec__CompilerGenerated42 obj = new _003C_003Ec__CompilerGenerated42(this);
		obj._003C43_003AmNewSlotID_003E = mNewSlotID;
		PlayerInventoryItem playerInventoryItem = obj._003C43_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInEquipmentSlot_003Ec__320<PlayerInventoryItem>);
		obj._003C43_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
		obj._003C43_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
		if (playerInventoryItem != null && playerInventoryItem == mPlayerInvItem)
		{
			obj._003C43_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C43_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
			return;
		}
		obj._003C43_003A_003C_003ETHIS_003E.ToSlotItem = playerInventoryItem;
		int num = -1;
		switch ((int)obj._003C43_003A_003C_003ETHIS_003E.InvenMode)
		{
		case 0:
			num = 1;
			break;
		case 1:
			num = 1;
			break;
		}
		if (mPlayerInvItem.iSlotType == 1 && num >= 0)
		{
			cnEvent sendevent = new cnEvent(2, 3, num);
			cnEvent.SendEvent(sendevent, 1, mPlayerInvItem.SlotID, 1, obj._003C43_003AmNewSlotID_003E, mPlayerInvItem);
		}
		else if (mPlayerInvItem.iSlotType == 3)
		{
			cnEvent sendevent = new cnEvent(2, 3, 1);
			cnEvent.SendEvent(sendevent, 3, mPlayerInvItem.SlotID, 1, obj._003C43_003AmNewSlotID_003E, mPlayerInvItem);
		}
		else if (mPlayerInvItem.iSlotType == 0)
		{
			if (obj._003C43_003A_003C_003ETHIS_003E.InvenMode == GUIMode.eGui_Combi)
			{
				cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 258, "", "", (string[])null);
				return;
			}
			obj._003C43_003A_003C_003ETHIS_003E.ToSlotItem = null;
			cnEvent sendevent = new cnEvent(5, 16, 6);
			cnEvent.SendEvent(sendevent, 1, 0);
			int num2 = (int)sendevent[0];
			if (num2 > -1)
			{
				sendevent = new cnEvent(2, 3, 1);
				cnEvent.SendEvent(sendevent, 0, mPlayerInvItem.SlotID, 1, num2, mPlayerInvItem);
			}
		}
		else if (mPlayerInvItem.iSlotType == 15)
		{
			obj._003C43_003A_003C_003ETHIS_003E.AttachMailItem(mPlayerInvItem, mPlayerInvItem.iOpt, 0, bAttach: false);
		}
		else if (mPlayerInvItem.iSlotType == 14)
		{
			obj._003C43_003A_003C_003ETHIS_003E.ToSlotItem = null;
			cnEvent sendevent = new cnEvent(5, 16, 6);
			cnEvent.SendEvent(sendevent, 1, 0);
			int num3 = (int)sendevent[0];
			if (num3 > -1)
			{
				sendevent = new cnEvent(2, 3, 15);
				cnEvent.SendEvent(sendevent, mPlayerInvItem.SlotID, num3);
			}
		}
		else if (mPlayerInvItem.iSlotType == 8)
		{
			cnEvent sendevent = new cnEvent(5, 16, 6);
			cnEvent.SendEvent(sendevent, 1, 0);
			int num4 = (int)sendevent[0];
			if (num4 > -1)
			{
				sendevent = new cnEvent(2, 3, 5);
				cnEvent.SendEvent(sendevent, (short)mPlayerInvItem.iID, (short)mPlayerInvItem.iSlotType, mPlayerInvItem.iOpt, mPlayerInvItem.SlotID);
			}
			else
			{
				cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 175, "", "", (string[])null);
			}
		}
		else if (mPlayerInvItem.iSlotType == 19 || mPlayerInvItem.iSlotType == 20)
		{
			obj._003C43_003A_003C_003ETHIS_003E.DetachCombiItem(mPlayerInvItem, mPlayerInvItem.iSlotType);
		}
		else if (mPlayerInvItem.iSlotType == 16)
		{
			cnEvent sendevent = new cnEvent(2, 3, 5);
			cnEvent.SendEvent(sendevent, mPlayerInvItem.SlotID, (short)0, (short)0);
		}
		else if (mPlayerInvItem.iSlotType == 21 || mPlayerInvItem.iSlotType == 22 || mPlayerInvItem.iSlotType == 23 || mPlayerInvItem.iSlotType == 24 || mPlayerInvItem.iSlotType == 25)
		{
			obj._003C43_003A_003C_003ETHIS_003E.DetachEnchantItem(mPlayerInvItem, mPlayerInvItem.iSlotType);
		}
	}

	private void PutItemInBankSlot(PlayerInventoryItem mPlayerInvItem, int mNewBankSlotID, Rect mDropSlotRect)
	{
		_ = 142;
		_003C_003Ec__CompilerGenerated43 obj = new _003C_003Ec__CompilerGenerated43(this);
		obj._003C44_003AmNewBankSlotID_003E = mNewBankSlotID;
		obj._003C44_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
		obj._003C44_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
		PlayerInventoryItem playerInventoryItem = obj._003C44_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInBankSlot_003Ec__321<PlayerInventoryItem>);
		cnEvent sendevent = new cnEvent(2, 3, 1);
		if (playerInventoryItem != null && playerInventoryItem == mPlayerInvItem)
		{
			obj._003C44_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C44_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
			return;
		}
		obj._003C44_003A_003C_003ETHIS_003E.ToSlotItem = playerInventoryItem;
		if (mPlayerInvItem.iSlotType == 1)
		{
			Logger.Log(string.Concat("From Type ", mPlayerInvItem.iSlotType, " SlotID ", mPlayerInvItem.SlotID, "To Type ", eSlotType.eSlotType_Bank, " SlotID ", obj._003C44_003AmNewBankSlotID_003E));
			cnEvent.SendEvent(sendevent, 1, mPlayerInvItem.SlotID, 3, obj._003C44_003AmNewBankSlotID_003E, mPlayerInvItem);
		}
		else
		{
			sendevent = new cnEvent(2, 3, 1);
			cnEvent.SendEvent(sendevent, 3, mPlayerInvItem.SlotID, 3, obj._003C44_003AmNewBankSlotID_003E, mPlayerInvItem);
		}
	}

	private void PutItemInEquipSlot(PlayerInventoryItem mPlayerInvItem, sItemType mItemType, Rect mDropSlotRect)
	{
		_ = 143;
		_003C_003Ec__CompilerGenerated44 obj = new _003C_003Ec__CompilerGenerated44(this);
		obj._003C45_003AmItemType_003E = mItemType;
		if (obj._003C45_003A_003C_003ETHIS_003E.InvenMode == GUIMode.eGui_Combi)
		{
			cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 259, "", "", (string[])null);
			return;
		}
		obj._003C45_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
		obj._003C45_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
		PlayerInventoryItem playerInventoryItem = obj._003C45_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInEquipSlot_003Ec__322<PlayerInventoryItem>);
		Logger.Log("PutItemInEquipSlot " + obj._003C45_003AmItemType_003E);
		cnEvent sendevent = new cnEvent(2, 3, 1);
		if (playerInventoryItem != null && playerInventoryItem == mPlayerInvItem)
		{
			obj._003C45_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C45_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
		}
		else if (mPlayerInvItem.iSlotType == 1)
		{
			int num = (int)obj._003C45_003AmItemType_003E;
			if (mPlayerInvItem.ItemType == sItemType.eItemType_Vehicle)
			{
				num = 8;
			}
			obj._003C45_003A_003C_003ETHIS_003E.ToSlotItem = playerInventoryItem;
			Logger.Log("iSlot " + num + " mItemType " + obj._003C45_003AmItemType_003E);
			cnEvent.SendEvent(sendevent, 1, mPlayerInvItem.SlotID, 0, num, mPlayerInvItem);
		}
		else if (mPlayerInvItem.iSlotType == 0)
		{
			obj._003C45_003A_003C_003ETHIS_003E.ToSlotItem = playerInventoryItem;
			if (mPlayerInvItem.SlotID == 0)
			{
				cnEvent.SendEvent(sendevent, 0, mPlayerInvItem.SlotID, 0, 7, mPlayerInvItem);
			}
			if (mPlayerInvItem.SlotID == 7)
			{
				cnEvent.SendEvent(sendevent, 0, mPlayerInvItem.SlotID, 0, 0, mPlayerInvItem);
			}
		}
	}

	private void PutItemInPc2pcSlot(PlayerInventoryItem mPlayerInvItem, int mNewPc2pcSlotID, Rect mDropSlotRect)
	{
		_ = 144;
		_003C_003Ec__CompilerGenerated45 obj = new _003C_003Ec__CompilerGenerated45(this);
		Logger.Log("PutItemInPc2pcSlot");
		obj._003C46_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
		obj._003C46_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
		PlayerInventoryItem playerInventoryItem = null;
		_ = 145;
		_003C_003Ec__CompilerGenerated323 obj2 = new _003C_003Ec__CompilerGenerated323();
		obj2._003C274_003Ascope46_003E = obj;
		obj2._003C274_003Ai_003E = 0;
		obj2._003C274_003Ai_003E = 0;
		while (obj2._003C274_003Ai_003E < 5)
		{
			playerInventoryItem = obj._003C46_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj2._003CPutItemInPc2pcSlot_003Ec__324<PlayerInventoryItem>);
			if (playerInventoryItem == null)
			{
				break;
			}
			obj2._003C274_003Ai_003E++;
		}
		if (obj2._003C274_003Ai_003E >= 5)
		{
			return;
		}
		cnEvent sendevent = new cnEvent(2, 3, 0);
		if (mPlayerInvItem.iSlotType != 1)
		{
			Logger.Log("mPlayerInvItem.iSlotType != (int)eSlotType.eSlotType_Inventory");
			obj._003C46_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C46_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
		}
		else if (mPlayerInvItem.ItemType == sItemType.eItemType_General)
		{
			cnItemDisplayInfo cnItemDisplayInfo2 = new cnItemDisplayInfo();
			cnItemDisplayInfo2.SetData((int)mPlayerInvItem.ItemType, mPlayerInvItem.iID, 1);
			if (cnItemDisplayInfo2.Trade == "Not tradable")
			{
				cnSystemMessageElement cnSystemMessageElement2 = cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 176, "", "", (string[])null);
				cnSystemMessageElement2.IconTexture = cnItemDisplayInfo2.Icon;
				return;
			}
			Logger.Log("PutItemInPc2pcSlot general");
			GUIMode invenMode = obj._003C46_003A_003C_003ETHIS_003E.InvenMode;
			int iSlotType = mPlayerInvItem.iSlotType;
			Rect pos = new Rect(-1f, -1f, 0f, 0f);
			PopupControll.Popup((int)invenMode, iSlotType, pos, 2, mPlayerInvItem, obj._003C46_003A_003C_003ETHIS_003E.ownstatus, obj._003C46_003A_003C_003ETHIS_003E);
		}
		else
		{
			if (mPlayerInvItem.ItemType >= sItemType.eItemType_General && mPlayerInvItem.ItemType != sItemType.eItemType_Chest)
			{
				return;
			}
			cnItemDisplayInfo cnItemDisplayInfo3 = new cnItemDisplayInfo();
			cnItemDisplayInfo3.SetData((int)mPlayerInvItem.ItemType, mPlayerInvItem.iID, mPlayerInvItem.iOpt);
			if (cnItemDisplayInfo3.Trade == "Not tradable")
			{
				cnSystemMessageElement cnSystemMessageElement3 = cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 176, "", "", (string[])null);
				cnSystemMessageElement3.IconTexture = cnItemDisplayInfo3.Icon;
				return;
			}
			obj._003C46_003A_003C_003ETHIS_003E.ToSlotItem = playerInventoryItem;
			Logger.Log("PutItemInPc2pcSlot " + mNewPc2pcSlotID);
			if (playerInventoryItem == null)
			{
				Logger.Log("PutItemInPc2pcSlot " + mNewPc2pcSlotID);
				cnEvent.SendEvent(sendevent, mPlayerInvItem.SlotID, mPlayerInvItem.iID, (int)mPlayerInvItem.ItemType, mPlayerInvItem.iOpt, obj2._003C274_003Ai_003E);
			}
		}
	}

	private void PutItemInEmailSlot(PlayerInventoryItem mPlayerInvItem, int mNewSlotID, Rect mDropSlotRect)
	{
		_ = 146;
		_003C_003Ec__CompilerGenerated46 obj = new _003C_003Ec__CompilerGenerated46(this);
		obj._003C47_003AmNewSlotID_003E = mNewSlotID;
		PlayerInventoryItem playerInventoryItem = obj._003C47_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInEmailSlot_003Ec__325<PlayerInventoryItem>);
		obj._003C47_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
		obj._003C47_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
		Logger.Log("PutItemInEmailSlot ");
		if (playerInventoryItem != null && playerInventoryItem == mPlayerInvItem)
		{
			obj._003C47_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C47_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
			return;
		}
		int num = 0;
		cnEvent cnEvent2 = new cnEvent(1, 1);
		if (mPlayerInvItem.ItemType == sItemType.eItemType_Chest)
		{
			return;
		}
		if (mPlayerInvItem.ItemType == sItemType.eItemType_General)
		{
			cnEvent2 = new cnEvent(1, 1);
			cnEvent.SendEvent(cnEvent2, 27, 0, mPlayerInvItem.iID);
			GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
			if (generalItemElement.m_iItemType == 3)
			{
				return;
			}
			cnEvent.SendEvent(cnEvent2, AvatarUtil.ItemTypeToTableType((int)mPlayerInvItem.ItemType), GeneralItemTableScript.Type.Data, mPlayerInvItem.iID);
			GeneralItemElement generalItemElement2 = (GeneralItemElement)cnEvent2[0];
			num = generalItemElement2.m_iTradeAble;
		}
		else
		{
			if (mPlayerInvItem.ItemType >= sItemType.eItemType_General)
			{
				return;
			}
			cnEvent.SendEvent(cnEvent2, AvatarUtil.ItemTypeToTableType((int)mPlayerInvItem.ItemType), EquipmentItemTableScript.Type.Data, mPlayerInvItem.iID);
			ItemElement itemElement = (ItemElement)cnEvent2[0];
			num = itemElement.m_iTradeAble;
			if (localized.combine == eCombine.eUse && ((mPlayerInvItem.iOpt >> 16) & 0xFFFF) > 0)
			{
				num = 0;
			}
			if (localized.korEnchant == eKorEnchant.eUse && (mPlayerInvItem.iOpt & 0xFFFF) > 0)
			{
				num = 1;
			}
		}
		if (num == 0)
		{
			cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 177, "", "", (string[])null);
			return;
		}
		int num2 = 0;
		int num3 = 0;
		List<PlayerInventoryItem>.Enumerator enumerator = obj._003C47_003A_003C_003ETHIS_003E.PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 15)
				{
					num2++;
					num3 += 1 << ((current.BankSlotID + 1) & 0x1F);
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		if (num2 >= 4 || mPlayerInvItem.iSlotType != 1)
		{
			return;
		}
		for (int i = 1; i < 5; i++)
		{
			if ((num3 & (1 << i)) == 0)
			{
				Logger.Log("slot num " + (i - 1));
				obj._003C47_003A_003C_003ETHIS_003E.AttachMailItem(mPlayerInvItem, mPlayerInvItem.iOpt, i - 1, bAttach: true);
				break;
			}
		}
	}

	private void PutItemInQuickSlot(PlayerInventoryItem mPlayerInvItem, int mNewSlotID, Rect mDropSlotRect)
	{
		_ = 147;
		_003C_003Ec__CompilerGenerated47 obj = new _003C_003Ec__CompilerGenerated47(this);
		obj._003C48_003AmNewSlotID_003E = mNewSlotID;
		PlayerInventoryItem playerInventoryItem = obj._003C48_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInQuickSlot_003Ec__326<PlayerInventoryItem>);
		obj._003C48_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
		obj._003C48_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
		cnEvent sendevent = new cnEvent(2, 3, 5);
		Logger.Log("PutItemInQuickSlot mNewSlotId " + obj._003C48_003AmNewSlotID_003E);
		if (mPlayerInvItem.iSlotType == 1 && mPlayerInvItem.ItemType == sItemType.eItemType_General)
		{
			Logger.Log("mNewSlotID " + obj._003C48_003AmNewSlotID_003E);
			cnEvent.SendEvent(sendevent, obj._003C48_003AmNewSlotID_003E, (short)7, (short)mPlayerInvItem.iID);
		}
		else if (mPlayerInvItem.iSlotType == 16 && mPlayerInvItem.ItemType == sItemType.eItemType_General)
		{
			cnEvent.SendEvent(sendevent, mPlayerInvItem.SlotID, 0, 0);
			cnEvent.SendEvent(sendevent, obj._003C48_003AmNewSlotID_003E, (short)7, (short)mPlayerInvItem.iID);
		}
	}

	public void AttachMailItem(PlayerInventoryItem mPlayerInvItem, int iOpt, int iSlot, bool bAttach)
	{
		_ = 148;
		_003C_003Ec__CompilerGenerated48 obj = new _003C_003Ec__CompilerGenerated48(this);
		obj._003C49_003AmPlayerInvItem_003E = mPlayerInvItem;
		if (bAttach)
		{
			if (obj._003C49_003AmPlayerInvItem_003E.ItemType == sItemType.eItemType_General)
			{
				PlayerInventoryItem playerInventoryItem = new PlayerInventoryItem(15, obj._003C49_003AmPlayerInvItem_003E.SlotID, "", obj._003C49_003AmPlayerInvItem_003E.iTimeLimit, obj._003C49_003AmPlayerInvItem_003E.icon, obj._003C49_003AmPlayerInvItem_003E.ItemType, obj._003C49_003AmPlayerInvItem_003E.iID, iOpt, mIsEquipped: false);
				playerInventoryItem.BankSlotID = iSlot;
				obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(playerInventoryItem);
				if (obj._003C49_003AmPlayerInvItem_003E.iOpt <= iOpt)
				{
					obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj._003C49_003AmPlayerInvItem_003E);
				}
				else
				{
					obj._003C49_003AmPlayerInvItem_003E.iOpt -= iOpt;
				}
			}
			else
			{
				PlayerInventoryItem playerInventoryItem2 = new PlayerInventoryItem(15, obj._003C49_003AmPlayerInvItem_003E.SlotID, "", obj._003C49_003AmPlayerInvItem_003E.iTimeLimit, obj._003C49_003AmPlayerInvItem_003E.icon, obj._003C49_003AmPlayerInvItem_003E.ItemType, obj._003C49_003AmPlayerInvItem_003E.iID, obj._003C49_003AmPlayerInvItem_003E.iOpt, mIsEquipped: false);
				playerInventoryItem2.BankSlotID = iSlot;
				obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(playerInventoryItem2);
				obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj._003C49_003AmPlayerInvItem_003E);
			}
		}
		else if (obj._003C49_003AmPlayerInvItem_003E.ItemType == sItemType.eItemType_General)
		{
			PlayerInventoryItem playerInventoryItem3 = obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CAttachMailItem_003Ec__327<PlayerInventoryItem>);
			if (playerInventoryItem3 == null)
			{
				PlayerInventoryItem playerInventoryItem4 = new PlayerInventoryItem(1, obj._003C49_003AmPlayerInvItem_003E.SlotID, "", obj._003C49_003AmPlayerInvItem_003E.iTimeLimit, obj._003C49_003AmPlayerInvItem_003E.icon, obj._003C49_003AmPlayerInvItem_003E.ItemType, obj._003C49_003AmPlayerInvItem_003E.iID, iOpt, mIsEquipped: false);
				playerInventoryItem4.BankSlotID = 0;
				obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(playerInventoryItem4);
			}
			else
			{
				playerInventoryItem3.iOpt += obj._003C49_003AmPlayerInvItem_003E.iOpt;
			}
			obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj._003C49_003AmPlayerInvItem_003E);
		}
		else
		{
			PlayerInventoryItem playerInventoryItem5 = new PlayerInventoryItem(1, obj._003C49_003AmPlayerInvItem_003E.SlotID, "", obj._003C49_003AmPlayerInvItem_003E.iTimeLimit, obj._003C49_003AmPlayerInvItem_003E.icon, obj._003C49_003AmPlayerInvItem_003E.ItemType, obj._003C49_003AmPlayerInvItem_003E.iID, obj._003C49_003AmPlayerInvItem_003E.iOpt, mIsEquipped: false);
			playerInventoryItem5.BankSlotID = 0;
			obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(playerInventoryItem5);
			obj._003C49_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj._003C49_003AmPlayerInvItem_003E);
		}
	}

	public void AttachStoreItem(sItemBase itembase, int iInvSlot, int iStoreSlot, int iTaros, bool bAttach)
	{
		_ = 149;
		_003C_003Ec__CompilerGenerated49 obj = new _003C_003Ec__CompilerGenerated49(this);
		obj._003C50_003AiStoreSlot_003E = iStoreSlot;
		obj._003C50_003AiInvSlot_003E = iInvSlot;
		OCSlotEntity[] array = null;
		cnEvent cnEvent2 = new cnEvent(5, 16, 1);
		cnEvent.SendEvent(cnEvent2, 1, 0);
		array = (OCSlotEntity[])cnEvent2[0];
		if (bAttach)
		{
			if (itembase.iType == 7)
			{
				PlayerInventoryItem playerInventoryItem = new PlayerInventoryItem(17, obj._003C50_003AiInvSlot_003E, "", array[obj._003C50_003AiInvSlot_003E].Item.iItemTimeLimit, (Texture2D)array[obj._003C50_003AiInvSlot_003E].pIconImage, (sItemType)array[obj._003C50_003AiInvSlot_003E].Item.iItemType, array[obj._003C50_003AiInvSlot_003E].Item.iItemTableID, itembase.iOpt, mIsEquipped: false);
				playerInventoryItem.BankSlotID = obj._003C50_003AiStoreSlot_003E;
				playerInventoryItem.iTaros = iTaros;
				obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(playerInventoryItem);
				PlayerInventoryItem playerInventoryItem2 = obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CAttachStoreItem_003Ec__328<PlayerInventoryItem>);
				if (playerInventoryItem2.iOpt <= itembase.iOpt)
				{
					obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(playerInventoryItem2);
				}
				else
				{
					playerInventoryItem2.iOpt -= itembase.iOpt;
				}
			}
			else
			{
				PlayerInventoryItem playerInventoryItem3 = new PlayerInventoryItem(17, obj._003C50_003AiInvSlot_003E, "", array[obj._003C50_003AiInvSlot_003E].Item.iItemTimeLimit, (Texture2D)array[obj._003C50_003AiInvSlot_003E].pIconImage, (sItemType)array[obj._003C50_003AiInvSlot_003E].Item.iItemType, array[obj._003C50_003AiInvSlot_003E].Item.iItemTableID, itembase.iOpt, mIsEquipped: false);
				playerInventoryItem3.BankSlotID = obj._003C50_003AiStoreSlot_003E;
				playerInventoryItem3.iTaros = iTaros;
				obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(playerInventoryItem3);
				PlayerInventoryItem item = obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CAttachStoreItem_003Ec__329<PlayerInventoryItem>);
				obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(item);
			}
			return;
		}
		_ = 150;
		_003C_003Ec__CompilerGenerated331 obj2 = new _003C_003Ec__CompilerGenerated331();
		obj2._003C275_003Ascope50_003E = obj;
		obj2._003C275_003ATempStoreItem_003E = obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CAttachStoreItem_003Ec__330<PlayerInventoryItem>);
		if (obj2._003C275_003ATempStoreItem_003E.ItemType == sItemType.eItemType_General)
		{
			PlayerInventoryItem playerInventoryItem4 = obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj2._003CAttachStoreItem_003Ec__332<PlayerInventoryItem>);
			if (playerInventoryItem4 == null)
			{
				obj2._003C275_003ATempStoreItem_003E.iSlotType = 1;
				return;
			}
			playerInventoryItem4.iOpt += obj2._003C275_003ATempStoreItem_003E.iOpt;
			obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj2._003C275_003ATempStoreItem_003E);
		}
		else
		{
			PlayerInventoryItem playerInventoryItem5 = new PlayerInventoryItem(1, obj2._003C275_003ATempStoreItem_003E.SlotID, "", obj2._003C275_003ATempStoreItem_003E.iTimeLimit, obj2._003C275_003ATempStoreItem_003E.icon, obj2._003C275_003ATempStoreItem_003E.ItemType, obj2._003C275_003ATempStoreItem_003E.iID, obj2._003C275_003ATempStoreItem_003E.iOpt, mIsEquipped: false);
			playerInventoryItem5.BankSlotID = 0;
			obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(playerInventoryItem5);
			obj._003C50_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj2._003C275_003ATempStoreItem_003E);
		}
	}

	public bool DragButton(Rect position, GUIContent content, GUIStyle style, PlayerInventoryItem mPlayerInvItem, bool mIsDraggable, bool mIsDropTarget, sItemType mDropTargetType)
	{
		int controlID = GUIUtility.GetControlID(dragButtonHash, FocusType.Passive);
		switch (Event.current.GetTypeForControl(controlID))
		{
		case EventType.MouseDown:
			if (position.Contains(Event.current.mousePosition) && !DropZoomAnimating)
			{
				GUIUtility.hotControl = controlID;
				Event.current.Use();
				SoundUtil.ButtonSound();
			}
			return false;
		case EventType.MouseUp:
			if (mIsDropTarget && GUIUtility.hotControl == controlID && !DropZoomAnimating && Input.GetMouseButtonUp(0))
			{
				mClickItem = mPlayerInvItem;
				Logger.Log("Icon is clicked! " + mClickItem.iID + " " + mClickItem.ItemType);
				if (mClickItem != null && mClickItem.iID > 0)
				{
					if (mClickItem.iQuickSlot > 0 && mDropTargetType == sItemType.eItemType_Quick)
					{
						OneClickItem();
					}
					else
					{
						GUIMode invenMode = InvenMode;
						int iSlotType = mClickItem.iSlotType;
						Rect pos = new Rect(-1f, -1f, 0f, 0f);
						if (!PopupControll.Popup((int)invenMode, iSlotType, pos, 7, mClickItem, ownstatus, this))
						{
							if (mClickItem.ItemType == sItemType.eItemType_General)
							{
								eInout eInout2 = eInout.eIn;
								if (mClickItem.iSlotType != 1)
								{
									eInout2 = eInout.eOut;
								}
								cnEvent cnEvent2 = new cnEvent(1, 1);
								cnEvent.SendEvent(cnEvent2, 27, 0, mClickItem.iID);
								GeneralItemElement generalItemElement = (GeneralItemElement)cnEvent2[0];
								if (eInout2 == eInout.eIn && generalItemElement.m_iSellAble == 0)
								{
									cnSystemMessageManager.SendSystemMessageBox(gameObject, 109, "", "");
									return false;
								}
								PopupWindow(sWindowType.eWindowType_UseGen);
								ref Rect reference2 = ref rectDoUse;
								reference2 = new Rect(Screen.width / 2 - 100, Screen.height / 2 - 200, 200f, 400f);
							}
							else if (mClickItem.ItemType == sItemType.eItemType_Nano)
							{
								nanoMachine.OnNanoIconClicked(mClickItem, InvenMode);
								if (mClickItem.iOpt == -1)
								{
									PopupWindow(sWindowType.eWindowType_NextNano);
								}
								else
								{
									PopupWindow(sWindowType.eWindowType_Nano);
								}
							}
							AddCacuNum(-1);
						}
					}
				}
				mActiveDragItem = null;
				GUIUtility.hotControl = 0;
				Event.current.Use();
				return position.Contains(Event.current.mousePosition);
			}
			if (GUIUtility.hotControl == controlID && !DropZoomAnimating && Input.GetMouseButtonUp(1))
			{
				mClickItem = mPlayerInvItem;
				if (mClickItem != null && mClickItem.iID > 0)
				{
					OneClickItem();
				}
			}
			else if (position.Contains(Event.current.mousePosition) && !DropZoomAnimating && mActiveDragItem != null)
			{
				if (mPlayerInvItem != null)
				{
					Logger.Log("position.Contains(Event.current.mousePosition) " + mPlayerInvItem.iSlotType);
				}
				Vector2 guiPoint2 = new Vector2(position.x, position.y);
				Vector2 vector2 = GUIUtility.GUIToScreenPoint(guiPoint2);
				Rect mDropSlotRect = new Rect(vector2.x, vector2.y, position.width, position.height);
				if (mPlayerInvItem != null && mIsDropTarget)
				{
					switch ((eSlotType)mPlayerInvItem.iSlotType)
					{
					case eSlotType.eSlotType_Inventory:
						if (mDropTargetType == sItemType.eItemType_Quick)
						{
							PutItemInQuickSlot(mActiveDragItem, mPlayerInvItem.iQuickSlot, mDropSlotRect);
						}
						else
						{
							PutItemInEquipmentSlot(mActiveDragItem, mPlayerInvItem.SlotID, mDropSlotRect);
						}
						break;
					case eSlotType.eSlotType_Equip:
						PutItemInEquipSlot(mActiveDragItem, mDropTargetType, mDropSlotRect);
						break;
					case eSlotType.eSlotType_Bank:
						PutItemInBankSlot(mActiveDragItem, mPlayerInvItem.SlotID, mDropSlotRect);
						break;
					case eSlotType.eSlotType_Pc2pc:
						PutItemInPc2pcSlot(mActiveDragItem, mPlayerInvItem.SlotID, mDropSlotRect);
						break;
					case eSlotType.eSlotType_SendEmail:
						PutItemInEmailSlot(mActiveDragItem, mPlayerInvItem.SlotID, mDropSlotRect);
						break;
					case eSlotType.eSlotType_Quick:
						PutItemInQuickSlot(mActiveDragItem, mPlayerInvItem.SlotID, mDropSlotRect);
						break;
					case eSlotType.eSlotType_CombiLook:
					case eSlotType.eSlotType_CombiStat:
						PutItemInCombiSlot(mActiveDragItem, mPlayerInvItem.SlotID, mDropSlotRect, mPlayerInvItem.iSlotType);
						break;
					case eSlotType.eSlotType_Enchant:
					case eSlotType.eSlotType_WpnRaw:
					case eSlotType.eSlotType_ArmorRaw:
					case eSlotType.eSlotType_EnchantHelp1:
					case eSlotType.eSlotType_EnchantHelp2:
						PutItemInEnchantSlot(mActiveDragItem, mPlayerInvItem.SlotID, mDropSlotRect, mPlayerInvItem.iSlotType);
						break;
					}
				}
				else
				{
					Logger.Log("mDropTargetType " + mDropTargetType);
					switch (mDropTargetType)
					{
					case sItemType.eItemType_Trash:
						mClickItem = mActiveDragItem;
						SendDel();
						break;
					case sItemType.eItemType_CombiLookArea:
						Logger.Log("eItemType_CombiLookArea");
						if (mActiveDragItem.iSlotType != 19)
						{
							if (mActiveDragItem.iSlotType == 20)
							{
								PlayerInventoryItem mPlayerInvItem3 = DetachCombiItem(mActiveDragItem, 20);
								AttachCombiItem(mPlayerInvItem3, 19);
							}
							else if (mActiveDragItem.iSlotType == 0)
							{
								cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 260, "", "", (string[])null);
							}
							else
							{
								AttachCombiItem(mActiveDragItem, 19);
							}
						}
						break;
					case sItemType.eItemType_CombiStatArea:
						Logger.Log("eItemType_CombiStatArea");
						if (mActiveDragItem.iSlotType == 19)
						{
							PlayerInventoryItem mPlayerInvItem2 = DetachCombiItem(mActiveDragItem, 19);
							AttachCombiItem(mPlayerInvItem2, 20);
						}
						else if (mActiveDragItem.iSlotType != 20)
						{
							if (mActiveDragItem.iSlotType == 0)
							{
								cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 260, "", "", (string[])null);
							}
							else
							{
								AttachCombiItem(mActiveDragItem, 20);
							}
						}
						break;
					case sItemType.eItemType_Hammer:
						mClickItem = mActiveDragItem;
						SendHammer();
						break;
					}
				}
				PlayerInventoryItem playerInventoryItem = null;
				mPlayerInvItem = playerInventoryItem;
				mActiveDragItem = playerInventoryItem;
			}
			return false;
		case EventType.MouseDrag:
			if (GUIUtility.hotControl == controlID && mIsDraggable && !DropZoomAnimating)
			{
				mDraggedControlID = GUIUtility.hotControl;
				Vector2 guiPoint = new Vector2(position.x, position.y);
				Vector2 vector = GUIUtility.GUIToScreenPoint(guiPoint);
				ref Rect reference = ref mDraggedControlRect;
				reference = new Rect(vector.x, vector.y, position.width, position.height);
				mActiveDragItem = mPlayerInvItem;
				GUIUtility.hotControl = 0;
				Event.current.Use();
			}
			break;
		case EventType.Repaint:
			if (style != null)
			{
				if (mPlayerInvItem != null)
				{
					style.Draw(position, content, controlID);
				}
				else
				{
					style.Draw(position, content, controlID);
				}
			}
			return false;
		}
		return false;
	}

	public void VendorClickItem(PlayerInventoryItem item)
	{
		mClickItem = item;
		GUIMode invenMode = InvenMode;
		int iSlotType = item.iSlotType;
		Rect pos = new Rect(-1f, -1f, 0f, 0f);
		PopupControll.Popup((int)invenMode, iSlotType, pos, 2, item, ownstatus, this);
	}

	public void StoreClickItem(PlayerInventoryItem item)
	{
		mClickItem = item;
		GUIMode invenMode = InvenMode;
		int iSlotType = item.iSlotType;
		Rect pos = new Rect(-1f, -1f, 0f, 0f);
		PopupControll.Popup((int)invenMode, iSlotType, pos, 2, item, ownstatus, this, 1);
	}

	public void RenderTryOn(Rect ownposition)
	{
		AvatarUtil.DrawCamera(ownposition, cmTryOn);
	}

	public void RenderCharactor(Rect ownposition)
	{
		AvatarUtil.DrawCamera(ownposition, cmOwnAvatar);
	}

	public void RenderClothes(Rect nano1, Rect nano2, Rect nano3)
	{
		if (cmNano[0].gameObject.active)
		{
			AvatarUtil.DrawCamera(nano1, cmNano[0]);
		}
		if (cmNano[1].gameObject.active)
		{
			AvatarUtil.DrawCamera(nano2, cmNano[1]);
		}
		if (cmNano[2].gameObject.active)
		{
			AvatarUtil.DrawCamera(nano3, cmNano[2]);
		}
	}

	public void RenderNanoMachine(Rect nano1, Rect nano2, Rect nano3)
	{
		if (cmNano[0].gameObject.active)
		{
			AvatarUtil.DrawCamera(nano1, cmNano[0]);
		}
		if (cmNano[1].gameObject.active)
		{
			AvatarUtil.DrawCamera(nano2, cmNano[1]);
		}
		if (cmNano[2].gameObject.active)
		{
			AvatarUtil.DrawCamera(nano3, cmNano[2]);
		}
	}

	public void RenderVendorNpc(Rect rect)
	{
		AvatarUtil.DrawCamera(rect, cmNpc);
	}

	public void SetNpc(cnEvent recEvent)
	{
		Transform transform = (Transform)recEvent[0];
		if (transform == null)
		{
			Logger.Log("SetNpc null");
		}
		if (cmNpc == null)
		{
			Logger.Log("cmNpc null");
		}
		cnCharRenderCamera cnCharRenderCamera2 = cmNpc.GetComponent(typeof(cnCharRenderCamera)) as cnCharRenderCamera;
		if (cnCharRenderCamera2 == null)
		{
			Logger.Log("Npc cam null");
		}
		cnCharRenderCamera2.SetAvatar(transform);
		if (recEvent.GetCount() == 3)
		{
			cnCharRenderCamera2.Distance = (float)recEvent[1];
			cnCharRenderCamera2.fHeight = (float)recEvent[2];
		}
		recEvent.iReturn = 1;
	}

	private void DelestEmailItem()
	{
		ArrayList arrayList = new ArrayList();
		List<PlayerInventoryItem>.Enumerator enumerator = PlayerInventoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PlayerInventoryItem current = enumerator.Current;
				if (current.iSlotType == 14 || current.iSlotType == 15)
				{
					arrayList.Add(current);
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		foreach (PlayerInventoryItem item in arrayList)
		{
			PlayerInventoryList.Remove(item);
		}
	}

	public void SetEmailItem(cnEvent recEvent)
	{
		mailArr = (sItemBase[])recEvent[0];
		DelestEmailItem();
		if (mailArr == null)
		{
			return;
		}
		int num = 0;
		sItemBase[] array = mailArr;
		int num2 = array.Length;
		for (int i = 0; i < num2; i++)
		{
			sItemBase sItemBase2 = array[i];
			num++;
			if (sItemBase2.iID > 0)
			{
				PlayerInventoryList.Add(new PlayerInventoryItem(14, num, "", sItemBase2.iTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(sItemBase2.iType, sItemBase2.iID, sItemBase2.iOpt)), (sItemType)sItemBase2.iType, sItemBase2.iID, sItemBase2.iOpt, mIsEquipped: false));
			}
		}
		recEvent.iReturn = 1;
	}

	private void ReEmailItem()
	{
		Logger.Log("ReEmaillItem ");
		if (mailArr == null)
		{
			return;
		}
		int num = 0;
		sItemBase[] array = mailArr;
		int num2 = array.Length;
		for (int i = 0; i < num2; i++)
		{
			sItemBase sItemBase2 = array[i];
			num++;
			if (sItemBase2.iID > 0)
			{
				PlayerInventoryList.Add(new PlayerInventoryItem(14, num, "", sItemBase2.iTimeLimit, (Texture2D)AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(sItemBase2.iType, sItemBase2.iID, sItemBase2.iOpt)), (sItemType)sItemBase2.iType, sItemBase2.iID, sItemBase2.iOpt, mIsEquipped: false));
			}
		}
	}

	public void ReceiveNanoPacket(cnEvent myevent)
	{
		csSocketData csSocketData2 = (csSocketData)myevent[0];
		if (csSocketData2 != null)
		{
			switch (csSocketData2.GetPacketType())
			{
			case 822083622u:
			{
				nanoMachine.bGUIEnabled = true;
				cnEvent recEvent4 = new cnEvent();
				ReceivePopupExit(recEvent4);
				PlayerInventoryList.Clear();
				GetNanoSlot();
				NanoClothes();
				GetEquipSlot();
				cnEvent cnEvent4 = new cnEvent(2, 4, 29);
				cnEvent4[0] = 5;
				cnEvent.SendEvent(cnEvent4);
				break;
			}
			case 822083625u:
			{
				nanoMachine.bGUIEnabled = true;
				cnEvent recEvent3 = new cnEvent();
				ReceivePopupExit(recEvent3);
				PlayerInventoryList.Clear();
				GetNanoSlot();
				NanoClothes();
				GetEquipSlot();
				cnEvent cnEvent3 = new cnEvent(2, 4, 29);
				cnEvent3[0] = 5;
				cnEvent.SendEvent(cnEvent3);
				break;
			}
			case 822083669u:
			{
				nanoMachine.bGUIEnabled = true;
				cnEvent recEvent2 = new cnEvent();
				ReceivePopupExit(recEvent2);
				break;
			}
			case 822083623u:
			{
				nanoMachine.bGUIEnabled = true;
				cnEvent recEvent = new cnEvent();
				ReceivePopupExit(recEvent);
				PlayerInventoryList.Clear();
				GetNanoSlot();
				NanoClothes();
				GetEquipSlot();
				cnEvent cnEvent2 = new cnEvent(2, 4, 29);
				cnEvent2[0] = 5;
				cnEvent.SendEvent(cnEvent2);
				break;
			}
			}
		}
	}

	private void PutItemInCombiSlot(PlayerInventoryItem mPlayerInvItem, int mNewSlotID, Rect mDropSlotRect, int iSlotType)
	{
		_ = 151;
		_003C_003Ec__CompilerGenerated50 obj = new _003C_003Ec__CompilerGenerated50(this);
		obj._003C51_003AiSlotType_003E = iSlotType;
		obj._003C51_003AmNewSlotID_003E = mNewSlotID;
		if (mPlayerInvItem.iSlotType == 0)
		{
			cnSystemMessageManager.SendSystemMessageBox((GameObject)null, 260, "", "", (string[])null);
			return;
		}
		if (mPlayerInvItem.iSlotType == 19 && obj._003C51_003AiSlotType_003E == 20)
		{
			PlayerInventoryItem playerInventoryItem = obj._003C51_003A_003C_003ETHIS_003E.DetachCombiItem(mPlayerInvItem, 19);
			cnEvent cnEvent2 = new cnEvent(1, 1);
			PlayerInventoryItem playerInventoryItem2 = obj._003C51_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInCombiSlot_003Ec__333<PlayerInventoryItem>);
			obj._003C51_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
			obj._003C51_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
			Logger.Log("PutItemInCombiSlot");
			if (playerInventoryItem2 != null && playerInventoryItem2 == playerInventoryItem)
			{
				obj._003C51_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C51_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
			}
			else
			{
				obj._003C51_003A_003C_003ETHIS_003E.AttachCombiItem(playerInventoryItem, 20);
			}
			return;
		}
		if (mPlayerInvItem.iSlotType == 20 && obj._003C51_003AiSlotType_003E == 19)
		{
			PlayerInventoryItem playerInventoryItem3 = obj._003C51_003A_003C_003ETHIS_003E.DetachCombiItem(mPlayerInvItem, 20);
			cnEvent cnEvent3 = new cnEvent(1, 1);
			PlayerInventoryItem playerInventoryItem4 = obj._003C51_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInCombiSlot_003Ec__334<PlayerInventoryItem>);
			obj._003C51_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
			obj._003C51_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
			Logger.Log("PutItemInCombiSlot");
			if (playerInventoryItem4 != null && playerInventoryItem4 == playerInventoryItem3)
			{
				obj._003C51_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C51_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
			}
			else
			{
				obj._003C51_003A_003C_003ETHIS_003E.AttachCombiItem(playerInventoryItem3, 19);
			}
			return;
		}
		cnEvent cnEvent4 = new cnEvent(1, 1);
		PlayerInventoryItem playerInventoryItem5 = obj._003C51_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInCombiSlot_003Ec__335<PlayerInventoryItem>);
		obj._003C51_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
		obj._003C51_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
		Logger.Log("PutItemInCombiSlot");
		if (playerInventoryItem5 != null && playerInventoryItem5 == mPlayerInvItem)
		{
			obj._003C51_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C51_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
		}
		else if (obj._003C51_003AiSlotType_003E == 19)
		{
			obj._003C51_003A_003C_003ETHIS_003E.AttachCombiItem(mPlayerInvItem, 19);
		}
		else if (obj._003C51_003AiSlotType_003E == 20)
		{
			obj._003C51_003A_003C_003ETHIS_003E.AttachCombiItem(mPlayerInvItem, 20);
		}
	}

	public void AttachCombiItem(PlayerInventoryItem mPlayerInvItem, int iSlotType)
	{
		_ = 152;
		_003C_003Ec__CompilerGenerated51 obj = new _003C_003Ec__CompilerGenerated51(this);
		obj._003C52_003AiSlotType_003E = iSlotType;
		PlayerInventoryItem playerInventoryItem = obj._003C52_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CAttachCombiItem_003Ec__336<PlayerInventoryItem>);
		if (playerInventoryItem != null)
		{
			obj._003C52_003A_003C_003ETHIS_003E.DetachCombiItem(playerInventoryItem, obj._003C52_003AiSlotType_003E);
		}
		PlayerInventoryItem item = new PlayerInventoryItem(obj._003C52_003AiSlotType_003E, mPlayerInvItem.SlotID, "", mPlayerInvItem.iTimeLimit, mPlayerInvItem.icon, mPlayerInvItem.ItemType, mPlayerInvItem.iID, mPlayerInvItem.iOpt, mIsEquipped: false);
		obj._003C52_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(item);
		obj._003C52_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(mPlayerInvItem);
		cnEvent cnEvent2 = new cnEvent(2, 4, 4);
		cnEvent2[0] = 25;
		cnEvent2[1] = obj._003C52_003AiSlotType_003E;
		cnEvent2[2] = true;
		cnEvent.SendEvent(cnEvent2);
	}

	public PlayerInventoryItem DetachCombiItem(PlayerInventoryItem mPlayerInvItem, int iSlotType)
	{
		PlayerInventoryItem playerInventoryItem = new PlayerInventoryItem(1, mPlayerInvItem.SlotID, "", mPlayerInvItem.iTimeLimit, mPlayerInvItem.icon, mPlayerInvItem.ItemType, mPlayerInvItem.iID, mPlayerInvItem.iOpt, mIsEquipped: false);
		PlayerInventoryList.Add(playerInventoryItem);
		PlayerInventoryList.Remove(mPlayerInvItem);
		cnEvent cnEvent2 = new cnEvent(2, 4, 4);
		cnEvent2[0] = 25;
		cnEvent2[1] = iSlotType;
		cnEvent2[2] = false;
		cnEvent.SendEvent(cnEvent2);
		return playerInventoryItem;
	}

	public static void SetQuickitem(int islot, int id)
	{
		QuickItem[islot] = id;
		if (id > 0)
		{
			QuickInfo[islot].t = AvatarUtil.GetIconTexture(AvatarUtil.GetEquipIconElement(7, id, 1));
			cnEvent cnEvent2 = new cnEvent(5, 16, 7);
			cnEvent.SendEvent(cnEvent2, 1, 0, id, 7);
			int num = (int)cnEvent2[0];
			if (num == -1)
			{
				QuickInfo[islot].bEmpty = true;
			}
			else
			{
				QuickInfo[islot].bEmpty = false;
			}
		}
		else
		{
			QuickInfo[islot].t = null;
			QuickInfo[islot].bEmpty = false;
		}
	}

	public static void CheckUseQuickitem(int iID)
	{
		int num = 0;
		int[] quickItem = QuickItem;
		int num2 = quickItem.Length;
		for (int i = 0; i < num2; i++)
		{
			int num3 = quickItem[i];
			if (num3 > 0 && num3 == iID)
			{
				cnEvent cnEvent2 = new cnEvent(5, 16, 7);
				cnEvent.SendEvent(cnEvent2, 1, 0, iID, 7);
				int num4 = (int)cnEvent2[0];
				if (num4 == -1)
				{
					QuickInfo[num].bEmpty = true;
				}
			}
			num++;
		}
	}

	private void PutItemInEnchantSlot(PlayerInventoryItem mPlayerInvItem, int mNewSlotID, Rect mDropSlotRect, int iSlotType)
	{
		_ = 153;
		_003C_003Ec__CompilerGenerated52 obj = new _003C_003Ec__CompilerGenerated52(this);
		obj._003C53_003AiSlotType_003E = iSlotType;
		obj._003C53_003AmNewSlotID_003E = mNewSlotID;
		if (mPlayerInvItem.iSlotType != 21 && mPlayerInvItem.iSlotType != 22 && mPlayerInvItem.iSlotType != 23 && mPlayerInvItem.iSlotType != 24 && mPlayerInvItem.iSlotType != 25)
		{
			cnEvent cnEvent2 = new cnEvent(1, 1);
			PlayerInventoryItem playerInventoryItem = obj._003C53_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CPutItemInEnchantSlot_003Ec__337<PlayerInventoryItem>);
			obj._003C53_003A_003C_003ETHIS_003E.DropTargetPositon.x = mDropSlotRect.xMin;
			obj._003C53_003A_003C_003ETHIS_003E.DropTargetPositon.y = mDropSlotRect.yMin;
			Logger.Log("PutItemInEnchantiSlot");
			if (playerInventoryItem != null && playerInventoryItem == mPlayerInvItem)
			{
				obj._003C53_003A_003C_003ETHIS_003E.StartCoroutine(obj._003C53_003A_003C_003ETHIS_003E.DropZoom(0.3f, 1.25f, 1f, 0.4f, 0f));
			}
			else
			{
				obj._003C53_003A_003C_003ETHIS_003E.AttachEnchantItem(mPlayerInvItem, obj._003C53_003AiSlotType_003E);
			}
		}
	}

	public void AttachEnchantItem(PlayerInventoryItem mPlayerInvItem, int iSlotType)
	{
		_ = 154;
		_003C_003Ec__CompilerGenerated53 obj = new _003C_003Ec__CompilerGenerated53(this);
		obj._003C54_003AiSlotType_003E = iSlotType;
		if (obj._003C54_003AiSlotType_003E == 21)
		{
			if (mPlayerInvItem.ItemType != sItemType.eItemType_Hand && mPlayerInvItem.ItemType != sItemType.eItemType_UpperBody && mPlayerInvItem.ItemType != sItemType.eItemType_LowerBody && mPlayerInvItem.ItemType != sItemType.eItemType_Foot)
			{
				return;
			}
			PlayerInventoryItem playerInventoryItem = obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CAttachEnchantItem_003Ec__338<PlayerInventoryItem>);
			if (playerInventoryItem != null)
			{
				obj._003C54_003A_003C_003ETHIS_003E.DetachEnchantItem(playerInventoryItem, obj._003C54_003AiSlotType_003E);
			}
			PlayerInventoryItem item = new PlayerInventoryItem(obj._003C54_003AiSlotType_003E, mPlayerInvItem.SlotID, "", mPlayerInvItem.iTimeLimit, mPlayerInvItem.icon, mPlayerInvItem.ItemType, mPlayerInvItem.iID, mPlayerInvItem.iOpt, mIsEquipped: false);
			obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(item);
			obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(mPlayerInvItem);
		}
		else if (obj._003C54_003AiSlotType_003E == 22 || obj._003C54_003AiSlotType_003E == 23)
		{
			cnEvent cnEvent2 = new cnEvent(2, 3, 6);
			cnEvent.SendEvent(cnEvent2);
			if (!(bool)cnEvent2[0] || mPlayerInvItem.ItemType != sItemType.eItemType_General)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			if (obj._003C54_003AiSlotType_003E == 22)
			{
				cnEvent cnEvent3 = new cnEvent(2, 3, 4);
				cnEvent.SendEvent(cnEvent3);
				num2 = (int)cnEvent3[0];
				num = (int)cnEvent3[1];
			}
			else
			{
				cnEvent cnEvent4 = new cnEvent(2, 3, 5);
				cnEvent.SendEvent(cnEvent4);
				num2 = (int)cnEvent4[0];
				num = (int)cnEvent4[1];
			}
			if (num2 == 0 || mPlayerInvItem.iID != num2)
			{
				return;
			}
			PlayerInventoryItem playerInventoryItem2 = obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CAttachEnchantItem_003Ec__339<PlayerInventoryItem>);
			if (playerInventoryItem2 != null)
			{
				obj._003C54_003A_003C_003ETHIS_003E.DetachEnchantItem(playerInventoryItem2, obj._003C54_003AiSlotType_003E);
			}
			if (mPlayerInvItem.iOpt > num)
			{
				PlayerInventoryItem item2 = new PlayerInventoryItem(obj._003C54_003AiSlotType_003E, mPlayerInvItem.SlotID, "", mPlayerInvItem.iTimeLimit, mPlayerInvItem.icon, mPlayerInvItem.ItemType, mPlayerInvItem.iID, num, mIsEquipped: false);
				obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(item2);
				mPlayerInvItem.iOpt -= num;
			}
			else
			{
				PlayerInventoryItem item3 = new PlayerInventoryItem(obj._003C54_003AiSlotType_003E, mPlayerInvItem.SlotID, "", mPlayerInvItem.iTimeLimit, mPlayerInvItem.icon, mPlayerInvItem.ItemType, mPlayerInvItem.iID, mPlayerInvItem.iOpt, mIsEquipped: false);
				obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(item3);
				obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(mPlayerInvItem);
			}
		}
		else
		{
			cnEvent cnEvent5 = new cnEvent(2, 3, 6);
			cnEvent.SendEvent(cnEvent5);
			if (!(bool)cnEvent5[0] || mPlayerInvItem.ItemType != sItemType.eItemType_General)
			{
				return;
			}
			int num3 = 0;
			int num4 = 0;
			cnEvent cnEvent6 = new cnEvent(2, 3, 7);
			cnEvent.SendEvent(cnEvent6);
			num3 = (int)cnEvent6[0];
			num4 = (int)cnEvent6[1];
			if (obj._003C54_003AiSlotType_003E == 24)
			{
				if (mPlayerInvItem.iID == num3)
				{
					return;
				}
			}
			else if (obj._003C54_003AiSlotType_003E == 25 && mPlayerInvItem.iID == num4)
			{
				return;
			}
			PlayerInventoryItem playerInventoryItem3 = obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CAttachEnchantItem_003Ec__340<PlayerInventoryItem>);
			if (playerInventoryItem3 != null)
			{
				obj._003C54_003A_003C_003ETHIS_003E.DetachEnchantItem(playerInventoryItem3, obj._003C54_003AiSlotType_003E);
			}
			PlayerInventoryItem item4 = new PlayerInventoryItem(obj._003C54_003AiSlotType_003E, mPlayerInvItem.SlotID, "", mPlayerInvItem.iTimeLimit, mPlayerInvItem.icon, mPlayerInvItem.ItemType, mPlayerInvItem.iID, mPlayerInvItem.iOpt, mIsEquipped: false);
			obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(item4);
			obj._003C54_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(mPlayerInvItem);
		}
		cnEvent cnEvent7 = new cnEvent(2, 4, 3);
		cnEvent7[0] = 29;
		cnEvent7[1] = obj._003C54_003AiSlotType_003E;
		cnEvent7[2] = true;
		cnEvent.SendEvent(cnEvent7);
	}

	public void DetachEnchantItem(PlayerInventoryItem mPlayerInvItem, int iSlotType)
	{
		_ = 155;
		_003C_003Ec__CompilerGenerated54 obj = new _003C_003Ec__CompilerGenerated54(this);
		obj._003C55_003AmPlayerInvItem_003E = mPlayerInvItem;
		switch (iSlotType)
		{
		case 21:
		{
			PlayerInventoryItem item3 = new PlayerInventoryItem(1, obj._003C55_003AmPlayerInvItem_003E.SlotID, "", obj._003C55_003AmPlayerInvItem_003E.iTimeLimit, obj._003C55_003AmPlayerInvItem_003E.icon, obj._003C55_003AmPlayerInvItem_003E.ItemType, obj._003C55_003AmPlayerInvItem_003E.iID, obj._003C55_003AmPlayerInvItem_003E.iOpt, mIsEquipped: false);
			obj._003C55_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(item3);
			obj._003C55_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj._003C55_003AmPlayerInvItem_003E);
			break;
		}
		case 22:
		case 23:
		{
			PlayerInventoryItem playerInventoryItem = obj._003C55_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CDetachEnchantItem_003Ec__341<PlayerInventoryItem>);
			if (playerInventoryItem == null)
			{
				PlayerInventoryItem item2 = new PlayerInventoryItem(1, obj._003C55_003AmPlayerInvItem_003E.SlotID, "", obj._003C55_003AmPlayerInvItem_003E.iTimeLimit, obj._003C55_003AmPlayerInvItem_003E.icon, obj._003C55_003AmPlayerInvItem_003E.ItemType, obj._003C55_003AmPlayerInvItem_003E.iID, obj._003C55_003AmPlayerInvItem_003E.iOpt, mIsEquipped: false);
				obj._003C55_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(item2);
			}
			else
			{
				playerInventoryItem.iOpt += obj._003C55_003AmPlayerInvItem_003E.iOpt;
			}
			obj._003C55_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj._003C55_003AmPlayerInvItem_003E);
			break;
		}
		default:
		{
			PlayerInventoryItem item = new PlayerInventoryItem(1, obj._003C55_003AmPlayerInvItem_003E.SlotID, "", obj._003C55_003AmPlayerInvItem_003E.iTimeLimit, obj._003C55_003AmPlayerInvItem_003E.icon, obj._003C55_003AmPlayerInvItem_003E.ItemType, obj._003C55_003AmPlayerInvItem_003E.iID, obj._003C55_003AmPlayerInvItem_003E.iOpt, mIsEquipped: false);
			obj._003C55_003A_003C_003ETHIS_003E.PlayerInventoryList.Add(item);
			obj._003C55_003A_003C_003ETHIS_003E.PlayerInventoryList.Remove(obj._003C55_003AmPlayerInvItem_003E);
			break;
		}
		}
		cnEvent cnEvent2 = new cnEvent(2, 4, 3);
		cnEvent2[0] = 29;
		cnEvent2[1] = iSlotType;
		cnEvent2[2] = false;
		cnEvent.SendEvent(cnEvent2);
	}

	public bool EnableEquipCombi(int iItemType, int iID, int iOpt)
	{
		int num = 0;
		if (iItemType >= 7 && iItemType != 10)
		{
			return false;
		}
		switch (iItemType)
		{
		case 0:
			num = 25;
			break;
		case 1:
			num = 23;
			break;
		case 2:
			num = 22;
			break;
		case 3:
			num = 24;
			break;
		case 4:
			num = 20;
			break;
		case 5:
			num = 19;
			break;
		case 6:
			num = 17;
			break;
		case 10:
			num = 26;
			break;
		}
		int num2 = (iOpt >> 16) & 0xFFFF;
		cnEvent cnEvent2;
		if (localized.combine == eCombine.eUse && num2 > 0)
		{
			cnEvent2 = new cnEvent(1, 0);
			cnEvent.SendEvent(cnEvent2, num);
			EquipmentItemTableScript equipmentItemTableScript = (EquipmentItemTableScript)cnEvent2[0];
			ItemElement itemElement = (ItemElement)equipmentItemTableScript.GetAt(0, iID);
			ItemElement itemElement2 = (ItemElement)equipmentItemTableScript.GetAt(0, num2);
			if (baseStatus.iLevel < itemElement.m_iMinReqLev || (itemElement2.m_iMentor > 0 && itemElement2.m_iMentor != ownstatus.iGuide))
			{
				return false;
			}
			return true;
		}
		cnEvent2 = new cnEvent(1, 0);
		cnEvent.SendEvent(cnEvent2, num);
		EquipmentItemTableScript equipmentItemTableScript2 = (EquipmentItemTableScript)cnEvent2[0];
		ItemElement itemElement3 = (ItemElement)equipmentItemTableScript2.GetAt(0, iID);
		if (baseStatus.iLevel < itemElement3.m_iMinReqLev || (itemElement3.m_iMentor > 0 && itemElement3.m_iMentor != ownstatus.iGuide))
		{
			return false;
		}
		return true;
	}

	private void ReceiveCheckVehicleFirstuse(cnEvent myevent)
	{
		_ = 156;
		_003C_003Ec__CompilerGenerated55 obj = new _003C_003Ec__CompilerGenerated55(this);
		PlayerInventoryItem playerInventoryItem = obj._003C56_003A_003C_003ETHIS_003E.PlayerInventoryList.Find(obj._003CReceiveCheckVehicleFirstuse_003Ec__342<PlayerInventoryItem>);
		if (playerInventoryItem != null)
		{
			cnFirstUseSysManager.CheckCondition(65);
		}
	}
}
