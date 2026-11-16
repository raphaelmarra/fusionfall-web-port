using UnityEngine;

public class TableContainer : MonoBehaviour
{
	public enum FuncType
	{
		GetTable,
		GetTableData,
		GetEngNanoNameData,
		GetGUITable,
		GetText,
		Max
	}

	public enum TableObject
	{
		AnimationTable,
		AvatarTable,
		ChatTable,
		EmoteTable,
		GuideTable,
		InstanceTable,
		MessageTable,
		MissionTable,
		NameTable,
		NanoTable,
		NpcTable,
		ShinyTable,
		SkillTable,
		ConditionTable,
		TransportationTable,
		VendorTable,
		XComTable,
		BackItemTable,
		FaceItemTable,
		GlassItemTable,
		HatItemTable,
		HeadItemTable,
		PantsItemTable,
		ShirtsItemTable,
		ShoesItemTable,
		WeaponItemTable,
		VehicleItemTable,
		GeneralItemTable,
		ChestItemTable,
		QuestItemTable,
		CreationItemTable,
		FirstUseTable,
		RulesTable,
		HelpTable,
		CutSceneTable,
		CombiningTable,
		FilterTable,
		ClassTable,
		EnchantTable,
		ClassSkillTable,
		SkillBookTable,
		Max
	}

	public delegate void ManagerFunc(cnEvent myevent);

	public XdtTableScript m_pUsTables = new XdtTableScript();

	public GUILanguageXdtTableScript m_pGUITable = new GUILanguageXdtTableScript();

	private XdtTableScript m_pDefaultTables;

	private BaseTableObject[] m_pTableObjects = new BaseTableObject[41];

	public static string OwnName = "TableManager";

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[5];

	private static TableContainer ms_tableContainer;

	public void LoadAssets()
	{
		Logger.Log("Load xdt files....");
		if (localized.local != eLocal.US && m_pUsTables == null)
		{
			m_pUsTables = (XdtTableScript)AssetLoader.Load("xdtdatas" + localized.attachStr[0] + ".asset", typeof(XdtTableScript));
		}
		if (m_pDefaultTables == null)
		{
			m_pDefaultTables = (XdtTableScript)AssetLoader.Load("xdtdatas" + localized.attachStr[(int)localized.local] + ".asset", typeof(XdtTableScript));
		}
		SetTableObjects();
	}

	public void LoadGUILanguageAssets()
	{
		Logger.Log("Load guixdt files....");
		m_pGUITable = (GUILanguageXdtTableScript)Resources.Load("guixdtdatas");
		m_pGUITable.m_pGUILanguageTable.Makedictionary();
	}

	public GUILanguageXdtTableScript GetGUILanguageTableScript()
	{
		return m_pGUITable;
	}

