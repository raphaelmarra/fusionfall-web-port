public struct csDefines
{
	public const uint SUCC = 1u;

	public const uint FAIL = 0u;

	public const uint SIZEOF_BYTE = 1u;

	public const uint SIZEOF_DWORD = 4u;

	public const uint SIZEOF_INT = 4u;

	public const uint SIZEOF_FLOAT = 4u;

	public const uint SIZEOF_SHORT = 2u;

	public const uint SIZEOF_ULONG = 4u;

	public const uint SIZEOF_UINT64 = 8u;

	public const uint SIZEOF_IP_STRING = 16u;

	public const uint SIZEOF_CN_UID_STRING = 50u;

	public const uint SIZEOF_ACCOUNT_STRING = 33u;

	public const uint SIZEOF_PASSWORD_STRING = 33u;

	public const uint SIZEOF_AUTH_ID_STRING = 255u;

	public const uint CN_MAX_COUNT_GROUP_MEMBER = 5u;

	public const uint CN_MAX_COUNT_PC_GROUP_MEMBER = 4u;

	public const uint CN_MAX_COUNT_NPC_GROUP_MEMBER = 5u;

	public const uint CHAT_MAX_STRING = 128u;

	public const uint PC_START_LOCATION_RANDOM_RANGE = 10000u;

	public const uint SIZEOF_ANNOUNCE_STRING = 512u;

	public const uint SERVER_COUNT_SHARD_CLIENT = 25u;

	public const uint EXIT_CODE_DISCONNECT = 0u;

	public const uint EXIT_CODE_REQ_BY_PC = 1u;

	public const uint EXIT_CODE_REQ_BY_SVR = 2u;

	public const uint EXIT_CODE_REQ_BY_GM = 3u;

	public const uint EXIT_CODE_HACK = 4u;

	public const uint EXIT_CODE_ERROR = 5u;

	public const uint EXIT_CODE_LIVE_CHECK = 6u;

	public const uint EXIT_CODE_REQ_BY_PC_DUPE_LOGIN = 7u;

	public const uint EXIT_CODE_SERVER_ERROR = 99u;

	public const uint SIZEOF_USER_ID = 32u;

	public const uint SIZEOF_USER_PW = 32u;

	public const uint SIZEOF_PC_SLOT = 4u;

	public const uint SIZEOF_PC_NAME = 16u;

	public const uint SIZEOF_PC_FIRST_NAME = 9u;

	public const uint SIZEOF_PC_LAST_NAME = 17u;

	public const uint SIZEOF_PC_NAME_FLAG = 8u;

	public const uint GENDER_NONE = 0u;

	public const uint GENDER_MALE = 1u;

	public const uint GENDER_FEMALE = 2u;

	public const uint MENTOR_CHANGE_BASE_COST = 100u;

	public const uint REPEAT_MISSION_RESET_TIME = 9u;

	public const uint SIZEOF_REPEAT_QUESTFLAG_NUMBER = 8u;

	public const uint FATIGUE_RESET_TIME = 0u;

	public const uint PC_FATIGUE_KILL_UNIT = 7u;

	public const uint PC_FATIGUE_1_LEVEL = 11420u;

	public const uint PC_FATIGUE_2_LEVEL = 6480u;

	public const uint PC_FATIGUE_MAX_LEVEL = 2u;

	public const uint PC_FUSIONMATTER_MAX = 999999999u;

	public const uint PC_CANDY_MAX = 999999999u;

	public const uint PC_BATTERY_MAX = 9999u;

	public const uint PC_LEVEL_MAX = 36u;

	public const uint SIZEOF_PC_BULLET_SLOT = 3u;

	public const uint PC_TICK_TIME = 5000u;

	public const uint SIZEOF_EQUIP_SLOT = 9u;

	public const uint EQUIP_SLOT_HAND = 0u;

	public const uint EQUIP_SLOT_UPPERBODY = 1u;

	public const uint EQUIP_SLOT_LOWERBODY = 2u;

	public const uint EQUIP_SLOT_FOOT = 3u;

	public const uint EQUIP_SLOT_HEAD = 4u;

	public const uint EQUIP_SLOT_FACE = 5u;

	public const uint EQUIP_SLOT_BACK = 6u;

	public const uint EQUIP_SLOT_END = 6u;

	public const uint EQUIP_SLOT_HAND_EX = 7u;

	public const uint EQUIP_SLOT_VEHICLE = 8u;

	public const uint WPN_EQUIP_TYPE_NONE = 0u;

	public const uint WPN_EQUIP_TYPE_OH_BLADE = 1u;

	public const uint WPN_EQUIP_TYPE_OH_CLUB = 2u;

	public const uint WPN_EQUIP_TYPE_OH_PISTOL = 3u;

	public const uint WPN_EQUIP_TYPE_OH_RIPLE = 4u;

	public const uint WPN_EQUIP_TYPE_OH_THROW = 5u;

	public const uint WPN_EQUIP_TYPE_DH_BLADE = 6u;

	public const uint WPN_EQUIP_TYPE_DH_CLUB = 7u;

	public const uint WPN_EQUIP_TYPE_DH_DPISTOL = 8u;

	public const uint WPN_EQUIP_TYPE_DH_RIPLE = 9u;

	public const uint WPN_EQUIP_TYPE_DH_THROW = 10u;

	public const uint WPN_EQUIP_TYPE_DH_ROCKET = 11u;

	public const uint SIZEOF_INVEN_SLOT = 50u;

	public const uint SIZEOF_QINVEN_SLOT = 50u;

	public const uint SIZEOF_BANK_SLOT = 119u;

	public const uint SIZEOF_RESTORE_SLOT = 5u;

	public const uint SIZEOF_NANO_BANK_SLOT = 37u;

	public const uint SIZEOF_QUEST_SLOT = 1024u;

	public const uint NANO_QUEST_INDEX = 0u;

	public const uint SIZEOF_RQUEST_SLOT = 9u;

	public const uint SIZEOF_QUESTFLAG_NUMBER = 32u;

	public const uint SIZEOF_EP_RECORD_SLOT = 51u;

	public const uint SIZEOF_TRADE_SLOT = 12u;

	public const uint SIZEOF_VENDOR_TABLE_SLOT = 20u;

	public const uint SIZEOF_VENDOR_RESTORE_SLOT = 5u;

	public const uint SIZEOF_QUEST_NPC_SLOT = 3u;

	public const uint SIZEOF_QUEST_ITEM_SLOT = 3u;

	public const uint SIZEOF_MAX_ITEM_STACK = 100u;

	public const uint SIZEOF_PC_SKILL_SLOT = 33u;

	public const uint SIZEOF_QUICK_SLOT = 8u;

	public const uint ENCHANT_WEAPON_MATERIAL_ID = 101u;

	public const uint ENCHANT_DEFENCE_MATERIAL_ID = 102u;

	public const uint SIZEOF_NANO_CARRY_SLOT = 3u;

	public const uint COUNTOF_NANO_PER_SET = 3u;

	public const uint SIZEOF_NANO_SET = 13u;

	public const uint SIZEOF_NANO_STYLE = 3u;

	public const uint NANO_STYLE_NONE = 1u;

	public const uint NANO_STYLE_CRYSTAL = 0u;

	public const uint NANO_STYLE_ENERGY = 1u;

	public const uint NANO_STYLE_FLUID = 2u;

	public const uint SIZEOF_NANO_TYPE = 4u;

	public const uint NANO_TYPE_POWER = 0u;

	public const uint NANO_TYPE_ACCURACY = 1u;

	public const uint NANO_TYPE_PROTECT = 2u;

	public const uint NANO_TYPE_DODGE = 3u;

	public const uint SIZEOF_NANO_TUNE_NEED_ITEM_SLOT = 10u;

	public const uint VALUE_ATTACK_MISS = 1u;

	public const float VALUE_BATTERY_EMPTY_PENALTY = 0.5f;

	public const uint MSG_ONLINE = 1u;

	public const uint MSG_BUSY = 2u;

	public const uint MSG_OFFLINE = 0u;

	public const uint SIZEOF_FREE_CHAT_STRING = 128u;

	public const uint SIZEOF_MENU_CHAT_STRING = 128u;

	public const uint SIZEOF_BUDDYLIST_SLOT = 50u;

	public const uint SIZEOF_EMAIL_SUBJECT_STRING = 32u;

	public const uint SIZEOF_EMAIL_CONTENT_STRING = 512u;

	public const uint SIZEOF_EMAIL_PAGE_SIZE = 5u;

	public const uint SIZEOF_EMAIL_ITEM_CNT = 4u;

	public const uint EMAIL_AND_MONEY_COST = 50u;

	public const uint EMAIL_ITEM_COST = 20u;

	public const uint BUDDYWARP_INTERVAL = 60u;

	public const uint EMAILSEND_TIME_DELAY = 60u;

	public const uint DB_ERROR_INVALID_DATA = 1u;

	public const uint DB_ERROR_HACK_ATTEMPT = 2u;

	public const uint DB_ERROR_ACCESS_FAIL = 3u;

	public const uint DB_ERROR_PC_INSERT_FAIL = 4u;

	public const uint CALL_NPC_MAX_CNT = 2048u;

	public const uint CN_EP_RING_MAX_CNT = 999u;

	public const float CN_EP_RANK_1 = 0.8f;

	public const float CN_EP_RANK_2 = 0.7f;

	public const float CN_EP_RANK_3 = 0.5f;

	public const float CN_EP_RANK_4 = 0.3f;

	public const float CN_EP_RANK_5 = 0.29f;

	public const uint HF_BIT_NONE = 0u;

	public const uint HF_BIT_NORMAL = 1u;

	public const uint HF_BIT_CRITICAL = 2u;

	public const uint HF_BIT_STYLE_WIN = 4u;

	public const uint HF_BIT_STYLE_TIE = 8u;

	public const uint HF_BIT_STYLE_LOSE = 16u;

	public const uint SKIN_COLOR_MAX = 12u;

	public const uint HAIR_COLOR_MAX = 18u;

	public const uint EYE_COLOR_MAX = 5u;

	public const uint BODY_TYPE_MAX = 3u;

	public const uint HEIGHT_TYPE_MAX = 5u;

	public const uint CLASS_TYPE_MAX = 4u;

	public const uint CN_EP_RACE_MODE_PRACTICE = 0u;

	public const uint CN_EP_RACE_MODE_RECORD = 1u;

	public const uint CN_EP_SECOM_NPC_TYPE_NUM = 13u;

	public const uint CN_EP_EECOM_NPC_TYPE_NUM = 14u;

	public const uint CN_EP_SIZE_SMALL = 0u;

	public const uint CN_EP_SIZE_MIDDLE = 1u;

	public const uint CN_EP_SIZE_BIG = 2u;

	public const uint CN_EP_TICKET_ITEM_ID_SMALL = 115u;

	public const uint CN_EP_TICKET_ITEM_ID_MIDDLE = 116u;

	public const uint CN_EP_TICKET_ITEM_ID_BIG = 117u;

	public const uint CN_EP_TICKET_ITEM_ID_FREE = 118u;

	public const uint CN_EP_DISTANCE_ERROR_SAFE_RANGE = 1200u;

	public const uint CN_ACCOUNT_LEVEL__MASTER = 1u;

	public const uint CN_ACCOUNT_LEVEL__POWER_DEVELOPER = 10u;

	public const uint CN_ACCOUNT_LEVEL__QA = 20u;

	public const uint CN_ACCOUNT_LEVEL__GM = 30u;

	public const uint CN_ACCOUNT_LEVEL__CS = 40u;

	public const uint CN_ACCOUNT_LEVEL__FREE_USER = 48u;

	public const uint CN_ACCOUNT_LEVEL__PAY_USER = 49u;

	public const uint CN_ACCOUNT_LEVEL__DEVELOPER = 50u;

	public const uint CN_ACCOUNT_LEVEL__CLOSEBETA_USER = 80u;

	public const uint CN_ACCOUNT_LEVEL__OPENBETA_USER = 85u;

	public const uint CN_ACCOUNT_LEVEL__USER = 99u;

	public const uint CN_SPECIAL_STATE_FLAG__PRINT_GM = 1u;

	public const uint CN_SPECIAL_STATE_FLAG__INVISIBLE = 2u;

	public const uint CN_SPECIAL_STATE_FLAG__INVULNERABLE = 4u;

	public const uint CN_SPECIAL_STATE_FLAG__FULL_UI = 16u;

	public const uint CN_SPECIAL_STATE_FLAG__COMBAT = 32u;

	public const uint CN_SPECIAL_STATE_FLAG__MUTE_FREECHAT = 64u;

	public const uint CN_GM_SET_VALUE_TYPE__HP = 1u;

	public const uint CN_GM_SET_VALUE_TYPE__WEAPON_BATTERY = 2u;

	public const uint CN_GM_SET_VALUE_TYPE__NANO_BATTERY = 3u;

	public const uint CN_GM_SET_VALUE_TYPE__FUSION_MATTER = 4u;

	public const uint CN_GM_SET_VALUE_TYPE__CANDY = 5u;

	public const uint CN_GM_SET_VALUE_TYPE__SPEED = 6u;

	public const uint CN_GM_SET_VALUE_TYPE__JUMP = 7u;

	public const uint CN_GM_SET_VALUE_TYPE__END = 8u;

	public const uint HEIGHT_CLIMBABLE = 150u;

	public const uint CN_GROUP_WARP_CHECK_RANGE = 1000u;

	public const uint WYVERN_LOCATION_FLAG_SIZE = 2u;

	public const uint CN_PC_EVENT_ID_GET_NANO_QUEST = 1u;

	public const uint CN_PC_EVENT_ID_DEFEAT_FUSE_AND_GET_NANO = 2u;

	public const uint _dCN_STREETSTALL__ITEMLIST_COUNT_MAX = 5u;

	public const uint CSB_BIT_NONE = 0u;

	public const uint CSB_BIT_UP_MOVE_SPEED = 1u;

	public const uint CSB_BIT_UP_SWIM_SPEED = 2u;

	public const uint CSB_BIT_UP_JUMP_HEIGHT = 4u;

	public const uint CSB_BIT_UP_STEALTH = 8u;

	public const uint CSB_BIT_PHOENIX = 16u;

	public const uint CSB_BIT_PROTECT_BATTERY = 32u;

	public const uint CSB_BIT_PROTECT_INFECTION = 64u;

	public const uint CSB_BIT_DN_MOVE_SPEED = 128u;

	public const uint CSB_BIT_DN_ATTACK_SPEED = 256u;

	public const uint CSB_BIT_STUN = 512u;

	public const uint CSB_BIT_MEZ = 1024u;

	public const uint CSB_BIT_KNOCKDOWN = 2048u;

	public const uint CSB_BIT_MINIMAP_ENEMY = 4096u;

	public const uint CSB_BIT_MINIMAP_TRESURE = 8192u;

	public const uint CSB_BIT_REWARD_BLOB = 16384u;

	public const uint CSB_BIT_REWARD_CASH = 32768u;

	public const uint CSB_BIT_INFECTION = 65536u;

	public const uint CSB_BIT_FREEDOM = 131072u;

	public const uint CSB_BIT_BOUNDINGBALL = 262144u;

	public const uint CSB_BIT_INVULNERABLE = 524288u;

	public const uint CSB_BIT_STIMPAKSLOT1 = 1048576u;

	public const uint CSB_BIT_STIMPAKSLOT2 = 2097152u;

	public const uint CSB_BIT_STIMPAKSLOT3 = 4194304u;

	public const uint CSB_BIT_HEAL = 8388608u;

	public const uint CSB_BIT_EXTRABANK = 16777216u;

	public const uint TIME_BUFF_CONFIRM_KEY_MAX = 2000000000u;

	public const uint READPACKET_SUCC = 0u;

	public const uint READPACKET_FAIL = 1u;

	public const uint READPACKET_RETURN = 2u;

	public const uint BITMASK_FROM2TO = 4278190080u;

	public const uint BITMASK_FROM = 4026531840u;

	public const uint BITMASK_TO = 251658240u;

	public const uint BITMASK_SENDBLOCK = 8388608u;

	public const uint BITMASK_AUTHED = 4194304u;

	public const uint BITMASK_U_ID = 4095u;

	public const uint CL2LS = 301989888u;

	public const uint CL2FE = 318767104u;

	public const uint LS2CL = 553648128u;

	public const uint LS2LS = 570425344u;

	public const uint LS2DBA = 654311424u;

	public const uint FE2CL = 822083584u;

	public const uint FE2FE = 855638016u;

	public const uint FE2GS = 872415232u;

	public const uint FE2EP = 905969664u;

	public const uint FE2MSG = 939524096u;

	public const uint GS2FE = 1124073472u;

	public const uint GS2GS = 1140850688u;

	public const uint GS2AI = 1157627904u;

	public const uint GS2EP = 1174405120u;

	public const uint GS2DBA = 1191182336u;

	public const uint GS2MSG = 1207959552u;

	public const uint GS2MGR = 1241513984u;

	public const uint AI2GS = 1409286144u;

	public const uint EP2FE = 1660944384u;

	public const uint EP2GS = 1677721600u;

	public const uint DBA2GS = 1946157056u;

	public const uint DBA2EP = 1962934272u;

	public const uint MSG2FE = 2197815296u;

	public const uint MSG2GS = 2214592512u;

	public const uint MSG2CMSG = 2298478592u;

	public const uint CMSG2MSG = 2550136832u;

	public const uint MGR2SPY = 3003121664u;

	public const uint SPY2MGR = 3019898880u;

	public const uint MGR2SA = 3036676096u;

	public const uint SA2MGR = 3053453312u;

	public const uint SA2SPY = 3070230528u;

	public const uint SPY2SA = 3087007744u;

	public const uint SPY2SVR = 3103784960u;

	public const uint SVR2SPY = 3120562176u;

	public const uint SCH2SVR = 3221225472u;

	public const uint SCH2LS = 3254779904u;

	public const uint SCH2FE = 3271557120u;

	public const uint SCH2GS = 3288334336u;

	public const uint SCH2AI = 3305111552u;

	public const uint SCH2EP = 3321888768u;

	public const uint SCH2DBA = 3338665984u;

	public const uint SCH2MSG = 3355443200u;

	public const uint SCH2CMSG = 3372220416u;

	public const uint CL2CDR = 520093696u;

	public const uint SENDBLOCK = 8388608u;

	public const uint AUTHED_X = 0u;

	public const uint AUTHED_O = 4194304u;

	public const uint SEND_SVR_FE = 1u;

	public const uint SEND_SVR_FE_ANY = 2u;

	public const uint SEND_SVR_FE_ALL = 3u;

	public const uint SEND_SVR_AI = 4u;

	public const uint SEND_SVR_AI_ANY = 5u;

	public const uint SEND_SVR_AI_ALL = 6u;

	public const uint SEND_SVR_FE_AI_ALL = 7u;

	public const uint SEND_SVR_DBA = 8u;

	public const uint SEND_SVR_GS = 9u;

	public const uint SEND_SVR_MSG = 10u;

	public const uint SEND_SVR_MSG_ANY = 11u;

	public const uint SEND_SVR_MSG_ALL = 12u;

	public const uint SEND_UNICAST = 1u;

	public const uint SEND_ANYCAST = 2u;

	public const uint SEND_ANYCAST_NEW = 3u;

	public const uint SEND_BROADCAST = 4u;

	public const uint CN_PACKET_BUFFER_SIZE = 4096u;

	public const uint P_CL2LS_REQ_LOGIN = 301989889u;

	public const uint P_CL2LS_REQ_CHECK_CHAR_NAME = 301989890u;

	public const uint P_CL2LS_REQ_SAVE_CHAR_NAME = 301989891u;

	public const uint P_CL2LS_REQ_CHAR_CREATE = 301989892u;

	public const uint P_CL2LS_REQ_CHAR_SELECT = 301989893u;

	public const uint P_CL2LS_REQ_CHAR_DELETE = 301989894u;

	public const uint P_CL2LS_REQ_SHARD_SELECT = 301989895u;

	public const uint P_CL2LS_REQ_SHARD_LIST_INFO = 301989896u;

	public const uint P_CL2LS_CHECK_NAME_LIST = 301989897u;

	public const uint P_CL2LS_REQ_SAVE_CHAR_TUTOR = 301989898u;

	public const uint P_CL2LS_REQ_PC_EXIT_DUPLICATE = 301989899u;

	public const uint P_CL2LS_REP_LIVE_CHECK = 301989900u;

	public const uint P_CL2LS_REQ_CHANGE_CHAR_NAME = 301989901u;

	public const uint P_CL2LS_REQ_SERVER_SELECT = 301989902u;

	public const uint P_CL2FE_REQ_PC_ENTER = 318767105u;

	public const uint P_CL2FE_REQ_PC_EXIT = 318767106u;

	public const uint P_CL2FE_REQ_PC_MOVE = 318767107u;

	public const uint P_CL2FE_REQ_PC_STOP = 318767108u;

	public const uint P_CL2FE_REQ_PC_JUMP = 318767109u;

	public const uint P_CL2FE_REQ_PC_ATTACK_NPCs = 318767110u;

	public const uint P_CL2FE_REQ_SEND_FREECHAT_MESSAGE = 318767111u;

	public const uint P_CL2FE_REQ_SEND_MENUCHAT_MESSAGE = 318767112u;

	public const uint P_CL2FE_REQ_PC_REGEN = 318767113u;

	public const uint P_CL2FE_REQ_ITEM_MOVE = 318767114u;

	public const uint P_CL2FE_REQ_PC_TASK_START = 318767115u;

	public const uint P_CL2FE_REQ_PC_TASK_END = 318767116u;

	public const uint P_CL2FE_REQ_NANO_EQUIP = 318767117u;

	public const uint P_CL2FE_REQ_NANO_UNEQUIP = 318767118u;

	public const uint P_CL2FE_REQ_NANO_ACTIVE = 318767119u;

	public const uint P_CL2FE_REQ_NANO_TUNE = 318767120u;

	public const uint P_CL2FE_REQ_NANO_SKILL_USE = 318767121u;

	public const uint P_CL2FE_REQ_PC_TASK_STOP = 318767122u;

	public const uint P_CL2FE_REQ_PC_TASK_CONTINUE = 318767123u;

	public const uint P_CL2FE_REQ_PC_GOTO = 318767124u;

	public const uint P_CL2FE_REQ_CHARGE_NANO_STAMINA = 318767125u;

	public const uint P_CL2FE_REQ_PC_KILL_QUEST_NPCs = 318767126u;

	public const uint P_CL2FE_REQ_PC_VENDOR_ITEM_BUY = 318767127u;

	public const uint P_CL2FE_REQ_PC_VENDOR_ITEM_SELL = 318767128u;

	public const uint P_CL2FE_REQ_PC_ITEM_DELETE = 318767129u;

	public const uint P_CL2FE_REQ_PC_GIVE_ITEM = 318767130u;

	public const uint P_CL2FE_REQ_PC_ROCKET_STYLE_READY = 318767131u;

	public const uint P_CL2FE_REQ_PC_ROCKET_STYLE_FIRE = 318767132u;

	public const uint P_CL2FE_REQ_PC_ROCKET_STYLE_HIT = 318767133u;

	public const uint P_CL2FE_REQ_PC_GRENADE_STYLE_READY = 318767134u;

	public const uint P_CL2FE_REQ_PC_GRENADE_STYLE_FIRE = 318767135u;

	public const uint P_CL2FE_REQ_PC_GRENADE_STYLE_HIT = 318767136u;

	public const uint P_CL2FE_REQ_PC_NANO_CREATE = 318767137u;

	public const uint P_CL2FE_REQ_PC_TRADE_OFFER = 318767138u;

	public const uint P_CL2FE_REQ_PC_TRADE_OFFER_CANCEL = 318767139u;

	public const uint P_CL2FE_REQ_PC_TRADE_OFFER_ACCEPT = 318767140u;

	public const uint P_CL2FE_REQ_PC_TRADE_OFFER_REFUSAL = 318767141u;

	public const uint P_CL2FE_REQ_PC_TRADE_OFFER_ABORT = 318767142u;

	public const uint P_CL2FE_REQ_PC_TRADE_CONFIRM = 318767143u;

	public const uint P_CL2FE_REQ_PC_TRADE_CONFIRM_CANCEL = 318767144u;

	public const uint P_CL2FE_REQ_PC_TRADE_CONFIRM_ABORT = 318767145u;

	public const uint P_CL2FE_REQ_PC_TRADE_ITEM_REGISTER = 318767146u;

	public const uint P_CL2FE_REQ_PC_TRADE_ITEM_UNREGISTER = 318767147u;

	public const uint P_CL2FE_REQ_PC_TRADE_CASH_REGISTER = 318767148u;

	public const uint P_CL2FE_REQ_PC_TRADE_EMOTES_CHAT = 318767149u;

	public const uint P_CL2FE_REQ_PC_BANK_OPEN = 318767150u;

	public const uint P_CL2FE_REQ_PC_BANK_CLOSE = 318767151u;

	public const uint P_CL2FE_REQ_PC_VENDOR_START = 318767152u;

	public const uint P_CL2FE_REQ_PC_VENDOR_TABLE_UPDATE = 318767153u;

	public const uint P_CL2FE_REQ_PC_VENDOR_ITEM_RESTORE_BUY = 318767154u;

	public const uint P_CL2FE_REQ_PC_COMBAT_BEGIN = 318767155u;

	public const uint P_CL2FE_REQ_PC_COMBAT_END = 318767156u;

	public const uint P_CL2FE_REQ_REQUEST_MAKE_BUDDY = 318767157u;

	public const uint P_CL2FE_REQ_ACCEPT_MAKE_BUDDY = 318767158u;

	public const uint P_CL2FE_REQ_SEND_BUDDY_FREECHAT_MESSAGE = 318767159u;

	public const uint P_CL2FE_REQ_SEND_BUDDY_MENUCHAT_MESSAGE = 318767160u;

	public const uint P_CL2FE_REQ_GET_BUDDY_STYLE = 318767161u;

	public const uint P_CL2FE_REQ_SET_BUDDY_BLOCK = 318767162u;

	public const uint P_CL2FE_REQ_REMOVE_BUDDY = 318767163u;

	public const uint P_CL2FE_REQ_GET_BUDDY_STATE = 318767164u;

	public const uint P_CL2FE_REQ_PC_JUMPPAD = 318767165u;

	public const uint P_CL2FE_REQ_PC_LAUNCHER = 318767166u;

	public const uint P_CL2FE_REQ_PC_ZIPLINE = 318767167u;

	public const uint P_CL2FE_REQ_PC_MOVEPLATFORM = 318767168u;

	public const uint P_CL2FE_REQ_PC_SLOPE = 318767169u;

	public const uint P_CL2FE_REQ_PC_STATE_CHANGE = 318767170u;

	public const uint P_CL2FE_REQ_PC_MAP_WARP = 318767171u;

	public const uint P_CL2FE_REQ_PC_GIVE_NANO = 318767172u;

	public const uint P_CL2FE_REQ_NPC_SUMMON = 318767173u;

	public const uint P_CL2FE_REQ_NPC_UNSUMMON = 318767174u;

	public const uint P_CL2FE_REQ_ITEM_CHEST_OPEN = 318767175u;

	public const uint P_CL2FE_REQ_PC_GIVE_NANO_SKILL = 318767176u;

	public const uint P_CL2FE_DOT_DAMAGE_ONOFF = 318767177u;

	public const uint P_CL2FE_REQ_PC_VENDOR_BATTERY_BUY = 318767178u;

	public const uint P_CL2FE_REQ_PC_WARP_USE_NPC = 318767179u;

	public const uint P_CL2FE_REQ_PC_GROUP_INVITE = 318767180u;

	public const uint P_CL2FE_REQ_PC_GROUP_INVITE_REFUSE = 318767181u;

	public const uint P_CL2FE_REQ_PC_GROUP_JOIN = 318767182u;

	public const uint P_CL2FE_REQ_PC_GROUP_LEAVE = 318767183u;

	public const uint P_CL2FE_REQ_PC_AVATAR_EMOTES_CHAT = 318767184u;

	public const uint P_CL2FE_REQ_PC_BUDDY_WARP = 318767185u;

	public const uint P_CL2FE_REQ_GET_MEMBER_STYLE = 318767186u;

	public const uint P_CL2FE_REQ_GET_GROUP_STYLE = 318767187u;

	public const uint P_CL2FE_REQ_PC_CHANGE_MENTOR = 318767188u;

	public const uint P_CL2FE_REQ_GET_BUDDY_LOCATION = 318767189u;

	public const uint P_CL2FE_REQ_NPC_GROUP_SUMMON = 318767190u;

	public const uint P_CL2FE_REQ_PC_WARP_TO_PC = 318767191u;

	public const uint P_CL2FE_REQ_EP_RANK_GET_LIST = 318767192u;

	public const uint P_CL2FE_REQ_EP_RANK_GET_DETAIL = 318767193u;

	public const uint P_CL2FE_REQ_EP_RANK_GET_PC_INFO = 318767194u;

	public const uint P_CL2FE_REQ_EP_RACE_START = 318767195u;

	public const uint P_CL2FE_REQ_EP_RACE_END = 318767196u;

	public const uint P_CL2FE_REQ_EP_RACE_CANCEL = 318767197u;

	public const uint P_CL2FE_REQ_EP_GET_RING = 318767198u;

	public const uint P_CL2FE_REQ_IM_CHANGE_SWITCH_STATUS = 318767199u;

	public const uint P_CL2FE_REQ_SHINY_PICKUP = 318767200u;

	public const uint P_CL2FE_REQ_SHINY_SUMMON = 318767201u;

	public const uint P_CL2FE_REQ_PC_MOVETRANSPORTATION = 318767202u;

	public const uint P_CL2FE_REQ_SEND_ALL_GROUP_FREECHAT_MESSAGE = 318767203u;

	public const uint P_CL2FE_REQ_SEND_ANY_GROUP_FREECHAT_MESSAGE = 318767204u;

	public const uint P_CL2FE_REQ_BARKER = 318767205u;

	public const uint P_CL2FE_REQ_SEND_ALL_GROUP_MENUCHAT_MESSAGE = 318767206u;

	public const uint P_CL2FE_REQ_SEND_ANY_GROUP_MENUCHAT_MESSAGE = 318767207u;

	public const uint P_CL2FE_REQ_REGIST_TRANSPORTATION_LOCATION = 318767208u;

	public const uint P_CL2FE_REQ_PC_WARP_USE_TRANSPORTATION = 318767209u;

	public const uint P_CL2FE_GM_REQ_PC_SPECIAL_STATE_SWITCH = 318767210u;

	public const uint P_CL2FE_GM_REQ_PC_SET_VALUE = 318767211u;

	public const uint P_CL2FE_GM_REQ_KICK_PLAYER = 318767212u;

	public const uint P_CL2FE_GM_REQ_TARGET_PC_TELEPORT = 318767213u;

	public const uint P_CL2FE_GM_REQ_PC_LOCATION = 318767214u;

	public const uint P_CL2FE_GM_REQ_PC_ANNOUNCE = 318767215u;

	public const uint P_CL2FE_REQ_SET_PC_BLOCK = 318767216u;

	public const uint P_CL2FE_REQ_REGIST_RXCOM = 318767217u;

	public const uint P_CL2FE_GM_REQ_PC_MOTD_REGISTER = 318767218u;

	public const uint P_CL2FE_REQ_ITEM_USE = 318767219u;

	public const uint P_CL2FE_REQ_WARP_USE_RECALL = 318767220u;

	public const uint P_CL2FE_REP_LIVE_CHECK = 318767221u;

	public const uint P_CL2FE_REQ_PC_MISSION_COMPLETE = 318767222u;

	public const uint P_CL2FE_REQ_PC_TASK_COMPLETE = 318767223u;

	public const uint P_CL2FE_REQ_NPC_INTERACTION = 318767224u;

	public const uint P_CL2FE_DOT_HEAL_ONOFF = 318767225u;

	public const uint P_CL2FE_REQ_PC_SPECIAL_STATE_SWITCH = 318767226u;

	public const uint P_CL2FE_REQ_PC_EMAIL_UPDATE_CHECK = 318767227u;

	public const uint P_CL2FE_REQ_PC_READ_EMAIL = 318767228u;

	public const uint P_CL2FE_REQ_PC_RECV_EMAIL_PAGE_LIST = 318767229u;

	public const uint P_CL2FE_REQ_PC_DELETE_EMAIL = 318767230u;

	public const uint P_CL2FE_REQ_PC_SEND_EMAIL = 318767231u;

	public const uint P_CL2FE_REQ_PC_RECV_EMAIL_ITEM = 318767232u;

	public const uint P_CL2FE_REQ_PC_RECV_EMAIL_CANDY = 318767233u;

	public const uint P_CL2FE_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF = 318767234u;

	public const uint P_CL2FE_REQ_PC_SET_CURRENT_MISSION_ID = 318767235u;

	public const uint P_CL2FE_REQ_NPC_GROUP_INVITE = 318767236u;

	public const uint P_CL2FE_REQ_NPC_GROUP_KICK = 318767237u;

	public const uint P_CL2FE_REQ_PC_FIRST_USE_FLAG_SET = 318767238u;

	public const uint P_CL2FE_REQ_PC_TRANSPORT_WARP = 318767239u;

	public const uint P_CL2FE_REQ_PC_TIME_TO_GO_WARP = 318767240u;

	public const uint P_CL2FE_REQ_PC_RECV_EMAIL_ITEM_ALL = 318767241u;

	public const uint P_CL2FE_REQ_CHANNEL_INFO = 318767242u;

	public const uint P_CL2FE_REQ_PC_CHANNEL_NUM = 318767243u;

	public const uint P_CL2FE_REQ_PC_WARP_CHANNEL = 318767244u;

	public const uint P_CL2FE_REQ_PC_LOADING_COMPLETE = 318767245u;

	public const uint P_CL2FE_REQ_PC_FIND_NAME_MAKE_BUDDY = 318767246u;

	public const uint P_CL2FE_REQ_PC_FIND_NAME_ACCEPT_BUDDY = 318767247u;

	public const uint P_CL2FE_REQ_PC_ATTACK_CHARs = 318767248u;

	public const uint P_CL2FE_PC_STREETSTALL_REQ_READY = 318767249u;

	public const uint P_CL2FE_PC_STREETSTALL_REQ_CANCEL = 318767250u;

	public const uint P_CL2FE_PC_STREETSTALL_REQ_REGIST_ITEM = 318767251u;

	public const uint P_CL2FE_PC_STREETSTALL_REQ_UNREGIST_ITEM = 318767252u;

	public const uint P_CL2FE_PC_STREETSTALL_REQ_SALE_START = 318767253u;

	public const uint P_CL2FE_PC_STREETSTALL_REQ_ITEM_LIST = 318767254u;

	public const uint P_CL2FE_PC_STREETSTALL_REQ_ITEM_BUY = 318767255u;

	public const uint P_CL2FE_REQ_PC_ITEM_COMBINATION = 318767256u;

	public const uint P_CL2FE_GM_REQ_SET_PC_SKILL = 318767257u;

	public const uint P_CL2FE_REQ_PC_SKILL_ADD = 318767258u;

	public const uint P_CL2FE_REQ_PC_SKILL_DEL = 318767259u;

	public const uint P_CL2FE_REQ_PC_SKILL_USE = 318767260u;

	public const uint P_CL2FE_REQ_PC_ROPE = 318767261u;

	public const uint P_CL2FE_REQ_PC_BELT = 318767262u;

	public const uint P_CL2FE_REQ_PC_VEHICLE_ON = 318767263u;

	public const uint P_CL2FE_REQ_PC_VEHICLE_OFF = 318767264u;

	public const uint P_CL2FE_REQ_PC_REGIST_QUICK_SLOT = 318767265u;

	public const uint P_CL2FE_REQ_PC_DISASSEMBLE_ITEM = 318767266u;

	public const uint P_CL2FE_GM_REQ_REWARD_RATE = 318767267u;

	public const uint P_CL2FE_REQ_PC_ITEM_ENCHANT = 318767268u;

	public const uint P_FE2CL_ERROR = 822083584u;

	public const uint P_FE2CL_REP_PC_ENTER_FAIL = 822083585u;

	public const uint P_FE2CL_REP_PC_ENTER_SUCC = 822083586u;

	public const uint P_FE2CL_PC_NEW = 822083587u;

	public const uint P_FE2CL_REP_PC_EXIT_FAIL = 822083588u;

	public const uint P_FE2CL_REP_PC_EXIT_SUCC = 822083589u;

	public const uint P_FE2CL_PC_EXIT = 822083590u;

	public const uint P_FE2CL_PC_AROUND = 822083591u;

	public const uint P_FE2CL_PC_MOVE = 822083592u;

	public const uint P_FE2CL_PC_STOP = 822083593u;

	public const uint P_FE2CL_PC_JUMP = 822083594u;

	public const uint P_FE2CL_NPC_ENTER = 822083595u;

	public const uint P_FE2CL_NPC_EXIT = 822083596u;

	public const uint P_FE2CL_NPC_MOVE = 822083597u;

	public const uint P_FE2CL_NPC_NEW = 822083598u;

	public const uint P_FE2CL_NPC_AROUND = 822083599u;

	public const uint P_FE2CL_AROUND_DEL_PC = 822083600u;

	public const uint P_FE2CL_AROUND_DEL_NPC = 822083601u;

	public const uint P_FE2CL_REP_SEND_FREECHAT_MESSAGE_SUCC = 822083602u;

	public const uint P_FE2CL_REP_SEND_FREECHAT_MESSAGE_FAIL = 822083603u;

	public const uint P_FE2CL_PC_ATTACK_NPCs_SUCC = 822083604u;

	public const uint P_FE2CL_PC_ATTACK_NPCs = 822083605u;

	public const uint P_FE2CL_NPC_ATTACK_PCs = 822083606u;

	public const uint P_FE2CL_REP_PC_REGEN_SUCC = 822083607u;

	public const uint P_FE2CL_REP_SEND_MENUCHAT_MESSAGE_SUCC = 822083608u;

	public const uint P_FE2CL_REP_SEND_MENUCHAT_MESSAGE_FAIL = 822083609u;

	public const uint P_FE2CL_PC_ITEM_MOVE_SUCC = 822083610u;

	public const uint P_FE2CL_PC_EQUIP_CHANGE = 822083611u;

	public const uint P_FE2CL_REP_PC_TASK_START_SUCC = 822083612u;

	public const uint P_FE2CL_REP_PC_TASK_START_FAIL = 822083613u;

	public const uint P_FE2CL_REP_PC_TASK_END_SUCC = 822083614u;

	public const uint P_FE2CL_REP_PC_TASK_END_FAIL = 822083615u;

	public const uint P_FE2CL_NPC_SKILL_READY = 822083616u;

	public const uint P_FE2CL_NPC_SKILL_FIRE = 822083617u;

	public const uint P_FE2CL_NPC_SKILL_HIT = 822083618u;

	public const uint P_FE2CL_NPC_SKILL_CORRUPTION_READY = 822083619u;

	public const uint P_FE2CL_NPC_SKILL_CORRUPTION_HIT = 822083620u;

	public const uint P_FE2CL_NPC_SKILL_CANCEL = 822083621u;

	public const uint P_FE2CL_REP_NANO_EQUIP_SUCC = 822083622u;

	public const uint P_FE2CL_REP_NANO_UNEQUIP_SUCC = 822083623u;

	public const uint P_FE2CL_REP_NANO_ACTIVE_SUCC = 822083624u;

	public const uint P_FE2CL_REP_NANO_TUNE_SUCC = 822083625u;

	public const uint P_FE2CL_NANO_ACTIVE = 822083626u;

	public const uint P_FE2CL_NANO_SKILL_USE_SUCC = 822083627u;

	public const uint P_FE2CL_NANO_SKILL_USE = 822083628u;

	public const uint P_FE2CL_REP_PC_TASK_STOP_SUCC = 822083629u;

	public const uint P_FE2CL_REP_PC_TASK_STOP_FAIL = 822083630u;

	public const uint P_FE2CL_REP_PC_TASK_CONTINUE_SUCC = 822083631u;

	public const uint P_FE2CL_REP_PC_TASK_CONTINUE_FAIL = 822083632u;

	public const uint P_FE2CL_REP_PC_GOTO_SUCC = 822083633u;

	public const uint P_FE2CL_REP_CHARGE_NANO_STAMINA = 822083634u;

	public const uint P_FE2CL_REP_PC_TICK = 822083635u;

	public const uint P_FE2CL_REP_PC_KILL_QUEST_NPCs_SUCC = 822083636u;

	public const uint P_FE2CL_REP_PC_VENDOR_ITEM_BUY_SUCC = 822083637u;

	public const uint P_FE2CL_REP_PC_VENDOR_ITEM_BUY_FAIL = 822083638u;

	public const uint P_FE2CL_REP_PC_VENDOR_ITEM_SELL_SUCC = 822083639u;

	public const uint P_FE2CL_REP_PC_VENDOR_ITEM_SELL_FAIL = 822083640u;

	public const uint P_FE2CL_REP_PC_ITEM_DELETE_SUCC = 822083641u;

	public const uint P_FE2CL_PC_ROCKET_STYLE_READY = 822083642u;

	public const uint P_FE2CL_REP_PC_ROCKET_STYLE_FIRE_SUCC = 822083643u;

	public const uint P_FE2CL_PC_ROCKET_STYLE_FIRE = 822083644u;

	public const uint P_FE2CL_PC_ROCKET_STYLE_HIT = 822083645u;

	public const uint P_FE2CL_PC_GRENADE_STYLE_READY = 822083646u;

	public const uint P_FE2CL_REP_PC_GRENADE_STYLE_FIRE_SUCC = 822083647u;

	public const uint P_FE2CL_PC_GRENADE_STYLE_FIRE = 822083648u;

	public const uint P_FE2CL_PC_GRENADE_STYLE_HIT = 822083649u;

	public const uint P_FE2CL_REP_PC_TRADE_OFFER = 822083650u;

	public const uint P_FE2CL_REP_PC_TRADE_OFFER_CANCEL = 822083651u;

	public const uint P_FE2CL_REP_PC_TRADE_OFFER_SUCC = 822083652u;

	public const uint P_FE2CL_REP_PC_TRADE_OFFER_REFUSAL = 822083653u;

	public const uint P_FE2CL_REP_PC_TRADE_OFFER_ABORT = 822083654u;

	public const uint P_FE2CL_REP_PC_TRADE_CONFIRM = 822083655u;

	public const uint P_FE2CL_REP_PC_TRADE_CONFIRM_CANCEL = 822083656u;

	public const uint P_FE2CL_REP_PC_TRADE_CONFIRM_ABORT = 822083657u;

	public const uint P_FE2CL_REP_PC_TRADE_CONFIRM_SUCC = 822083658u;

	public const uint P_FE2CL_REP_PC_TRADE_CONFIRM_FAIL = 822083659u;

	public const uint P_FE2CL_REP_PC_TRADE_ITEM_REGISTER_SUCC = 822083660u;

	public const uint P_FE2CL_REP_PC_TRADE_ITEM_REGISTER_FAIL = 822083661u;

	public const uint P_FE2CL_REP_PC_TRADE_ITEM_UNREGISTER_SUCC = 822083662u;

	public const uint P_FE2CL_REP_PC_TRADE_ITEM_UNREGISTER_FAIL = 822083663u;

	public const uint P_FE2CL_REP_PC_TRADE_CASH_REGISTER_SUCC = 822083664u;

	public const uint P_FE2CL_REP_PC_TRADE_CASH_REGISTER_FAIL = 822083665u;

	public const uint P_FE2CL_REP_PC_TRADE_EMOTES_CHAT = 822083666u;

	public const uint P_FE2CL_REP_PC_NANO_CREATE_SUCC = 822083667u;

	public const uint P_FE2CL_REP_PC_NANO_CREATE_FAIL = 822083668u;

	public const uint P_FE2CL_REP_NANO_TUNE_FAIL = 822083669u;

	public const uint P_FE2CL_REP_PC_BANK_OPEN_SUCC = 822083670u;

	public const uint P_FE2CL_REP_PC_BANK_OPEN_FAIL = 822083671u;

	public const uint P_FE2CL_REP_PC_BANK_CLOSE_SUCC = 822083672u;

	public const uint P_FE2CL_REP_PC_BANK_CLOSE_FAIL = 822083673u;

	public const uint P_FE2CL_REP_PC_VENDOR_START_SUCC = 822083674u;

	public const uint P_FE2CL_REP_PC_VENDOR_START_FAIL = 822083675u;

	public const uint P_FE2CL_REP_PC_VENDOR_TABLE_UPDATE_SUCC = 822083676u;

	public const uint P_FE2CL_REP_PC_VENDOR_TABLE_UPDATE_FAIL = 822083677u;

	public const uint P_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_SUCC = 822083678u;

	public const uint P_FE2CL_REP_PC_VENDOR_ITEM_RESTORE_BUY_FAIL = 822083679u;

	public const uint P_FE2CL_CHAR_TIME_BUFF_TIME_OUT = 822083680u;

	public const uint P_FE2CL_REP_PC_GIVE_ITEM_SUCC = 822083681u;

	public const uint P_FE2CL_REP_PC_GIVE_ITEM_FAIL = 822083682u;

	public const uint P_FE2CL_REP_PC_BUDDYLIST_INFO_SUCC = 822083683u;

	public const uint P_FE2CL_REP_PC_BUDDYLIST_INFO_FAIL = 822083684u;

	public const uint P_FE2CL_REP_REQUEST_MAKE_BUDDY_SUCC = 2197815397u;

	public const uint P_FE2CL_REP_REQUEST_MAKE_BUDDY_FAIL = 822083686u;

	public const uint P_FE2CL_REP_ACCEPT_MAKE_BUDDY_SUCC = 822083687u;

	public const uint P_FE2CL_REP_ACCEPT_MAKE_BUDDY_FAIL = 822083688u;

	public const uint P_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_SUCC = 822083689u;

	public const uint P_FE2CL_REP_SEND_BUDDY_FREECHAT_MESSAGE_FAIL = 822083690u;

	public const uint P_FE2CL_REP_SEND_BUDDY_MENUCHAT_MESSAGE_SUCC = 822083691u;

	public const uint P_FE2CL_REP_SEND_BUDDY_MENUCHAT_MESSAGE_FAIL = 822083692u;

	public const uint P_FE2CL_REP_GET_BUDDY_STYLE_SUCC = 822083693u;

	public const uint P_FE2CL_REP_GET_BUDDY_STYLE_FAIL = 822083694u;

	public const uint P_FE2CL_REP_GET_BUDDY_STATE_SUCC = 822083695u;

	public const uint P_FE2CL_REP_GET_BUDDY_STATE_FAIL = 822083696u;

	public const uint P_FE2CL_REP_SET_BUDDY_BLOCK_SUCC = 822083697u;

	public const uint P_FE2CL_REP_SET_BUDDY_BLOCK_FAIL = 822083698u;

	public const uint P_FE2CL_REP_REMOVE_BUDDY_SUCC = 822083699u;

	public const uint P_FE2CL_REP_REMOVE_BUDDY_FAIL = 822083700u;

	public const uint P_FE2CL_PC_JUMPPAD = 822083701u;

	public const uint P_FE2CL_PC_LAUNCHER = 822083702u;

	public const uint P_FE2CL_PC_ZIPLINE = 822083703u;

	public const uint P_FE2CL_PC_MOVEPLATFORM = 822083704u;

	public const uint P_FE2CL_PC_SLOPE = 822083705u;

	public const uint P_FE2CL_PC_STATE_CHANGE = 822083706u;

	public const uint P_FE2CL_REP_REQUEST_MAKE_BUDDY_SUCC_TO_ACCEPTER = 822083707u;

	public const uint P_FE2CL_REP_REWARD_ITEM = 822083708u;

	public const uint P_FE2CL_REP_ITEM_CHEST_OPEN_SUCC = 822083709u;

	public const uint P_FE2CL_REP_ITEM_CHEST_OPEN_FAIL = 822083710u;

	public const uint P_FE2CL_CHAR_TIME_BUFF_TIME_TICK = 822083711u;

	public const uint P_FE2CL_REP_PC_VENDOR_BATTERY_BUY_SUCC = 822083712u;

	public const uint P_FE2CL_REP_PC_VENDOR_BATTERY_BUY_FAIL = 822083713u;

	public const uint P_FE2CL_NPC_ROCKET_STYLE_FIRE = 822083714u;

	public const uint P_FE2CL_NPC_GRENADE_STYLE_FIRE = 822083715u;

	public const uint P_FE2CL_NPC_BULLET_STYLE_HIT = 822083716u;

	public const uint P_FE2CL_CHARACTER_ATTACK_CHARACTERs = 822083717u;

	public const uint P_FE2CL_PC_GROUP_INVITE = 822083718u;

	public const uint P_FE2CL_PC_GROUP_INVITE_FAIL = 822083719u;

	public const uint P_FE2CL_PC_GROUP_INVITE_REFUSE = 822083720u;

	public const uint P_FE2CL_PC_GROUP_JOIN = 822083721u;

	public const uint P_FE2CL_PC_GROUP_JOIN_FAIL = 822083722u;

	public const uint P_FE2CL_PC_GROUP_JOIN_SUCC = 822083723u;

	public const uint P_FE2CL_PC_GROUP_LEAVE = 822083724u;

	public const uint P_FE2CL_PC_GROUP_LEAVE_FAIL = 822083725u;

	public const uint P_FE2CL_PC_GROUP_LEAVE_SUCC = 822083726u;

	public const uint P_FE2CL_PC_GROUP_MEMBER_INFO = 822083727u;

	public const uint P_FE2CL_REP_PC_WARP_USE_NPC_SUCC = 822083728u;

	public const uint P_FE2CL_REP_PC_WARP_USE_NPC_FAIL = 822083729u;

	public const uint P_FE2CL_REP_PC_AVATAR_EMOTES_CHAT = 822083730u;

	public const uint P_FE2CL_REP_PC_CHANGE_MENTOR_SUCC = 822083731u;

	public const uint P_FE2CL_REP_PC_CHANGE_MENTOR_FAIL = 822083732u;

	public const uint P_FE2CL_REP_GET_MEMBER_STYLE_FAIL = 822083733u;

	public const uint P_FE2CL_REP_GET_MEMBER_STYLE_SUCC = 822083734u;

	public const uint P_FE2CL_REP_GET_GROUP_STYLE_FAIL = 822083735u;

	public const uint P_FE2CL_REP_GET_GROUP_STYLE_SUCC = 822083736u;

	public const uint P_FE2CL_PC_REGEN = 822083737u;

	public const uint P_FE2CL_INSTANCE_MAP_INFO = 822083738u;

	public const uint P_FE2CL_TRANSPORTATION_ENTER = 822083739u;

	public const uint P_FE2CL_TRANSPORTATION_EXIT = 822083740u;

	public const uint P_FE2CL_TRANSPORTATION_MOVE = 822083741u;

	public const uint P_FE2CL_TRANSPORTATION_NEW = 822083742u;

	public const uint P_FE2CL_TRANSPORTATION_AROUND = 822083743u;

	public const uint P_FE2CL_AROUND_DEL_TRANSPORTATION = 822083744u;

	public const uint P_FE2CL_REP_EP_RANK_LIST = 822083745u;

	public const uint P_FE2CL_REP_EP_RANK_DETAIL = 822083746u;

	public const uint P_FE2CL_REP_EP_RANK_PC_INFO = 822083747u;

	public const uint P_FE2CL_REP_EP_RACE_START_SUCC = 822083748u;

	public const uint P_FE2CL_REP_EP_RACE_START_FAIL = 822083749u;

	public const uint P_FE2CL_REP_EP_RACE_END_SUCC = 822083750u;

	public const uint P_FE2CL_REP_EP_RACE_END_FAIL = 822083751u;

	public const uint P_FE2CL_REP_EP_RACE_CANCEL_SUCC = 822083752u;

	public const uint P_FE2CL_REP_EP_RACE_CANCEL_FAIL = 822083753u;

	public const uint P_FE2CL_REP_EP_GET_RING_SUCC = 822083754u;

	public const uint P_FE2CL_REP_EP_GET_RING_FAIL = 822083755u;

	public const uint P_FE2CL_REP_IM_CHANGE_SWITCH_STATUS = 822083756u;

	public const uint P_FE2CL_SHINY_ENTER = 822083757u;

	public const uint P_FE2CL_SHINY_EXIT = 822083758u;

	public const uint P_FE2CL_SHINY_NEW = 822083759u;

	public const uint P_FE2CL_SHINY_AROUND = 822083760u;

	public const uint P_FE2CL_AROUND_DEL_SHINY = 822083761u;

	public const uint P_FE2CL_REP_SHINY_PICKUP_FAIL = 822083762u;

	public const uint P_FE2CL_REP_SHINY_PICKUP_SUCC = 822083763u;

	public const uint P_FE2CL_PC_MOVETRANSPORTATION = 822083764u;

	public const uint P_FE2CL_REP_SEND_ALL_GROUP_FREECHAT_MESSAGE_SUCC = 822083765u;

	public const uint P_FE2CL_REP_SEND_ALL_GROUP_FREECHAT_MESSAGE_FAIL = 822083766u;

	public const uint P_FE2CL_REP_SEND_ANY_GROUP_FREECHAT_MESSAGE_SUCC = 822083767u;

	public const uint P_FE2CL_REP_SEND_ANY_GROUP_FREECHAT_MESSAGE_FAIL = 822083768u;

	public const uint P_FE2CL_REP_BARKER = 822083769u;

	public const uint P_FE2CL_REP_SEND_ALL_GROUP_MENUCHAT_MESSAGE_SUCC = 822083770u;

	public const uint P_FE2CL_REP_SEND_ALL_GROUP_MENUCHAT_MESSAGE_FAIL = 822083771u;

	public const uint P_FE2CL_REP_SEND_ANY_GROUP_MENUCHAT_MESSAGE_SUCC = 822083772u;

	public const uint P_FE2CL_REP_SEND_ANY_GROUP_MENUCHAT_MESSAGE_FAIL = 822083773u;

	public const uint P_FE2CL_REP_PC_REGIST_TRANSPORTATION_LOCATION_FAIL = 822083774u;

	public const uint P_FE2CL_REP_PC_REGIST_TRANSPORTATION_LOCATION_SUCC = 822083775u;

	public const uint P_FE2CL_REP_PC_WARP_USE_TRANSPORTATION_FAIL = 822083776u;

	public const uint P_FE2CL_REP_PC_WARP_USE_TRANSPORTATION_SUCC = 822083777u;

	public const uint P_FE2CL_ANNOUNCE_MSG = 822083778u;

	public const uint P_FE2CL_REP_PC_SPECIAL_STATE_SWITCH_SUCC = 822083779u;

	public const uint P_FE2CL_PC_SPECIAL_STATE_CHANGE = 822083780u;

	public const uint P_FE2CL_GM_REP_PC_SET_VALUE = 822083781u;

	public const uint P_FE2CL_GM_PC_CHANGE_VALUE = 822083782u;

	public const uint P_FE2CL_GM_REP_PC_LOCATION = 822083783u;

	public const uint P_FE2CL_GM_REP_PC_ANNOUNCE = 822083784u;

	public const uint P_FE2CL_REP_PC_BUDDY_WARP_FAIL = 822083785u;

	public const uint P_FE2CL_REP_PC_CHANGE_LEVEL = 822083786u;

	public const uint P_FE2CL_REP_SET_PC_BLOCK_SUCC = 822083787u;

	public const uint P_FE2CL_REP_SET_PC_BLOCK_FAIL = 822083788u;

	public const uint P_FE2CL_REP_REGIST_RXCOM = 822083789u;

	public const uint P_FE2CL_REP_REGIST_RXCOM_FAIL = 822083790u;

	public const uint P_FE2CL_PC_INVEN_FULL_MSG = 822083791u;

	public const uint P_FE2CL_REQ_LIVE_CHECK = 822083792u;

	public const uint P_FE2CL_PC_MOTD_LOGIN = 822083793u;

	public const uint P_FE2CL_REP_PC_ITEM_USE_FAIL = 822083794u;

	public const uint P_FE2CL_REP_PC_ITEM_USE_SUCC = 822083795u;

	public const uint P_FE2CL_PC_ITEM_USE = 822083796u;

	public const uint P_FE2CL_REP_GET_BUDDY_LOCATION_SUCC = 822083797u;

	public const uint P_FE2CL_REP_GET_BUDDY_LOCATION_FAIL = 822083798u;

	public const uint P_FE2CL_REP_PC_RIDING_FAIL = 822083799u;

	public const uint P_FE2CL_REP_PC_RIDING_SUCC = 822083800u;

	public const uint P_FE2CL_PC_RIDING = 822083801u;

	public const uint P_FE2CL_PC_BROOMSTICK_MOVE = 822083802u;

	public const uint P_FE2CL_REP_PC_BUDDY_WARP_OTHER_SHARD_SUCC = 822083803u;

	public const uint P_FE2CL_REP_WARP_USE_RECALL_FAIL = 822083804u;

	public const uint P_FE2CL_REP_PC_EXIT_DUPLICATE = 822083805u;

	public const uint P_FE2CL_REP_PC_MISSION_COMPLETE_SUCC = 822083806u;

	public const uint P_FE2CL_PC_BUFF_UPDATE = 822083807u;

	public const uint P_FE2CL_REP_PC_NEW_EMAIL = 822083808u;

	public const uint P_FE2CL_REP_PC_READ_EMAIL_SUCC = 822083809u;

	public const uint P_FE2CL_REP_PC_READ_EMAIL_FAIL = 822083810u;

	public const uint P_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_SUCC = 822083811u;

	public const uint P_FE2CL_REP_PC_RECV_EMAIL_PAGE_LIST_FAIL = 822083812u;

	public const uint P_FE2CL_REP_PC_DELETE_EMAIL_SUCC = 822083813u;

	public const uint P_FE2CL_REP_PC_DELETE_EMAIL_FAIL = 822083814u;

	public const uint P_FE2CL_REP_PC_SEND_EMAIL_SUCC = 822083815u;

	public const uint P_FE2CL_REP_PC_SEND_EMAIL_FAIL = 822083816u;

	public const uint P_FE2CL_REP_PC_RECV_EMAIL_ITEM_SUCC = 822083817u;

	public const uint P_FE2CL_REP_PC_RECV_EMAIL_ITEM_FAIL = 822083818u;

	public const uint P_FE2CL_REP_PC_RECV_EMAIL_CANDY_SUCC = 822083819u;

	public const uint P_FE2CL_REP_PC_RECV_EMAIL_CANDY_FAIL = 822083820u;

	public const uint P_FE2CL_PC_SUDDEN_DEAD = 822083821u;

	public const uint P_FE2CL_REP_GM_REQ_TARGET_PC_SPECIAL_STATE_ONOFF_SUCC = 822083822u;

	public const uint P_FE2CL_REP_PC_SET_CURRENT_MISSION_ID = 822083823u;

	public const uint P_FE2CL_REP_NPC_GROUP_INVITE_FAIL = 822083824u;

	public const uint P_FE2CL_REP_NPC_GROUP_INVITE_SUCC = 822083825u;

	public const uint P_FE2CL_REP_NPC_GROUP_KICK_FAIL = 822083826u;

	public const uint P_FE2CL_REP_NPC_GROUP_KICK_SUCC = 822083827u;

	public const uint P_FE2CL_PC_EVENT = 822083828u;

	public const uint P_FE2CL_REP_PC_TRANSPORT_WARP_SUCC = 822083829u;

	public const uint P_FE2CL_REP_PC_TRADE_EMOTES_CHAT_FAIL = 822083830u;

	public const uint P_FE2CL_REP_PC_RECV_EMAIL_ITEM_ALL_SUCC = 822083831u;

	public const uint P_FE2CL_REP_PC_RECV_EMAIL_ITEM_ALL_FAIL = 822083832u;

	public const uint P_FE2CL_REP_PC_LOADING_COMPLETE_SUCC = 822083833u;

	public const uint P_FE2CL_REP_CHANNEL_INFO = 822083834u;

	public const uint P_FE2CL_REP_PC_CHANNEL_NUM = 822083835u;

	public const uint P_FE2CL_REP_PC_WARP_CHANNEL_FAIL = 822083836u;

	public const uint P_FE2CL_REP_PC_WARP_CHANNEL_SUCC = 822083837u;

	public const uint P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_SUCC = 822083838u;

	public const uint P_FE2CL_REP_PC_FIND_NAME_MAKE_BUDDY_FAIL = 822083839u;

	public const uint P_FE2CL_REP_PC_FIND_NAME_ACCEPT_BUDDY_FAIL = 822083840u;

	public const uint P_FE2CL_REP_PC_BUDDY_WARP_SAME_SHARD_SUCC = 822083841u;

	public const uint P_FE2CL_PC_ATTACK_CHARs_SUCC = 822083842u;

	public const uint P_FE2CL_PC_ATTACK_CHARs = 822083843u;

	public const uint P_FE2CL_NPC_ATTACK_CHARs = 822083844u;

	public const uint P_FE2CL_REP_PC_CHANGE_LEVEL_SUCC = 822083845u;

	public const uint P_FE2CL_REP_PC_NANO_CREATE = 822083846u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_READY_SUCC = 822083847u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_READY_FAIL = 822083848u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_CANCEL_SUCC = 822083849u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_CANCEL_FAIL = 822083850u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_SUCC = 822083851u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_REGIST_ITEM_FAIL = 822083852u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_SUCC = 822083853u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_UNREGIST_ITEM_FAIL = 822083854u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_SALE_START_SUCC = 822083855u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_SALE_START_FAIL = 822083856u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_ITEM_LIST = 822083857u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_ITEM_LIST_FAIL = 822083858u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_BUYER = 822083859u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_SUCC_SELLER = 822083860u;

	public const uint P_FE2CL_PC_STREETSTALL_REP_ITEM_BUY_FAIL = 822083861u;

	public const uint P_FE2CL_REP_PC_ITEM_COMBINATION_SUCC = 822083862u;

	public const uint P_FE2CL_REP_PC_ITEM_COMBINATION_FAIL = 822083863u;

	public const uint P_FE2CL_PC_CASH_BUFF_UPDATE = 822083864u;

	public const uint P_FE2CL_REP_PC_SKILL_ADD_SUCC = 822083865u;

	public const uint P_FE2CL_REP_PC_SKILL_ADD_FAIL = 822083866u;

	public const uint P_FE2CL_REP_PC_SKILL_DEL_SUCC = 822083867u;

	public const uint P_FE2CL_REP_PC_SKILL_DEL_FAIL = 822083868u;

	public const uint P_FE2CL_REP_PC_SKILL_USE_SUCC = 822083869u;

	public const uint P_FE2CL_REP_PC_SKILL_USE_FAIL = 822083870u;

	public const uint P_FE2CL_PC_SKILL_USE = 822083871u;

	public const uint P_FE2CL_PC_ROPE = 822083872u;

	public const uint P_FE2CL_PC_BELT = 822083873u;

	public const uint P_FE2CL_PC_VEHICLE_ON_SUCC = 822083874u;

	public const uint P_FE2CL_PC_VEHICLE_ON_FAIL = 822083875u;

	public const uint P_FE2CL_PC_VEHICLE_OFF_SUCC = 822083876u;

	public const uint P_FE2CL_PC_VEHICLE_OFF_FAIL = 822083877u;

	public const uint P_FE2CL_PC_QUICK_SLOT_INFO = 822083878u;

	public const uint P_FE2CL_REP_PC_REGIST_QUICK_SLOT_FAIL = 822083879u;

	public const uint P_FE2CL_REP_PC_REGIST_QUICK_SLOT_SUCC = 822083880u;

	public const uint P_FE2CL_PC_DELETE_TIME_LIMIT_ITEM = 822083881u;

	public const uint P_FE2CL_REP_PC_DISASSEMBLE_ITEM_SUCC = 822083882u;

	public const uint P_FE2CL_REP_PC_DISASSEMBLE_ITEM_FAIL = 822083883u;

	public const uint P_FE2CL_GM_REP_REWARD_RATE_SUCC = 822083884u;

	public const uint P_FE2CL_REP_PC_ITEM_ENCHANT_SUCC = 822083885u;

	public const uint P_FE2CL_REP_PC_ITEM_ENCHANT_FAIL = 822083886u;

	public const uint P_LS2CL_REP_LOGIN_SUCC = 553648129u;

	public const uint P_LS2CL_REP_LOGIN_FAIL = 553648130u;

	public const uint P_LS2CL_REP_CHAR_INFO = 553648131u;

	public const uint P_LS2CL_REP_CHECK_CHAR_NAME_SUCC = 553648133u;

	public const uint P_LS2CL_REP_CHECK_CHAR_NAME_FAIL = 553648134u;

	public const uint P_LS2CL_REP_SAVE_CHAR_NAME_SUCC = 553648135u;

	public const uint P_LS2CL_REP_SAVE_CHAR_NAME_FAIL = 553648136u;

	public const uint P_LS2CL_REP_CHAR_CREATE_SUCC = 553648137u;

	public const uint P_LS2CL_REP_CHAR_CREATE_FAIL = 553648138u;

	public const uint P_LS2CL_REP_CHAR_SELECT_SUCC = 553648139u;

	public const uint P_LS2CL_REP_CHAR_SELECT_FAIL = 553648140u;

	public const uint P_LS2CL_REP_CHAR_DELETE_SUCC = 553648141u;

	public const uint P_LS2CL_REP_CHAR_DELETE_FAIL = 553648142u;

	public const uint P_LS2CL_REP_SHARD_SELECT_SUCC = 553648143u;

	public const uint P_LS2CL_REP_SHARD_SELECT_FAIL = 553648144u;

	public const uint P_LS2CL_REP_VERSION_CHECK_SUCC = 553648145u;

	public const uint P_LS2CL_REP_VERSION_CHECK_FAIL = 553648146u;

	public const uint P_LS2CL_REP_CHECK_NAME_LIST_SUCC = 553648147u;

	public const uint P_LS2CL_REP_CHECK_NAME_LIST_FAIL = 553648148u;

	public const uint P_LS2CL_REP_PC_EXIT_DUPLICATE = 553648149u;

	public const uint P_LS2CL_REQ_LIVE_CHECK = 553648150u;

	public const uint P_LS2CL_REP_CHANGE_CHAR_NAME_SUCC = 553648151u;

	public const uint P_LS2CL_REP_CHANGE_CHAR_NAME_FAIL = 553648152u;

	public const uint P_LS2CL_REP_SHARD_LIST_INFO_SUCC = 553648153u;

	private byte _0024PRIVATE_0024;
}
