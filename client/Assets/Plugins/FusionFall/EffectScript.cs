using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class EffectScript
{
	public class ParticleKey
	{
		public struct sScriptKey
		{
			[MarshalAs(UnmanagedType.R4)]
			public float time;

			[MarshalAs(UnmanagedType.LPArray, SizeConst = 3)]
			public Vector3 translate;

			[MarshalAs(UnmanagedType.I4)]
			public int genType;
		}

		public string m_strParticleName;

		public int scriptKeyCount;

		public sScriptKey[] scriptKeys;

		public void ReadParticleKey(BinaryReader binReader)
		{
			byte[] array = new byte[128];
			binReader.Read(array, 0, 128);
			ImportUtilities.ConvertToString(array, ref m_strParticleName, 128);
			scriptKeyCount = binReader.ReadInt32();
			scriptKeys = new sScriptKey[scriptKeyCount];
			for (int i = 0; i < scriptKeyCount; i++)
			{
				sScriptKey typeIn = default;
				array = ImportUtilities.ReadBinaryStream(binReader, Marshal.SizeOf((object)typeIn));
				ImportUtilities.ConvertToType(array, ref typeIn);
				ref Vector3 translate = ref typeIn.translate;
				translate = new Vector3(typeIn.translate.x, typeIn.translate.z, typeIn.translate.y);
				scriptKeys[i] = typeIn;
			}
		}
	}

	public int index;

	public string effectName;

	public string nifFileName;

	public float maxTimer;

	public int particleKeyCount;

	public ParticleKey[] particleKeys;

	public void ReadEffect(BinaryReader binReader, int iVersion)
	{
		byte[] array = new byte[128];
		if (iVersion >= 3)
		{
			binReader.Read(array, 0, 128);
			ImportUtilities.ConvertToString(array, ref effectName, 128);
		}
		maxTimer = binReader.ReadSingle();
		if (iVersion >= 2)
		{
			binReader.Read(array, 0, 128);
			ImportUtilities.ConvertToString(array, ref nifFileName, 128);
		}
		particleKeyCount = binReader.ReadInt32();
		particleKeys = new ParticleKey[particleKeyCount];
		for (int i = 0; i < particleKeyCount; i++)
		{
			ParticleKey particleKey = new ParticleKey();
			particleKey.ReadParticleKey(binReader);
			particleKeys[i] = particleKey;
		}
	}
}
