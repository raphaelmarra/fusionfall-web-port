using System;
using UnityEngine;

public class ConfigurableInput : MonoBehaviour
{
	public enum Axis
	{
		Horizontal,
		Vertical,
		CameraX,
		CameraY,
		CameraZoom,
		HorizontalTurn,
		Menu1,
		Menu2,
		Attack,
		NanoAttack,
		Vehicle
	}

	private struct AxisKeys
	{
		public Key up;

		public Key down;

		public bool flip;
	}

	public enum Key
	{
		Up,
		Down,
		Left,
		Right,
		Esc,
		Jump,
		Fire1,
		Fire2,
		Nano1,
		Nano2,
		Nano3,
		WpnChange,
		WpnCharge,
		NanoCharge,
		Inventory,
		NanoBook,
		Journal,
		QEmailBox,
		Contacts,
		Help,
		AutoRun,
		Menu,
		WorldMap,
		Option,
		LeftTurn,
		RightTurn,
		FreeCamera,
		SendChat,
		ZoomIn,
		ZoomOut,
		CameraUp,
		CameraDown,
		CameraLeft,
		CameraRight,
		Skill1,
		Skill2,
		Skill3,
		VehicleToggle,
		None
	}

	public class KeyMapping
	{
		public KeyCode key;

		public int axis = -1;
	}

	private enum eInputEvent
	{
		eNone,
		eActive,
		eDown,
		eUp
	}

	public static float CameraSensitivity = 5f;

	private static AxisKeys[] axisKeyMappings = new AxisKeys[Enum.GetValues(typeof(Axis)).Length];

	private static string[] defaultMappingNames = new string[2] { "normal", "alt" };

	public static string[] PadName = new string[3] { "XBox 360", "RumblePad 2", "PS2" };

	private static KeyCode[,] defaultMappings = new KeyCode[3, 39]
	{
		{
			KeyCode.W,
			KeyCode.S,
			KeyCode.A,
			KeyCode.D,
			KeyCode.BackQuote,
			KeyCode.Space,
			KeyCode.Z,
			KeyCode.X,
			KeyCode.Alpha1,
			KeyCode.Alpha2,
			KeyCode.Alpha3,
			KeyCode.Tab,
			KeyCode.R,
			KeyCode.C,
			KeyCode.I,
			KeyCode.N,
			KeyCode.J,
			KeyCode.P,
			KeyCode.None,
			KeyCode.H,
			KeyCode.Home,
			KeyCode.Return,
			KeyCode.M,
			KeyCode.Quote,
			KeyCode.Q,
			KeyCode.E,
			KeyCode.LeftControl,
			KeyCode.None,
			KeyCode.Plus,
			KeyCode.Minus,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.R,
			KeyCode.F,
			KeyCode.Z,
			KeyCode.V,
			KeyCode.None
		},
		{
			KeyCode.UpArrow,
			KeyCode.DownArrow,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.Mouse0,
			KeyCode.Mouse1,
			KeyCode.Keypad1,
			KeyCode.Keypad2,
			KeyCode.Keypad3,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.KeypadEnter,
			KeyCode.None,
			KeyCode.None,
			KeyCode.LeftArrow,
			KeyCode.RightArrow,
			KeyCode.RightControl,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.Mouse0,
			KeyCode.None,
			KeyCode.None
		},
		{
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.JoystickButton0,
			KeyCode.None,
			KeyCode.None,
			KeyCode.JoystickButton2,
			KeyCode.JoystickButton3,
			KeyCode.JoystickButton1,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.JoystickButton7,
			KeyCode.JoystickButton6,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None,
			KeyCode.None
		}
	};

	private static int[,] defaultAxisMappings = new int[3, 39]
	{
		{
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, 2, 2,
			1, 1, 0, 0, -1, -1, -1, -1, -1
		},
		{
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1
		},
		{
			4, 4, 3, 3, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			7, 7, 6, 6, -1, -1, -1, -1, -1
		}
	};

	private static KeyCode[,] defaultWinPadMappings;

