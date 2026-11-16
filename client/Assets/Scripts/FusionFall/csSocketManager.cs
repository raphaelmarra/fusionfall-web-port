using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using UnityEngine;

public class csSocketManager
{
	protected static string strDefaultKey;

	protected static ulong DefaultKey;

	protected static uint DefaultERSize;

	protected static uint Size_Xor_Encrypt_Key_64bit;

	public static ulong EKey;

	public static ulong FEKey;

	protected static csSocket m_Socket;

	public static Queue m_PacketQueue;

	protected static bool bGameSvn;

	public static bool bConnetOut;

	protected static csSocketData[] m_arrSocketData;

	protected static int iMaxSocketSize;

	protected static int iCurSocketPos;

	protected static int iReadSocketPos;

	protected static int iVirtualCurSocketPos;

	static csSocketManager()
	{
		strDefaultKey = "m@rQn~W#";
		DefaultERSize = 8u;
		Size_Xor_Encrypt_Key_64bit = 8u;
		EKey = 0uL;
		FEKey = 0uL;
		m_Socket = null;
		m_PacketQueue = new Queue();
		bGameSvn = false;
		bConnetOut = false;
		m_arrSocketData = new csSocketData[100];
		iMaxSocketSize = 100;
		iCurSocketPos = 0;
		iReadSocketPos = 0;
		iVirtualCurSocketPos = 0;
		byte[] array = new byte[8];
		IntPtr source = Marshal.StringToCoTaskMemAnsi(strDefaultKey);
		Marshal.Copy(source, array, 0, (int)Size_Xor_Encrypt_Key_64bit);
		IntPtr intPtr = Marshal.AllocHGlobal((int)Size_Xor_Encrypt_Key_64bit);
		Marshal.Copy(array, 0, intPtr, (int)Size_Xor_Encrypt_Key_64bit);
		ulong defaultKey = (ulong)Marshal.PtrToStructure(intPtr, typeof(ulong));
		DefaultKey = defaultKey;
		EKey = DefaultKey;
		for (int i = 0; i < 100; i++)
		{
			m_arrSocketData[i] = new csSocketData();
		}
	}

	public static void Create()
	{
		if (m_Socket != null)
		{
			m_Socket.Close();
		}
		m_Socket = new csSocket();
	}

	public static bool Connect(string szIPAddress, int port)
	{
		Create();
		bConnetOut = false;
		IPEndPoint remote_end_point = new IPEndPoint(IPAddress.Parse(szIPAddress), port);
		m_Socket.Connect(remote_end_point);
		EKey = DefaultKey;
		Logger.Log("key defaultKey Set");
		return true;
	}

	public static bool Disconnect()
	{
		if (m_Socket != null)
		{
			m_Socket.Close();
		}
		bConnetOut = true;
		return true;
	}

	public static void Shutdown(int socType)
	{
		// Original: fechava o NetworkStream do TcpClient e o socket. O transporte fecha os dois.
		m_Socket.Close();
	}

	public static void Send(csSocketData p)
	{
		if (m_Socket != null && !bConnetOut)
		{
			m_Socket.Send(p);
		}
		else
		{
			Logger.Log("Send skip");
		}
	}

	public static csSocketData Read()
	{
		return m_Socket.Read();
	}

	public static void Update()
	{
		if (m_Socket != null)
		{
			m_Socket.Update();
		}
	}

	public static ulong Get_DefaultKey()
	{
		return DefaultKey;
	}

	public static ulong Creat_64Bit_Key(ulong uiTime, int iv1, int iv2)
	{
		ulong num = 0uL;
		ulong num2 = (ulong)(iv1 + 1);
		ulong num3 = (ulong)(iv2 + 1);
		ulong num4 = 0uL;
		ulong num5 = 0uL;
		Logger.Log("DefaultKey " + DefaultKey + " uiTime " + uiTime + " iv1 " + num2 + " iv2 " + num3);
		num = DefaultKey * (uiTime * num2 * num3);
		Logger.Log("End " + num);
		return num;
	}

	public static int Encrypt_Data(byte[] data, int size)
	{
		uint num = BitConverter.ToUInt32(data, 0);
		if (num < 318767104)
		{
			bGameSvn = false;
		}
		else
		{
			bGameSvn = true;
		}
		int eRSize = size % ((int)DefaultERSize / 2 + 1) * 2 + (int)DefaultERSize;
		int size2 = Encrypt_xor_64bit(EKey, data, size);
		return Encrypt_byte_change_A(eRSize, data, size2);
	}

