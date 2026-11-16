using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class AssetData
{
	public enum Source
	{
		XDB,
		XDT
	}

	public struct FieldType
	{
		public const byte INT = 1;

		public const byte FLOAT = 2;

		public const byte STRING = 3;

		public const byte WSTRING = 4;

		private byte _0024PRIVATE_0024;
	}

	private enum ValueDefines
	{
		INT = 1,
		FLOAT,
		STRING,
		WSTRING
	}

	public class TempData
	{
		public ArrayList DataField = new ArrayList();

		public object this[int index]
		{
			get
			{
				return DataField[index];
			}
			set
			{
				if (DataField.Count <= index)
				{
					DataField.Add(value);
				}
				else
				{
					DataField[index] = value;
				}
			}
		}

		public int GetCount()
		{
			return DataField.Count;
		}
	}

	public class Reader
	{
		public int m_iFieldSize;

		public int m_iTableSize;

		public byte[] m_FieldTypeArray;

		public string[] m_FieldNameArray;

		public int m_iTableVersion;

		public ArrayList m_TableData = new ArrayList();

		public TempData this[int index]
		{
			get
			{
				return (TempData)m_TableData[index];
			}
			set
			{
				if (m_TableData.Count <= index)
				{
					m_TableData.Add(value);
				}
				else
				{
					m_TableData[index] = value;
				}
			}
		}

		public virtual void LoadTableData(BinaryReader data)
		{
			TempData tempData = new TempData();
			for (int i = 0; i < m_iFieldSize; i++)
			{
				switch ((ValueDefines)m_FieldTypeArray[i])
				{
				case ValueDefines.INT:
				{
					int num3 = data.ReadInt32();
					tempData.DataField.Add(num3);
					break;
				}
				case ValueDefines.FLOAT:
				{
					float num2 = data.ReadSingle();
					tempData.DataField.Add(num2);
					break;
				}
				case ValueDefines.STRING:
				{
					int num4 = data.ReadInt32();
					if (num4 == 0)
					{
						tempData.DataField.Add("null");
						break;
					}
					byte[] array2 = new byte[num4];
					array2 = data.ReadBytes(num4);
					Encoding encoding = Encoding.Default;
					string value2 = encoding.GetString(array2);
					tempData.DataField.Add(value2);
					break;
				}
				case ValueDefines.WSTRING:
				{
					int num = data.ReadInt32();
					if (num == 0)
					{
						tempData.DataField.Add("null");
						break;
					}
					byte[] array = new byte[num * 2];
					array = data.ReadBytes(num * 2);
					Encoding unicode = Encoding.Unicode;
					string value = unicode.GetString(array);
					tempData.DataField.Add(value);
					break;
				}
				}
			}
			m_TableData.Add(tempData);
		}

		public bool LoadFile(XDB xdb, string tableName)
		{
			MemoryStream input = xdb.ToMemoryStream(tableName);
			BinaryReader data = new BinaryReader(input);
			return LoadFromReader(ref data);
		}

		public bool LoadFile(XDT xdt, string filename)
		{
			FileStream fileStream = new FileStream(filename, FileMode.OpenOrCreate, FileAccess.Read);
			if (fileStream == null)
			{
				return false;
			}
			BinaryReader data = new BinaryReader(fileStream);
			return LoadFromReader(ref data);
		}

		public bool LoadFromReader(ref BinaryReader data)
		{
			m_TableData.Clear();
			int[] array = new int[6];
			data.ReadBytes(32);
			int num = data.ReadInt32();
			m_iTableVersion = data.ReadInt32();
			for (int i = 0; i < 6; i++)
			{
				array[i] = data.ReadInt32();
			}
			if (num <= 2)
			{
				return false;
			}
			m_iFieldSize = data.ReadInt32();
			m_FieldTypeArray = new byte[m_iFieldSize];
			m_FieldTypeArray = data.ReadBytes(m_iFieldSize);
			m_iTableSize = data.ReadInt32();
			for (int j = 0; j < m_iTableSize; j++)
			{
				LoadTableData(data);
			}
			m_FieldNameArray = new string[m_iFieldSize];
			for (int k = 0; k < m_iFieldSize; k++)
			{
				switch ((ValueDefines)m_FieldTypeArray[k])
				{
				case ValueDefines.INT:
					m_FieldNameArray[k] = "int";
					break;
				case ValueDefines.FLOAT:
					m_FieldNameArray[k] = "float";
					break;
				case ValueDefines.STRING:
					m_FieldNameArray[k] = "string";
					break;
				case ValueDefines.WSTRING:
					m_FieldNameArray[k] = "wstring";
					break;
				}
			}
			data.Close();
			return true;
		}
	}

	private string[] SourceName = new string[158]
	{
		"1stChatTable", "2ndChatTable", "3rdChatTable", "AITable", "AvatarGrowTable", "AvatarTable", "BarkerTable", "ChatString", "ChatTable", "ChestChangeTable",
		"ChestIconTable", "ClassIcon", "ClassSkill_BuffEffect", "ClassSkill_Charging", "ClassSkill_Icon", "ClassSkill_Manager", "ClassSkill_Skill", "ClassSkill_Sound", "ClassSkill_String", "ClassString",
		"ClassType", "ClassTable", "ClassWpnType", "CombatAggroTable", "CombatConstantsTable", "CombiningTable", "Condition_Character", "CutSceneText", "Description", "DescriptionString",
		"DescriptionTable", "EmoteLink", "EmoteTable", "EmoteTexture", "EnchantStuffItem", "EnchantTable", "FilterTable", "FirstNameTable", "FirstUseString", "FirstUseTable",
		"FreeZoneTable", "GroupConstantsTable", "GuideStringTable", "GuideTable", "HelpString", "HelpTable", "InstanceTable", "ItemBackIcon", "ItemBackMesh", "ItemBackSound",
		"ItemBackString", "ItemBackTable", "ItemChestString", "ItemChestTable", "ItemCreationTable", "ItemDropTable", "ItemFaceIcon", "ItemFaceMesh", "ItemFaceSound", "ItemFaceString",
		"ItemFaceTable", "ItemGeneralIcon", "ItemGeneralString", "ItemGeneralTable", "ItemGlassIcon", "ItemGlassMesh", "ItemGlassSound", "ItemGlassString", "ItemGlassTable", "ItemHatIcon",
		"ItemHatMesh", "ItemHatSound", "ItemHatString", "ItemHatTable", "ItemHeadIcon", "ItemHeadMesh", "ItemHeadSound", "ItemHeadString", "ItemHeadTable", "ItemPantsIcon",
		"ItemPantsMesh", "ItemPantsSound", "ItemPantsString", "ItemPantsTable", "ItemQuestIcon", "ItemQuestString", "ItemQuestTable", "ItemShirtIcon", "ItemShirtMesh", "ItemShirtSound",
		"ItemShirtString", "ItemShirtTable", "ItemShoesIcon", "ItemShoesMesh", "ItemShoesSound", "ItemShoesString", "ItemShoesTable", "ItemSkillBookIcon", "ItemSkillBookString", "ItemSkillBookTable",
		"ItemVehicleIcon", "ItemVehicleMesh", "ItemVehicleSound", "ItemVehicleString", "ItemVehicleTable", "ItemWpnIcon", "ItemWpnMesh", "ItemWpnSound", "ItemWpnString", "ItemWpnTable",
		"Journal_ID", "LastNameTable", "LVDiffRevise", "M", "MiddleNameTable", "MissionField", "MissionStringTable", "Mob", "NamefilterTable", "NameString",
		"Nano", "NanoIcon", "NanoMesh", "NanoString", "NanoTable", "NanoTuneIcon", "NanoTuneString", "NanoTuneTable", "NpcGroup", "NpcIcon",
		"NpcMesh", "NpcString", "NpcTable", "Reward", "RulesString", "RulesTable", "ServiceString", "ShinyMesh", "ShinyString", "ShinyTable",
		"SkillBuffEffect", "SkillConstantsTable", "SkillIcon", "SkillString", "SkillTable", "StatusTable", "SystemMessage", "TransIcon", "TransportationMesh", "TransportationTable",
		"TransportationWarpString", "TransportationWyvernString", "UnfilterTable", "VendorTable", "WarpLocationTable", "WarpTable", "WyvernLocationTable", "XComTable"
	};

	public string[] Table => SourceName;

	public string[] FileName => SourceName;

	public static XdtTableScript GetTableScript()
	{
		XdtTableScript result = null;
		if (BaseOptions.IsBuild)
		{
			Debug.Log("Table script creation @build");
			if (BuildOptions.AssetDataSrc == Source.XDB)
			{
				result = XDB.LoadData();
			}
			else
			{
				if (BuildOptions.AssetDataSrc != Source.XDT)
				{
					throw new Exception("Unhandled BuildOption.AssetDataSrc.");
				}
				result = XDT.LoadData();
			}
		}
		else if (BaseOptions.IsRuntime)
		{
			Debug.LogWarning("FIXME: Table script creation @runtime ... does this make sense?");
			if (BuildOptions.AssetDataSrc == Source.XDB)
			{
				result = XDB.LoadData();
			}
			else
			{
				if (BuildOptions.AssetDataSrc != Source.XDT)
				{
					throw new Exception("Unhandled BuildOption.AssetDataSrc.");
				}
				result = XDT.LoadData();
			}
		}
		return result;
	}

	protected static XdtTableScript LoadData(SortedDictionary<string, Reader> xdtlist)
	{
		XdtTableScript xdtTableScript = ScriptableObject.CreateInstance<XdtTableScript>();
		xdtTableScript.m_pNpcTable = new NpcTableScript();
		CreateNpc(xdtTableScript.m_pNpcTable, xdtlist["NpcTable"], xdtlist["NpcString"], xdtlist["NpcIcon"], xdtlist["BarkerTable"], xdtlist["NpcMesh"], xdtlist["NpcGroup"], xdtlist["ServiceString"]);
		xdtTableScript.m_pBackItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pBackItemTable, xdtlist["ItemBackTable"], xdtlist["ItemBackString"], xdtlist["ItemBackIcon"], xdtlist["ItemBackSound"], xdtlist["ItemBackMesh"]);
		xdtTableScript.m_pFaceItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pFaceItemTable, xdtlist["ItemFaceTable"], xdtlist["ItemFaceString"], xdtlist["ItemFaceIcon"], xdtlist["ItemFaceSound"], xdtlist["ItemFaceMesh"]);
		xdtTableScript.m_pGlassItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pGlassItemTable, xdtlist["ItemGlassTable"], xdtlist["ItemGlassString"], xdtlist["ItemGlassIcon"], xdtlist["ItemGlassSound"], xdtlist["ItemGlassMesh"]);
		xdtTableScript.m_pHatItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pHatItemTable, xdtlist["ItemHatTable"], xdtlist["ItemHatString"], xdtlist["ItemHatIcon"], xdtlist["ItemHatSound"], xdtlist["ItemHatMesh"]);
		xdtTableScript.m_pHeadItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pHeadItemTable, xdtlist["ItemHeadTable"], xdtlist["ItemHeadString"], xdtlist["ItemHeadIcon"], xdtlist["ItemHeadSound"], xdtlist["ItemHeadMesh"]);
		xdtTableScript.m_pPantsItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pPantsItemTable, xdtlist["ItemPantsTable"], xdtlist["ItemPantsString"], xdtlist["ItemPantsIcon"], xdtlist["ItemPantsSound"], xdtlist["ItemPantsMesh"]);
		xdtTableScript.m_pShirtsItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pShirtsItemTable, xdtlist["ItemShirtTable"], xdtlist["ItemShirtString"], xdtlist["ItemShirtIcon"], xdtlist["ItemShirtSound"], xdtlist["ItemShirtMesh"]);
		xdtTableScript.m_pShoesItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pShoesItemTable, xdtlist["ItemShoesTable"], xdtlist["ItemShoesString"], xdtlist["ItemShoesIcon"], xdtlist["ItemShoesSound"], xdtlist["ItemShoesMesh"]);
		xdtTableScript.m_pWeaponItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pWeaponItemTable, xdtlist["ItemWpnTable"], xdtlist["ItemWpnString"], xdtlist["ItemWpnIcon"], xdtlist["ItemWpnSound"], xdtlist["ItemWpnMesh"]);
		xdtTableScript.m_pVehicleItemTable = new EquipmentItemTableScript();
		CreateEquipTable(xdtTableScript.m_pVehicleItemTable, xdtlist["ItemVehicleTable"], xdtlist["ItemVehicleString"], xdtlist["ItemVehicleIcon"], xdtlist["ItemVehicleSound"], xdtlist["ItemVehicleMesh"]);
		xdtTableScript.m_pNameTable = new NameTableScript();
		CreateNameTable(xdtTableScript.m_pNameTable, xdtlist["FirstNameTable"], xdtlist["MiddleNameTable"], xdtlist["LastNameTable"]);
		xdtTableScript.m_pChatTable = new ChatTableScript();
		CreateChatTable(xdtTableScript.m_pChatTable, xdtlist["1stChatTable"], xdtlist["2ndChatTable"], xdtlist["3rdChatTable"], xdtlist["ChatTable"], xdtlist["ChatString"], xdtlist["ClassTable"], xdtlist["EmoteLink"]);
		xdtTableScript.m_pAvatarTable = new AvatarTableScript();
		CreateAvatarTable(xdtTableScript.m_pAvatarTable, xdtlist["AvatarTable"], xdtlist["AvatarGrowTable"]);
		xdtTableScript.m_pEmoteTable = new EmoteTableScript();
		CreateEmoteTable(xdtTableScript.m_pEmoteTable, xdtlist["EmoteTable"], xdtlist["EmoteTexture"]);
		xdtTableScript.m_pGeneralItemTable = new GeneralItemTableScript();
		CreateGeneralItemTable(xdtTableScript.m_pGeneralItemTable, xdtlist["ItemGeneralTable"], xdtlist["ItemGeneralString"], xdtlist["ItemGeneralIcon"]);
		xdtTableScript.m_pChestItemTable = new ChestItemTableScript();
		CreateChestItemTable(xdtTableScript.m_pChestItemTable, xdtlist["ItemChestTable"], xdtlist["ItemChestString"], xdtlist["ChestIconTable"]);
		xdtTableScript.m_pQuestItemTable = new QuestItemTableScript();
		CreateQuestItemTable(xdtTableScript.m_pQuestItemTable, xdtlist["ItemQuestTable"], xdtlist["ItemQuestString"], xdtlist["ItemQuestIcon"]);
		xdtTableScript.m_pAnimationTable = new AnimationTableScript();
		CreateAnimationTable(xdtTableScript.m_pAnimationTable, xdtlist["M"], xdtlist["Mob"], xdtlist["Nano"]);
		xdtTableScript.m_pGuideTable = new GuideTableScript();
		CreateGuideTable(xdtTableScript.m_pGuideTable, xdtlist["GuideTable"], xdtlist["GuideStringTable"]);
		xdtTableScript.m_pInstanceTable = new InstanceTableScript();
		CreateInstanceTable(xdtTableScript.m_pInstanceTable, xdtlist["InstanceTable"], xdtlist["WarpTable"], xdtlist["NameString"]);
		xdtTableScript.m_pMessageTable = new MessageTableScript();
		CreateMessageTable(xdtTableScript.m_pMessageTable, xdtlist["SystemMessage"]);
		xdtTableScript.m_pMissionTable = new MissionTableScript();
		CreateMissionTable(xdtTableScript.m_pMissionTable, xdtlist["MissionField"], xdtlist["MissionStringTable"], xdtlist["Journal_ID"], xdtlist["Reward"]);
		xdtTableScript.m_pNanoTable = new NanoTableScript();
		CreateNanoTable(xdtTableScript.m_pNanoTable, xdtlist["NanoTable"], xdtlist["NanoString"], xdtlist["NanoMesh"], xdtlist["NanoIcon"], xdtlist["NanoTuneTable"], xdtlist["NanoTuneString"], xdtlist["NanoTuneIcon"]);
		xdtTableScript.m_pShinyTable = new ShinyTableScript();
		CreateShinyTable(xdtTableScript.m_pShinyTable, xdtlist["ShinyTable"], xdtlist["ShinyMesh"], xdtlist["ShinyString"]);
		xdtTableScript.m_pSkillTable = new SkillTableScript();
		CreateSkillTable(xdtTableScript.m_pSkillTable, xdtlist["SkillTable"], xdtlist["SkillIcon"], xdtlist["SkillBuffEffect"], xdtlist["SkillString"]);
		xdtTableScript.m_pConditionTable = new StatusTableScript();
		CreateStatusTable(xdtTableScript.m_pConditionTable, xdtlist["StatusTable"]);
		xdtTableScript.m_pTransportationTable = new TransportationTableScript();
		CreateTransportTable(xdtTableScript.m_pTransportationTable, xdtlist["TransportationTable"], xdtlist["TransportationMesh"], xdtlist["WarpLocationTable"], xdtlist["TransportationWarpString"], xdtlist["WyvernLocationTable"], xdtlist["TransportationWyvernString"], xdtlist["TransIcon"]);
		xdtTableScript.m_pVendorTable = new VendorTableScript();
		CreateVendorTable(xdtTableScript.m_pVendorTable, xdtlist["VendorTable"]);
		xdtTableScript.m_pXComTable = new XComTableScript();
		CreateXcomTable(xdtTableScript.m_pXComTable, xdtlist["XComTable"]);
		xdtTableScript.m_pCreationItemTable = new CreationItemTableScript();
		CreateCreationItemTable(xdtTableScript.m_pCreationItemTable, xdtlist["ItemCreationTable"]);
		xdtTableScript.m_pFirstUseTable = new FirstUseTableScript();
		CreateFirstUseTable(xdtTableScript.m_pFirstUseTable, xdtlist["FirstUseTable"], xdtlist["FirstUseString"]);
		xdtTableScript.m_pRulesTable = new RulesTableScript();
		CreateRulesTable(xdtTableScript.m_pRulesTable, xdtlist["RulesTable"], xdtlist["RulesString"]);
		xdtTableScript.m_pHelpTable = new HelpTableScript();
		CreateHelpTable(xdtTableScript.m_pHelpTable, xdtlist["HelpTable"], xdtlist["HelpString"], xdtlist["DescriptionTable"], xdtlist["Description"], xdtlist["DescriptionString"]);
		xdtTableScript.m_pCutSceneTable = new CutSceneTableScript();
		CutSceneTable(xdtTableScript.m_pCutSceneTable, xdtlist["CutSceneText"]);
		xdtTableScript.m_pCombiningTable = new CombiningTableScript();
		CreateCombiningTable(xdtTableScript.m_pCombiningTable, xdtlist["CombiningTable"]);
		xdtTableScript.m_pFilterTable = new FilterTableScript();
		CreateFilterTable(xdtTableScript.m_pFilterTable, xdtlist["UnfilterTable"], xdtlist["FilterTable"], xdtlist["NamefilterTable"]);
		xdtTableScript.m_pClassTable = new ClassTableScript();
		CreateClassTable(xdtTableScript.m_pClassTable, xdtlist["ClassType"], xdtlist["ClassString"], xdtlist["ClassWpnType"], xdtlist["ClassIcon"]);
		xdtTableScript.m_pEnchantTable = new EnchantTableScript();
		CreateEnchantTable(xdtTableScript.m_pEnchantTable, xdtlist["EnchantTable"]);
		xdtTableScript.m_pClassSkillTable = new ClassSkillTableScript();
		CreateClassSkillTable(xdtTableScript.m_pClassSkillTable, xdtlist["ClassSkill_Charging"], xdtlist["ClassSkill_Manager"], xdtlist["ClassSkill_Skill"], xdtlist["ClassSkill_String"], xdtlist["ClassSkill_BuffEffect"], xdtlist["ClassSkill_Icon"], xdtlist["ClassSkill_Sound"], xdtlist["Condition_Character"]);
		xdtTableScript.m_pSkillBookTable = new SkillBookTableScript();
		CreateSkillBookTable(xdtTableScript.m_pSkillBookTable, xdtlist["ItemSkillBookTable"], xdtlist["ItemSkillBookString"], xdtlist["ItemSkillBookIcon"]);
		return xdtTableScript;
	}

	private static void CreateTransportTable(TransportationTableScript script, Reader bus, Reader busmesh, Reader warp, Reader warpstring, Reader broomstick, Reader broomstickstring, Reader icon)
	{
		script.m_pTransportationData = new TransportationElement[bus.m_iTableSize + 1];
		for (int i = 0; i < bus.m_iTableSize; i++)
		{
			int num = 0;
			TransportationElement transportationElement = new TransportationElement();
			transportationElement.m_iVehicleID = (int)bus[i][num++];
			transportationElement.m_iNPCID = (int)bus[i][num++];
			transportationElement.m_iLocalString = (int)bus[i][num++];
			transportationElement.m_iMoveType = (int)bus[i][num++];
			transportationElement.m_iStartLocation = (int)bus[i][num++];
			transportationElement.m_iEndLocation = (int)bus[i][num++];
			transportationElement.m_iCost = (int)bus[i][num++];
			transportationElement.m_iSpeed = (int)bus[i][num++];
			transportationElement.m_iMesh = (int)bus[i][num++];
			transportationElement.m_iSound = (int)bus[i][num++];
			transportationElement.m_iRouteNum = (int)bus[i][num++];
			script.m_pTransportationData[i + 1] = transportationElement;
		}
		script.m_pTransportationMeshData = new MeshNameElement[busmesh.m_iTableSize + 1];
		for (int j = 0; j < busmesh.m_iTableSize; j++)
		{
			int num2 = 0;
			MeshNameElement meshNameElement = new MeshNameElement();
			meshNameElement.m_pstrMMeshModelString = (string)busmesh[j][num2++];
			if (busmesh.m_iTableVersion == 1)
			{
				script.m_pTransportationMeshData[j + 1] = meshNameElement;
				continue;
			}
			meshNameElement.m_pstrMTextureString = (string)busmesh[j][num2++];
			meshNameElement.m_pstrMTextureString2 = (string)busmesh[j][num2++];
			meshNameElement.m_pstrFMeshModelString = (string)busmesh[j][num2++];
			meshNameElement.m_pstrFTextureString = (string)busmesh[j][num2++];
			meshNameElement.m_pstrFTextureString2 = (string)busmesh[j][num2++];
			script.m_pTransportationMeshData[j + 1] = meshNameElement;
		}
		script.m_pTransportationWarpLocation = new TransportLocationElement[warp.m_iTableSize + 1];
		for (int k = 0; k < warp.m_iTableSize; k++)
		{
			int num3 = 0;
			TransportLocationElement transportLocationElement = new TransportLocationElement();
			transportLocationElement.m_iLocationID = (int)warp[k][num3++];
			transportLocationElement.m_iNPCID = (int)warp[k][num3++];
			transportLocationElement.m_iXpos = (int)warp[k][num3++];
			transportLocationElement.m_iYpos = (int)warp[k][num3++];
			transportLocationElement.m_iZpos = (int)warp[k][num3++];
			transportLocationElement.m_iIcon = (int)warp[k][num3++];
			if (warp.m_iTableVersion >= 3)
			{
				transportLocationElement.m_iZone = (int)warp[k][num3++];
			}
			script.m_pTransportationWarpLocation[k + 1] = transportLocationElement;
		}
		script.m_pTransportationWarpString = new TransportationStringElement[warpstring.m_iTableSize + 1];
		for (int l = 0; l < warpstring.m_iTableSize; l++)
		{
			int num4 = 0;
			TransportationStringElement transportationStringElement = new TransportationStringElement();
			transportationStringElement.m_pstrLocationName = (string)warpstring[l][num4++];
			transportationStringElement.m_pstrLocationInfo = (string)warpstring[l][num4++];
			script.m_pTransportationWarpString[l + 1] = transportationStringElement;
		}
		script.m_pBroomstickLocation = new TransportLocationElement[broomstick.m_iTableSize + 1];
		for (int m = 0; m < broomstick.m_iTableSize; m++)
		{
			int num5 = 0;
			TransportLocationElement transportLocationElement2 = new TransportLocationElement();
			transportLocationElement2.m_iLocationID = (int)broomstick[m][num5++];
			transportLocationElement2.m_iNPCID = (int)broomstick[m][num5++];
			transportLocationElement2.m_iXpos = (int)broomstick[m][num5++];
			transportLocationElement2.m_iYpos = (int)broomstick[m][num5++];
			transportLocationElement2.m_iZpos = (int)broomstick[m][num5++];
			transportLocationElement2.m_iIcon = (int)broomstick[m][num5++];
			if (broomstick.m_iTableVersion >= 3)
			{
				transportLocationElement2.m_iZone = (int)broomstick[m][num5++];
			}
			script.m_pBroomstickLocation[m + 1] = transportLocationElement2;
		}
		script.m_pBroomstickString = new TransportationStringElement[broomstickstring.m_iTableSize + 1];
		for (int n = 0; n < broomstickstring.m_iTableSize; n++)
		{
			int num6 = 0;
			TransportationStringElement transportationStringElement2 = new TransportationStringElement();
			transportationStringElement2.m_pstrLocationName = (string)broomstickstring[n][num6++];
			transportationStringElement2.m_pstrLocationInfo = (string)broomstickstring[n][num6++];
			script.m_pBroomstickString[n + 1] = transportationStringElement2;
		}
		script.m_pTransIcon = new IconElement[icon.m_iTableSize + 1];
		for (int num7 = 0; num7 < icon.m_iTableSize; num7++)
		{
			int num8 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)icon[num7][num8++];
			iconElement.m_iIconNumber = (int)icon[num7][num8++];
			script.m_pTransIcon[num7 + 1] = iconElement;
		}
	}

	private static void CreateStatusTable(StatusTableScript script, Reader data)
	{
		script.m_pConditionData = new StatusElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			StatusElement statusElement = new StatusElement();
			for (int j = 0; j < 22; j++)
			{
				statusElement.m_iConditionMap[j] = (int)data[i][num++];
			}
			script.m_pConditionData[i + 1] = statusElement;
		}
	}

	private static void CreateSkillTable(SkillTableScript script, Reader skill, Reader skillicon, Reader buff, Reader str)
	{
		script.m_pSkillData = new SkillElement[skill.m_iTableSize + 1];
		for (int i = 0; i < skill.m_iTableSize; i++)
		{
			int num = 0;
			SkillElement skillElement = new SkillElement();
			skillElement.m_iSkillNumber = (int)skill[i][num++];
			skillElement.m_iSkillType = (int)skill[i][num++];
			skillElement.m_iEffectTarget = (int)skill[i][num++];
			skillElement.m_iEffectType = (int)skill[i][num++];
			skillElement.m_iTargetType = (int)skill[i][num++];
			skillElement.m_iValueA_Type = (int)skill[i][num++];
			for (int j = 0; j < 4; j++)
			{
				skillElement.m_iValueA[j] = (int)skill[i][num++];
			}
			skillElement.m_iValueB_Type = (int)skill[i][num++];
			for (int k = 0; k < 4; k++)
			{
				skillElement.m_iValueB[k] = (int)skill[i][num++];
			}
			skillElement.m_iValueC_Type = (int)skill[i][num++];
			for (int l = 0; l < 4; l++)
			{
				skillElement.m_iValueC[l] = (int)skill[i][num++];
			}
			skillElement.m_iEffectRange = (int)skill[i][num++];
			skillElement.m_iEffectAngle = (int)skill[i][num++];
			skillElement.m_iEffectArea = (int)skill[i][num++];
			skillElement.m_iCoolTime = (int)skill[i][num++];
			skillElement.m_iTargetNumber = (int)skill[i][num++];
			skillElement.m_iBatteryDrainType = (int)skill[i][num++];
			for (int m = 0; m < 4; m++)
			{
				skillElement.m_iBatteryDrainUse[m] = (int)skill[i][num++];
			}
			skillElement.m_iInitialTime = (int)skill[i][num++];
			skillElement.m_iDeleverTime = (int)skill[i][num++];
			skillElement.m_iDelayTime = (int)skill[i][num++];
			for (int n = 0; n < 4; n++)
			{
				skillElement.m_iDurationTime[n] = (int)skill[i][num++];
			}
			skillElement.m_iDBType = (int)skill[i][num++];
			skillElement.m_iIcon = (int)skill[i][num++];
			skillElement.m_iEffect = (int)skill[i][num++];
			skillElement.m_iTargetEffect = (int)skill[i][num++];
			skillElement.m_iBuffEffect = (int)skill[i][num++];
			skillElement.m_iSound = (int)skill[i][num++];
			skillElement.m_iCoolType = (int)skill[i][num++];
			script.m_pSkillData[i + 1] = skillElement;
		}
		script.m_pSkillBuffData = new SkillBuffElement[buff.m_iTableSize + 1];
		for (int num2 = 0; num2 < buff.m_iTableSize; num2++)
		{
			int num3 = 0;
			SkillBuffElement skillBuffElement = new SkillBuffElement();
			skillBuffElement.m_iBuffNumber = (int)buff[num2][num3++];
			skillBuffElement.m_iBuffEffect = (int)buff[num2][num3++];
			skillBuffElement.m_iBuffEffectInstant = (int)buff[num2][num3++];
			skillBuffElement.m_iBuffIcon = (int)buff[num2][num3++];
			if (buff.m_iTableVersion >= 3)
			{
				skillBuffElement.m_iBuffCashIcon = (int)buff[num2][num3++];
			}
			script.m_pSkillBuffData[num2 + 1] = skillBuffElement;
		}
		script.m_pSkillIconData = new IconElement[skillicon.m_iTableSize + 1];
		for (int num4 = 0; num4 < skillicon.m_iTableSize; num4++)
		{
			int num5 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)skillicon[num4][num5++];
			iconElement.m_iIconNumber = (int)skillicon[num4][num5++];
			script.m_pSkillIconData[num4 + 1] = iconElement;
		}
		script.m_pSkillStringData = new StringTableElement[str.m_iTableSize + 1];
		for (int num6 = 0; num6 < str.m_iTableSize; num6++)
		{
			int num7 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)str[num6][num7++];
			stringTableElement.m_strComment = (string)str[num6][num7++];
			script.m_pSkillStringData[num6 + 1] = stringTableElement;
		}
	}

	private static void CreateShinyTable(ShinyTableScript script, Reader shiny, Reader shinymesh, Reader shinystring)
	{
		script.m_pShinyData = new ShinyElement[shiny.m_iTableSize + 1];
		for (int i = 0; i < shiny.m_iTableSize; i++)
		{
			int num = 0;
			ShinyElement shinyElement = new ShinyElement();
			shinyElement.m_iShinyID = (int)shiny[i][num++];
			shinyElement.m_iShinyName = (int)shiny[i][num++];
			shinyElement.m_iRegenTime = (int)shiny[i][num++];
			shinyElement.m_iDropNumber = (int)shiny[i][num++];
			shinyElement.m_iSkillNumber = (int)shiny[i][num++];
			shinyElement.m_iDurationTime = (int)shiny[i][num++];
			shinyElement.m_iMesh = (int)shiny[i][num++];
			shinyElement.m_iExinctionEffect = (int)shiny[i][num++];
			shinyElement.m_iGetEffect = (int)shiny[i][num++];
			script.m_pShinyData[i + 1] = shinyElement;
		}
		script.m_pShinyStringData = new StringTableElement[shinystring.m_iTableSize + 1];
		for (int j = 0; j < shinystring.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)shinystring[j][num2++];
			stringTableElement.m_strComment = (string)shinystring[j][num2++];
			stringTableElement.m_strComment1 = (string)shinystring[j][num2++];
			if (shinystring.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)shinystring[j][num2++];
			}
			if (shinystring.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)shinystring[j][num2++];
			}
			script.m_pShinyStringData[j + 1] = stringTableElement;
		}
		script.m_pShinyMeshData = new MeshNameElement[shinymesh.m_iTableSize + 1];
		for (int k = 0; k < shinymesh.m_iTableSize; k++)
		{
			int num3 = 0;
			MeshNameElement meshNameElement = new MeshNameElement();
			meshNameElement.m_pstrMMeshModelString = (string)shinymesh[k][num3++];
			if (shinymesh.m_iTableVersion == 1)
			{
				script.m_pShinyMeshData[k + 1] = meshNameElement;
				continue;
			}
			meshNameElement.m_pstrMTextureString = (string)shinymesh[k][num3++];
			meshNameElement.m_pstrMTextureString2 = (string)shinymesh[k][num3++];
			meshNameElement.m_pstrFMeshModelString = (string)shinymesh[k][num3++];
			meshNameElement.m_pstrFTextureString = (string)shinymesh[k][num3++];
			meshNameElement.m_pstrFTextureString2 = (string)shinymesh[k][num3++];
			script.m_pShinyMeshData[k + 1] = meshNameElement;
		}
	}

	private static void CreateNanoTable(NanoTableScript script, Reader nano, Reader nanostring, Reader nanomesh, Reader nanoicon, Reader tune, Reader tunestring, Reader tuneicon)
	{
		script.m_pNanoData = new NanoElement[nano.m_iTableSize + 1];
		for (int i = 0; i < nano.m_iTableSize; i++)
		{
			int num = 0;
			NanoElement nanoElement = new NanoElement();
			nanoElement.m_iNanoNumber = (int)nano[i][num++];
			nanoElement.m_iNanoName = (int)nano[i][num++];
			nanoElement.m_iComment = (int)nano[i][num++];
			nanoElement.m_iNanoBattery1 = (int)nano[i][num++];
			nanoElement.m_iNanoBattery2 = (int)nano[i][num++];
			nanoElement.m_iNanoBattery3 = (int)nano[i][num++];
			nanoElement.m_iNanoDrain = (int)nano[i][num++];
			nanoElement.m_iBatteryRecharge = (int)nano[i][num++];
			nanoElement.m_iStyle = (int)nano[i][num++];
			nanoElement.m_iNanoSet = (int)nano[i][num++];
			nanoElement.m_iPower = (int)nano[i][num++];
			nanoElement.m_iAccuracy = (int)nano[i][num++];
			nanoElement.m_iProtection = (int)nano[i][num++];
			nanoElement.m_iDodge = (int)nano[i][num++];
			nanoElement.m_iNeedQItemID = (int)nano[i][num++];
			nanoElement.m_iNeedFusionMatterCnt = (int)nano[i][num++];
			for (int j = 0; j < 3; j++)
			{
				nanoElement.m_iTune[j] = (int)nano[i][num++];
			}
			nanoElement.m_iMesh = (int)nano[i][num++];
			nanoElement.m_iIcon1 = (int)nano[i][num++];
			nanoElement.m_iEffect1 = (int)nano[i][num++];
			nanoElement.m_iSound = (int)nano[i][num++];
			script.m_pNanoData[i + 1] = nanoElement;
		}
		script.m_pNanoStringData = new StringTableElement[nanostring.m_iTableSize + 1];
		for (int k = 0; k < nanostring.m_iTableSize; k++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)nanostring[k][num2++];
			stringTableElement.m_strComment = (string)nanostring[k][num2++];
			stringTableElement.m_strComment1 = (string)nanostring[k][num2++];
			if (nanostring.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)nanostring[k][num2++];
			}
			if (nanostring.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)nanostring[k][num2++];
			}
			script.m_pNanoStringData[k + 1] = stringTableElement;
		}
		script.m_pNanoMeshData = new MeshNameElement[nanomesh.m_iTableSize + 1];
		for (int l = 0; l < nanomesh.m_iTableSize; l++)
		{
			int num3 = 0;
			MeshNameElement meshNameElement = new MeshNameElement();
			meshNameElement.m_pstrMMeshModelString = (string)nanomesh[l][num3++];
			if (nanomesh.m_iTableVersion == 1)
			{
				script.m_pNanoMeshData[l + 1] = meshNameElement;
				continue;
			}
			meshNameElement.m_pstrMTextureString = (string)nanomesh[l][num3++];
			meshNameElement.m_pstrMTextureString2 = (string)nanomesh[l][num3++];
			meshNameElement.m_pstrFMeshModelString = (string)nanomesh[l][num3++];
			meshNameElement.m_pstrFTextureString = (string)nanomesh[l][num3++];
			meshNameElement.m_pstrFTextureString2 = (string)nanomesh[l][num3++];
			script.m_pNanoMeshData[l + 1] = meshNameElement;
		}
		script.m_pNanoIconData = new IconElement[nanoicon.m_iTableSize + 1];
		for (int m = 0; m < nanoicon.m_iTableSize; m++)
		{
			int num4 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)nanoicon[m][num4++];
			iconElement.m_iIconNumber = (int)nanoicon[m][num4++];
			script.m_pNanoIconData[m + 1] = iconElement;
		}
		script.m_pNanoTuneData = new NanoTuneElement[tune.m_iTableSize + 1];
		for (int n = 0; n < tune.m_iTableSize; n++)
		{
			int num5 = 0;
			NanoTuneElement nanoTuneElement = new NanoTuneElement();
			nanoTuneElement.m_iTuneNumber = (int)tune[n][num5++];
			nanoTuneElement.m_iTuneName = (int)tune[n][num5++];
			nanoTuneElement.m_iComment = (int)tune[n][num5++];
			nanoTuneElement.m_iReqFusionMatter = (int)tune[n][num5++];
			nanoTuneElement.m_iReqItemID = (int)tune[n][num5++];
			nanoTuneElement.m_iReqItemCount = (int)tune[n][num5++];
			nanoTuneElement.m_iSkillID = (int)tune[n][num5++];
			script.m_pNanoTuneData[n + 1] = nanoTuneElement;
		}
		script.m_pNanoTuneStringData = new StringTableElement[tunestring.m_iTableSize + 1];
		for (int num6 = 0; num6 < tunestring.m_iTableSize; num6++)
		{
			int num7 = 0;
			StringTableElement stringTableElement2 = new StringTableElement();
			stringTableElement2.m_strName = (string)tunestring[num6][num7++];
			stringTableElement2.m_strComment = (string)tunestring[num6][num7++];
			stringTableElement2.m_strComment1 = (string)tunestring[num6][num7++];
			if (tunestring.m_iTableVersion >= 2)
			{
				stringTableElement2.m_strComment2 = (string)tunestring[num6][num7++];
			}
			if (tunestring.m_iTableVersion >= 3)
			{
				stringTableElement2.m_iExtraNumber = (int)tunestring[num6][num7++];
			}
			script.m_pNanoTuneStringData[num6 + 1] = stringTableElement2;
		}
		script.m_pNanoTuneIconData = new IconElement[tuneicon.m_iTableSize + 1];
		for (int num8 = 0; num8 < tuneicon.m_iTableSize; num8++)
		{
			int num9 = 0;
			IconElement iconElement2 = new IconElement();
			iconElement2.m_iIconType = (int)tuneicon[num8][num9++];
			iconElement2.m_iIconNumber = (int)tuneicon[num8][num9++];
			script.m_pNanoTuneIconData[num8 + 1] = iconElement2;
		}
	}

	private static void CreateMissionTable(MissionTableScript script, Reader mission, Reader stringdata, Reader journal, Reader reward)
	{
		script.m_pMissionData = new MissionElement[mission.m_iTableSize + 1];
		for (int i = 0; i < mission.m_iTableSize; i++)
		{
			MissionElement missionElement = new MissionElement();
			int num = 0;
			missionElement.m_iHMissionType = (int)mission[i][num++];
			missionElement.m_iHMissionID = (int)mission[i][num++];
			missionElement.m_iHMissionName = (int)mission[i][num++];
			missionElement.m_iHTaskType = (int)mission[i][num++];
			missionElement.m_iHTaskID = (int)mission[i][num++];
			missionElement.m_iHNPCID = (int)mission[i][num++];
			missionElement.m_iHJournalNPCID = (int)mission[i][num++];
			missionElement.m_iHTerminatorNPCID = (int)mission[i][num++];
			missionElement.m_iHDifficultyType = (int)mission[i][num++];
			for (int j = 0; j < 4; j++)
			{
				missionElement.m_iHBarkerTextID[j] = (int)mission[i][num++];
			}
			missionElement.m_iHCurrentObjective = (int)mission[i][num++];
			missionElement.m_iRequireInstanceID = (int)mission[i][num++];
			if (mission.m_iTableVersion == 8)
			{
				missionElement.m_iRepeatflag = (int)mission[i][num++];
				missionElement.m_iKorStReqLvlMin = (int)mission[i][num++];
			}
			missionElement.m_iCTRReqLvMin = (int)mission[i][num++];
			missionElement.m_iCTRReqLvMax = (int)mission[i][num++];
			for (int k = 0; k < 5; k++)
			{
				missionElement.m_iCSTRReqNano[k] = (int)mission[i][num++];
			}
			missionElement.m_iCSTReqGuide = (int)mission[i][num++];
			for (int l = 0; l < 2; l++)
			{
				missionElement.m_iCSTReqMission[l] = (int)mission[i][num++];
			}
			missionElement.m_iCSTEntranceGroupMin = (int)mission[i][num++];
			missionElement.m_iCSTEntranceGroupMax = (int)mission[i][num++];
			for (int m = 0; m < 3; m++)
			{
				missionElement.m_iCSTItemID[m] = (int)mission[i][num++];
				missionElement.m_iCSTItemNumNeeded[m] = (int)mission[i][num++];
			}
			missionElement.m_iCSTTrigger = (int)mission[i][num++];
			missionElement.m_iCSUCheckTimer = (int)mission[i][num++];
			for (int n = 0; n < 3; n++)
			{
				missionElement.m_iCSUEnemyID[n] = (int)mission[i][num++];
				missionElement.m_iCSUNumToKill[n] = (int)mission[i][num++];
			}
			for (int num2 = 0; num2 < 3; num2++)
			{
				missionElement.m_iCSUItemID[num2] = (int)mission[i][num++];
				missionElement.m_iCSUItemNumNeeded[num2] = (int)mission[i][num++];
			}
			missionElement.m_iCSUDEFNPCID = (int)mission[i][num++];
			missionElement.m_iCSUDEFNPCAI = (int)mission[i][num++];
			missionElement.m_iCSUDEPNPCFollow = (int)mission[i][num++];
			missionElement.m_iSTGrantTimer = (int)mission[i][num++];
			for (int num3 = 0; num3 < 3; num3++)
			{
				missionElement.m_iSTItemID[num3] = (int)mission[i][num++];
				missionElement.m_iSTItemNumNeeded[num3] = (int)mission[i][num++];
				missionElement.m_iSTItemDropRate[num3] = (int)mission[i][num++];
			}
			missionElement.m_iSTGrantWayPoint = (int)mission[i][num++];
			missionElement.m_iSTSpawnMonsterID = (int)mission[i][num++];
			missionElement.m_iSTSpwanLocation = (int)mission[i][num++];
			missionElement.m_iSTMessageType = (int)mission[i][num++];
			missionElement.m_iSTMessageTextID = (int)mission[i][num++];
			missionElement.m_iSTMessageSendNPC = (int)mission[i][num++];
			missionElement.m_iSTDialogBubble = (int)mission[i][num++];
			missionElement.m_iSTDialogBubbleNPCID = (int)mission[i][num++];
			missionElement.m_iSTJournalIDAdd = (int)mission[i][num++];
			missionElement.m_pstrSTScript = (string)mission[i][num++];
			missionElement.m_iSTNanoID = (int)mission[i][num++];
			if (mission.m_iTableVersion == 8)
			{
				missionElement.m_iKorSuccRewardID = (int)mission[i][num++];
			}
			missionElement.m_iSUReward = (int)mission[i][num++];
			missionElement.m_iSUOutgoingMission = (int)mission[i][num++];
			missionElement.m_iSUOutgoingTask = (int)mission[i][num++];
			for (int num4 = 0; num4 < 3; num4++)
			{
				missionElement.m_iSUItem[num4] = (int)mission[i][num++];
				missionElement.m_iSUInstancename[num4] = (int)mission[i][num++];
			}
			missionElement.m_iSUMessageType = (int)mission[i][num++];
			missionElement.m_iSUMessagetextID = (int)mission[i][num++];
			missionElement.m_iSUMessageSendNPC = (int)mission[i][num++];
			missionElement.m_iSUDialogBubble = (int)mission[i][num++];
			missionElement.m_iSUDialogBubbleNPCID = (int)mission[i][num++];
			missionElement.m_iSUJournaliDAdd = (int)mission[i][num++];
			missionElement.m_iFOutgoingMission = (int)mission[i][num++];
			missionElement.m_iFOutgoingTask = (int)mission[i][num++];
			for (int num5 = 0; num5 < 3; num5++)
			{
				missionElement.m_iFItemID[num5] = (int)mission[i][num++];
				missionElement.m_iFItemNumNeeded[num5] = (int)mission[i][num++];
			}
			missionElement.m_iFMessageType = (int)mission[i][num++];
			missionElement.m_iFMessageTextID = (int)mission[i][num++];
			missionElement.m_iFMessageSendNPC = (int)mission[i][num++];
			missionElement.m_iFDialogBubble = (int)mission[i][num++];
			missionElement.m_iFDialogBubbleNPCID = (int)mission[i][num++];
			missionElement.m_iFJournalIDAdd = (int)mission[i][num++];
			for (int num6 = 0; num6 < 4; num6++)
			{
				missionElement.m_iDelItemID[num6] = (int)mission[i][num++];
			}
			for (int num7 = 0; num7 < 5; num7++)
			{
				missionElement.m_iMentorEmailID[num7] = (int)mission[i][num++];
			}
			script.m_pMissionData[i + 1] = missionElement;
		}
		script.m_pJournalData = new JournalElement[journal.m_iTableSize + 1];
		for (int num8 = 0; num8 < journal.m_iTableSize; num8++)
		{
			JournalElement journalElement = new JournalElement();
			int num9 = 0;
			journalElement.m_iMissionSummary = (int)journal[num8][num9++];
			journalElement.m_iDetaileMissionDesc = (int)journal[num8][num9++];
			journalElement.m_iMissionCompleteSummary = (int)journal[num8][num9++];
			journalElement.m_iDetaileMissionCompleteSummary = (int)journal[num8][num9++];
			journalElement.m_iTaskSummary = (int)journal[num8][num9++];
			journalElement.m_iDetailedTaskDesc = (int)journal[num8][num9++];
			script.m_pJournalData[num8 + 1] = journalElement;
		}
		script.m_pMissionStringData = new NameStringElement[stringdata.m_iTableSize + 1];
		for (int num10 = 0; num10 < stringdata.m_iTableSize; num10++)
		{
			NameStringElement nameStringElement = new NameStringElement();
			nameStringElement.m_pstrNameString = (string)stringdata[num10][0];
			script.m_pMissionStringData[num10 + 1] = nameStringElement;
		}
		script.m_pRewardData = new RewardElement[reward.m_iTableSize + 1];
		for (int num11 = 0; num11 < reward.m_iTableSize; num11++)
		{
			RewardElement rewardElement = new RewardElement();
			int num12 = 0;
			rewardElement.m_iMissionRewardID = (int)reward[num11][num12++];
			for (int num13 = 0; num13 < 4; num13++)
			{
				rewardElement.m_iMissionRewardItemID[num13] = (int)reward[num11][num12++];
				rewardElement.m_iMissionRewarItemType[num13] = (int)reward[num11][num12++];
			}
			rewardElement.m_iBox1Choice = (int)reward[num11][num12++];
			for (int num14 = 0; num14 < 4; num14++)
			{
				rewardElement.m_iMissionRewardItemID2[num14] = (int)reward[num11][num12++];
				rewardElement.m_iMissionRewardItemType2[num14] = (int)reward[num11][num12++];
			}
			rewardElement.m_iBox2Choice = (int)reward[num11][num12++];
			rewardElement.m_iCash = (int)reward[num11][num12++];
			rewardElement.m_iFusionMatter = (int)reward[num11][num12++];
			script.m_pRewardData[num11 + 1] = rewardElement;
		}
	}

	private static void CreateMessageTable(MessageTableScript script, Reader data)
	{
		script.m_pMessageData = new MessageElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			MessageElement messageElement = new MessageElement();
			messageElement.m_szString = (string)data[i][num++];
			messageElement.m_iButtonType = (int)data[i][num++];
			script.m_pMessageData[i + 1] = messageElement;
		}
	}

	private static void CreateInstanceTable(InstanceTableScript script, Reader insdata, Reader warpdata, Reader stringdata)
	{
		script.m_pInstanceData = new InstanceElement[insdata.m_iTableSize + 1];
		for (int i = 0; i < insdata.m_iTableSize; i++)
		{
			int num = 0;
			InstanceElement instanceElement = new InstanceElement();
			num++;
			instanceElement.m_iZoneX = (int)insdata[i][num++];
			instanceElement.m_iZoneY = (int)insdata[i][num++];
			num++;
			instanceElement.m_iInstanceNameID = (int)insdata[i][num++];
			num++;
			num++;
			num++;
			instanceElement.m_iIsEP = (int)insdata[i][num++];
			num += 5;
			instanceElement.m_ScoreMax = (int)insdata[i][num++];
			num += 8;
			if (insdata.m_iTableVersion >= 5)
			{
				instanceElement.m_SortIndex = (int)insdata[i][num++];
			}
			else
			{
				instanceElement.m_SortIndex = 0;
			}
			script.m_pInstanceData[i + 1] = instanceElement;
		}
		script.m_pWarpData = new WarpElement[warpdata.m_iTableSize + 1];
		for (int j = 0; j < warpdata.m_iTableSize; j++)
		{
			int num2 = 0;
			WarpElement warpElement = new WarpElement();
			warpElement.m_iWarpNumber = (int)warpdata[j][num2++];
			warpElement.m_iWarpGroupType = (int)warpdata[j][num2++];
			warpElement.m_iNpcNumber = (int)warpdata[j][num2++];
			warpElement.m_iIsInstance = (int)warpdata[j][num2++];
			warpElement.m_iToMapNum = (int)warpdata[j][num2++];
			warpElement.m_iToX = (int)warpdata[j][num2++];
			warpElement.m_iToY = (int)warpdata[j][num2++];
			warpElement.m_iToZ = (int)warpdata[j][num2++];
			warpElement.m_iLimit_Level = (int)warpdata[j][num2++];
			warpElement.m_iLimit_TaskID = (int)warpdata[j][num2++];
			if (warpdata.m_iTableVersion >= 4)
			{
				warpElement.m_iMissionID = (int)warpdata[j][num2++];
			}
			warpElement.m_iLimit_ItemType = (int)warpdata[j][num2++];
			warpElement.m_iLimit_ItemID = (int)warpdata[j][num2++];
			warpElement.m_iLimit_UseItemType = (int)warpdata[j][num2++];
			warpElement.m_iLimit_UseItemID = (int)warpdata[j][num2++];
			warpElement.m_iCost = (int)warpdata[j][num2++];
			script.m_pWarpData[j + 1] = warpElement;
		}
		script.m_pWarpNameData = new NameStringElement[stringdata.m_iTableSize + 1];
		for (int k = 0; k < stringdata.m_iTableSize; k++)
		{
			NameStringElement nameStringElement = new NameStringElement();
			nameStringElement.m_pstrNameString = (string)stringdata[k][0];
			script.m_pWarpNameData[k + 1] = nameStringElement;
		}
	}

	private static void CreateGuideTable(GuideTableScript script, Reader table, Reader stringtable)
	{
		script.m_pGuideData = new GuideElement[table.m_iTableSize + 1];
		for (int i = 0; i < table.m_iTableSize; i++)
		{
			int num = 0;
			GuideElement guideElement = new GuideElement();
			guideElement.m_iNameIndex = (int)table[i][num++];
			for (int j = 0; j < 36; j++)
			{
				guideElement.m_iQuest[j] = (int)table[i][num++];
			}
			guideElement.m_iSelect = (int)table[i][num++];
			guideElement.m_iLoginNomail = (int)table[i][num++];
			guideElement.m_iLoginMail = (int)table[i][num++];
			guideElement.m_iLevelUp = (int)table[i][num++];
			script.m_pGuideData[i + 1] = guideElement;
		}
		script.m_pGuideStringData = new GuideStringElement[stringtable.m_iTableSize + 1];
		for (int k = 0; k < stringtable.m_iTableSize; k++)
		{
			int num2 = 0;
			GuideStringElement guideStringElement = new GuideStringElement();
			guideStringElement.m_iNum = (int)stringtable[k][num2++];
			guideStringElement.m_pszString = (string)stringtable[k][num2++];
			script.m_pGuideStringData[k + 1] = guideStringElement;
		}
	}

	private static void CreateAnimationTable(AnimationTableScript script, Reader atable, Reader npctable, Reader nanotable)
	{
		script.m_pAvatarData = new AnimationElement[atable.m_iTableSize + 1];
		for (int i = 0; i < atable.m_iTableSize; i++)
		{
			int num = 0;
			AnimationElement animationElement = new AnimationElement();
			animationElement.m_iAniState = (int)atable[i][num++];
			animationElement.m_szSequenceName = (string)atable[i][num++];
			animationElement.m_szNextMotion = (string)atable[i][num++];
			animationElement.m_iEndOfSequence = (int)atable[i][num++];
			script.m_pAvatarData[i + 1] = animationElement;
		}
		script.m_pNpcData = new AnimationElement[npctable.m_iTableSize + 1];
		for (int j = 0; j < npctable.m_iTableSize; j++)
		{
			int num2 = 0;
			AnimationElement animationElement2 = new AnimationElement();
			animationElement2.m_iAniState = (int)npctable[j][num2++];
			animationElement2.m_szSequenceName = (string)npctable[j][num2++];
			animationElement2.m_szNextMotion = (string)npctable[j][num2++];
			animationElement2.m_iEndOfSequence = (int)npctable[j][num2++];
			script.m_pNpcData[j + 1] = animationElement2;
		}
		script.m_pNanoData = new AnimationElement[nanotable.m_iTableSize + 1];
		for (int k = 0; k < nanotable.m_iTableSize; k++)
		{
			int num3 = 0;
			AnimationElement animationElement3 = new AnimationElement();
			animationElement3.m_iAniState = (int)nanotable[k][num3++];
			animationElement3.m_szSequenceName = (string)nanotable[k][num3++];
			animationElement3.m_szNextMotion = (string)nanotable[k][num3++];
			animationElement3.m_iEndOfSequence = (int)nanotable[k][num3++];
			script.m_pNanoData[k + 1] = animationElement3;
		}
	}

	private static void CreateQuestItemTable(QuestItemTableScript script, Reader itemtable, Reader itemstring, Reader itemicon)
	{
		script.m_pItemData = new QuestItemElement[itemtable.m_iTableSize + 1];
		for (int i = 0; i < itemtable.m_iTableSize; i++)
		{
			int num = 0;
			QuestItemElement questItemElement = new QuestItemElement();
			questItemElement.m_iItemNumber = (int)itemtable[i][num++];
			questItemElement.m_iItemName = (int)itemtable[i][num++];
			questItemElement.m_iComment = (int)itemtable[i][num++];
			questItemElement.m_iQuestStart = (int)itemtable[i][num++];
			questItemElement.m_iDelete = (int)itemtable[i][num++];
			questItemElement.m_iIcon = (int)itemtable[i][num++];
			script.m_pItemData[i + 1] = questItemElement;
		}
		script.m_pItemStringData = new StringTableElement[itemstring.m_iTableSize + 1];
		for (int j = 0; j < itemstring.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)itemstring[j][num2++];
			stringTableElement.m_strComment = (string)itemstring[j][num2++];
			stringTableElement.m_strComment1 = (string)itemstring[j][num2++];
			if (itemstring.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)itemstring[j][num2++];
			}
			if (itemstring.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)itemstring[j][num2++];
			}
			script.m_pItemStringData[j + 1] = stringTableElement;
		}
		script.m_pItemIconData = new IconElement[itemicon.m_iTableSize + 1];
		for (int k = 0; k < itemicon.m_iTableSize; k++)
		{
			int num3 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)itemicon[k][num3++];
			iconElement.m_iIconNumber = (int)itemicon[k][num3++];
			script.m_pItemIconData[k + 1] = iconElement;
		}
	}

	private static void CreateChestItemTable(ChestItemTableScript script, Reader itemtable, Reader itemstring, Reader itemicon)
	{
		script.m_pItemData = new ChestItemElement[itemtable.m_iTableSize + 1];
		for (int i = 0; i < itemtable.m_iTableSize; i++)
		{
			int num = 0;
			ChestItemElement chestItemElement = new ChestItemElement();
			chestItemElement.m_iItemNumber = (int)itemtable[i][num++];
			chestItemElement.m_iItemName = (int)itemtable[i][num++];
			chestItemElement.m_iChestDesc = (int)itemtable[i][num++];
			chestItemElement.m_iTradeAble = (int)itemtable[i][num++];
			chestItemElement.m_iItemPrice = (int)itemtable[i][num++];
			chestItemElement.m_iItemSellPrice = (int)itemtable[i][num++];
			chestItemElement.m_iSellAble = (int)itemtable[i][num++];
			chestItemElement.m_iStackNumber = (int)itemtable[i][num++];
			chestItemElement.m_iIcon = (int)itemtable[i][num++];
			if (itemtable.m_iTableVersion >= 4)
			{
				chestItemElement.m_iChestCheck = (int)itemtable[i][num++];
			}
			script.m_pItemData[i + 1] = chestItemElement;
		}
		script.m_pItemStringData = new StringTableElement[itemstring.m_iTableSize + 1];
		for (int j = 0; j < itemstring.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)itemstring[j][num2++];
			stringTableElement.m_strComment = (string)itemstring[j][num2++];
			stringTableElement.m_strComment1 = (string)itemstring[j][num2++];
			if (itemstring.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)itemstring[j][num2++];
			}
			if (itemstring.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)itemstring[j][num2++];
			}
			script.m_pItemStringData[j + 1] = stringTableElement;
		}
		script.m_pItemIconData = new IconElement[itemicon.m_iTableSize + 1];
		for (int k = 0; k < itemicon.m_iTableSize; k++)
		{
			int num3 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)itemicon[k][num3++];
			iconElement.m_iIconNumber = (int)itemicon[k][num3++];
			script.m_pItemIconData[k + 1] = iconElement;
		}
	}

	private static void CreateGeneralItemTable(GeneralItemTableScript script, Reader itemtable, Reader itemstring, Reader itemicon)
	{
		script.m_pItemData = new GeneralItemElement[itemtable.m_iTableSize + 1];
		for (int i = 0; i < itemtable.m_iTableSize; i++)
		{
			int num = 0;
			GeneralItemElement generalItemElement = new GeneralItemElement();
			generalItemElement.m_iItemNumber = (int)itemtable[i][num++];
			generalItemElement.m_iItemName = (int)itemtable[i][num++];
			generalItemElement.m_iComment = (int)itemtable[i][num++];
			generalItemElement.m_iTradeAble = (int)itemtable[i][num++];
			generalItemElement.m_iItemPrice = (int)itemtable[i][num++];
			generalItemElement.m_iItemSellPrice = (int)itemtable[i][num++];
			generalItemElement.m_iSellAble = (int)itemtable[i][num++];
			generalItemElement.m_iStackNumber = (int)itemtable[i][num++];
			generalItemElement.m_iBatteryRecharge = (int)itemtable[i][num++];
			generalItemElement.m_iItemType = (int)itemtable[i][num++];
			generalItemElement.m_iStimPackAttri = (int)itemtable[i][num++];
			generalItemElement.m_iLinkSkill = (int)itemtable[i][num++];
			generalItemElement.m_iIcon = (int)itemtable[i][num++];
			if (itemtable.m_iTableVersion >= 5)
			{
				generalItemElement.m_iCash = (int)itemtable[i][num++];
			}
			script.m_pItemData[i + 1] = generalItemElement;
		}
		script.m_pItemStringData = new StringTableElement[itemstring.m_iTableSize + 1];
		for (int j = 0; j < itemstring.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)itemstring[j][num2++];
			stringTableElement.m_strComment = (string)itemstring[j][num2++];
			stringTableElement.m_strComment1 = (string)itemstring[j][num2++];
			if (itemstring.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)itemstring[j][num2++];
			}
			if (itemstring.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)itemstring[j][num2++];
			}
			script.m_pItemStringData[j + 1] = stringTableElement;
		}
		script.m_pItemIconData = new IconElement[itemicon.m_iTableSize + 1];
		for (int k = 0; k < itemicon.m_iTableSize; k++)
		{
			int num3 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)itemicon[k][num3++];
			iconElement.m_iIconNumber = (int)itemicon[k][num3++];
			script.m_pItemIconData[k + 1] = iconElement;
		}
	}

	private static void CreateEmoteTable(EmoteTableScript script, Reader edata, Reader tdata)
	{
		script.m_pEmoteAnimationData = new EmoteAnimationElement[edata.m_iTableSize + 1];
		for (int i = 0; i < edata.m_iTableSize; i++)
		{
			int num = 0;
			EmoteAnimationElement emoteAnimationElement = new EmoteAnimationElement();
			emoteAnimationElement.m_iEmoteNumber = (int)edata[i][num++];
			emoteAnimationElement.m_iUser = (int)edata[i][num++];
			emoteAnimationElement.m_iAvatarAnimation = (int)edata[i][num++];
			emoteAnimationElement.m_iNanoAnimation = (int)edata[i][num++];
			emoteAnimationElement.m_iTexture = (int)edata[i][num++];
			emoteAnimationElement.m_iDuration = (int)edata[i][num++];
			script.m_pEmoteAnimationData[i + 1] = emoteAnimationElement;
		}
		script.m_pEmoteTextureData = new MeshNameElement[tdata.m_iTableSize + 1];
		for (int j = 0; j < tdata.m_iTableSize; j++)
		{
			int num2 = 0;
			MeshNameElement meshNameElement = new MeshNameElement();
			meshNameElement.m_pstrMMeshModelString = (string)tdata[j][num2++];
			if (tdata.m_iTableVersion == 1)
			{
				script.m_pEmoteTextureData[j + 1] = meshNameElement;
				continue;
			}
			meshNameElement.m_pstrMTextureString = (string)tdata[j][num2++];
			meshNameElement.m_pstrMTextureString2 = (string)tdata[j][num2++];
			meshNameElement.m_pstrFMeshModelString = (string)tdata[j][num2++];
			meshNameElement.m_pstrFTextureString = (string)tdata[j][num2++];
			meshNameElement.m_pstrFTextureString2 = (string)tdata[j][num2++];
			script.m_pEmoteTextureData[j + 1] = meshNameElement;
		}
	}

	private static void CreateAvatarTable(AvatarTableScript script, Reader adata, Reader gdata)
	{
		script.m_pAvatarData = new AvatarElement[adata.m_iTableSize + 1];
		for (int i = 0; i < adata.m_iTableSize; i++)
		{
			int num = 0;
			AvatarElement avatarElement = new AvatarElement();
			avatarElement.m_iPower = (int)adata[i][num++];
			avatarElement.m_iAccuracy = (int)adata[i][num++];
			avatarElement.m_iProtection = (int)adata[i][num++];
			avatarElement.m_iDodge = (int)adata[i][num++];
			avatarElement.m_iRunSpeed = (int)adata[i][num++];
			avatarElement.m_iSwimSpeed = (int)adata[i][num++];
			avatarElement.m_iJumpHeight = (int)adata[i][num++];
			avatarElement.m_iJumpDistance = (int)adata[i][num++];
			avatarElement.m_iViewAngle = (int)adata[i][num++];
			avatarElement.m_iViewDistance = (int)adata[i][num++];
			avatarElement.m_iAtkRange = (int)adata[i][num++];
			avatarElement.m_iAtkAngle = (int)adata[i][num++];
			avatarElement.m_iEffectArea = (int)adata[i][num++];
			avatarElement.m_iTargetMode = (int)adata[i][num++];
			avatarElement.m_iTargetNumber = (int)adata[i][num++];
			avatarElement.m_iInitialTime = (int)adata[i][num++];
			avatarElement.m_iDeliverTime = (int)adata[i][num++];
			avatarElement.m_iDelayTime = (int)adata[i][num++];
			avatarElement.m_iDurationTime = (int)adata[i][num++];
			if (adata.m_iTableVersion == 4)
			{
				avatarElement.m_iBonusUp = (int)adata[i][num++];
			}
			script.m_pAvatarData[i + 1] = avatarElement;
		}
		script.m_pAvatarGrowData = new AvatarGrowElement[gdata.m_iTableSize + 1];
		for (int j = 0; j < gdata.m_iTableSize; j++)
		{
			int num2 = 0;
			AvatarGrowElement avatarGrowElement = new AvatarGrowElement();
			avatarGrowElement.m_iLevel = (int)gdata[j][num2++];
			avatarGrowElement.m_iHpUp = (int)gdata[j][num2++];
			avatarGrowElement.m_iMaxHP = (int)gdata[j][num2++];
			avatarGrowElement.m_iAccuracy = (int)gdata[j][num2++];
			avatarGrowElement.m_iDodge = (int)gdata[j][num2++];
			avatarGrowElement.m_iPower = (int)gdata[j][num2++];
			avatarGrowElement.m_iProtection = (int)gdata[j][num2++];
			avatarGrowElement.m_iReqBlob_NanoCreate = (int)gdata[j][num2++];
			avatarGrowElement.m_iReqBlob_NanoTune = (int)gdata[j][num2++];
			avatarGrowElement.m_iFMLimit = (int)gdata[j][num2++];
			avatarGrowElement.m_iMobFM = (int)gdata[j][num2++];
			avatarGrowElement.m_iNanoQuestTaskID = (int)gdata[j][num2++];
			avatarGrowElement.m_iNanoID = (int)gdata[j][num2++];
			if (gdata.m_iTableVersion == 5)
			{
				avatarGrowElement.m_iBonusFM = (int)gdata[j][num2++];
				avatarGrowElement.m_iDeathFM = (int)gdata[j][num2++];
			}
			script.m_pAvatarGrowData[j + 1] = avatarGrowElement;
		}
	}

	private static void CreateChatTable(ChatTableScript script, Reader fdata, Reader sdata, Reader tdata, Reader chat, Reader chatstring, Reader classdata, Reader emote)
	{
		script.m_pFirstChatData = new ChatTableElement[fdata.m_iTableSize + 1];
		for (int i = 0; i < fdata.m_iTableSize; i++)
		{
			int num = 0;
			ChatTableElement chatTableElement = new ChatTableElement();
			chatTableElement.m_iItemStringIndex = (int)fdata[i][num++];
			chatTableElement.m_iItemConditionNum = (int)fdata[i][num++];
			chatTableElement.m_iItemConditionNum2 = (int)fdata[i][num++];
			for (int j = 0; j < 30; j++)
			{
				chatTableElement.m_iNextItem[j] = (int)fdata[i][num++];
			}
			script.m_pFirstChatData[i + 1] = chatTableElement;
		}
		script.m_pSecondChatData = new ChatTableElement[sdata.m_iTableSize + 1];
		for (int k = 0; k < sdata.m_iTableSize; k++)
		{
			int num2 = 0;
			ChatTableElement chatTableElement2 = new ChatTableElement();
			chatTableElement2.m_iItemStringIndex = (int)sdata[k][num2++];
			chatTableElement2.m_iItemConditionNum = (int)sdata[k][num2++];
			chatTableElement2.m_iItemConditionNum2 = (int)sdata[k][num2++];
			for (int l = 0; l < 30; l++)
			{
				chatTableElement2.m_iNextItem[l] = (int)sdata[k][num2++];
			}
			script.m_pSecondChatData[k + 1] = chatTableElement2;
		}
		script.m_pThirdChatData = new ChatTableElement[tdata.m_iTableSize + 1];
		for (int m = 0; m < tdata.m_iTableSize; m++)
		{
			int num3 = 0;
			ChatTableElement chatTableElement3 = new ChatTableElement();
			chatTableElement3.m_iItemStringIndex = (int)tdata[m][num3++];
			chatTableElement3.m_iItemConditionNum = (int)tdata[m][num3++];
			chatTableElement3.m_iItemConditionNum2 = (int)tdata[m][num3++];
			for (int n = 0; n < 30; n++)
			{
				chatTableElement3.m_iNextItem[n] = (int)tdata[m][num3++];
			}
			script.m_pThirdChatData[m + 1] = chatTableElement3;
		}
		script.m_pChatStringData = new MeshNameElement[chatstring.m_iTableSize + 1];
		for (int num4 = 0; num4 < chatstring.m_iTableSize; num4++)
		{
			int num5 = 0;
			MeshNameElement meshNameElement = new MeshNameElement();
			meshNameElement.m_pstrMMeshModelString = (string)chatstring[num4][num5++];
			if (chatstring.m_iTableVersion == 1)
			{
				script.m_pChatStringData[num4 + 1] = meshNameElement;
				continue;
			}
			meshNameElement.m_pstrMTextureString = (string)chatstring[num4][num5++];
			meshNameElement.m_pstrMTextureString2 = (string)chatstring[num4][num5++];
			meshNameElement.m_pstrFMeshModelString = (string)chatstring[num4][num5++];
			meshNameElement.m_pstrFTextureString = (string)chatstring[num4][num5++];
			meshNameElement.m_pstrFTextureString2 = (string)chatstring[num4][num5++];
			script.m_pChatStringData[num4 + 1] = meshNameElement;
		}
		script.m_pMenuChatData = new MenuChatTableElement[chat.m_iTableSize + 1];
		for (int num6 = 0; num6 < chat.m_iTableSize; num6++)
		{
			int num7 = 0;
			MenuChatTableElement menuChatTableElement = new MenuChatTableElement();
			menuChatTableElement.m_iChatNum1 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum2 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum3 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum4 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum5 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum6 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum7 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum8 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum9 = (int)chat[num6][num7++];
			menuChatTableElement.m_iChatNum10 = (int)chat[num6][num7++];
			script.m_pMenuChatData[num6 + 1] = menuChatTableElement;
		}
		script.m_pMenuChatClassData = new MenuChatClassElement[classdata.m_iTableSize + 1];
		for (int num8 = 0; num8 < classdata.m_iTableSize; num8++)
		{
			int num9 = 0;
			MenuChatClassElement menuChatClassElement = new MenuChatClassElement();
			menuChatClassElement.m_iChatString = (int)classdata[num8][num9++];
			menuChatClassElement.m_iLinkChatNum = (int)classdata[num8][num9++];
			script.m_pMenuChatClassData[num8 + 1] = menuChatClassElement;
		}
		script.m_pMenuChatEmoteData = new MenuChatEmoteElement[emote.m_iTableSize + 1];
		for (int num10 = 0; num10 < emote.m_iTableSize; num10++)
		{
			int num11 = 0;
			MenuChatEmoteElement menuChatEmoteElement = new MenuChatEmoteElement();
			menuChatEmoteElement.m_iLinkEmoteNum = (int)emote[num10][num11++];
			script.m_pMenuChatEmoteData[num10 + 1] = menuChatEmoteElement;
		}
	}

	private static void CreateNameTable(NameTableScript script, Reader firstname, Reader midname, Reader lastname)
	{
		script.m_pFirstName = new NameStringElement[firstname.m_iTableSize + 1];
		for (int i = 0; i < firstname.m_iTableSize; i++)
		{
			NameStringElement nameStringElement = new NameStringElement();
			nameStringElement.m_pstrNameString = (string)firstname[i][0];
			script.m_pFirstName[i + 1] = nameStringElement;
		}
		script.m_pMiddleName = new NameStringElement[midname.m_iTableSize + 1];
		for (int j = 0; j < midname.m_iTableSize; j++)
		{
			NameStringElement nameStringElement2 = new NameStringElement();
			nameStringElement2.m_pstrNameString = (string)midname[j][0];
			script.m_pMiddleName[j + 1] = nameStringElement2;
		}
		script.m_pLastName = new NameStringElement[lastname.m_iTableSize + 1];
		for (int k = 0; k < lastname.m_iTableSize; k++)
		{
			NameStringElement nameStringElement3 = new NameStringElement();
			nameStringElement3.m_pstrNameString = (string)lastname[k][0];
			script.m_pLastName[k + 1] = nameStringElement3;
		}
	}

	private static void CreateEquipTable(EquipmentItemTableScript script, Reader itemtable, Reader itemstring, Reader itemicon, Reader itemsound, Reader itemcmesh)
	{
		if (itemtable.m_iTableVersion < 5)
		{
			Debug.Log("itemtable can not convert table. because not match version");
			return;
		}
		script.m_pItemData = new ItemElement[itemtable.m_iTableSize + 1];
		for (int i = 0; i < itemtable.m_iTableSize; i++)
		{
			int num = 0;
			ItemElement itemElement = new ItemElement();
			itemElement.m_iItemNumber = (int)itemtable[i][num++];
			itemElement.m_iItemName = (int)itemtable[i][num++];
			itemElement.m_iComment = (int)itemtable[i][num++];
			itemElement.m_iTradeAble = (int)itemtable[i][num++];
			itemElement.m_iItemPrice = (int)itemtable[i][num++];
			itemElement.m_iItemSellPrice = (int)itemtable[i][num++];
			itemElement.m_iSellAble = (int)itemtable[i][num++];
			itemElement.m_iStackNumber = (int)itemtable[i][num++];
			itemElement.m_iEquipLoc = (int)itemtable[i][num++];
			itemElement.m_iEquipType = (int)itemtable[i][num++];
			itemElement.m_ibattery = (int)itemtable[i][num++];
			itemElement.m_iBatteryDrain = (int)itemtable[i][num++];
			itemElement.m_iMinReqLev = (int)itemtable[i][num++];
			itemElement.m_iReqSex = (int)itemtable[i][num++];
			itemElement.m_iMentor = (int)itemtable[i][num++];
			itemElement.m_iAtkRange = (int)itemtable[i][num++];
			itemElement.m_iAtkAngle = (int)itemtable[i][num++];
			itemElement.m_iEffectArea = (int)itemtable[i][num++];
			itemElement.m_iTargetMode = (int)itemtable[i][num++];
			itemElement.m_iTargetNumber = (int)itemtable[i][num++];
			itemElement.m_iInitalTime = (int)itemtable[i][num++];
			itemElement.m_iDeliverTime = (int)itemtable[i][num++];
			itemElement.m_iDelayTime = (int)itemtable[i][num++];
			itemElement.m_iDurationTime = (int)itemtable[i][num++];
			itemElement.m_iUp_power = (int)itemtable[i][num++];
			itemElement.m_iUp_accuracy = (int)itemtable[i][num++];
			itemElement.m_iUp_protection = (int)itemtable[i][num++];
			itemElement.m_iUp_dodge = (int)itemtable[i][num++];
			itemElement.m_iUp_runSpeed = (int)itemtable[i][num++];
			itemElement.m_iUp_swimSpeed = (int)itemtable[i][num++];
			itemElement.m_iUp_jumpHeight = (int)itemtable[i][num++];
			itemElement.m_iUp_jumpDistance = (int)itemtable[i][num++];
			itemElement.m_iUp_atkRate = (int)itemtable[i][num++];
			itemElement.m_iUp_effectArea = (int)itemtable[i][num++];
			itemElement.m_iUp_addFusionMatter = (int)itemtable[i][num++];
			itemElement.m_iUp_addCandy = (int)itemtable[i][num++];
			itemElement.m_iUp_addItemfind = (int)itemtable[i][num++];
			itemElement.m_iMesh = (int)itemtable[i][num++];
			itemElement.m_iIcon = (int)itemtable[i][num++];
			itemElement.m_iEffect1 = (int)itemtable[i][num++];
			itemElement.m_iSound1 = (int)itemtable[i][num++];
			if (itemtable.m_iTableVersion >= 6)
			{
				itemElement.m_iRarity = (int)itemtable[i][num++];
			}
			if (itemtable.m_iTableVersion >= 7)
			{
				itemElement.m_iPointRat = (int)itemtable[i][num++];
				itemElement.m_iGroupRat = (int)itemtable[i][num++];
				itemElement.m_iDefenseRat = (int)itemtable[i][num++];
			}
			if (itemtable.m_iTableVersion >= 8)
			{
				itemElement.m_iEffect2 = (int)itemtable[i][num++];
				itemElement.m_iSound2 = (int)itemtable[i][num++];
			}
			if (itemtable.m_iTableVersion >= 9)
			{
				itemElement.m_iCashAble = (int)itemtable[i][num++];
			}
			script.m_pItemData[i + 1] = itemElement;
		}
		script.m_pItemStringData = new StringTableElement[itemstring.m_iTableSize + 1];
		for (int j = 0; j < itemstring.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)itemstring[j][num2++];
			stringTableElement.m_strComment = (string)itemstring[j][num2++];
			stringTableElement.m_strComment1 = (string)itemstring[j][num2++];
			if (itemstring.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)itemstring[j][num2++];
			}
			if (itemstring.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)itemstring[j][num2++];
			}
			script.m_pItemStringData[j + 1] = stringTableElement;
		}
		script.m_pItemMeshData = new MeshNameElement[itemcmesh.m_iTableSize + 1];
		for (int k = 0; k < itemcmesh.m_iTableSize; k++)
		{
			int num3 = 0;
			MeshNameElement meshNameElement = new MeshNameElement();
			meshNameElement.m_pstrMMeshModelString = (string)itemcmesh[k][num3++];
			if (itemcmesh.m_iTableVersion == 1)
			{
				script.m_pItemMeshData[k + 1] = meshNameElement;
				continue;
			}
			meshNameElement.m_pstrMTextureString = (string)itemcmesh[k][num3++];
			meshNameElement.m_pstrMTextureString2 = (string)itemcmesh[k][num3++];
			meshNameElement.m_pstrFMeshModelString = (string)itemcmesh[k][num3++];
			meshNameElement.m_pstrFTextureString = (string)itemcmesh[k][num3++];
			meshNameElement.m_pstrFTextureString2 = (string)itemcmesh[k][num3++];
			script.m_pItemMeshData[k + 1] = meshNameElement;
		}
		script.m_pItemIconData = new IconElement[itemicon.m_iTableSize + 1];
		for (int l = 0; l < itemicon.m_iTableSize; l++)
		{
			int num4 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)itemicon[l][num4++];
			iconElement.m_iIconNumber = (int)itemicon[l][num4++];
			script.m_pItemIconData[l + 1] = iconElement;
		}
		script.m_pItemSoundData = new SoundElement[itemsound.m_iTableSize + 1];
		for (int m = 0; m < itemsound.m_iTableSize; m++)
		{
			int num5 = 0;
			SoundElement soundElement = new SoundElement();
			soundElement.m_pstrSoundString1 = (string)itemsound[m][num5++];
			soundElement.m_pstrSoundString2 = (string)itemsound[m][num5++];
			soundElement.m_pstrSoundString3 = (string)itemsound[m][num5++];
			script.m_pItemSoundData[m + 1] = soundElement;
		}
	}

	private static void CreateNpc(NpcTableScript script, Reader npctable, Reader npcstring, Reader npcicon, Reader npcbarker, Reader npcmesh, Reader npcGroup, Reader serstring)
	{
		if (npctable.m_iTableVersion != 17 && npctable.m_iTableVersion != 16)
		{
			Debug.Log("can not convert npc table. because not match version " + npctable.m_iTableVersion);
			return;
		}
		script.m_pNpcData = new NpcTableElement[npctable.m_iTableSize + 1];
		for (int i = 0; i < npctable.m_iTableSize; i++)
		{
			int num = 0;
			NpcTableElement npcTableElement = new NpcTableElement();
			npcTableElement.m_iNpcNumber = (int)npctable[i][num++];
			npcTableElement.m_iDifficulty = (int)npctable[i][num++];
			npcTableElement.m_iNpcName = (int)npctable[i][num++];
			npcTableElement.m_iComment = (int)npctable[i][num++];
			npcTableElement.m_iTeam = (int)npctable[i][num++];
			npcTableElement.m_iNpcLevel = (int)npctable[i][num++];
			npcTableElement.m_iNpcType = (int)npctable[i][num++];
			npcTableElement.m_iHNpc = (int)npctable[i][num++];
			npcTableElement.m_iHNpcNum = (int)npctable[i][num++];
			npcTableElement.m_iNpcStyle = (int)npctable[i][num++];
			npcTableElement.m_iLegStyle = (int)npctable[i][num++];
			npcTableElement.m_iAiType = (int)npctable[i][num++];
			npcTableElement.m_iHP = (int)npctable[i][num++];
			npcTableElement.m_iHPRegen = (int)npctable[i][num++];
			npcTableElement.m_iDropType = (int)npctable[i][num++];
			npcTableElement.m_iRegenTime = (int)npctable[i][num++];
			npcTableElement.m_iHeight = (int)npctable[i][num++];
			npcTableElement.m_iRadius = (int)npctable[i][num++];
			npcTableElement.m_fScale = (float)npctable[i][num++];
			npcTableElement.m_iPower = (int)npctable[i][num++];
			npcTableElement.m_iAccuracy = (int)npctable[i][num++];
			npcTableElement.m_iProtection = (int)npctable[i][num++];
			npcTableElement.m_iDodge = (int)npctable[i][num++];
			npcTableElement.m_iWalkSpeed = (int)npctable[i][num++];
			npcTableElement.m_iRunSpeed = (int)npctable[i][num++];
			npcTableElement.m_fAnimationSpeed = (float)npctable[i][num++];
			npcTableElement.m_fWalkAnimationSpeed = (float)npctable[i][num++];
			npcTableElement.m_fRunAnimationSpeed = (float)npctable[i][num++];
			npcTableElement.m_iSwimSpeed = (int)npctable[i][num++];
			npcTableElement.m_iJumpHeight = (int)npctable[i][num++];
			npcTableElement.m_iJumpDistance = (int)npctable[i][num++];
			npcTableElement.m_iSightRange = (int)npctable[i][num++];
			npcTableElement.m_iIdleRange = (int)npctable[i][num++];
			npcTableElement.m_iCombatRange = (int)npctable[i][num++];
			npcTableElement.m_iAtkRange = (int)npctable[i][num++];
			npcTableElement.m_iAtkAngle = (int)npctable[i][num++];
			npcTableElement.m_iEffectArea = (int)npctable[i][num++];
			npcTableElement.m_iTargetMode = (int)npctable[i][num++];
			npcTableElement.m_iTargetNumber = (int)npctable[i][num++];
			npcTableElement.m_iInitalTime = (int)npctable[i][num++];
			npcTableElement.m_iDeliverTime = (int)npctable[i][num++];
			npcTableElement.m_iDelayTime = (int)npctable[i][num++];
			npcTableElement.m_iDurationTime = (int)npctable[i][num++];
			npcTableElement.m_iMegaType = (int)npctable[i][num++];
			npcTableElement.m_iMegaTypeProb = (int)npctable[i][num++];
			npcTableElement.m_iMegaAni = (int)npctable[i][num++];
			npcTableElement.m_iMegaString = (int)npctable[i][num++];
			npcTableElement.m_iCorruptionType = (int)npctable[i][num++];
			npcTableElement.m_iCorruptionTypeProb = (int)npctable[i][num++];
			npcTableElement.m_iCorruptionString = (int)npctable[i][num++];
			npcTableElement.m_iActiveSkill1 = (int)npctable[i][num++];
			npcTableElement.m_iActiveSkill1Prob = (int)npctable[i][num++];
			npcTableElement.m_iActiveSkill1Ani = (int)npctable[i][num++];
			npcTableElement.m_iActiveSkill1String = (int)npctable[i][num++];
			npcTableElement.m_iActiveSkill2 = (int)npctable[i][num++];
			npcTableElement.m_iActiveSkill2Prob = (int)npctable[i][num++];
			npcTableElement.m_iActiveSkill2Ani = (int)npctable[i][num++];
			npcTableElement.m_iActiveSkill2String = (int)npctable[i][num++];
			npcTableElement.m_iSupportSkill = (int)npctable[i][num++];
			npcTableElement.m_iSupportSkillAni = (int)npctable[i][num++];
			npcTableElement.m_iSupportSkillString = (int)npctable[i][num++];
			npcTableElement.m_iPassiveBuff = (int)npctable[i][num++];
			npcTableElement.m_iMesh = (int)npctable[i][num++];
			npcTableElement.m_iIcon1 = (int)npctable[i][num++];
			npcTableElement.m_iMapIcon = (int)npctable[i][num++];
			npcTableElement.m_iEffect = (int)npctable[i][num++];
			npcTableElement.m_iSound = (int)npctable[i][num++];
			npcTableElement.m_iBarkerType = (int)npctable[i][num++];
			npcTableElement.m_iBarkerNumber = (int)npctable[i][num++];
			if (npctable.m_iTableVersion >= 17)
			{
				npcTableElement.m_iServiceNumber = (int)npctable[i][num++];
			}
			script.m_pNpcData[i + 1] = npcTableElement;
		}
		script.m_pNpcStringData = new StringTableElement[npcstring.m_iTableSize + 1];
		for (int j = 0; j < npcstring.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)npcstring[j][num2++];
			stringTableElement.m_strComment = (string)npcstring[j][num2++];
			stringTableElement.m_strComment1 = (string)npcstring[j][num2++];
			if (npcstring.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)npcstring[j][num2++];
			}
			if (npcstring.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)npcstring[j][num2++];
			}
			script.m_pNpcStringData[j + 1] = stringTableElement;
		}
		script.m_pNpcBarkerData = new StringTableElement[npcbarker.m_iTableSize + 1];
		for (int k = 0; k < npcbarker.m_iTableSize; k++)
		{
			int num3 = 0;
			StringTableElement stringTableElement2 = new StringTableElement();
			stringTableElement2.m_strName = (string)npcbarker[k][num3++];
			stringTableElement2.m_strComment = (string)npcbarker[k][num3++];
			stringTableElement2.m_strComment1 = (string)npcbarker[k][num3++];
			if (npcbarker.m_iTableVersion >= 2)
			{
				stringTableElement2.m_strComment2 = (string)npcbarker[k][num3++];
			}
			if (npcbarker.m_iTableVersion >= 3)
			{
				stringTableElement2.m_iExtraNumber = (int)npcbarker[k][num3++];
			}
			script.m_pNpcBarkerData[k + 1] = stringTableElement2;
		}
		script.m_pNpcMeshData = new MeshNameElement[npcmesh.m_iTableSize + 1];
		for (int l = 0; l < npcmesh.m_iTableSize; l++)
		{
			int num4 = 0;
			MeshNameElement meshNameElement = new MeshNameElement();
			meshNameElement.m_pstrMMeshModelString = (string)npcmesh[l][num4++];
			if (npcmesh.m_iTableVersion == 1)
			{
				script.m_pNpcMeshData[l + 1] = meshNameElement;
				continue;
			}
			meshNameElement.m_pstrMTextureString = (string)npcmesh[l][num4++];
			meshNameElement.m_pstrMTextureString2 = (string)npcmesh[l][num4++];
			meshNameElement.m_pstrFMeshModelString = (string)npcmesh[l][num4++];
			meshNameElement.m_pstrFTextureString = (string)npcmesh[l][num4++];
			meshNameElement.m_pstrFTextureString2 = (string)npcmesh[l][num4++];
			script.m_pNpcMeshData[l + 1] = meshNameElement;
		}
		script.m_pNpcIconData = new IconElement[npcicon.m_iTableSize + 1];
		for (int m = 0; m < npcicon.m_iTableSize; m++)
		{
			int num5 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)npcicon[m][num5++];
			iconElement.m_iIconNumber = (int)npcicon[m][num5++];
			script.m_pNpcIconData[m + 1] = iconElement;
		}
		script.m_pNpcGroupData = new NpcGroupTableElement[npcGroup.m_iTableSize + 1];
		for (int n = 0; n < npcGroup.m_iTableSize; n++)
		{
			int num6 = 0;
			NpcGroupTableElement npcGroupTableElement = new NpcGroupTableElement();
			npcGroupTableElement.iMember1 = (int)npcGroup[n][num6++];
			npcGroupTableElement.iMember2 = (int)npcGroup[n][num6++];
			npcGroupTableElement.iMember3 = (int)npcGroup[n][num6++];
			npcGroupTableElement.iMember4 = (int)npcGroup[n][num6++];
			npcGroupTableElement.iMember5 = (int)npcGroup[n][num6++];
			script.m_pNpcGroupData[n + 1] = npcGroupTableElement;
		}
		script.m_pNpcServiceData = new ServiceString[serstring.m_iTableSize + 1];
		for (int num7 = 0; num7 < serstring.m_iTableSize; num7++)
		{
			int num8 = 0;
			ServiceString serviceString = new ServiceString();
			serviceString.iMember = (int)serstring[num7][num8++];
			serviceString.m_strService = (string)serstring[num7][num8++];
			script.m_pNpcServiceData[num7 + 1] = serviceString;
		}
	}

	private static void CreateXcomTable(XComTableScript script, Reader data)
	{
		script.m_pXComData = new XComElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			XComElement xComElement = new XComElement();
			xComElement.m_iXcomNumber = (int)data[i][num++];
			xComElement.m_iXpos = (int)data[i][num++];
			xComElement.m_iYpos = (int)data[i][num++];
			xComElement.m_iZpos = (int)data[i][num++];
			xComElement.m_iZone = (int)data[i][num++];
			xComElement.m_iFree = (int)data[i][num++];
			xComElement.m_iRegenRangeMin = (int)data[i][num++];
			xComElement.m_iRegenRangeMax = (int)data[i][num++];
			if (data.m_iTableVersion == 2)
			{
				xComElement.m_iWarpNumber = (int)data[i][num++];
			}
			script.m_pXComData[i + 1] = xComElement;
		}
	}

	private static void CreateVendorTable(VendorTableScript script, Reader data)
	{
		script.m_pItemData = new VendorItemElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			VendorItemElement vendorItemElement = new VendorItemElement();
			vendorItemElement.m_iNpcNumber = (int)data[i][num++];
			vendorItemElement.m_iSortNumber = (int)data[i][num++];
			vendorItemElement.m_iItemType = (int)data[i][num++];
			vendorItemElement.m_iitemID = (int)data[i][num++];
			vendorItemElement.m_iSellCost = (int)data[i][num++];
			script.m_pItemData[i + 1] = vendorItemElement;
		}
	}

	private static void CreateCreationItemTable(CreationItemTableScript script, Reader data)
	{
		script.m_pCreationItemData = new CreationItemElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			CreationItemElement creationItemElement = new CreationItemElement();
			creationItemElement.m_iShirtM = (int)data[i][num++];
			creationItemElement.m_iPantsM = (int)data[i][num++];
			creationItemElement.m_iShoesM = (int)data[i][num++];
			creationItemElement.m_iHairM = (int)data[i][num++];
			creationItemElement.m_iFaceM = (int)data[i][num++];
			creationItemElement.m_iShirtF = (int)data[i][num++];
			creationItemElement.m_iPantsF = (int)data[i][num++];
			creationItemElement.m_iShoesF = (int)data[i][num++];
			creationItemElement.m_iHairF = (int)data[i][num++];
			creationItemElement.m_iFaceF = (int)data[i][num++];
			creationItemElement.m_iWeapon = (int)data[i][num++];
			script.m_pCreationItemData[i + 1] = creationItemElement;
		}
	}

	private static void CreateFirstUseTable(FirstUseTableScript script, Reader data, Reader stringdata)
	{
		script.m_pFirstUseData = new FirstUseTableElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			FirstUseTableElement firstUseTableElement = new FirstUseTableElement();
			firstUseTableElement.m_iString = (int)data[i][num++];
			firstUseTableElement.m_iCompDuration = (int)data[i][num++];
			firstUseTableElement.m_iIconDuration = (int)data[i][num++];
			firstUseTableElement.m_iHelpSub = (int)data[i][num++];
			firstUseTableElement.m_iHelpMain = (int)data[i][num++];
			script.m_pFirstUseData[i + 1] = firstUseTableElement;
		}
		script.m_pFirstUseString = new StringTableElement[stringdata.m_iTableSize + 1];
		for (int j = 0; j < stringdata.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)stringdata[j][num2++];
			stringTableElement.m_strComment = (string)stringdata[j][num2++];
			stringTableElement.m_strComment1 = (string)stringdata[j][num2++];
			if (stringdata.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)stringdata[j][num2++];
			}
			if (stringdata.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)stringdata[j][num2++];
			}
			script.m_pFirstUseString[j + 1] = stringTableElement;
		}
	}

	private static void CreateRulesTable(RulesTableScript script, Reader data, Reader stringdata)
	{
		script.m_pRulesData = new RulesTableElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			RulesTableElement rulesTableElement = new RulesTableElement();
			rulesTableElement.m_iString = (int)data[i][num++];
			rulesTableElement.m_iImage = (int)data[i][num++];
			rulesTableElement.m_iPrev = (int)data[i][num++];
			rulesTableElement.m_iNext = (int)data[i][num++];
			script.m_pRulesData[i + 1] = rulesTableElement;
		}
		script.m_pRulesString = new StringTableElement[stringdata.m_iTableSize + 1];
		for (int j = 0; j < stringdata.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)stringdata[j][num2++];
			stringTableElement.m_strComment = (string)stringdata[j][num2++];
			stringTableElement.m_strComment1 = (string)stringdata[j][num2++];
			if (stringdata.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)stringdata[j][num2++];
			}
			if (stringdata.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)stringdata[j][num2++];
			}
			script.m_pRulesString[j + 1] = stringTableElement;
		}
	}

	private static void CreateHelpTable(HelpTableScript script, Reader data, Reader stringdata, Reader data1, Reader data2, Reader stringdata1)
	{
		script.m_pHelpData = new HelpTableElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			HelpTableElement helpTableElement = new HelpTableElement();
			helpTableElement.m_iTitleStartString = (int)data[i][num++];
			helpTableElement.m_iSubEndString = (int)data[i][num++];
			script.m_pHelpData[i + 1] = helpTableElement;
		}
		script.m_pHelpString = new StringTableElement[stringdata.m_iTableSize + 1];
		for (int j = 0; j < stringdata.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)stringdata[j][num2++];
			stringTableElement.m_strComment = (string)stringdata[j][num2++];
			stringTableElement.m_strComment1 = (string)stringdata[j][num2++];
			if (stringdata.m_iTableVersion >= 2)
			{
				stringTableElement.m_strComment2 = (string)stringdata[j][num2++];
			}
			if (stringdata.m_iTableVersion >= 3)
			{
				stringTableElement.m_iExtraNumber = (int)stringdata[j][num2++];
			}
			script.m_pHelpString[j + 1] = stringTableElement;
		}
		script.m_pHelpPageData = new HelpPageTableElement[data1.m_iTableSize + 1];
		for (int k = 0; k < data1.m_iTableSize; k++)
		{
			int num3 = 0;
			HelpPageTableElement helpPageTableElement = new HelpPageTableElement();
			helpPageTableElement.m_iStartContent = (int)data1[k][num3++];
			helpPageTableElement.m_iEndContent = (int)data1[k][num3++];
			script.m_pHelpPageData[k + 1] = helpPageTableElement;
		}
		script.m_pHelpPageDescData = new HelpPageDescTableElement[data2.m_iTableSize + 1];
		for (int l = 0; l < data2.m_iTableSize; l++)
		{
			int num4 = 0;
			HelpPageDescTableElement helpPageDescTableElement = new HelpPageDescTableElement();
			helpPageDescTableElement.m_iType = (int)data2[l][num4++];
			helpPageDescTableElement.m_iSize = (int)data2[l][num4++];
			helpPageDescTableElement.m_iColor = (int)data2[l][num4++];
			helpPageDescTableElement.m_iString = (int)data2[l][num4++];
			script.m_pHelpPageDescData[l + 1] = helpPageDescTableElement;
		}
		script.m_pHelpPageString = new StringTableElement[stringdata1.m_iTableSize + 1];
		for (int m = 0; m < stringdata1.m_iTableSize; m++)
		{
			int num5 = 0;
			StringTableElement stringTableElement2 = new StringTableElement();
			stringTableElement2.m_strName = (string)stringdata1[m][num5++];
			stringTableElement2.m_strComment = (string)stringdata1[m][num5++];
			stringTableElement2.m_strComment1 = (string)stringdata1[m][num5++];
			if (stringdata1.m_iTableVersion >= 2)
			{
				stringTableElement2.m_strComment2 = (string)stringdata1[m][num5++];
			}
			if (stringdata1.m_iTableVersion >= 3)
			{
				stringTableElement2.m_iExtraNumber = (int)stringdata1[m][num5++];
			}
			script.m_pHelpPageString[m + 1] = stringTableElement2;
		}
	}

	private static void CutSceneTable(CutSceneTableScript script, Reader data)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int key = (int)data[i][0];
			int num = (int)data[i][1];
			if (dictionary.ContainsKey(key))
			{
				dictionary[key]++;
			}
			else
			{
				dictionary.Add(key, 1);
			}
		}
		Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator();
		script.m_SceneData = new CutSceneElement[dictionary.Count];
		for (int j = 0; j < script.m_SceneData.Length; j++)
		{
			if (!enumerator.MoveNext())
			{
				break;
			}
			script.m_SceneData[j] = new CutSceneElement();
			script.m_SceneData[j].m_iEvent = enumerator.Current.Key;
			script.m_SceneData[j].m_TextElement = new CutSceneTableElement[enumerator.Current.Value];
		}
		for (int k = 0; k < data.m_iTableSize; k++)
		{
			int key = (int)data[k][0];
			int num = (int)data[k][1];
			string strText = (string)data[k][2];
			CutSceneTableElement cutSceneTableElement = new CutSceneTableElement();
			cutSceneTableElement.m_iLine = num;
			cutSceneTableElement.m_strText = strText;
			script.AddSceneTableElement(key, cutSceneTableElement);
		}
	}

	private static void CreateCombiningTable(CombiningTableScript script, Reader data)
	{
		script.m_pCombiningData = new CombiningElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			CombiningElement combiningElement = new CombiningElement();
			combiningElement.m_iLevelGap = (int)data[i][num++];
			combiningElement.m_fSameGrade = (float)data[i][num++];
			combiningElement.m_fOneGrade = (float)data[i][num++];
			combiningElement.m_fTwoGrade = (float)data[i][num++];
			combiningElement.m_fThreeGrade = (float)data[i][num++];
			combiningElement.m_fLevelGapStandard = (float)data[i][num++];
			combiningElement.m_iLookConstant = (int)data[i][num++];
			combiningElement.m_iStatConstant = (int)data[i][num++];
			script.m_pCombiningData[i + 1] = combiningElement;
		}
	}

	private static void CreateFilterTable(FilterTableScript script, Reader whiteFilter, Reader blackFilter, Reader nameFilter)
	{
		script.m_pWhiteFilterData = new FilterElement[whiteFilter.m_iTableSize + 1];
		for (int i = 0; i < whiteFilter.m_iTableSize; i++)
		{
			int num = 0;
			FilterElement filterElement = new FilterElement();
			filterElement.m_strText = (string)whiteFilter[i][num++];
			script.m_pWhiteFilterData[i + 1] = filterElement;
		}
		script.m_pBlackFilterData = new FilterElement[blackFilter.m_iTableSize + 1];
		for (int j = 0; j < blackFilter.m_iTableSize; j++)
		{
			int num2 = 0;
			FilterElement filterElement2 = new FilterElement();
			filterElement2.m_strText = (string)blackFilter[j][num2++];
			script.m_pBlackFilterData[j + 1] = filterElement2;
		}
		script.m_pNameFilterData = new FilterElement[nameFilter.m_iTableSize + 1];
		for (int k = 0; k < nameFilter.m_iTableSize; k++)
		{
			int num3 = 0;
			FilterElement filterElement3 = new FilterElement();
			filterElement3.m_strText = (string)nameFilter[k][num3++];
			script.m_pNameFilterData[k + 1] = filterElement3;
		}
	}

	private static void CreateClassTable(ClassTableScript script, Reader classType, Reader classString, Reader classWpnType, Reader classIcon)
	{
		script.m_pClassTypeData = new ClassTypeElement[classType.m_iTableSize + 1];
		for (int i = 0; i < classType.m_iTableSize; i++)
		{
			int num = 0;
			ClassTypeElement classTypeElement = new ClassTypeElement();
			classTypeElement.m_iClassNum = (int)classType[i][num++];
			classTypeElement.m_iClassName = (int)classType[i][num++];
			classTypeElement.m_iWpnType1 = (int)classType[i][num++];
			classTypeElement.m_iWpnType2 = (int)classType[i][num++];
			classTypeElement.m_iBasicWpn = (int)classType[i][num++];
			classTypeElement.m_iBonusHP = (int)classType[i][num++];
			classTypeElement.m_iBonusPow = (int)classType[i][num++];
			classTypeElement.m_iBonusAcc = (int)classType[i][num++];
			classTypeElement.m_iBonusPro = (int)classType[i][num++];
			classTypeElement.m_iBonusDod = (int)classType[i][num++];
			classTypeElement.m_iIcon = (int)classType[i][num++];
			script.m_pClassTypeData[i + 1] = classTypeElement;
		}
		script.m_pClassString = new StringTableElement[classString.m_iTableSize + 1];
		for (int j = 0; j < classString.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)classString[j][num2++];
			stringTableElement.m_strComment = (string)classString[j][num2++];
			script.m_pClassString[j + 1] = stringTableElement;
		}
		script.m_pClassWpnTypeData = new ClassWpnTypeElement[classWpnType.m_iTableSize + 1];
		for (int k = 0; k < classWpnType.m_iTableSize; k++)
		{
			int num3 = 0;
			ClassWpnTypeElement classWpnTypeElement = new ClassWpnTypeElement();
			classWpnTypeElement.m_iWpnType = (int)classWpnType[k][num3++];
			classWpnTypeElement.m_iRateOfFire = (int)classWpnType[k][num3++];
			classWpnTypeElement.m_iOverheatMax = (int)classWpnType[k][num3++];
			classWpnTypeElement.m_iOverheatUse = (int)classWpnType[k][num3++];
			classWpnTypeElement.m_iUnuseCool = (int)classWpnType[k][num3++];
			classWpnTypeElement.m_iUseCool = (int)classWpnType[k][num3++];
			classWpnTypeElement.m_iCoolTime = (int)classWpnType[k][num3++];
			classWpnTypeElement.m_iOverheatEffect = (int)classWpnType[k][num3++];
			script.m_pClassWpnTypeData[k + 1] = classWpnTypeElement;
		}
		script.m_pClassIconData = new IconElement[classIcon.m_iTableSize + 1];
		for (int l = 0; l < classIcon.m_iTableSize; l++)
		{
			int num4 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)classIcon[l][num4++];
			iconElement.m_iIconNumber = (int)classIcon[l][num4++];
			script.m_pClassIconData[l + 1] = iconElement;
		}
	}

	private static void CreateEnchantTable(EnchantTableScript script, Reader data)
	{
		script.m_pEnchantData = new EnchantElement[data.m_iTableSize + 1];
		for (int i = 0; i < data.m_iTableSize; i++)
		{
			int num = 0;
			EnchantElement enchantElement = new EnchantElement();
			enchantElement.m_iEnchantGrade = (int)data[i][num++];
			enchantElement.m_iCost = (int)data[i][num++];
			enchantElement.m_iClass = (int)data[i][num++];
			enchantElement.m_iWpnMatter = (int)data[i][num++];
			enchantElement.m_iCostumeMatter = (int)data[i][num++];
			enchantElement.m_iProbability = (int)data[i][num++];
			enchantElement.m_iOffenceUp = (int)data[i][num++];
			enchantElement.m_iDefenceUp = (int)data[i][num++];
			enchantElement.m_iFailType = (int)data[i][num++];
			enchantElement.m_iNoDropProb = (int)data[i][num++];
			enchantElement.m_iOneDropProb = (int)data[i][num++];
			enchantElement.m_iTwoDropProb = (int)data[i][num++];
			enchantElement.m_iThreeDropProb = (int)data[i][num++];
			enchantElement.m_iFourDropProb = (int)data[i][num++];
			script.m_pEnchantData[i + 1] = enchantElement;
		}
	}

	private static void CreateClassSkillTable(ClassSkillTableScript script, Reader classCharging, Reader classManager, Reader classSkill, Reader classString, Reader classBuff, Reader classIcon, Reader classSound, Reader classCondition)
	{
		script.m_pClassSkillChargingElement = new ClassSkillChargingElement[classCharging.m_iTableSize + 1];
		for (int i = 0; i < classCharging.m_iTableSize; i++)
		{
			int num = 0;
			ClassSkillChargingElement classSkillChargingElement = new ClassSkillChargingElement();
			classSkillChargingElement.m_iMax = (int)classCharging[i][num++];
			classSkillChargingElement.m_iStandard = (int)classCharging[i][num++];
			classSkillChargingElement.m_fTickplus = (int)classCharging[i][num++];
			classSkillChargingElement.m_fTickminus = (int)classCharging[i][num++];
			classSkillChargingElement.m_iAttackplus = (int)classCharging[i][num++];
			classSkillChargingElement.m_iDefensplus = (int)classCharging[i][num++];
			classSkillChargingElement.m_iDeadline = (int)classCharging[i][num++];
			classSkillChargingElement.m_iDeaddown = (int)classCharging[i][num++];
			script.m_pClassSkillChargingElement[i + 1] = classSkillChargingElement;
		}
		script.m_pSkillManagerData = new ClassSkillManagerElement[classManager.m_iTableSize + 1];
		for (int j = 0; j < classManager.m_iTableSize; j++)
		{
			int num2 = 0;
			ClassSkillManagerElement classSkillManagerElement = new ClassSkillManagerElement();
			classSkillManagerElement.m_iPriority = (int)classManager[j][num2++];
			classSkillManagerElement.m_iSkillbutton = (int)classManager[j][num2++];
			classSkillManagerElement.m_iSkillNumber = (int)classManager[j][num2++];
			classSkillManagerElement.m_iConditionChar = (int)classManager[j][num2++];
			classSkillManagerElement.m_iConditionSkill = (int)classManager[j][num2++];
			classSkillManagerElement.m_iKeyMintime = (int)classManager[j][num2++];
			classSkillManagerElement.m_iKeyMaxtime = (int)classManager[j][num2++];
			classSkillManagerElement.m_iMotionSkipTime = (int)classManager[j][num2++];
			script.m_pSkillManagerData[j + 1] = classSkillManagerElement;
		}
		script.m_pSkillData = new ClassSkilElement[classSkill.m_iTableSize + 1];
		for (int k = 0; k < classSkill.m_iTableSize; k++)
		{
			int num3 = 0;
			ClassSkilElement classSkilElement = new ClassSkilElement();
			classSkilElement.m_iSkillNumber = (int)classSkill[k][num3++];
			classSkilElement.m_iSkillType = (int)classSkill[k][num3++];
			classSkilElement.m_iEffectTarget = (int)classSkill[k][num3++];
			classSkilElement.m_iEffectType = (int)classSkill[k][num3++];
			classSkilElement.m_iTargetType = (int)classSkill[k][num3++];
			classSkilElement.m_iValueA_Type = (int)classSkill[k][num3++];
			for (int l = 0; l < 4; l++)
			{
				classSkilElement.m_iValueA[l] = (int)classSkill[k][num3++];
			}
			classSkilElement.m_iValueB_Type = (int)classSkill[k][num3++];
			for (int m = 0; m < 4; m++)
			{
				classSkilElement.m_iValueB[m] = (int)classSkill[k][num3++];
			}
			classSkilElement.m_iValueC_Type = (int)classSkill[k][num3++];
			for (int n = 0; n < 4; n++)
			{
				classSkilElement.m_iValueC[n] = (int)classSkill[k][num3++];
			}
			classSkilElement.m_iEffectRange = (int)classSkill[k][num3++];
			classSkilElement.m_iEffectAngle = (int)classSkill[k][num3++];
			classSkilElement.m_iEffectArea = (int)classSkill[k][num3++];
			classSkilElement.m_iCoolTime = (int)classSkill[k][num3++];
			classSkilElement.m_iTargetNumber = (int)classSkill[k][num3++];
			classSkilElement.m_iBatteryDrainType = (int)classSkill[k][num3++];
			for (int num4 = 0; num4 < 4; num4++)
			{
				classSkilElement.m_iBatteryDrainUse[num4] = (int)classSkill[k][num3++];
			}
			classSkilElement.m_iInitialTime = (int)classSkill[k][num3++];
			classSkilElement.m_iDeleverTime = (int)classSkill[k][num3++];
			classSkilElement.m_iDelayTime = (int)classSkill[k][num3++];
			for (int num5 = 0; num5 < 4; num5++)
			{
				classSkilElement.m_iDurationTime[num5] = (int)classSkill[k][num3++];
			}
			classSkilElement.m_iDBType = (int)classSkill[k][num3++];
			classSkilElement.m_iIcon = (int)classSkill[k][num3++];
			classSkilElement.m_iEffect = (int)classSkill[k][num3++];
			classSkilElement.m_iTargetEffect = (int)classSkill[k][num3++];
			classSkilElement.m_iBuffEffect = (int)classSkill[k][num3++];
			classSkilElement.m_iSound = (int)classSkill[k][num3++];
			classSkilElement.m_iCoolType = (int)classSkill[k][num3++];
			classSkilElement.m_iClassType = (int)classSkill[k][num3++];
			classSkilElement.m_iClassNum = (int)classSkill[k][num3++];
			classSkilElement.m_iWpnType = (int)classSkill[k][num3++];
			classSkilElement.m_iDisCharging = (int)classSkill[k][num3++];
			classSkilElement.m_iPlusCharging = (int)classSkill[k][num3++];
			classSkilElement.m_iMoveType = (int)classSkill[k][num3++];
			classSkilElement.m_iMoveSpeed = (int)classSkill[k][num3++];
			classSkilElement.m_iJumpPower = (int)classSkill[k][num3++];
			classSkilElement.m_iSkillLevel = (int)classSkill[k][num3++];
			classSkilElement.m_iAnimationTime = (int)classSkill[k][num3++];
			script.m_pSkillData[k + 1] = classSkilElement;
		}
		script.m_pSkillString = new ClassSkillString[classString.m_iTableSize + 1];
		for (int num6 = 0; num6 < classString.m_iTableSize; num6++)
		{
			int num7 = 0;
			ClassSkillString classSkillString = new ClassSkillString();
			classSkillString.m_SkillName = (string)classString[num6][num7++];
			classSkillString.m_ClassName = (string)classString[num6][num7++];
			classSkillString.m_WpnName = (string)classString[num6][num7++];
			classSkillString.m_skillAccount1 = (string)classString[num6][num7++];
			classSkillString.m_skillAccount2 = (string)classString[num6][num7++];
			classSkillString.m_animationName = (string)classString[num6][num7++];
			script.m_pSkillString[num6 + 1] = classSkillString;
		}
		script.m_pSkillBuffElement = new ClassSkillBuffElement[classBuff.m_iTableSize + 1];
		for (int num8 = 0; num8 < classBuff.m_iTableSize; num8++)
		{
			int num9 = 0;
			ClassSkillBuffElement classSkillBuffElement = new ClassSkillBuffElement();
			classSkillBuffElement.m_iBuffNumber = (int)classBuff[num8][num9++];
			classSkillBuffElement.m_iBuffEffect = (int)classBuff[num8][num9++];
			classSkillBuffElement.m_iBuffEffectInstant = (int)classBuff[num8][num9++];
			script.m_pSkillBuffElement[num8 + 1] = classSkillBuffElement;
		}
		script.m_pSkillIconData = new IconElement[classIcon.m_iTableSize + 1];
		for (int num10 = 0; num10 < classIcon.m_iTableSize; num10++)
		{
			int num11 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)classIcon[num10][num11++];
			iconElement.m_iIconNumber = (int)classIcon[num10][num11++];
			script.m_pSkillIconData[num10 + 1] = iconElement;
		}
		script.m_pSkillSound = new SoundElement[classSound.m_iTableSize + 1];
		for (int num12 = 0; num12 < classSound.m_iTableSize; num12++)
		{
			int num13 = 0;
			SoundElement soundElement = new SoundElement();
			soundElement.m_pstrSoundString1 = (string)classSound[num12][num13++];
			soundElement.m_pstrSoundString2 = (string)classSound[num12][num13++];
			soundElement.m_pstrSoundString3 = (string)classSound[num12][num13++];
			script.m_pSkillSound[num12 + 1] = soundElement;
		}
		script.m_pClassSkillCondition = new ClassSkillConditionElement[classCondition.m_iTableSize + 1];
		for (int num14 = 0; num14 < classCondition.m_iTableSize; num14++)
		{
			int num15 = 0;
			ClassSkillConditionElement classSkillConditionElement = new ClassSkillConditionElement();
			classSkillConditionElement.m_iIndex = (int)classCondition[num14][num15++];
			classSkillConditionElement.m_iBattleCondition = (int)classCondition[num14][num15++];
			classSkillConditionElement.m_iMoveCondition = (int)classCondition[num14][num15++];
			classSkillConditionElement.m_iJumpCondition = (int)classCondition[num14][num15++];
			script.m_pClassSkillCondition[num14 + 1] = classSkillConditionElement;
		}
	}

	private static void CreateSkillBookTable(SkillBookTableScript script, Reader itemtable, Reader classString, Reader classIcon)
	{
		script.m_pSkillBookElement = new SkilBookItemElement[itemtable.m_iTableSize + 1];
		for (int i = 0; i < itemtable.m_iTableSize; i++)
		{
			int num = 0;
			SkilBookItemElement skilBookItemElement = new SkilBookItemElement();
			skilBookItemElement.m_iItemNumber = (int)itemtable[i][num++];
			skilBookItemElement.m_iItemName = (int)itemtable[i][num++];
			skilBookItemElement.m_iComment = (int)itemtable[i][num++];
			skilBookItemElement.m_iTradeAble = (int)itemtable[i][num++];
			skilBookItemElement.m_iItemPrice = (int)itemtable[i][num++];
			skilBookItemElement.m_iItemSellPrice = (int)itemtable[i][num++];
			skilBookItemElement.m_iSellAble = (int)itemtable[i][num++];
			skilBookItemElement.m_iStackNumber = (int)itemtable[i][num++];
			skilBookItemElement.m_iClassNumber = (int)itemtable[i][num++];
			skilBookItemElement.m_iMinLevel = (int)itemtable[i][num++];
			skilBookItemElement.m_iSkillPrev = (int)itemtable[i][num++];
			skilBookItemElement.m_iSkillLearn = (int)itemtable[i][num++];
			skilBookItemElement.m_iIcon = (int)itemtable[i][num++];
			skilBookItemElement.m_iCash = (int)itemtable[i][num++];
			skilBookItemElement.m_iPrecedeSkill = (int)itemtable[i][num++];
			script.m_pSkillBookElement[i + 1] = skilBookItemElement;
		}
		script.m_pSkillBookString = new StringTableElement[classString.m_iTableSize + 1];
		for (int j = 0; j < classString.m_iTableSize; j++)
		{
			int num2 = 0;
			StringTableElement stringTableElement = new StringTableElement();
			stringTableElement.m_strName = (string)classString[j][num2++];
			stringTableElement.m_strComment = (string)classString[j][num2++];
			stringTableElement.m_strComment1 = (string)classString[j][num2++];
			script.m_pSkillBookString[j + 1] = stringTableElement;
		}
		script.m_pSkillBookIconData = new IconElement[classIcon.m_iTableSize + 1];
		for (int k = 0; k < classIcon.m_iTableSize; k++)
		{
			int num3 = 0;
			IconElement iconElement = new IconElement();
			iconElement.m_iIconType = (int)classIcon[k][num3++];
			iconElement.m_iIconNumber = (int)classIcon[k][num3++];
			script.m_pSkillBookIconData[k + 1] = iconElement;
		}
	}
}
