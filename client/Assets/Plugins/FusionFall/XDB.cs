#define DEBUG
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using MySql.Data.MySqlClient;
using UnityEngine;

public class XDB : AssetData
{
	private struct Config
	{
		public static string UserName = "cmog";

		public static string Password = "scooby";

		public static string Url = "ffs1ps10.turner.com";

		public static string DatabaseName = "XDB";

		public static string Pooling = "false";

		private byte _0024PRIVATE_0024;
	}

	private IDbConnection connection;

	public ConnectionState State => HasConnection() ? connection.State : ConnectionState.Closed;

	public bool HasConnection()
	{
		return null != connection;
	}

	public bool IsStateOpen()
	{
		return HasConnection() && ConnectionState.Open == connection.State;
	}

	public static string GetConnectionString()
	{
		return "Server=" + Config.Url + ";Database=" + Config.DatabaseName + ";User ID=" + Config.UserName + ";Password=" + Config.Password + ";Pooling=" + Config.Pooling + "";
	}

	public byte[] ToByteArray(string tableName)
	{
		System.Diagnostics.Debug.Assert(IsStateOpen(), "No Database connection is open.");
		List<byte> list = new List<byte>();
		List<byte> list2 = new List<byte>();
		List<byte> list3 = new List<byte>();
		list3.Add(Encoding.ASCII.GetBytes("#")[0]);
		List<byte> header = GetHeader(tableName);
		list.AddRange(header);
		IDbCommand dbCommand = connection.CreateCommand();
		string commandText = "SELECT * FROM `" + Config.DatabaseName + "`.`" + tableName + "` ORDER BY ID";
		dbCommand.CommandText = commandText;
		IDataReader dataReader = dbCommand.ExecuteReader();
		int value = dataReader.FieldCount - 1;
		list.AddRange(BitConverter.GetBytes(value));
		List<byte> list4 = new List<byte>();
		for (int i = 1; i < dataReader.FieldCount; i++)
		{
			string text = dataReader.GetDataTypeName(i).ToUpper();
			string text2 = text;
			if (text2 != null)
			{
				text2 = string.IsInterned(text2);
				if ((object)text2 == "FLOAT")
				{
					list2.Add(2);
					continue;
				}
				if ((object)text2 == "INT")
				{
					list2.Add(1);
					continue;
				}
				if ((object)text2 == "VARCHAR")
				{
					list2.Add(3);
					continue;
				}
				if ((object)text2 == "TEXT" || (object)text2 == "BLOB")
				{
					list2.Add(4);
					continue;
				}
			}
			throw new Exception("Unknown field type read from XDB");
		}
		for (int j = 1; j < dataReader.FieldCount; j++)
		{
			string name = dataReader.GetName(j);
			byte[] bytes = BitConverter.GetBytes(name.Length);
			byte[] bytes2 = Encoding.ASCII.GetBytes(name);
			list3.AddRange(bytes);
			list3.AddRange(bytes2);
		}
		int num = 0;
		while (dataReader.Read())
		{
			num++;
			for (int k = 1; k < dataReader.FieldCount; k++)
			{
				string text3 = dataReader.GetDataTypeName(k).ToUpper();
				string text4 = text3;
				if (text4 != null)
				{
					text4 = string.IsInterned(text4);
					if ((object)text4 == "FLOAT")
					{
						float value2 = float.Parse(dataReader[k].ToString());
						list4.AddRange(BitConverter.GetBytes(value2));
						continue;
					}
					if ((object)text4 == "INT")
					{
						int value3 = int.Parse(dataReader[k].ToString());
						list4.AddRange(BitConverter.GetBytes(value3));
						continue;
					}
					if ((object)text4 == "VARCHAR")
					{
						string s = (((object)dataReader[k].GetType() == typeof(DBNull)) ? "null" : ((string)dataReader[k]));
						byte[] bytes3 = Encoding.ASCII.GetBytes(s);
						byte[] bytes4 = BitConverter.GetBytes(bytes3.Length);
						list4.AddRange(bytes4);
						list4.AddRange(bytes3);
						continue;
					}
					if ((object)text4 == "TEXT" || (object)text4 == "BLOB")
					{
						string s2 = (((object)dataReader[k].GetType() == typeof(DBNull)) ? "null" : ((string)dataReader[k]));
						byte[] bytes5 = Encoding.Unicode.GetBytes(s2);
						byte[] bytes6 = BitConverter.GetBytes(bytes5.Length);
						list4.AddRange(bytes6);
						list4.AddRange(bytes5);
						continue;
					}
				}
				throw new Exception("Unknown field type read from XDB");
			}
		}
		dataReader.Close();
		dataReader = null;
		dbCommand.Dispose();
		dbCommand = null;
		list.AddRange(list2);
		list.AddRange(BitConverter.GetBytes(num));
		list.AddRange(list4);
		list.AddRange(list3);
		return list.ToArray();
	}