	private void Awake()
	{
		ms_tableContainer = this;
		transform.name = OwnName;
		arrayCallFunc[0] = ReceiveTable;
		arrayCallFunc[1] = ReceiveTableData;
		arrayCallFunc[2] = ReceiveEngNanoNameData;
		arrayCallFunc[3] = ReceiveGUITable;
		arrayCallFunc[4] = ReceiveText;
		LoadGUILanguageAssets();
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.FuncNumber](myevent);
	}

	public void ReceiveTable(cnEvent myevent)
	{
		int index = (int)myevent[0];
		myevent[0] = GetObject(index);
	}

	public void ReceiveTableData(cnEvent myevent)
	{
		int ojectidx = (int)myevent[0];
		int tableidx = (int)myevent[1];
		int elementidx = (int)myevent[2];
		myevent[0] = GetObjectData(ojectidx, tableidx, elementidx);
	}

	public static BaseTableElement GetTableData(int ojectidx, int tableidx, int elementidx)
	{
		return ms_tableContainer.GetObjectData(ojectidx, tableidx, elementidx);
	}

	public static BaseTableObject GetTable(int index)
	{
		return ms_tableContainer.GetObject(index);
	}

	public void ReceiveEngNanoNameData(cnEvent myevent)
	{
		if (localized.local == eLocal.US)
		{
			myevent[0] = m_pDefaultTables.m_pNanoTable.m_pNanoStringData[(int)myevent[0]].m_strName;
		}
		else
		{
			myevent[0] = m_pUsTables.m_pNanoTable.m_pNanoStringData[(int)myevent[0]].m_strName;
		}
	}

	public void ReceiveGUITable(cnEvent myevent)
	{
		myevent[0] = m_pGUITable.m_pGUILanguageTable;
	}

	public void ReceiveText(cnEvent myevent)
	{
		if (localized.local != eLocal.US)
		{
			myevent[0] = m_pGUITable.m_pGUILanguageTable.GetStr((string)myevent[0]);
		}
		if (myevent[1] != null)
		{
			myevent[0] = AvatarUtil.PrintF((string)myevent[0], (string[])myevent[1]);
		}
	}

	private BaseTableObject GetObject(int index)
	{
		if (m_pDefaultTables == null)
		{
			return null;
		}
		if (index < 0 || index >= 41)
		{
			return null;
		}
		return m_pTableObjects[index];
	}

	private BaseTableElement GetObjectData(int ojectidx, int tableidx, int elementidx)
	{
		if (m_pDefaultTables == null)
		{
			return null;
		}
		if (ojectidx < 0 || ojectidx >= 41)
		{
			return null;
		}
		return m_pTableObjects[ojectidx].GetAt(tableidx, elementidx);
	}

	private void SetTableObjects()
	{
		m_pTableObjects[0] = m_pDefaultTables.m_pAnimationTable;
		m_pTableObjects[1] = m_pDefaultTables.m_pAvatarTable;
		m_pTableObjects[17] = m_pDefaultTables.m_pBackItemTable;
		m_pTableObjects[2] = m_pDefaultTables.m_pChatTable;
		m_pTableObjects[28] = m_pDefaultTables.m_pChestItemTable;
		m_pTableObjects[13] = m_pDefaultTables.m_pConditionTable;
		m_pTableObjects[3] = m_pDefaultTables.m_pEmoteTable;
		m_pTableObjects[18] = m_pDefaultTables.m_pFaceItemTable;
		m_pTableObjects[27] = m_pDefaultTables.m_pGeneralItemTable;
		m_pTableObjects[19] = m_pDefaultTables.m_pGlassItemTable;
		m_pTableObjects[4] = m_pDefaultTables.m_pGuideTable;
		m_pTableObjects[20] = m_pDefaultTables.m_pHatItemTable;
		m_pTableObjects[21] = m_pDefaultTables.m_pHeadItemTable;
		m_pTableObjects[5] = m_pDefaultTables.m_pInstanceTable;
		m_pTableObjects[6] = m_pDefaultTables.m_pMessageTable;
		m_pTableObjects[7] = m_pDefaultTables.m_pMissionTable;
		m_pTableObjects[8] = m_pDefaultTables.m_pNameTable;
		m_pTableObjects[9] = m_pDefaultTables.m_pNanoTable;
		m_pTableObjects[10] = m_pDefaultTables.m_pNpcTable;
		m_pTableObjects[22] = m_pDefaultTables.m_pPantsItemTable;
		m_pTableObjects[29] = m_pDefaultTables.m_pQuestItemTable;
		m_pTableObjects[11] = m_pDefaultTables.m_pShinyTable;
		m_pTableObjects[23] = m_pDefaultTables.m_pShirtsItemTable;
		m_pTableObjects[24] = m_pDefaultTables.m_pShoesItemTable;
		m_pTableObjects[12] = m_pDefaultTables.m_pSkillTable;
		m_pTableObjects[14] = m_pDefaultTables.m_pTransportationTable;
		m_pTableObjects[15] = m_pDefaultTables.m_pVendorTable;
		m_pTableObjects[25] = m_pDefaultTables.m_pWeaponItemTable;
		m_pTableObjects[26] = m_pDefaultTables.m_pVehicleItemTable;
		m_pTableObjects[16] = m_pDefaultTables.m_pXComTable;
		m_pTableObjects[30] = m_pDefaultTables.m_pCreationItemTable;
		m_pTableObjects[31] = m_pDefaultTables.m_pFirstUseTable;
		m_pTableObjects[32] = m_pDefaultTables.m_pRulesTable;
		m_pTableObjects[33] = m_pDefaultTables.m_pHelpTable;
		m_pTableObjects[34] = m_pDefaultTables.m_pCutSceneTable;
		m_pTableObjects[35] = m_pDefaultTables.m_pCombiningTable;
		m_pTableObjects[36] = m_pDefaultTables.m_pFilterTable;
		m_pTableObjects[37] = m_pDefaultTables.m_pClassTable;
		m_pTableObjects[38] = m_pDefaultTables.m_pEnchantTable;
		m_pTableObjects[39] = m_pDefaultTables.m_pClassSkillTable;
		m_pTableObjects[40] = m_pDefaultTables.m_pSkillBookTable;
	}

	private void Update()
	{
	}
}
