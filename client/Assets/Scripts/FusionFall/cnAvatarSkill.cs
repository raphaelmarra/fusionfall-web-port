using UnityEngine;

public class cnAvatarSkill : MonoBehaviour
{
	public const int Max_Skill = 32;

	private float[] SkillCoolTime = new float[32];

	private int iCurSkill;

	private int iNextSkill;

	private cnAvatarThirdPersonMove move;

	private cnAvatarAnimation ani;

	private cnAvatarAttack att;

	public int CurSkill
	{
		get
		{
			return iCurSkill;
		}
		set
		{
			CurSkill = value;
		}
	}

	public void Start()
	{
		ani = GetComponent(typeof(cnAvatarAnimation)) as cnAvatarAnimation;
		move = GetComponent(typeof(cnAvatarThirdPersonMove)) as cnAvatarThirdPersonMove;
		att = GetComponent(typeof(cnAvatarAttack)) as cnAvatarAttack;
	}

	public void SetAvatar(Transform t)
	{
	}

	private void OnGUI()
	{
		if (iCurSkill == 1 || iCurSkill == 3)
		{
			Rect rect = new Rect(0f, 0f, Screen.width, Screen.height);
		}
	}

	private void CallSkill(int iSkill)
	{
		Logger.Log("CallSkill " + iSkill);
		switch (iSkill)
		{
		case 1:
		{
			iCurSkill = 1;
			sP_CL2FE_REQ_PC_LAUNCHER sP_CL2FE_REQ_PC_LAUNCHER5 = new sP_CL2FE_REQ_PC_LAUNCHER
			{
				iSpeed = 2000,
				iAngle = (int)move.fCurAngle - 180
			};
			Vector3 zero = Vector3.zero;
			zero.z = 1f;
			Vector3 vector = transform.TransformDirection(zero);
			Vector3 kVec7 = transform.position + vector * ((float)sP_CL2FE_REQ_PC_LAUNCHER5.iSpeed / 100f);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER5.iVX, ref sP_CL2FE_REQ_PC_LAUNCHER5.iVY, ref sP_CL2FE_REQ_PC_LAUNCHER5.iVZ, ref kVec7);
			Vector3 kVec8 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
			Vector3 vector2 = new Vector3(0f, 0f, 0f);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER5.iX, ref sP_CL2FE_REQ_PC_LAUNCHER5.iY, ref sP_CL2FE_REQ_PC_LAUNCHER5.iZ, ref kVec8);
			sP_CL2FE_REQ_PC_LAUNCHER5.iCliTime = (ulong)(iSkill + 40000);
			move.SetMoveType(cnAvatarStatus.MoveType.Skill);
			ani.AvatarDash(1);
			break;
		}
		case 2:
		{
			iCurSkill = 2;
			sP_CL2FE_REQ_PC_LAUNCHER sP_CL2FE_REQ_PC_LAUNCHER4 = new sP_CL2FE_REQ_PC_LAUNCHER
			{
				iSpeed = 0,
				iAngle = (int)move.fCurAngle - 180
			};
			Vector3 zero = Vector3.zero;
			zero.z = 1f;
			Vector3 vector = transform.TransformDirection(zero);
			Vector3 kVec5 = transform.position + vector * ((float)sP_CL2FE_REQ_PC_LAUNCHER4.iSpeed / 100f);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER4.iVX, ref sP_CL2FE_REQ_PC_LAUNCHER4.iVY, ref sP_CL2FE_REQ_PC_LAUNCHER4.iVZ, ref kVec5);
			Vector3 kVec6 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
			Vector3 vector2 = new Vector3(0f, 0f, 0f);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER4.iX, ref sP_CL2FE_REQ_PC_LAUNCHER4.iY, ref sP_CL2FE_REQ_PC_LAUNCHER4.iZ, ref kVec6);
			sP_CL2FE_REQ_PC_LAUNCHER4.iCliTime = (ulong)(iSkill + 0);
			move.SetMoveType(cnAvatarStatus.MoveType.Skill);
			ani.AvatarDash(2);
			break;
		}
		case 3:
		{
			iCurSkill = 3;
			att.UserSkillAttack(iCurSkill);
			sP_CL2FE_REQ_PC_LAUNCHER sP_CL2FE_REQ_PC_LAUNCHER3 = new sP_CL2FE_REQ_PC_LAUNCHER
			{
				iSpeed = 1000,
				iAngle = (int)move.fCurAngle - 180
			};
			Vector3 zero = Vector3.zero;
			zero.z = 1f;
			Vector3 vector = transform.TransformDirection(zero);
			Vector3 kVec3 = transform.position + vector * ((float)sP_CL2FE_REQ_PC_LAUNCHER3.iSpeed / 100f);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER3.iVX, ref sP_CL2FE_REQ_PC_LAUNCHER3.iVY, ref sP_CL2FE_REQ_PC_LAUNCHER3.iVZ, ref kVec3);
			Vector3 kVec4 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
			Vector3 vector2 = new Vector3(0f, 0f, 0f);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER3.iX, ref sP_CL2FE_REQ_PC_LAUNCHER3.iY, ref sP_CL2FE_REQ_PC_LAUNCHER3.iZ, ref kVec4);
			sP_CL2FE_REQ_PC_LAUNCHER3.iCliTime = (ulong)(iSkill + 60000);
			move.SetMoveType(cnAvatarStatus.MoveType.Skill);
			ani.AvatarDash(3);
			break;
		}
		case 4:
		{
			iCurSkill = 4;
			att.UserSkillAttack(iCurSkill);
			sP_CL2FE_REQ_PC_LAUNCHER sP_CL2FE_REQ_PC_LAUNCHER2 = new sP_CL2FE_REQ_PC_LAUNCHER
			{
				iSpeed = 0,
				iAngle = (int)move.fCurAngle - 180
			};
			Vector3 zero = Vector3.zero;
			zero.z = 1f;
			Vector3 vector = transform.TransformDirection(zero);
			Vector3 kVec = transform.position + vector * ((float)sP_CL2FE_REQ_PC_LAUNCHER2.iSpeed / 100f);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER2.iVX, ref sP_CL2FE_REQ_PC_LAUNCHER2.iVY, ref sP_CL2FE_REQ_PC_LAUNCHER2.iVZ, ref kVec);
			Vector3 kVec2 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
			Vector3 vector2 = new Vector3(0f, 0f, 0f);
			CoordUtil.ClientToServer(ref sP_CL2FE_REQ_PC_LAUNCHER2.iX, ref sP_CL2FE_REQ_PC_LAUNCHER2.iY, ref sP_CL2FE_REQ_PC_LAUNCHER2.iZ, ref kVec2);
			sP_CL2FE_REQ_PC_LAUNCHER2.iCliTime = (ulong)(iSkill + 0);
			move.SetMoveType(cnAvatarStatus.MoveType.Skill);
			ani.AvatarDash(4);
			break;
		}
		}
	}

	public void ForceUpdate()
	{
	}
}
