using System;
using System.Runtime.InteropServices;

public class csSocketData
{
	protected static IntPtr m_pBuff = Marshal.AllocHGlobal(8192);

	protected readonly int typeSkip = 4;

	public uint m_iPacketSize;

	public byte[] m_PacketData = new byte[8192];

	public static uint packSize = 0u;

	public csSocketData()
	{
		m_iPacketSize = 0u;
	}

	public T GetStructT<T>(int offset) where T : struct
	{
		int num = Marshal.SizeOf(typeof(T));
		if (m_iPacketSize - offset - typeSkip < num)
		{
			throw new Exception();
		}
		Marshal.Copy(m_PacketData, offset + 4, m_pBuff, num);
		return (T)Marshal.PtrToStructure(m_pBuff, typeof(T));
	}

	public uint GetPacketSize()
	{
		return m_iPacketSize;
	}

	public uint GetPacketType()
	{
		return BitConverter.ToUInt32(m_PacketData, 0);
	}

	public void InitPacket(int packetSize, int packetType)
	{
		if (packetSize >= 0)
		{
			m_iPacketSize = (uint)(packetSize + typeSkip);
			Buffer.BlockCopy(BitConverter.GetBytes(packetType), 0, m_PacketData, 0, typeSkip);
		}
		else
		{
			Logger.Log("packet size err : ");
		}
	}

	public void SetStruct(object o, int offset)
	{
		if (m_PacketData == null)
		{
			return;
		}
		int num = Marshal.SizeOf(o.GetType());
		if (num != 0)
		{
			if (m_iPacketSize - offset - typeSkip < num)
			{
				throw new Exception();
			}
			Marshal.StructureToPtr(o, m_pBuff, fDeleteOld: true);
			Marshal.Copy(m_pBuff, m_PacketData, offset + typeSkip, num);
		}
	}

	public void SetStructParam(params object[] o)
	{
		int num = 0;
		for (int i = 0; i < o.Length; i++)
		{
			SetStruct(o[i], num);
			num += Marshal.SizeOf(o[i].GetType());
		}
	}
}
