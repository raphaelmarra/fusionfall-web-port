using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 24)]
public struct sP_FE2CL_PC_GRENADE_STYLE_HIT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iPC_ID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBulletID;

	[MarshalAs(UnmanagedType.Struct)]
	public sPCBullet Bullet;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}
