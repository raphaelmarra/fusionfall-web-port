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
		int num = TamanhoMono(o.GetType());
		if (num != 0)
		{
			if (m_iPacketSize - offset - typeSkip < num)
			{
				// mensagem de diagnóstico (porte); o original lançava Exception() sem texto
				throw new Exception($"SetStruct: {o.GetType().Name} tem {num} bytes; pacote de {m_iPacketSize - typeSkip} bytes, deslocamento {offset}");
			}
			Marshal.StructureToPtr(o, m_pBuff, fDeleteOld: true);
			Marshal.Copy(m_pBuff, m_PacketData, offset + typeSkip, num);
		}
	}

	// Porte: o compilador Mono antigo punha o campo $PRIVATE$ nas estruturas vazias, e o Mono do Unity 2.5 as media com 0 bytes
	// (o original envia P_CL2FE_REQ_PC_EMAIL_UPDATE_CHECK com tamanho 0). No IL2CPP o mesmo campo mede 1 byte.
	static readonly System.Collections.Generic.Dictionary<Type, int> tamanhos = new System.Collections.Generic.Dictionary<Type, int>();
	static int TamanhoMono(Type t)
	{
		if (tamanhos.TryGetValue(t, out int n)) return n;
		var campos = t.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
		n = campos.Length == 1 && campos[0].Name.Contains("PRIVATE") ? 0 : Marshal.SizeOf(t);
		tamanhos[t] = n;
		return n;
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
