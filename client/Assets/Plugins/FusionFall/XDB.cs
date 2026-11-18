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
				/* C37: text2 = string.IsInterned(text2); comparação por conteúdo abaixo */
				if (text2 == "FLOAT")
				{
					list2.Add(2);
					continue;
				}
				if (text2 == "INT")
				{
					list2.Add(1);
					continue;
				}
				if (text2 == "VARCHAR")
				{
					list2.Add(3);
					continue;
				}
				if (text2 == "TEXT" || text2 == "BLOB")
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
					/* C37: text4 = string.IsInterned(text4); comparação por conteúdo abaixo */
					if (text4 == "FLOAT")
					{
						float value2 = float.Parse(dataReader[k].ToString());
						list4.AddRange(BitConverter.GetBytes(value2));
						continue;
					}
					if (text4 == "INT")
					{
						int value3 = int.Parse(dataReader[k].ToString());
						list4.AddRange(BitConverter.GetBytes(value3));
						continue;
					}
					if (text4 == "VARCHAR")
					{
						string s = (((object)dataReader[k].GetType() == typeof(DBNull)) ? "null" : ((string)dataReader[k]));
						byte[] bytes3 = Encoding.ASCII.GetBytes(s);
						byte[] bytes4 = BitConverter.GetBytes(bytes3.Length);
						list4.AddRange(bytes4);
						list4.AddRange(bytes3);
						continue;
					}
					if (text4 == "TEXT" || text4 == "BLOB")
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
			/* C37: text = string.IsInterned(text); comparação por conteúdo abaixo */
			if (text == "ChatTable1st")
			{
				return 1;
			}
			if (text == "ChatTable2nd")
			{
				return 1;
			}
			if (text == "ChatTable3rd")
			{
				return 1;
			}
			if (text == "AITable")
			{
				return 1;
			}
			if (text == "AvatarGrowTable")
			{
				return 4;
			}
			if (text == "AvatarTable")
			{
				return 3;
			}
			if (text == "BarkerTable")
			{
				return 2;
			}
			if (text == "ChatTable")
			{
				return 1;
			}
			if (text == "ChatString")
			{
				return 1;
			}
			if (text == "ChestChangeTable")
			{
				return 2;
			}
			if (text == "ChestIconTable")
			{
				return 1;
			}
			if (text == "ClassIcon")
			{
				return 1;
			}
			if (text == "ClassSkill_BuffEffect")
			{
				return 2;
			}
			if (text == "ClassSkill_Charging")
			{
				return 1;
			}
			if (text == "ClassSkill_Icon")
			{
				return 1;
			}
			if (text == "ClassSkill_Manager")
			{
				return 1;
			}
			if (text == "ClassSkill_Skill")
			{
				return 5;
			}
			if (text == "ClassSkill_Sound")
			{
				return 1;
			}
			if (text == "ClassSkill_String")
			{
				return 1;
			}
			if (text == "ClassString")
			{
				return 1;
			}
			if (text == "ClassTable")
			{
				return 1;
			}
			if (text == "ClassType")
			{
				return 1;
			}
			if (text == "ClassWpnType")
			{
				return 1;
			}
			if (text == "CombatAggroTable")
			{
				return 1;
			}
			if (text == "CombatConstantsTable")
			{
				return 3;
			}
			if (text == "CombiningTable")
			{
				return 1;
			}
			if (text == "Condition_Character")
			{
				return 1;
			}
			if (text == "CutSceneText")
			{
				return 1;
			}
			if (text == "Description")
			{
				return 1;
			}
			if (text == "DescriptionString")
			{
				return 1;
			}
			if (text == "DescriptionTable")
			{
				return 1;
			}
			if (text == "EmoteLink")
			{
				return 1;
			}
			if (text == "EmoteTable")
			{
				return 1;
			}
			if (text == "EmoteTexture")
			{
				return 1;
			}
			if (text == "EnchantStuffItem")
			{
				return 1;
			}
			if (text == "EnchantTable")
			{
				return 1;
			}
			if (text == "FilterTable")
			{
				return 1;
			}
			if (text == "FirstNameTable")
			{
				return 1;
			}
			if (text == "FirstUseString")
			{
				return 1;
			}
			if (text == "FirstUseTable")
			{
				return 1;
			}
			if (text == "FreeZoneTable")
			{
				return 1;
			}
			if (text == "GroupConstantsTable")
			{
				return 1;
			}
			if (text == "GuideStringTable")
			{
				return 1;
			}
			if (text == "GuideTable")
			{
				return 2;
			}
			if (text == "HelpString")
			{
				return 1;
			}
			if (text == "HelpTable")
			{
				return 1;
			}
			if (text == "InstanceTable")
			{
				return 5;
			}
			if (text == "ItemBackIcon")
			{
				return 1;
			}
			if (text == "ItemBackMesh")
			{
				return 2;
			}
			if (text == "ItemBackSound")
			{
				return 1;
			}
			if (text == "ItemBackString")
			{
				return 1;
			}
			if (text == "ItemBackTable")
			{
				return 9;
			}
			if (text == "ItemChestString")
			{
				return 1;
			}
			if (text == "ItemChestTable")
			{
				return 4;
			}
			if (text == "ItemCreationTable")
			{
				return 2;
			}
			if (text == "ItemDropTable")
			{
				return 3;
			}
			if (text == "ItemFaceIcon")
			{
				return 1;
			}
			if (text == "ItemFaceMesh")
			{
				return 2;
			}
			if (text == "ItemFaceSound")
			{
				return 1;
			}
			if (text == "ItemFaceString")
			{
				return 1;
			}
			if (text == "ItemFaceTable")
			{
				return 9;
			}
			if (text == "ItemGeneralIcon")
			{
				return 1;
			}
			if (text == "ItemGeneralString")
			{
				return 1;
			}
			if (text == "ItemGeneralTable")
			{
				return 5;
			}
			if (text == "ItemGlassIcon")
			{
				return 1;
			}
			if (text == "ItemGlassMesh")
			{
				return 2;
			}
			if (text == "ItemGlassSound")
			{
				return 1;
			}
			if (text == "ItemGlassString")
			{
				return 1;
			}
			if (text == "ItemGlassTable")
			{
				return 9;
			}
			if (text == "ItemHatIcon")
			{
				return 1;
			}
			if (text == "ItemHatMesh")
			{
				return 2;
			}
			if (text == "ItemHatSound")
			{
				return 1;
			}
			if (text == "ItemHatString")
			{
				return 1;
			}
			if (text == "ItemHatTable")
			{
				return 9;
			}
			if (text == "ItemHeadIcon")
			{
				return 1;
			}
			if (text == "ItemHeadMesh")
			{
				return 2;
			}
			if (text == "ItemHeadSound")
			{
				return 1;
			}
			if (text == "ItemHeadString")
			{
				return 1;
			}
			if (text == "ItemHeadTable")
			{
				return 9;
			}
			if (text == "ItemPantsIcon")
			{
				return 1;
			}
			if (text == "ItemPantsMesh")
			{
				return 2;
			}
			if (text == "ItemPantsSound")
			{
				return 1;
			}
			if (text == "ItemPantsString")
			{
				return 1;
			}
			if (text == "ItemPantsTable")
			{
				return 9;
			}
			if (text == "ItemQuestIcon")
			{
				return 1;
			}
			if (text == "ItemQuestString")
			{
				return 1;
			}
			if (text == "ItemQuestTable")
			{
				return 2;
			}
			if (text == "ItemShirtIcon")
			{
				return 1;
			}
			if (text == "ItemShirtMesh")
			{
				return 2;
			}
			if (text == "ItemShirtSound")
			{
				return 1;
			}
			if (text == "ItemShirtString")
			{
				return 1;
			}
			if (text == "ItemShirtTable")
			{
				return 9;
			}
			if (text == "ItemShoesIcon")
			{
				return 1;
			}
			if (text == "ItemShoesMesh")
			{
				return 2;
			}
			if (text == "ItemShoesSound")
			{
				return 1;
			}
			if (text == "ItemShoesString")
			{
				return 1;
			}
			if (text == "ItemShoesTable")
			{
				return 9;
			}
			if (text == "ItemSkillBookIcon")
			{
				return 1;
			}
			if (text == "ItemSkillBookString")
			{
				return 1;
			}
			if (text == "ItemSkillBookTable")
			{
				return 5;
			}
			if (text == "ItemVehicleIcon")
			{
				return 1;
			}
			if (text == "ItemVehicleMesh")
			{
				return 2;
			}
			if (text == "ItemVehicleSound")
			{
				return 1;
			}
			if (text == "ItemVehicleString")
			{
				return 1;
			}
			if (text == "ItemVehicleTable")
			{
				return 9;
			}
			if (text == "ItemWpnIcon")
			{
				return 1;
			}
			if (text == "ItemWpnMesh")
			{
				return 2;
			}
			if (text == "ItemWpnSound")
			{
				return 1;
			}
			if (text == "ItemWpnString")
			{
				return 1;
			}
			if (text == "ItemWpnTable")
			{
				return 9;
			}
			if (text == "Journal_ID")
			{
				return 1;
			}
			if (text == "LastNameTable")
			{
				return 1;
			}
			if (text == "LVDiffRevise")
			{
				return 1;
			}
			if (text == "M")
			{
				return 1;
			}
			if (text == "MiddleNameTable")
			{
				return 1;
			}
			if (text == "MissionField")
			{
				return 8;
			}
			if (text == "MissionStringTable")
			{
				return 1;
			}
			if (text == "Mob")
			{
				return 1;
			}
			if (text == "NamefilterTable")
			{
				return 1;
			}
			if (text == "NameString")
			{
				return 1;
			}
			if (text == "Nano")
			{
				return 1;
			}
			if (text == "NanoIcon")
			{
				return 1;
			}
			if (text == "NanoMesh")
			{
				return 2;
			}
			if (text == "NanoString")
			{
				return 1;
			}
			if (text == "NanoTable")
			{
				return 4;
			}
			if (text == "NanoTuneIcon")
			{
				return 1;
			}
			if (text == "NanoTuneString")
			{
				return 1;
			}
			if (text == "NanoTuneTable")
			{
				return 3;
			}
			if (text == "NpcGroup")
			{
				return 1;
			}
			if (text == "NpcIcon")
			{
				return 1;
			}
			if (text == "NpcMesh")
			{
				return 2;
			}
			if (text == "NpcString")
			{
				return 3;
			}
			if (text == "NpcTable")
			{
				return 17;
			}
			if (text == "Reward")
			{
				return 1;
			}
			if (text == "RulesString")
			{
				return 1;
			}
			if (text == "RulesTable")
			{
				return 1;
			}
			if (text == "ServiceString")
			{
				return 1;
			}
			if (text == "ShinyMesh")
			{
				return 2;
			}
			if (text == "ShinyString")
			{
				return 1;
			}
			if (text == "ShinyTable")
			{
				return 1;
			}
			if (text == "SkillBuffEffect")
			{
				return 3;
			}
			if (text == "SkillConstantsTable")
			{
				return 1;
			}
			if (text == "SkillIcon")
			{
				return 1;
			}
			if (text == "SkillString")
			{
				return 1;
			}
			if (text == "SkillTable")
			{
				return 5;
			}
			if (text == "StatusTable")
			{
				return 1;
			}
			if (text == "SystemMessage")
			{
				return 1;
			}
			if (text == "TransIcon")
			{
				return 1;
			}
			if (text == "TransportationMesh")
			{
				return 2;
			}
			if (text == "TransportationTable")
			{
				return 2;
			}
			if (text == "TransportationWarpString")
			{
				return 1;
			}
			if (text == "TransportationWyvernString")
			{
				return 1;
			}
			if (text == "UnfilterTable")
			{
				return 1;
			}
			if (text == "VendorTable")
			{
				return 4;
			}
			if (text == "WarpLocationTable")
			{
				return 3;
			}
			if (text == "WarpTable")
			{
				return 4;
			}
			if (text == "WyvernLocationTable")
			{
				return 3;
			}
			if (text == "XComTable")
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
