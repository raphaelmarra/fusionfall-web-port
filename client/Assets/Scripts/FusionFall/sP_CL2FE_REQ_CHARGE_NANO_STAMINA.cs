using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 4)]
public struct sP_CL2FE_REQ_CHARGE_NANO_STAMINA
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;
}
