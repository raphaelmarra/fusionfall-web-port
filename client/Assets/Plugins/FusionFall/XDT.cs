#define DEBUG
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public class XDT : AssetData
{
	private static XDB xdb = new XDB();

	protected static bool Write(string tableName, string path)
	{
		System.Diagnostics.Debug.Assert(xdb.IsStateOpen(), "No Database connection is open.");
		if (!path.EndsWith("" + Path.DirectorySeparatorChar + ""))
		{
			path += Path.DirectorySeparatorChar;
		}
		string path2 = path + tableName + ".xdt";
		byte[] buffer = xdb.ToByteArray(tableName);
		if (File.Exists(path2))
		{
			File.Delete(path2);
		}
		BinaryWriter binaryWriter = new BinaryWriter(File.Open(path2, FileMode.CreateNew));
		binaryWriter.Write(buffer);
		return File.Exists(path2);
	}

	public static bool WriteAll()
	{
		bool flag = true;
		if (!Directory.Exists(BuildOptions.XdtTablesPath))
		{
			Directory.CreateDirectory(BuildOptions.XdtTablesPath);
		}
		xdb.OpenConnection();
		string[] table = xdb.Table;
		int num = table.Length;
		for (int i = 0; i < num; i++)
		{
			string tableName = table[i];
			flag = Write(tableName, BuildOptions.XdtTablesPath) && flag;
		}
		xdb.CloseConnection();
		return flag;
	}

	public static XdtTableScript LoadData()
	{
		SortedDictionary<string, Reader> sortedDictionary = new SortedDictionary<string, Reader>();
		XDT xDT = new XDT();
		string[] fileName = xDT.FileName;
		int num = fileName.Length;
		for (int i = 0; i < num; i++)
		{
			string text = fileName[i];
			string text2 = BuildOptions.XdtTablesPath + text + ".xdt";
			UnityEngine.Debug.Log("Reading: " + text2);
			Reader reader = new Reader();
			if (!reader.LoadFile(xDT, text2))
			{
				UnityEngine.Debug.Log("Failed to load " + text2);
				return null;
			}
			sortedDictionary.Add(text, reader);
		}
		return AssetData.LoadData(sortedDictionary);
	}
}