	private static int[,] defaultWinPadAxisMacMappings;

	private static KeyCode[,] defaultOsxPadMappings;

	private static int[,] defaultOsxPadAxisMacMappings;

	private static KeyMapping[] mapping;

	private static KeyMapping[] altMapping;

	public static KeyMapping[] padMapping;

	public static bool bSameKey;

	private static string[] availableAxes;

	private static int[] arrInputEvent;

	private static KeyCode[] curPadKey;

	private static int[] curPadMap;

	public static int iJoyType;

	private static string joystickName;

	public static bool bInputUpdate;

	private static bool bWinPc;

	static ConfigurableInput()
	{
		KeyCode[,] array = new KeyCode[3, 39];
		array[0, 5] = KeyCode.JoystickButton0;
		array[0, 8] = KeyCode.JoystickButton2;
		array[0, 9] = KeyCode.JoystickButton3;
		array[0, 10] = KeyCode.JoystickButton1;
		array[0, 11] = KeyCode.JoystickButton5;
		array[0, 13] = KeyCode.JoystickButton4;
		array[0, 21] = KeyCode.JoystickButton7;
		array[1, 5] = KeyCode.JoystickButton1;
		array[1, 6] = KeyCode.JoystickButton7;
		array[1, 7] = KeyCode.JoystickButton6;
		array[1, 8] = KeyCode.JoystickButton0;
		array[1, 9] = KeyCode.JoystickButton3;
		array[1, 10] = KeyCode.JoystickButton2;
		array[1, 11] = KeyCode.JoystickButton5;
		array[1, 13] = KeyCode.JoystickButton4;
		array[1, 21] = KeyCode.JoystickButton9;
		array[1, 36] = KeyCode.JoystickButton7;
		array[2, 5] = KeyCode.JoystickButton1;
		array[2, 6] = KeyCode.JoystickButton7;
		array[2, 7] = KeyCode.JoystickButton6;
		array[2, 8] = KeyCode.JoystickButton0;
		array[2, 9] = KeyCode.JoystickButton3;
		array[2, 10] = KeyCode.JoystickButton2;
		array[2, 11] = KeyCode.JoystickButton5;
		array[2, 13] = KeyCode.JoystickButton4;
		array[2, 21] = KeyCode.JoystickButton9;
		array[2, 36] = KeyCode.JoystickButton7;
		defaultWinPadMappings = array;
		defaultWinPadAxisMacMappings = new int[3, 39]
		{
			{
				4, 4, 3, 3, -1, -1, 5, 5, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, 9, 9,
				7, 7, 6, 6, -1, -1, 5, 8, -1
			},
			{
				4, 4, 3, 3, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, 8, 8,
				6, 6, 5, 5, -1, -1, -1, 7, -1
			},
			{
				4, 4, 3, 3, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, 8, 8,
				5, 5, 6, 6, -1, -1, -1, 7, -1
			}
		};
		KeyCode[,] array2 = new KeyCode[3, 39];
		array2[0, 5] = KeyCode.JoystickButton16;
		array2[0, 8] = KeyCode.JoystickButton18;
		array2[0, 9] = KeyCode.JoystickButton19;
		array2[0, 10] = KeyCode.JoystickButton17;
		array2[0, 11] = KeyCode.JoystickButton14;
		array2[0, 13] = KeyCode.JoystickButton13;
		array2[0, 21] = KeyCode.JoystickButton9;
		array2[0, 28] = KeyCode.JoystickButton5;
		array2[0, 29] = KeyCode.JoystickButton6;
		array2[0, 37] = KeyCode.Joystick1Button8;
		array2[1, 5] = KeyCode.JoystickButton1;
		array2[1, 6] = KeyCode.JoystickButton7;
		array2[1, 7] = KeyCode.JoystickButton6;
		array2[1, 8] = KeyCode.JoystickButton0;
		array2[1, 9] = KeyCode.JoystickButton3;
		array2[1, 10] = KeyCode.JoystickButton2;
		array2[1, 11] = KeyCode.JoystickButton5;
		array2[1, 13] = KeyCode.JoystickButton4;
		array2[1, 21] = KeyCode.JoystickButton9;
		array2[1, 36] = KeyCode.JoystickButton7;
		array2[2, 5] = KeyCode.JoystickButton1;
		array2[2, 6] = KeyCode.JoystickButton7;
		array2[2, 7] = KeyCode.JoystickButton6;
		array2[2, 8] = KeyCode.JoystickButton0;
		array2[2, 9] = KeyCode.JoystickButton3;
		array2[2, 10] = KeyCode.JoystickButton2;
		array2[2, 11] = KeyCode.JoystickButton5;
		array2[2, 13] = KeyCode.JoystickButton4;
		array2[2, 21] = KeyCode.JoystickButton9;
		array2[2, 36] = KeyCode.JoystickButton7;
		defaultOsxPadMappings = array2;
		defaultOsxPadAxisMacMappings = new int[3, 39]
		{
			{
				4, 4, 3, 3, -1, -1, 8, 7, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				6, 6, 5, 5, -1, -1, 8, -1, -1
			},
			{
				4, 4, 3, 3, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, 8, 8,
				6, 6, 5, 5, -1, -1, -1, 7, -1
			},
			{
				6, 6, 5, 5, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
				-1, -1, -1, -1, -1, -1, -1, -1, 8, 8,
				3, 3, 4, 4, -1, -1, -1, 7, -1
			}
		};
		bSameKey = false;
		availableAxes = new string[13]
		{
			"Mouse X", "Mouse Y", "Mouse ScrollWheel", "Joy X", "Joy Y", "Joy 3", "Joy 4", "Joy 5", "Joy 6", "Joy 7",
			"Joy 8", "Joy 9", "Joy 10"
		};
		arrInputEvent = new int[availableAxes.Length * 2];
		curPadKey = new KeyCode[Enum.GetValues(typeof(Key)).Length];
		curPadMap = new int[Enum.GetValues(typeof(Key)).Length];
		iJoyType = 0;
		joystickName = "";
		bInputUpdate = false;
		bWinPc = true;
	}