	public MemoryStream ToMemoryStream(string tableName)
	{
		System.Diagnostics.Debug.Assert(IsStateOpen(), "No Database connection is open.");
		return new MemoryStream(ToByteArray(tableName));
	}

	public bool OpenConnection()
	{
		if (null != connection)
		{
			CloseConnection();
		}
		connection = new MySqlConnection(GetConnectionString());
		connection.Open();
		UnityEngine.Debug.Log("Open connection to " + Config.Url + "." + Config.DatabaseName + ": " + ((!IsStateOpen()) ? "Fail" : "Success"));
		return IsStateOpen();
	}

	public List<byte> GetHeader(string tableName)
	{
		List<byte> list = new List<byte>();
		byte[] bytes = Encoding.ASCII.GetBytes("Grigon data export file");
		byte[] collection = new byte[32 - bytes.Length];
		byte[] bytes2 = BitConverter.GetBytes(3);
		if (BaseOptions.IsDebug && GetTableVersion(tableName) == -1)
		{
			throw new Exception("Invalid table version for table: " + tableName);
		}
		byte[] bytes3 = BitConverter.GetBytes(GetTableVersion(tableName));
		byte[] collection2 = new byte[24];
		list.AddRange(bytes);
		list.AddRange(collection);
		list.AddRange(bytes2);
		list.AddRange(bytes3);
		list.AddRange(collection2);
		return list;
	}

