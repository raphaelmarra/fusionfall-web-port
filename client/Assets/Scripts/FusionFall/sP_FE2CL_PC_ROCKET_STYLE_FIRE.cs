using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 48)]
public struct sP_FE2CL_PC_ROCKET_STYLE_FIRE
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I4)]
	public int iX;

	[MarshalAs(UnmanagedType.I4)]
	public int iY;

	[MarshalAs(UnmanagedType.I4)]
	public int iZ;

	[MarshalAs(UnmanagedType.I4)]
	public int iToX;

	[MarshalAs(UnmanagedType.I4)]
	public int iToY;

	[MarshalAs(UnmanagedType.I4)]
	public int iToZ;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBulletID;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCBullet Bullet;

	[MarshalAs(UnmanagedType.I4)]
	public int bNanoDeactive;
}