	private static float GetAxis(KeyMapping up, KeyMapping down)
	{
		if (up.axis != -1)
		{
			return Input.GetAxis(availableAxes[up.axis]);
		}
		if (down.axis != -1)
		{
			return Input.GetAxis(availableAxes[down.axis]);
		}
		if (Input.GetKey(up.key))
		{
			return 1f;
		}
		if (Input.GetKey(down.key))
		{
			return -1f;
		}
		return 0f;
	}

	public static bool GetAxisFlip(Axis axis)
	{
		return axisKeyMappings[(int)axis].flip;
	}

	public static void SetAxisFlip(Axis axis, bool value)
	{
		axisKeyMappings[(int)axis].flip = value;
	}

	private static float GetAxisOnly(KeyMapping up, KeyMapping down)
	{
		if (up.axis != -1)
		{
			return Input.GetAxis(availableAxes[up.axis]);
		}
		if (down.axis != -1)
		{
			return Input.GetAxis(availableAxes[down.axis]);
		}
		return 0f;
	}

	public static float GetAxisOnly(Axis axis)
	{
		float num = 0f;
		num += GetAxisOnly(mapping[(int)axisKeyMappings[(int)axis].up], mapping[(int)axisKeyMappings[(int)axis].down]);
		num += GetAxisOnly(altMapping[(int)axisKeyMappings[(int)axis].up], altMapping[(int)axisKeyMappings[(int)axis].down]);
		num = ((axis != Axis.CameraY) ? (num + GetAxisOnly(padMapping[(int)axisKeyMappings[(int)axis].up], padMapping[(int)axisKeyMappings[(int)axis].down])) : (num - GetAxisOnly(padMapping[(int)axisKeyMappings[(int)axis].up], padMapping[(int)axisKeyMappings[(int)axis].down])));
		if (axisKeyMappings[(int)axis].flip)
		{
			num = 0f - num;
		}
		float num2 = Mathf.Clamp(num, -1f, 1f);
		if (num2 != 0f)
		{
			bInputUpdate = true;
		}
		return num2;
	}

