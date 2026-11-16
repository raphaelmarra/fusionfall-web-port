using System;
using UnityEngine;

[Serializable]
public class EnvironmentCollision
{
	public bool sliding;

	public float lastPriorityHitFrame;

	public bool nonPriorityCollision;

	public Vector3 contactPointNormal = Vector3.zero;

	public Vector3 terrainCorrection = Vector3.zero;

	public Transform currentSurface;

	public Transform currentBusSurface;

	public Transform currentRopeSurface;

	public Transform currentBeltSurface;

	public EpPlatformTrigger currentPlatform;

	public Vector3 platformMoveDelta = Vector3.zero;

	public Vector3 rotatingPlatformOffset = Vector3.zero;

	public Vector3 platformPosition = Vector3.zero;

	public Vector3 beltMoveDelta = Vector3.zero;

	public Vector3 busPosition = Vector3.zero;

	public Vector3 busMoveDelta = Vector3.zero;

	public EpPlatformTrigger.MoveType platformMoveType;

	public EpSlopeTrigger currentSlope;

	public EpBeltTrigger currentBelt;

	public EpRopeTrigger currentRope;

	public cnBusMoveController currentBus;

	private static int terrainLayer => LayerMask.NameToLayer("Terrain");

	public bool HandleSurfaceSliding(CharacterController controller, float slideAngleLimit, float slideSpeedModifier, ref Vector3 kMovement)
	{
		if (nonPriorityCollision && controller.collisionFlags != CollisionFlags.None)
		{
			if (Vector3.Angle(contactPointNormal, Vector3.up) > slideAngleLimit)
			{
				Vector3 vector = new Vector3(contactPointNormal.x, 0f, contactPointNormal.z).normalized * slideSpeedModifier;
				kMovement = new Vector3(vector.x, kMovement.y * 2f, vector.z);
				sliding = true;
				return true;
			}
			sliding = false;
		}
		return false;
	}

	public void CalculatePlatformVectors(Transform avatar)
	{
		platformMoveDelta = Vector3.zero;
		rotatingPlatformOffset = Vector3.zero;
		busMoveDelta = Vector3.zero;
		beltMoveDelta = Vector3.zero;
		if (currentPlatform != null)
		{
			if (platformMoveType == EpPlatformTrigger.MoveType.xRotate || platformMoveType == EpPlatformTrigger.MoveType.zRotate)
			{
				contactPointNormal.y = 0f;
				rotatingPlatformOffset = contactPointNormal * 0.25f;
				contactPointNormal *= 0.9f;
			}
			else
			{
				Vector3 lhs = currentPlatform.transform.position - platformPosition;
				if (!(platformPosition.y >= avatar.position.y) || Vector3.Dot(lhs, avatar.position - currentPlatform.transform.position) > 0f)
				{
					platformMoveDelta = currentPlatform.transform.position - platformPosition;
				}
				platformPosition = currentPlatform.transform.position;
			}
		}
		if (currentBus != null)
		{
			Vector3 lhs2 = currentBus.transform.position - busPosition;
			if (!(busPosition.y >= avatar.position.y) || Vector3.Dot(lhs2, avatar.position - currentBus.transform.position) > 0f)
			{
				busMoveDelta = currentBus.transform.position - busPosition;
			}
			busPosition = currentBus.transform.position;
		}
		if (!(currentBelt != null))
		{
			return;
		}
		Waypoint waypoint = currentBelt.head;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		float num = float.MaxValue;
		while (waypoint != null)
		{
			Vector3 lhs3 = waypoint.transform.position - avatar.position;
			float magnitude = lhs3.magnitude;
			if (num > magnitude && waypoint.next != null)
			{
				Vector3 position = waypoint.transform.position;
				Vector3 position2 = waypoint.next.transform.position;
				Vector3 rhs = position2 - position;
				lhs3.Normalize();
				rhs.Normalize();
				if (Vector3.Dot(lhs3, rhs) < 0f)
				{
					num = magnitude;
					vector = position;
					vector2 = position2;
				}
			}
			waypoint = waypoint.next;
		}
		beltMoveDelta = (vector2 - vector).normalized * currentBelt.speed * Time.deltaTime;
	}

