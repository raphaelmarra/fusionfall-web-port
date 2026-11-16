using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_FE2CL_SHINY_ENTER
{
	[MarshalAs(UnmanagedType.Struct)]
	public sShinyAppearanceData ShinyAppearanceData;
}