	private static int Encrypt_xor_64bit(ulong key, byte[] data, int size)
	{
		int i = 0;
		int num = 0;
		for (; i + Size_Xor_Encrypt_Key_64bit <= size; i += (int)Size_Xor_Encrypt_Key_64bit)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((int)Size_Xor_Encrypt_Key_64bit);
			Marshal.Copy(data, i, intPtr, (int)Size_Xor_Encrypt_Key_64bit);
			ulong num2 = (ulong)Marshal.PtrToStructure(intPtr, typeof(ulong));
			num2 ^= key;
			intPtr = Marshal.AllocHGlobal((int)Size_Xor_Encrypt_Key_64bit);
			Marshal.StructureToPtr((object)num2, intPtr, true);
			Marshal.Copy(intPtr, data, i, (int)Size_Xor_Encrypt_Key_64bit);
		}
		num = (int)Size_Xor_Encrypt_Key_64bit - (i + (int)Size_Xor_Encrypt_Key_64bit - size);
		IntPtr intPtr2 = Marshal.AllocHGlobal((int)Size_Xor_Encrypt_Key_64bit);
		Marshal.Copy(data, i, intPtr2, num);
		ulong num3 = (ulong)Marshal.PtrToStructure(intPtr2, typeof(ulong));
		num3 ^= key;
		intPtr2 = Marshal.AllocHGlobal((int)Size_Xor_Encrypt_Key_64bit);
		Marshal.StructureToPtr((object)num3, intPtr2, true);
		Marshal.Copy(intPtr2, data, i, num);
		return i + num;
	}

	private static int Encrypt_byte_change_A(int ERSize, byte[] data, int size)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (num + ERSize <= size)
		{
			int num4 = num + num3;
			int num5 = num + (ERSize - 1 - num3);
			byte b = data[num4];
			data[num4] = data[num5];
			data[num5] = b;
			num += ERSize;
			num3++;
			if (num3 > ERSize / 2)
			{
				num3 = 0;
			}
		}
		num2 = ERSize - (num + ERSize - size);
		return num + num2;
	}

	public static int Decrypt_Data(byte[] data, int size)
	{
		int eRSize = size % ((int)DefaultERSize / 2 + 1) * 2 + (int)DefaultERSize;
		int size2 = Encrypt_byte_change_A(eRSize, data, size);
		size2 = ((!bGameSvn) ? Encrypt_xor_64bit(EKey, data, size2) : Encrypt_xor_64bit(FEKey, data, size2));
		uint num = BitConverter.ToUInt32(data, 0);
		return size2;
	}

	public static csSocketData GetPacket()
	{
		csSocketData result = null;
		if (iReadSocketPos < iVirtualCurSocketPos)
		{
			result = m_arrSocketData[iReadSocketPos++];
		}
		if (iReadSocketPos >= iMaxSocketSize)
		{
			iReadSocketPos -= iMaxSocketSize;
			iVirtualCurSocketPos -= iMaxSocketSize;
		}
		return result;
	}

	public static csSocketData GetSocketData()
	{
		csSocketData result = m_arrSocketData[iCurSocketPos++];
		iVirtualCurSocketPos++;
		if (iCurSocketPos >= iMaxSocketSize)
		{
			iCurSocketPos -= iMaxSocketSize;
		}
		if (iCurSocketPos == iReadSocketPos)
		{
			iMaxSocketSize += iMaxSocketSize;
			csSocketData[] array = new csSocketData[iMaxSocketSize];
			Debug.Log("new socket data iReadSocket pos " + iReadSocketPos + " iCurSocketPos " + iCurSocketPos + " iMaxSocketSize " + iMaxSocketSize);
			for (int i = 0; i < iMaxSocketSize; i++)
			{
				if (i < iCurSocketPos)
				{
					array[i + iMaxSocketSize / 2] = m_arrSocketData[i];
					array[i] = new csSocketData();
				}
				else if (i >= iReadSocketPos && i < iMaxSocketSize / 2)
				{
					array[i] = m_arrSocketData[i];
				}
				else if (array[i] == null)
				{
					array[i] = new csSocketData();
				}
			}
			iCurSocketPos += iMaxSocketSize / 2;
			m_arrSocketData = array;
		}
		return result;
	}
}
