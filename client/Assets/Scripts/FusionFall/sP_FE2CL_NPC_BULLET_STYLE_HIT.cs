using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4, Size = 28)]
public struct sP_FE2CL_NPC_BULLET_STYLE_HIT
{
	[MarshalAs(UnmanagedType.I4)]
	public int iNPC_ID;

	[MarshalAs(UnmanagedType.I1)]
	public sbyte iBulletID;

	[MarshalAs(UnmanagedType.Struct)]
	public sNPCBullet Bullet;

	[MarshalAs(UnmanagedType.I4)]
	public int iTargetCnt;
}