	public void ResetVariables()
	{
		terrainCorrection = Vector3.zero;
	}

	public void GetTerrainCorrection(Vector3 transformPosition, ControllerColliderHit hit)
	{
		if (hit.gameObject.layer == terrainLayer && hit.point.y > transformPosition.y + 0.1f)
		{
			terrainCorrection = Vector3.up * (hit.point.y - transformPosition.y);
		}
	}

	public void HandlePlatformCollision(Transform t)
	{
		nonPriorityCollision = false;
		if ((currentSurface != null && !(currentSurface.position.y >= t.position.y)) || (lastPriorityHitFrame < Time.time && currentSurface != t) || !currentPlatform)
		{
			lastPriorityHitFrame = Time.time;
			currentSurface = t;
			Transform transform = t;
			while (transform.parent != null && transform.parent.tag == "EpPlatformTrigger")
			{
				transform = transform.parent;
			}
			platformPosition = transform.position;
			currentPlatform = transform.GetComponent(typeof(EpPlatformTrigger)) as EpPlatformTrigger;
			platformMoveType = currentPlatform.moveType;
		}
		else if (lastPriorityHitFrame < Time.time && currentSurface == t)
		{
			lastPriorityHitFrame = Time.time;
		}
	}

	public bool HandleSlopeCollision(Transform t)
	{
		nonPriorityCollision = false;
		if (currentSurface != t)
		{
			currentSurface = t;
			Transform transform = t;
			while (transform.parent != null && transform.parent.tag == "EpSlopeTrigger")
			{
				transform = transform.parent;
			}
			if (currentSlope == null || currentSlope.transform != transform)
			{
				currentSlope = transform.GetComponent(typeof(EpSlopeTrigger)) as EpSlopeTrigger;
				return true;
			}
		}
		return false;
	}

	public bool HandleBeltCollision(Transform t)
	{
		nonPriorityCollision = false;
		if (currentBeltSurface != t)
		{
			lastPriorityHitFrame = Time.time;
			currentBeltSurface = t;
			Transform transform = t;
			while (transform.parent != null && transform.parent.tag == "EpBeltTrigger")
			{
				transform = transform.parent;
			}
			if (currentBelt == null || currentBelt.transform != transform)
			{
				currentBelt = transform.GetComponent(typeof(EpBeltTrigger)) as EpBeltTrigger;
				return true;
			}
		}
		return false;
	}

	public bool HandleRopeCollision(Transform t)
	{
		nonPriorityCollision = false;
		lastPriorityHitFrame = Time.time;
		if (currentRopeSurface != t)
		{
			currentRopeSurface = t;
			Transform transform = t;
			while (transform.parent != null && transform.parent.tag == "EpRopeTrigger")
			{
				transform = transform.parent;
			}
			if (currentRope == null || currentRope.transform != transform)
			{
				currentRope = transform.GetComponent(typeof(EpRopeTrigger)) as EpRopeTrigger;
				return true;
			}
		}
		return false;
	}

	public void HandleBusCollision(Transform t)
	{
		nonPriorityCollision = false;
		if ((currentBusSurface != null && !(currentBusSurface.position.y >= t.position.y)) || (lastPriorityHitFrame < Time.time && currentBusSurface != t) || !currentBus)
		{
			lastPriorityHitFrame = Time.time;
			currentBusSurface = t;
			Transform transform = t;
			while (transform.parent != null && transform.parent.tag == "Bus")
			{
				transform = transform.parent;
			}
			busPosition = transform.position;
			currentBus = transform.GetComponent(typeof(cnBusMoveController)) as cnBusMoveController;
			if (currentBus == null)
			{
				Logger.Log("bus is null");
			}
		}
		else if (lastPriorityHitFrame < Time.time && currentBusSurface == t)
		{
			lastPriorityHitFrame = Time.time;
		}
	}
}
