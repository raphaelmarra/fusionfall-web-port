using System;
using System.IO;
using System.Runtime.InteropServices;

public class ImportUtilities
{
	public static void ConvertToType<T>(byte[] byteArray, ref T typeIn)
	{
		int num = Marshal.SizeOf((object)typeIn);
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		Marshal.Copy(byteArray, 0, intPtr, num);
		typeIn = (T)Marshal.PtrToStructure(intPtr, typeof(T));
		Marshal.FreeHGlobal(intPtr);
	}

	public static void ConvertToString(byte[] byteArray, ref string stringIn, int bytesToRead)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(bytesToRead);
		Marshal.Copy(byteArray, 0, intPtr, bytesToRead);
		stringIn = Marshal.PtrToStringAnsi(intPtr, bytesToRead);
		Marshal.FreeHGlobal(intPtr);
	}

	public static byte[] ReadBinaryStream(BinaryReader binReader, int size)
	{
		byte[] array = new byte[size];
		binReader.Read(array, 0, size);
		return array;
	}
}
