using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_FE2CL_TRANSPORTATION_ENTER
{
	[MarshalAs(UnmanagedType.Struct)]
	public sTransportationAppearanceData AppearanceData;
}
