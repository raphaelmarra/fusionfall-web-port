using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_CL2FE_DOT_DAMAGE_ONOFF
{
	[MarshalAs(UnmanagedType.I4)]
	public int iFlag;
}