	public static int GetTableVersion(string tableName)
	{
		string text = tableName;
		if (text != null)
		{
			text = string.IsInterned(text);
			if ((object)text == "ChatTable1st")
			{
				return 1;
			}
			if ((object)text == "ChatTable2nd")
			{
				return 1;
			}
			if ((object)text == "ChatTable3rd")
			{
				return 1;
			}
			if ((object)text == "AITable")
			{
				return 1;
			}
			if ((object)text == "AvatarGrowTable")
			{
				return 4;
			}
			if ((object)text == "AvatarTable")
			{
				return 3;
			}
			if ((object)text == "BarkerTable")
			{
				return 2;
			}
			if ((object)text == "ChatTable")
			{
				return 1;
			}
			if ((object)text == "ChatString")
			{
				return 1;
			}
			if ((object)text == "ChestChangeTable")
			{
				return 2;
			}
			if ((object)text == "ChestIconTable")
			{
				return 1;
			}
			if ((object)text == "ClassIcon")
			{
				return 1;
			}
			if ((object)text == "ClassSkill_BuffEffect")
			{
				return 2;
			}
			if ((object)text == "ClassSkill_Charging")
			{
				return 1;
			}
			if ((object)text == "ClassSkill_Icon")
			{
				return 1;
			}
			if ((object)text == "ClassSkill_Manager")
			{
				return 1;
			}
			if ((object)text == "ClassSkill_Skill")
			{
				return 5;
			}
			if ((object)text == "ClassSkill_Sound")
			{
				return 1;
			}
			if ((object)text == "ClassSkill_String")
			{
				return 1;
			}
			if ((object)text == "ClassString")
			{
				return 1;
			}
			if ((object)text == "ClassTable")
			{
				return 1;
			}
			if ((object)text == "ClassType")
			{
				return 1;
			}
			if ((object)text == "ClassWpnType")
			{
				return 1;
			}
			if ((object)text == "CombatAggroTable")
			{
				return 1;
			}
			if ((object)text == "CombatConstantsTable")
			{
				return 3;
			}
			if ((object)text == "CombiningTable")
			{
				return 1;
			}
			if ((object)text == "Condition_Character")
			{
				return 1;
			}
			if ((object)text == "CutSceneText")
			{
				return 1;
			}
			if ((object)text == "Description")
			{
				return 1;
			}
			if ((object)text == "DescriptionString")
			{
				return 1;
			}
			if ((object)text == "DescriptionTable")
			{
				return 1;
			}
			if ((object)text == "EmoteLink")
			{
				return 1;
			}
			if ((object)text == "EmoteTable")
			{
				return 1;
			}
			if ((object)text == "EmoteTexture")
			{
				return 1;
			}
			if ((object)text == "EnchantStuffItem")
			{
				return 1;
			}
			if ((object)text == "EnchantTable")
			{
				return 1;
			}
			if ((object)text == "FilterTable")
			{
				return 1;
			}
			if ((object)text == "FirstNameTable")
			{
				return 1;
			}
			if ((object)text == "FirstUseString")
			{
				return 1;
			}
			if ((object)text == "FirstUseTable")
			{
				return 1;
			}
			if ((object)text == "FreeZoneTable")
			{
				return 1;
			}
			if ((object)text == "GroupConstantsTable")
			{
				return 1;
			}
			if ((object)text == "GuideStringTable")
			{
				return 1;
			}
			if ((object)text == "GuideTable")
			{
				return 2;
			}
			if ((object)text == "HelpString")
			{
				return 1;
			}
			if ((object)text == "HelpTable")
			{
				return 1;
			}
			if ((object)text == "InstanceTable")
			{
				return 5;
			}
			if ((object)text == "ItemBackIcon")
			{
				return 1;
			}
			if ((object)text == "ItemBackMesh")
			{
				return 2;
			}
			if ((object)text == "ItemBackSound")
			{
				return 1;
			}
			if ((object)text == "ItemBackString")
			{
				return 1;
			}
			if ((object)text == "ItemBackTable")
			{
				return 9;
			}
			if ((object)text == "ItemChestString")
			{
				return 1;
			}
			if ((object)text == "ItemChestTable")
			{
				return 4;
			}
			if ((object)text == "ItemCreationTable")
			{
				return 2;
			}
			if ((object)text == "ItemDropTable")
			{
				return 3;
			}
			if ((object)text == "ItemFaceIcon")
			{
				return 1;
			}
			if ((object)text == "ItemFaceMesh")
			{
				return 2;
			}
			if ((object)text == "ItemFaceSound")
			{
				return 1;
			}
			if ((object)text == "ItemFaceString")
			{
				return 1;
			}
			if ((object)text == "ItemFaceTable")
			{
				return 9;
			}
			if ((object)text == "ItemGeneralIcon")
			{
				return 1;
			}
			if ((object)text == "ItemGeneralString")
			{
				return 1;
			}
			if ((object)text == "ItemGeneralTable")
			{
				return 5;
			}
			if ((object)text == "ItemGlassIcon")
			{
				return 1;
			}
			if ((object)text == "ItemGlassMesh")
			{
				return 2;
			}
			if ((object)text == "ItemGlassSound")
			{
				return 1;
			}
			if ((object)text == "ItemGlassString")
			{
				return 1;
			}
			if ((object)text == "ItemGlassTable")
			{
				return 9;
			}
			if ((object)text == "ItemHatIcon")
			{
				return 1;
			}
			if ((object)text == "ItemHatMesh")
			{
				return 2;
			}
			if ((object)text == "ItemHatSound")
			{
				return 1;
			}
			if ((object)text == "ItemHatString")
			{
				return 1;
			}
			if ((object)text == "ItemHatTable")
			{
				return 9;
			}
			if ((object)text == "ItemHeadIcon")
			{
				return 1;
			}
			if ((object)text == "ItemHeadMesh")
			{
				return 2;
			}
			if ((object)text == "ItemHeadSound")
			{
				return 1;
			}
			if ((object)text == "ItemHeadString")
			{
				return 1;
			}
			if ((object)text == "ItemHeadTable")
			{
				return 9;
			}
			if ((object)text == "ItemPantsIcon")
			{
				return 1;
			}
			if ((object)text == "ItemPantsMesh")
			{
				return 2;
			}
			if ((object)text == "ItemPantsSound")
			{
				return 1;
			}
			if ((object)text == "ItemPantsString")
			{
				return 1;
			}
			if ((object)text == "ItemPantsTable")
			{
				return 9;
			}
			if ((object)text == "ItemQuestIcon")
			{
				return 1;
			}
			if ((object)text == "ItemQuestString")
			{
				return 1;
			}
			if ((object)text == "ItemQuestTable")
			{
				return 2;
			}
			if ((object)text == "ItemShirtIcon")
			{
				return 1;
			}
			if ((object)text == "ItemShirtMesh")
			{
				return 2;
			}
			if ((object)text == "ItemShirtSound")
			{
				return 1;
			}
			if ((object)text == "ItemShirtString")
			{
				return 1;
			}
			if ((object)text == "ItemShirtTable")
			{
				return 9;
			}
			if ((object)text == "ItemShoesIcon")
			{
				return 1;
			}
			if ((object)text == "ItemShoesMesh")
			{
				return 2;
			}
			if ((object)text == "ItemShoesSound")
			{
				return 1;
			}
			if ((object)text == "ItemShoesString")
			{
				return 1;
			}
			if ((object)text == "ItemShoesTable")
			{
				return 9;
			}
			if ((object)text == "ItemSkillBookIcon")
			{
				return 1;
			}
			if ((object)text == "ItemSkillBookString")
			{
				return 1;
			}
			if ((object)text == "ItemSkillBookTable")
			{
				return 5;
			}
			if ((object)text == "ItemVehicleIcon")
			{
				return 1;
			}
			if ((object)text == "ItemVehicleMesh")
			{
				return 2;
			}
			if ((object)text == "ItemVehicleSound")
			{
				return 1;
			}
			if ((object)text == "ItemVehicleString")
			{
				return 1;
			}
			if ((object)text == "ItemVehicleTable")
			{
				return 9;
			}
			if ((object)text == "ItemWpnIcon")
			{
				return 1;
			}
			if ((object)text == "ItemWpnMesh")
			{
				return 2;
			}
			if ((object)text == "ItemWpnSound")
			{
				return 1;
			}
			if ((object)text == "ItemWpnString")
			{
				return 1;
			}
			if ((object)text == "ItemWpnTable")
			{
				return 9;
			}
			if ((object)text == "Journal_ID")
			{
				return 1;
			}
			if ((object)text == "LastNameTable")
			{
				return 1;
			}
			if ((object)text == "LVDiffRevise")
			{
				return 1;
			}
			if ((object)text == "M")
			{
				return 1;
			}
			if ((object)text == "MiddleNameTable")
			{
				return 1;
			}
			if ((object)text == "MissionField")
			{
				return 8;
			}
			if ((object)text == "MissionStringTable")
			{
				return 1;
			}
			if ((object)text == "Mob")
			{
				return 1;
			}
			if ((object)text == "NamefilterTable")
			{
				return 1;
			}
			if ((object)text == "NameString")
			{
				return 1;
			}
			if ((object)text == "Nano")
			{
				return 1;
			}
			if ((object)text == "NanoIcon")
			{
				return 1;
			}
			if ((object)text == "NanoMesh")
			{
				return 2;
			}
			if ((object)text == "NanoString")
			{
				return 1;
			}
			if ((object)text == "NanoTable")
			{
				return 4;
			}
			if ((object)text == "NanoTuneIcon")
			{
				return 1;
			}
			if ((object)text == "NanoTuneString")
			{
				return 1;
			}
			if ((object)text == "NanoTuneTable")
			{
				return 3;
			}
			if ((object)text == "NpcGroup")
			{
				return 1;
			}
			if ((object)text == "NpcIcon")
			{
				return 1;
			}
			if ((object)text == "NpcMesh")
			{
				return 2;
			}
			if ((object)text == "NpcString")
			{
				return 3;
			}
			if ((object)text == "NpcTable")
			{
				return 17;
			}
			if ((object)text == "Reward")
			{
				return 1;
			}
			if ((object)text == "RulesString")
			{
				return 1;
			}
			if ((object)text == "RulesTable")
			{
				return 1;
			}
			if ((object)text == "ServiceString")
			{
				return 1;
			}
			if ((object)text == "ShinyMesh")
			{
				return 2;
			}
			if ((object)text == "ShinyString")
			{
				return 1;
			}
			if ((object)text == "ShinyTable")
			{
				return 1;
			}
			if ((object)text == "SkillBuffEffect")
			{
				return 3;
			}
			if ((object)text == "SkillConstantsTable")
			{
				return 1;
			}
			if ((object)text == "SkillIcon")
			{
				return 1;
			}
			if ((object)text == "SkillString")
			{
				return 1;
			}
			if ((object)text == "SkillTable")
			{
				return 5;
			}
			if ((object)text == "StatusTable")
			{
				return 1;
			}
			if ((object)text == "SystemMessage")
			{
				return 1;
			}
			if ((object)text == "TransIcon")
			{
				return 1;
			}
			if ((object)text == "TransportationMesh")
			{
				return 2;
			}
			if ((object)text == "TransportationTable")
			{
				return 2;
			}
			if ((object)text == "TransportationWarpString")
			{
				return 1;
			}
			if ((object)text == "TransportationWyvernString")
			{
				return 1;
			}
			if ((object)text == "UnfilterTable")
			{
				return 1;
			}
			if ((object)text == "VendorTable")
			{
				return 4;
			}
			if ((object)text == "WarpLocationTable")
			{
				return 3;
			}
			if ((object)text == "WarpTable")
			{
				return 4;
			}
			if ((object)text == "WyvernLocationTable")
			{
				return 3;
			}
			if ((object)text == "XComTable")
			{
				return 1;
			}
		}
		throw new Exception("Version not known for table: " + tableName);
	}

	public void CloseConnection()
	{
		if (null != connection)
		{
			connection.Close();
		}
		connection = null;
	}

	public static XdtTableScript LoadData()
	{
		SortedDictionary<string, Reader> sortedDictionary = new SortedDictionary<string, Reader>();
		XDB xDB = new XDB();
		xDB.OpenConnection();
		string[] table = xDB.Table;
		int num = table.Length;
		for (int i = 0; i < num; i++)
		{
			string text = table[i];
			UnityEngine.Debug.Log("Reading " + text);
			Reader reader = new Reader();
			reader.LoadFile(xDB, text);
			sortedDictionary.Add(text, reader);
		}
		xDB.CloseConnection();
		return AssetData.LoadData(sortedDictionary);
	}
}