	public static float GetPadAxisOnly(Axis axis)
	{
		float num = 0f;
		num = ((axis != Axis.CameraY) ? (num + GetAxisOnly(padMapping[(int)axisKeyMappings[(int)axis].up], padMapping[(int)axisKeyMappings[(int)axis].down])) : (num - GetAxisOnly(padMapping[(int)axisKeyMappings[(int)axis].up], padMapping[(int)axisKeyMappings[(int)axis].down])));
		if (axisKeyMappings[(int)axis].flip)
		{
			num = 0f - num;
		}
		float num2 = Mathf.Clamp(num, -1f, 1f);
		if (num2 != 0f)
		{
			bInputUpdate = true;
		}
		return num2;
	}

	public static float GetAxis(Axis axis)
	{
		float num = 0f;
		num += GetAxis(mapping[(int)axisKeyMappings[(int)axis].up], mapping[(int)axisKeyMappings[(int)axis].down]);
		num += GetAxis(altMapping[(int)axisKeyMappings[(int)axis].up], altMapping[(int)axisKeyMappings[(int)axis].down]);
		num += GetAxis(padMapping[(int)axisKeyMappings[(int)axis].up], padMapping[(int)axisKeyMappings[(int)axis].down]);
		if (axisKeyMappings[(int)axis].flip)
		{
			num = 0f - num;
		}
		float num2 = Mathf.Clamp(num, -1f, 1f);
		if (num2 != 0f)
		{
			bInputUpdate = true;
		}
		return num2;
	}

	public static float GetAxisZoom(Axis axis)
	{
		float num = 0f;
		num += GetAxis(mapping[(int)axisKeyMappings[(int)axis].up], mapping[(int)axisKeyMappings[(int)axis].down]);
		num += GetAxis(altMapping[(int)axisKeyMappings[(int)axis].up], altMapping[(int)axisKeyMappings[(int)axis].down]);
		if (axisKeyMappings[(int)axis].flip)
		{
			num = 0f - num;
		}
		float num2 = Mathf.Clamp(num, -1f, 1f);
		if (num2 != 0f)
		{
			bInputUpdate = true;
		}
		return num2;
	}

