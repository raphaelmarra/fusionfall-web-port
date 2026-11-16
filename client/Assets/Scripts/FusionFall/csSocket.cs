using System;
using System.Collections;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

public class csSocket : TcpClient
{
	protected static readonly int packetBuffSize = 4096;

	protected static readonly int readDataBuffSize = 8192;

	protected static readonly int typeSkip = 4;

	public byte[] m_ReadDataBuffer = new byte[readDataBuffSize];

	private byte[] myReadBuffer = new byte[packetBuffSize];

	private byte[] CopyTemp = new byte[readDataBuffSize];

	public Queue m_PacketQueue = new Queue();

	protected bool m_bLoop = true;

	private Thread s;

	private int curReadBuffsize;

	public csSocket()
	{
		s = null;
		ReceiveBufferSize = packetBuffSize;
		SendBufferSize = packetBuffSize;
	}

	~csSocket()
	{
		CloseSocket();
	}

	public void Send(csSocketData p)
	{
		if (p == null)
		{
			Logger.Log("SocketData Null");
			return;
		}
		int num = (int)(p.m_iPacketSize + typeSkip);
		csSocketManager.Encrypt_Data(p.m_PacketData, (int)p.m_iPacketSize);
		byte[] array = new byte[num];
		int num2 = 0;
		Buffer.BlockCopy(BitConverter.GetBytes(p.m_iPacketSize), 0, array, num2, typeSkip);
		num2 += typeSkip;
		Array.Copy(p.m_PacketData, 0L, array, num2, p.m_iPacketSize);
		num2 += (int)p.m_iPacketSize;
		NetworkStream networkStream = GetStream();
		if (csSocketManager.bConnetOut)
		{
			return;
		}
		try
		{
			if (networkStream != null && networkStream.CanWrite)
			{
				networkStream.Write(array, 0, num2);
			}
		}
		catch (Exception)
		{
			cnEvent cnEvent2 = new cnEvent(18, 0);
			cnEvent.SendEvent(cnEvent2, eManager.Frame);
			GameObject pMode = (GameObject)cnEvent2[0];
			csSocketManager.bConnetOut = true;
			cnSystemMessageManager.SendSystemMessageBox(pMode, 216, "", "", (string[])null);
		}
	}

	public csSocketData Read()
	{
		return null;
	}

	public void ReadQueue(Queue buffQue)
	{
	}

	public void CloseSocket()
	{
		if (s != null)
		{
			m_bLoop = false;
			s.Interrupt();
			s.Join();
		}
		Close();
	}

	public void Update()
	{
		uint num = 0u;
		if (!Active)
		{
			return;
		}
		NetworkStream networkStream = GetStream();
		if (csSocketManager.bConnetOut)
		{
			return;
		}
		try
		{
			if (networkStream == null || !networkStream.CanRead)
			{
				return;
			}
			int num2 = 0;
			while (networkStream.DataAvailable && packetBuffSize + curReadBuffsize < readDataBuffSize)
			{
				num2 = networkStream.Read(myReadBuffer, 0, packetBuffSize);
				if (num2 > 0)
				{
					Array.Copy(myReadBuffer, 0, m_ReadDataBuffer, curReadBuffsize, num2);
					curReadBuffsize += num2;
				}
			}
			while (curReadBuffsize > 8)
			{
				if (curReadBuffsize >= 4)
				{
					num = BitConverter.ToUInt32(m_ReadDataBuffer, 0);
				}
				if (curReadBuffsize >= num + typeSkip)
				{
					csSocketData socketData = csSocketManager.GetSocketData();
					socketData.m_iPacketSize = num;
					Array.Copy(m_ReadDataBuffer, typeSkip, socketData.m_PacketData, 0L, num);
					uint num3 = (uint)(curReadBuffsize - (num + typeSkip));
					if (num3 != 0)
					{
						m_ReadDataBuffer.CopyTo(CopyTemp, 0);
						Array.Copy(CopyTemp, num + typeSkip, m_ReadDataBuffer, 0L, num3);
					}
					curReadBuffsize = (int)num3;
					continue;
				}
				break;
			}
		}
		catch (Exception)
		{
			cnEvent cnEvent2 = new cnEvent(18, 0);
			cnEvent.SendEvent(cnEvent2, eManager.Frame);
			GameObject pMode = (GameObject)cnEvent2[0];
			csSocketManager.bConnetOut = true;
			cnSystemMessageManager.SendSystemMessageBox(pMode, 216, "", "", (string[])null);
		}
	}

	protected void ReadPacket()
	{
		uint num = 0u;
		int num2 = 0;
		NetworkStream networkStream = GetStream();
		byte[] array = new byte[packetBuffSize];
		while (m_bLoop)
		{
			if (networkStream.CanRead)
			{
				int num3 = 0;
				while (networkStream.DataAvailable && packetBuffSize + num2 < readDataBuffSize)
				{
					num3 = networkStream.Read(array, 0, packetBuffSize);
					if (num3 > 0)
					{
						Array.Copy(array, 0, m_ReadDataBuffer, num2, num3);
						num2 += num3;
					}
				}
				if (num2 >= 4)
				{
					num = BitConverter.ToUInt32(m_ReadDataBuffer, 0);
				}
				if (num2 >= num + typeSkip)
				{
					csSocketData csSocketData2 = new csSocketData();
					csSocketData2.m_iPacketSize = num;
					csSocketData2.m_PacketData = new byte[num];
					Array.Copy(m_ReadDataBuffer, typeSkip, csSocketData2.m_PacketData, 0L, num);
					uint num4 = (uint)(num2 - (num + typeSkip));
					Thread.BeginCriticalRegion();
					m_PacketQueue.Enqueue(csSocketData2);
					Thread.EndCriticalRegion();
					if (num4 != 0)
					{
						m_ReadDataBuffer.CopyTo(CopyTemp, 0);
						Array.Copy(CopyTemp, num + typeSkip, m_ReadDataBuffer, 0L, num4);
					}
					num2 = (int)num4;
				}
			}
			Thread.Sleep(1);
		}
	}

	public void Start()
	{
	}
}
