using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class Particle
{
	public struct sGenerateProperty
	{
		[MarshalAs(UnmanagedType.LPArray, SizeConst = 3)]
		public Vector3 initVelocity;

		[MarshalAs(UnmanagedType.LPArray, SizeConst = 3)]
		public Vector3 gravityForce;

		[MarshalAs(UnmanagedType.LPArray, SizeConst = 3)]
		public Vector3 plane;

		[MarshalAs(UnmanagedType.R4)]
		public float randomPosition;

		[MarshalAs(UnmanagedType.R4)]
		public float randomAngle;

		[MarshalAs(UnmanagedType.R4)]
		public float randomVelocity;

		[MarshalAs(UnmanagedType.R4)]
		public float randomTime;

		[MarshalAs(UnmanagedType.I4)]
		public int genType;

		[MarshalAs(UnmanagedType.I4)]
		public int billboardType;

		[MarshalAs(UnmanagedType.R4)]
		public float lifeTime;

		[MarshalAs(UnmanagedType.I4)]
		public int genPerSec;

		[MarshalAs(UnmanagedType.I4)]
		public int NumPerGen;
	}

	public struct sAnimationKey
	{
		[MarshalAs(UnmanagedType.R4)]
		public float rotation;

		[MarshalAs(UnmanagedType.R4)]
		public float scaleX;

		[MarshalAs(UnmanagedType.R4)]
		public float scaleY;

		[MarshalAs(UnmanagedType.R4)]
		public float time;
	}

	public struct sMaterialKey
	{
		[MarshalAs(UnmanagedType.R4)]
		public float r;

		[MarshalAs(UnmanagedType.R4)]
		public float g;

		[MarshalAs(UnmanagedType.R4)]
		public float b;

		[MarshalAs(UnmanagedType.R4)]
		public float a;

		[MarshalAs(UnmanagedType.R4)]
		public float time;
	}

	public struct sTextureKey
	{
		[MarshalAs(UnmanagedType.R4)]
		public float posX;

		[MarshalAs(UnmanagedType.R4)]
		public float posY;

		[MarshalAs(UnmanagedType.R4)]
		public float scaleX;

		[MarshalAs(UnmanagedType.R4)]
		public float scaleY;

		[MarshalAs(UnmanagedType.R4)]
		public float time;
	}

	public struct sTextureProperty
	{
		[MarshalAs(UnmanagedType.I4)]
		public int blendOP;

		[MarshalAs(UnmanagedType.I4)]
		public int srcBlendType;

		[MarshalAs(UnmanagedType.I4)]
		public int destBlendType;

		[MarshalAs(UnmanagedType.Bool)]
		public bool uvScroll;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string textureName;
	}

	public int index;

	public string particleName;

	public int materialKeyCount;

	public ArrayList materialKeys = new ArrayList();

	public ArrayList textureKeys = new ArrayList();

	public int textureKeyCount;

	public sTextureProperty textureProperty;

	public ArrayList animationKeys = new ArrayList();

	public int animationKeyCount;

	public sGenerateProperty generateProperty;

	public void ReadParticle(BinaryReader binReader)
	{
		byte[] array = new byte[128];
		binReader.Read(array, 0, 128);
		ImportUtilities.ConvertToString(array, ref particleName, 128);
		materialKeyCount = binReader.ReadInt32();
		for (int i = 0; i < materialKeyCount; i++)
		{
			sMaterialKey typeIn = default;
			array = ImportUtilities.ReadBinaryStream(binReader, Marshal.SizeOf((object)typeIn));
			ImportUtilities.ConvertToType(array, ref typeIn);
			foreach (object materialKey in materialKeys)
			{
				sMaterialKey sMaterialKey2 = (sMaterialKey)materialKey;
				if (sMaterialKey2.time == typeIn.time)
				{
					materialKeys.Remove(sMaterialKey2);
				}
			}
			materialKeys.Add(typeIn);
		}
		array = ImportUtilities.ReadBinaryStream(binReader, Marshal.SizeOf((object)textureProperty));
		ImportUtilities.ConvertToType(array, ref textureProperty);
		textureProperty.srcBlendType = (int)Mathf.Clamp(textureProperty.srcBlendType, 1f, 10f);
		textureProperty.destBlendType = (int)Mathf.Clamp(textureProperty.destBlendType, 1f, 10f);
		textureKeyCount = binReader.ReadInt32();
		for (int j = 0; j < textureKeyCount; j++)
		{
			sTextureKey typeIn2 = default;
			array = ImportUtilities.ReadBinaryStream(binReader, Marshal.SizeOf((object)typeIn2));
			ImportUtilities.ConvertToType(array, ref typeIn2);
			foreach (object textureKey in textureKeys)
			{
				sTextureKey sTextureKey2 = (sTextureKey)textureKey;
				if (sTextureKey2.time == typeIn2.time)
				{
					textureKeys.Remove(sTextureKey2);
				}
			}
			textureKeys.Add(typeIn2);
		}
		animationKeyCount = binReader.ReadInt32();
		for (int k = 0; k < animationKeyCount; k++)
		{
			sAnimationKey typeIn3 = default;
			array = ImportUtilities.ReadBinaryStream(binReader, Marshal.SizeOf((object)typeIn3));
			ImportUtilities.ConvertToType(array, ref typeIn3);
			typeIn3.rotation *= 57.29578f;
			foreach (object animationKey in animationKeys)
			{
				sAnimationKey sAnimationKey2 = (sAnimationKey)animationKey;
				if (sAnimationKey2.time == typeIn3.time)
				{
					animationKeys.Remove(sAnimationKey2);
				}
			}
			animationKeys.Add(typeIn3);
		}
		generateProperty = default;
		array = ImportUtilities.ReadBinaryStream(binReader, Marshal.SizeOf((object)generateProperty));
		ImportUtilities.ConvertToType(array, ref generateProperty);
		ref Vector3 initVelocity = ref generateProperty.initVelocity;
		initVelocity = new Vector3(0f - generateProperty.initVelocity.x, generateProperty.initVelocity.z, generateProperty.initVelocity.y);
		ref Vector3 gravityForce = ref generateProperty.gravityForce;
		gravityForce = new Vector3(0f - generateProperty.gravityForce.x, generateProperty.gravityForce.z, generateProperty.gravityForce.y);
		ref Vector3 plane = ref generateProperty.plane;
		plane = new Vector3(generateProperty.plane.x, generateProperty.plane.z, generateProperty.plane.y);
	}
}