	private static bool userGetKey(KeyCode kcode)
	{
		int num = (int)(kcode - 350);
		if ((arrInputEvent[num] & 1) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool GetKey(Key key)
	{
		if (padMapping[(int)key].key > KeyCode.Joystick1Button19)
		{
			return userGetKey(padMapping[(int)key].key);
		}
		return (Input.GetKey(mapping[(int)key].key) || Input.GetKey(altMapping[(int)key].key) || Input.GetKey(padMapping[(int)key].key)) && (bInputUpdate = true);
	}

	public static bool GetAltKey(Key key)
	{
		return Input.GetKey(altMapping[(int)key].key) && (bInputUpdate = true);
	}

	private static bool userGetKeyDown(KeyCode kcode)
	{
		int num = (int)(kcode - 350);
		if ((arrInputEvent[num] & 2) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool GetKeyDown(Key key)
	{
		if (padMapping[(int)key].key > KeyCode.Joystick1Button19)
		{
			return userGetKeyDown(padMapping[(int)key].key);
		}
		return (Input.GetKeyDown(mapping[(int)key].key) || Input.GetKeyDown(altMapping[(int)key].key) || Input.GetKeyDown(padMapping[(int)key].key)) && (bInputUpdate = true);
	}

	private static bool userGetKeyUp(KeyCode kcode)
	{
		int num = (int)(kcode - 350);
		if ((arrInputEvent[num] & 3) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool GetKeyUp(Key key)
	{
		if (padMapping[(int)key].key > KeyCode.Joystick1Button19)
		{
			return userGetKeyDown(padMapping[(int)key].key);
		}
		return (Input.GetKeyUp(mapping[(int)key].key) || Input.GetKeyUp(altMapping[(int)key].key) || Input.GetKeyUp(padMapping[(int)key].key)) && (bInputUpdate = true);
	}

	public static bool GetStickInput(KeyCode key)
	{
		return true;
	}

	private static bool SameKey(KeyMapping[] keyMapping, KeyCode k)
	{
		KeyMapping[] array = mapping;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			KeyMapping keyMapping2 = array[i];
			if (keyMapping2.key == k)
			{
				return true;
			}
		}
		KeyMapping[] array2 = altMapping;
		int num2 = array2.Length;
		for (int j = 0; j < num2; j++)
		{
			KeyMapping keyMapping3 = array2[j];
			if (keyMapping3.key == k)
			{
				return true;
			}
		}
		KeyMapping[] array3 = padMapping;
		int num3 = array3.Length;
		for (int l = 0; l < num3; l++)
		{
			KeyMapping keyMapping4 = array3[l];
			if (keyMapping4.key == k)
			{
				return true;
			}
		}
		return false;
	}

	private static bool SameAxis(KeyMapping[] keyMapping, int iAxis)
	{
		KeyMapping[] array = mapping;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			KeyMapping keyMapping2 = array[i];
			if (keyMapping2.axis == iAxis)
			{
				return true;
			}
		}
		KeyMapping[] array2 = altMapping;
		int num2 = array2.Length;
		for (int j = 0; j < num2; j++)
		{
			KeyMapping keyMapping3 = array2[j];
			if (keyMapping3.axis == iAxis)
			{
				return true;
			}
		}
		KeyMapping[] array3 = padMapping;
		int num3 = array3.Length;
		for (int k = 0; k < num3; k++)
		{
			KeyMapping keyMapping4 = array3[k];
			if (keyMapping4.axis == iAxis)
			{
				return true;
			}
		}
		return false;
	}

	private static bool RemapKey(Key key, KeyMapping[] keyMapping, bool joyStickControls)
	{
		Key key2 = Key.None;
		foreach (object value in Enum.GetValues(typeof(Axis)))
		{
			int num = (int)value;
			if (axisKeyMappings[num].up == key)
			{
				key2 = axisKeyMappings[num].down;
			}
			if (axisKeyMappings[num].down == key)
			{
				key2 = axisKeyMappings[num].up;
			}
		}
		foreach (object value2 in Enum.GetValues(typeof(KeyCode)))
		{
			int num2 = (int)value2;
			if (joyStickControls == num2 >= 330 && Input.GetKeyDown((KeyCode)num2))
			{
				if (SameKey(keyMapping, (KeyCode)num2))
				{
					Logger.Log("SameKey");
					bSameKey = true;
					return false;
				}
				Logger.Log("RemapKey " + num2);
				keyMapping[(int)key].key = (KeyCode)num2;
				keyMapping[(int)key].axis = -1;
				if (key2 != Key.None)
				{
					keyMapping[(int)key2].axis = -1;
				}
				return true;
			}
		}
		if (key2 != Key.None)
		{
			int num3 = -1;
			float num4 = 0f;
			for (int i = 0; i < availableAxes.Length; i++)
			{
				if (joyStickControls == i >= 3)
				{
					float num5 = Mathf.Abs(Input.GetAxis(availableAxes[i]));
					if ((double)num5 > 0.4)
					{
						Logger.Log("GetAxis val " + num5 + " " + availableAxes[i]);
					}
					if (num5 > num4 && (double)num5 > 0.4)
					{
						num4 = num5;
						num3 = i;
					}
				}
			}
			if (num3 != -1)
			{
				if (SameAxis(keyMapping, num3))
				{
					Logger.Log("SameKey");
					bSameKey = true;
					return false;
				}
				keyMapping[(int)key].axis = num3;
				keyMapping[(int)key2].axis = num3;
				return true;
			}
		}
		else
		{
			int num6 = -1;
			float num7 = 0f;
			for (int j = 0; j < availableAxes.Length; j++)
			{
				if (joyStickControls == j >= 3)
				{
					float num8 = Mathf.Abs(Input.GetAxis(availableAxes[j]));
					if ((double)num8 > 0.4)
					{
						Logger.Log("GetAxis val " + num8 + " " + availableAxes[j]);
					}
					if (num8 > num7 && (double)num8 > 0.4)
					{
						num7 = num8;
						num6 = j;
					}
				}
			}
			if (num6 != -1)
			{
				if (SameAxis(keyMapping, num6))
				{
					Logger.Log("SameKey");
					bSameKey = true;
					return false;
				}
				keyMapping[(int)key].axis = num6;
				keyMapping[(int)key2].axis = num6;
				return true;
			}
		}
		return false;
	}

	public static bool RemapKey(Key key)
	{
		return RemapKey(key, mapping, joyStickControls: false);
	}

	public static bool RemapAltKey(Key key)
	{
		return RemapKey(key, altMapping, joyStickControls: false);
	}

	public static bool RemapPadKey(Key key)
	{
		return RemapKey(key, padMapping, joyStickControls: true);
	}

	public static string GetKeyName(Key key)
	{
		if (mapping[(int)key].axis == -1)
		{
			return mapping[(int)key].key.ToString();
		}
		return availableAxes[mapping[(int)key].axis];
	}

	public static string GetAltKeyName(Key key)
	{
		if (altMapping[(int)key].axis == -1)
		{
			return altMapping[(int)key].key.ToString();
		}
		return availableAxes[altMapping[(int)key].axis];
	}

	public static string GetPadKeyName(Key key)
	{
		if (padMapping[(int)key].axis == -1)
		{
			return padMapping[(int)key].key.ToString();
		}
		return availableAxes[padMapping[(int)key].axis];
	}

	public static int NumKeys()
	{
		return mapping.Length;
	}

	private static void LoadJoystickMapping()
	{
		int num = PlayerPrefs.GetInt("InputVer", 0);
		iJoyType = PlayerPrefs.GetInt("PadType", 0);
		if (num != 2)
		{
			Logger.Log("LoadJoystickMapping");
			ResetInputControl();
			ResetMappings();
			return;
		}
		foreach (object value in Enum.GetValues(typeof(Key)))
		{
			int num2 = (int)value;
			padMapping[num2].key = (KeyCode)PlayerPrefs.GetInt(((Key)num2).ToString() + "PadMapping", (int)curPadKey[num2]);
			padMapping[num2].axis = PlayerPrefs.GetInt(((Key)num2).ToString() + "PadAxisMapping", curPadMap[num2]);
		}
	}

	public static void ResetInputControl()
	{
		CameraSensitivity = 5f;
		SetAxisFlip(Axis.CameraY, value: false);
	}

	public static void ResetPadMap()
	{
		if (bWinPc)
		{
			foreach (object value in Enum.GetValues(typeof(Key)))
			{
				int num = (int)value;
				curPadKey[num] = defaultWinPadMappings[iJoyType, num];
				curPadMap[num] = defaultWinPadAxisMacMappings[iJoyType, num];
			}
		}
		else
		{
			foreach (object value2 in Enum.GetValues(typeof(Key)))
			{
				int num2 = (int)value2;
				curPadKey[num2] = defaultOsxPadMappings[iJoyType, num2];
				curPadMap[num2] = defaultOsxPadAxisMacMappings[iJoyType, num2];
			}
		}
		foreach (object value3 in Enum.GetValues(typeof(Key)))
		{
			int num3 = (int)value3;
			padMapping[num3].key = curPadKey[num3];
			padMapping[num3].axis = curPadMap[num3];
		}
	}

	public static void ResetMappings()
	{
		iJoyType = 0;
		if (bWinPc)
		{
			foreach (object value in Enum.GetValues(typeof(Key)))
			{
				int num = (int)value;
				curPadKey[num] = defaultWinPadMappings[iJoyType, num];
				curPadMap[num] = defaultWinPadAxisMacMappings[iJoyType, num];
			}
		}
		else
		{
			foreach (object value2 in Enum.GetValues(typeof(Key)))
			{
				int num2 = (int)value2;
				curPadKey[num2] = defaultOsxPadMappings[iJoyType, num2];
				curPadMap[num2] = defaultOsxPadAxisMacMappings[iJoyType, num2];
			}
		}
		foreach (object value3 in Enum.GetValues(typeof(Key)))
		{
			int num3 = (int)value3;
			mapping[num3].key = defaultMappings[0, num3];
			mapping[num3].axis = defaultAxisMappings[0, num3];
			altMapping[num3].key = defaultMappings[1, num3];
			altMapping[num3].axis = defaultAxisMappings[1, num3];
			padMapping[num3].key = curPadKey[num3];
			padMapping[num3].axis = curPadMap[num3];
		}
	}

	public static void LoadMappings()
	{
		CameraSensitivity = PlayerPrefs.GetFloat("Camera Sensitivity", 5f);
		foreach (object value in Enum.GetValues(typeof(Key)))
		{
			int num = (int)value;
			mapping[num].key = (KeyCode)PlayerPrefs.GetInt(((Key)num).ToString() + "Mapping", (int)defaultMappings[0, num]);
			mapping[num].axis = PlayerPrefs.GetInt(((Key)num).ToString() + "AxisMapping", defaultAxisMappings[0, num]);
			altMapping[num].key = (KeyCode)PlayerPrefs.GetInt(((Key)num).ToString() + "AltMapping", (int)defaultMappings[1, num]);
			altMapping[num].axis = PlayerPrefs.GetInt(((Key)num).ToString() + "AltAxisMapping", defaultAxisMappings[1, num]);
		}
		axisKeyMappings[3].flip = PlayerPrefs.GetInt(Axis.CameraY.ToString() + "flip", 0) != 0;
		LoadJoystickMapping();
	}

	public static void WriteMappings()
	{
		Compat25.PrefsSetInt("InputVer", 2);
		Compat25.PrefsSetInt("PadType", iJoyType);
		Compat25.PrefsSetFloat("Camera Sensitivity", CameraSensitivity);
		foreach (object value in Enum.GetValues(typeof(Key)))
		{
			int num = (int)value;
			Compat25.PrefsSetInt(((Key)num).ToString() + "Mapping", (int)mapping[num].key);
			Compat25.PrefsSetInt(((Key)num).ToString() + "AxisMapping", mapping[num].axis);
			Compat25.PrefsSetInt(((Key)num).ToString() + "AltMapping", (int)altMapping[num].key);
			Compat25.PrefsSetInt(((Key)num).ToString() + "AltAxisMapping", altMapping[num].axis);
			Compat25.PrefsSetInt(((Key)num).ToString() + "PadMapping", (int)padMapping[num].key);
			Compat25.PrefsSetInt(((Key)num).ToString() + "PadAxisMapping", padMapping[num].axis);
		}
		Compat25.PrefsSetInt(Axis.CameraY.ToString() + "flip", axisKeyMappings[3].flip ? 1 : 0);
	}

	private void Start()
	{
		Logger.Log("configurableInput");
		if (Application.platform == RuntimePlatform.WebGLPlayer)
		{
			bWinPc = true;
		}
		else
		{
			bWinPc = false;
		}
		mapping = new KeyMapping[Enum.GetValues(typeof(Key)).Length];
		altMapping = new KeyMapping[Enum.GetValues(typeof(Key)).Length];
		padMapping = new KeyMapping[Enum.GetValues(typeof(Key)).Length];
		for (int i = 0; i < Enum.GetValues(typeof(Key)).Length; i++)
		{
			mapping[i] = new KeyMapping();
			altMapping[i] = new KeyMapping();
			padMapping[i] = new KeyMapping();
		}
		axisKeyMappings[0].up = Key.Right;
		axisKeyMappings[0].down = Key.Left;
		axisKeyMappings[0].flip = false;
		axisKeyMappings[5].up = Key.RightTurn;
		axisKeyMappings[5].down = Key.LeftTurn;
		axisKeyMappings[5].flip = false;
		axisKeyMappings[1].up = Key.Down;
		axisKeyMappings[1].down = Key.Up;
		axisKeyMappings[1].flip = true;
		axisKeyMappings[2].up = Key.CameraRight;
		axisKeyMappings[2].down = Key.CameraLeft;
		axisKeyMappings[2].flip = false;
		axisKeyMappings[3].up = Key.CameraUp;
		axisKeyMappings[3].down = Key.CameraDown;
		axisKeyMappings[3].flip = false;
		axisKeyMappings[4].up = Key.ZoomIn;
		axisKeyMappings[4].down = Key.ZoomOut;
		axisKeyMappings[4].flip = false;
		axisKeyMappings[6].up = Key.Inventory;
		axisKeyMappings[6].down = Key.Journal;
		axisKeyMappings[6].flip = false;
		axisKeyMappings[7].up = Key.QEmailBox;
		axisKeyMappings[7].down = Key.Contacts;
		axisKeyMappings[7].flip = false;
		axisKeyMappings[8].up = Key.Fire1;
		axisKeyMappings[8].down = Key.Fire1;
		axisKeyMappings[8].flip = false;
		axisKeyMappings[9].up = Key.Fire2;
		axisKeyMappings[9].down = Key.Fire2;
		axisKeyMappings[9].flip = false;
		axisKeyMappings[10].up = Key.VehicleToggle;
		axisKeyMappings[10].down = Key.None;
		axisKeyMappings[10].flip = false;
		if (bWinPc)
		{
			foreach (object value in Enum.GetValues(typeof(Key)))
			{
				int num = (int)value;
				curPadKey[num] = defaultWinPadMappings[iJoyType, num];
				curPadMap[num] = defaultWinPadAxisMacMappings[iJoyType, num];
			}
		}
		else
		{
			foreach (object value2 in Enum.GetValues(typeof(Key)))
			{
				int num2 = (int)value2;
				curPadKey[num2] = defaultOsxPadMappings[iJoyType, num2];
				curPadMap[num2] = defaultOsxPadAxisMacMappings[iJoyType, num2];
			}
		}
		LoadMappings();
	}

	private void userPadUpdate()
	{
		int num = 0;
		string[] array = availableAxes;
		int num2 = array.Length;
		for (int i = 0; i < num2; i++)
		{
			string axisName = array[i];
			float axis = Input.GetAxis(axisName);
			if (axis > 0.2f)
			{
				if (arrInputEvent[num] == 0)
				{
					arrInputEvent[num] |= 1;
					arrInputEvent[num] |= 2;
					if (arrInputEvent[num + 1] != 0)
					{
						if (arrInputEvent[num + 1] != 3)
						{
							arrInputEvent[num + 1] = 3;
						}
						else
						{
							arrInputEvent[num + 1] = 0;
						}
					}
				}
				else if ((arrInputEvent[num] & 2) > 0)
				{
					arrInputEvent[num] = 1;
				}
			}
			else if (axis < -0.2f)
			{
				if (arrInputEvent[num + 1] == 0)
				{
					arrInputEvent[num + 1] |= 1;
					arrInputEvent[num + 1] |= 2;
					if (arrInputEvent[num] != 0)
					{
						if (arrInputEvent[num] != 3)
						{
							arrInputEvent[num] = 3;
						}
						else
						{
							arrInputEvent[num] = 0;
						}
					}
				}
				else if ((arrInputEvent[num + 1] & 2) > 0)
				{
					arrInputEvent[num + 1] = 1;
				}
			}
			else
			{
				if (arrInputEvent[num] != 0)
				{
					if (arrInputEvent[num] != 3)
					{
						arrInputEvent[num] = 3;
					}
					else
					{
						arrInputEvent[num] = 0;
					}
				}
				if (arrInputEvent[num + 1] != 0)
				{
					if (arrInputEvent[num + 1] != 3)
					{
						arrInputEvent[num + 1] = 3;
					}
					else
					{
						arrInputEvent[num + 1] = 0;
					}
				}
			}
			num += 2;
		}
	}

	private void Update()
	{
		userPadUpdate();
	}
}
