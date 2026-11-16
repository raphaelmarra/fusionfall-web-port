using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class cnDexterShipEventScene : MonoBehaviour
{
	public enum eEventScene
	{
		NameCreate,
		SelectTutorial,
		Max
	}

	public enum FuncType
	{
		ReceivePacket,
		InitMode,
		Max
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated178
		{
			internal string _003C179_003Atitle_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated179
		{
			internal int _003C180_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated180
		{
			internal cnEvent _003C181_003Asendevent_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated181
		{
			internal int _003C182_003Ai_003E;
		}

		internal cnDexterShipEventScene _003C7_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated178 _003C7_003Ascope179_003E;

		internal _003C_003Ec__CompilerGenerated179 _003C7_003Ascope180_003E;

		internal _003C_003Ec__CompilerGenerated181 _003C7_003Ascope182_003E;

		internal _003C_003Ec__CompilerGenerated180 _003C7_003Ascope181_003E;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated6(int _0024PC, cnDexterShipEventScene parent)
		{
			this._0024PC = _0024PC;
			_003C7_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				switch (_0024PC)
				{
				case 0:
					_003C7_003A_003C_003ETHIS_003E.bEventFlag = true;
					_003C7_003A_003C_003ETHIS_003E.fScreenAlpha = 1f;
					_003C7_003A_003C_003ETHIS_003E.fSubTitleAlpha = 1f;
					_ = 29;
					_003C7_003Ascope179_003E = new _003C_003Ec__CompilerGenerated178();
					_003C7_003Ascope179_003E._003C179_003Atitle_003E = TextManager.GetSceneText(1, 1);
					_003C7_003A_003C_003ETHIS_003E.PlaySound("DexlabsText_Typed");
					_ = 30;
					_003C7_003Ascope180_003E = new _003C_003Ec__CompilerGenerated179();
					_003C7_003Ascope180_003E._003C180_003Ai_003E = 1;
					goto IL_00e0;
				case 1:
					_003C7_003Ascope180_003E._003C180_003Ai_003E++;
					goto IL_00e0;
				case 2:
					_003C7_003A_003C_003ETHIS_003E.PlaySound("HologramOn");
					_003C7_003A_003C_003ETHIS_003E.PlaySound("Dexter_CCHello", TextManager.GetSceneText(1, 2));
					_003C7_003A_003C_003ETHIS_003E.EventAni(_003C7_003A_003C_003ETHIS_003E.Dexter, "observe");
					_003C7_003A_003C_003ETHIS_003E.bRenderHologram = true;
					_003C7_003A_003C_003ETHIS_003E.HologramSound = _003C7_003A_003C_003ETHIS_003E.LoopSound("Machine_Running");
					_ = 31;
					_003C7_003Ascope181_003E = new _003C_003Ec__CompilerGenerated180();
					_003C7_003Ascope181_003E._003C181_003Asendevent_003E = new cnEvent(2, 15);
					_003C7_003Ascope181_003E._003C181_003Asendevent_003E[0] = eFadeType.WIn;
					cnEvent.SendEvent(_003C7_003Ascope181_003E._003C181_003Asendevent_003E);
					_ = 32;
					_003C7_003Ascope182_003E = new _003C_003Ec__CompilerGenerated181();
					_003C7_003Ascope182_003E._003C182_003Ai_003E = 0;
					goto IL_026b;
				case 3:
					_003C7_003Ascope182_003E._003C182_003Ai_003E++;
					goto IL_026b;
				case 4:
					_003C7_003A_003C_003ETHIS_003E.PlaySound("Dexter_CCInput", TextManager.GetSceneText(1, 3));
					_003C7_003A_003C_003ETHIS_003E.EventAni(_003C7_003A_003C_003ETHIS_003E.Dexter, "talk");
					_0024current = new WaitForSeconds(10f);
					_0024PC = 5;
					break;
				case 5:
					_003C7_003A_003C_003ETHIS_003E.VOSubTitleClear();
					_003C7_003A_003C_003ETHIS_003E.EventAni(_003C7_003A_003C_003ETHIS_003E.Dexter, "stand1");
					_0024current = new WaitForSeconds(1f);
					_0024PC = 6;
					break;
				case 6:
					if ((bool)_003C7_003A_003C_003ETHIS_003E.HologramSound)
					{
						UnityEngine.Object.Destroy(_003C7_003A_003C_003ETHIS_003E.HologramSound);
					}
					_003C7_003A_003C_003ETHIS_003E.bEventFlag = false;
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_00e0:
					if (_003C7_003Ascope180_003E._003C180_003Ai_003E < _003C7_003Ascope179_003E._003C179_003Atitle_003E.Length)
					{
						_003C7_003A_003C_003ETHIS_003E.SubTitle = _003C7_003Ascope179_003E._003C179_003Atitle_003E.Substring(0, _003C7_003Ascope180_003E._003C180_003Ai_003E);
						_0024current = new WaitForSeconds(0.05f);
						_0024PC = 1;
					}
					else
					{
						_0024current = new WaitForSeconds(1f);
						_0024PC = 2;
					}
					break;
					IL_026b:
					if (_003C7_003Ascope182_003E._003C182_003Ai_003E < 10)
					{
						_003C7_003A_003C_003ETHIS_003E.fSubTitleAlpha = 1f - (float)_003C7_003Ascope182_003E._003C182_003Ai_003E / 9f;
						_003C7_003A_003C_003ETHIS_003E.fScreenAlpha = 1f - (float)_003C7_003Ascope182_003E._003C182_003Ai_003E / 9f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 3;
					}
					else
					{
						_003C7_003A_003C_003ETHIS_003E.SubTitle = "";
						cnEvent.SendEvent(_003C7_003Ascope181_003E._003C181_003Asendevent_003E);
						_0024current = new WaitForSeconds(2.5f);
						_0024PC = 4;
					}
					break;
				}
				return true;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private class _003C_003Ec__CompilerGenerated7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated182
		{
			internal int _003C183_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated183
		{
			internal float _003C184_003Af_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated184
		{
			internal int _003C185_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated185
		{
			internal float _003C186_003Af_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated186
		{
			internal int _003C187_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated187
		{
			internal float _003C188_003Af_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated188
		{
			internal int _003C189_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated189
		{
			internal Vector3 _003C190_003AvPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated190
		{
			internal int _003C191_003Ai_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated191
		{
			internal Vector3 _003C192_003AvPos_003E;
		}

		[CompilerGenerated]
		public class _003C_003Ec__CompilerGenerated192
		{
			internal int _003C193_003Ai_003E;
		}

		internal cnDexterShipEventScene _003C8_003A_003C_003ETHIS_003E;

		internal int _0024PC;

		internal object _0024current;

		internal _003C_003Ec__CompilerGenerated186 _003C8_003Ascope187_003E;

		internal _003C_003Ec__CompilerGenerated182 _003C8_003Ascope183_003E;

		internal _003C_003Ec__CompilerGenerated189 _003C8_003Ascope190_003E;

		internal _003C_003Ec__CompilerGenerated192 _003C8_003Ascope193_003E;

		internal _003C_003Ec__CompilerGenerated183 _003C8_003Ascope184_003E;

		internal _003C_003Ec__CompilerGenerated190 _003C8_003Ascope191_003E;

		internal _003C_003Ec__CompilerGenerated187 _003C8_003Ascope188_003E;

		internal _003C_003Ec__CompilerGenerated184 _003C8_003Ascope185_003E;

		internal _003C_003Ec__CompilerGenerated188 _003C8_003Ascope189_003E;

		internal _003C_003Ec__CompilerGenerated191 _003C8_003Ascope192_003E;

		internal _003C_003Ec__CompilerGenerated185 _003C8_003Ascope186_003E;

		object IEnumerator<object>.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_0024PC <= 0)
				{
					throw new InvalidOperationException();
				}
				return _0024current;
			}
		}

		public _003C_003Ec__CompilerGenerated7(int _0024PC, cnDexterShipEventScene parent)
		{
			this._0024PC = _0024PC;
			_003C8_003A_003C_003ETHIS_003E = parent;
		}

		[CompilerGenerated]
		public bool MoveNext()
		{
			try
			{
				Transform transform4;
				Vector3 vNpcPosition4;
				Vector3 vector8;
				switch (_0024PC)
				{
				case 0:
					_003C8_003A_003C_003ETHIS_003E.fScreenAlpha = 0f;
					EffectController.PreloadEffect(740);
					_003C8_003A_003C_003ETHIS_003E.bEventFlag = true;
					_003C8_003A_003C_003ETHIS_003E.bRenderHologram = true;
					_003C8_003A_003C_003ETHIS_003E.PlaySound("HologramOn");
					_003C8_003A_003C_003ETHIS_003E.HologramSound = _003C8_003A_003C_003ETHIS_003E.LoopSound("Machine_Running");
					_003C8_003A_003C_003ETHIS_003E.EventAni(_003C8_003A_003C_003ETHIS_003E.Dexter, "inven");
					_003C8_003A_003C_003ETHIS_003E.invEffect = EffectController.InstantiateEffect(740, _003C8_003A_003C_003ETHIS_003E.Dexter.transform.position, _003C8_003A_003C_003ETHIS_003E.Dexter.transform.rotation);
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Dexter_CC01", TextManager.GetSceneText(1, 4));
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Beeping");
					_0024current = new WaitForSeconds(5.5f);
					_0024PC = 1;
					break;
				case 1:
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Computress_CC01", TextManager.GetSceneText(1, 5));
					SoundUtil.Playsound("Comm_SlideIn");
					_003C8_003A_003C_003ETHIS_003E.EventAni(_003C8_003A_003C_003ETHIS_003E.Computress, "event1");
					_0024current = new WaitForSeconds(1f);
					_0024PC = 2;
					break;
				case 2:
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Beeping");
					_0024current = new WaitForSeconds(4f);
					_0024PC = 3;
					break;
				case 3:
					_003C8_003A_003C_003ETHIS_003E.EventAni(_003C8_003A_003C_003ETHIS_003E.Computress, "event2");
					_0024current = new WaitForSeconds(1.3f);
					_0024PC = 4;
					break;
				case 4:
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Dexter_CCEnginePwr", TextManager.GetSceneText(1, 6));
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Beeping");
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 5;
					break;
				case 5:
					_003C8_003A_003C_003ETHIS_003E.DeeDee.transform.rotation = Quaternion.Euler(0f, 0f, -70f);
					_003C8_003A_003C_003ETHIS_003E.PlaySound("DeeDee_Laugh_01");
					_ = 33;
					_003C8_003Ascope183_003E = new _003C_003Ec__CompilerGenerated182();
					_003C8_003Ascope183_003E._003C183_003Ai_003E = 0;
					goto IL_033d;
				case 6:
					_003C8_003Ascope183_003E._003C183_003Ai_003E++;
					goto IL_033d;
				case 7:
				{
					Transform transform2 = _003C8_003A_003C_003ETHIS_003E.DeeDee.transform;
					Vector3 vNpcPosition2 = _003C8_003A_003C_003ETHIS_003E.vNpcPosition;
					Vector3 vector4 = new Vector3(4f, 0.5f, -2f);
					transform2.position = vNpcPosition2 + vector4;
					_003C8_003A_003C_003ETHIS_003E.DeeDee.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
					_0024current = new WaitForSeconds(1f);
					_0024PC = 8;
					break;
				}
				case 8:
					_003C8_003A_003C_003ETHIS_003E.VOSubTitleClear();
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Engine");
					_003C8_003A_003C_003ETHIS_003E.fShakeSize = 0.5f;
					_003C8_003A_003C_003ETHIS_003E.bCameraShake = true;
					if ((bool)_003C8_003A_003C_003ETHIS_003E.HologramSound)
					{
						UnityEngine.Object.Destroy(_003C8_003A_003C_003ETHIS_003E.HologramSound);
					}
					_003C8_003A_003C_003ETHIS_003E.HologramSound = _003C8_003A_003C_003ETHIS_003E.LoopSound("Vibration1");
					_003C8_003A_003C_003ETHIS_003E.DeeDee.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
					_003C8_003A_003C_003ETHIS_003E.PlaySound("DeeDee_Laugh02");
					_ = 35;
					_003C8_003Ascope185_003E = new _003C_003Ec__CompilerGenerated184();
					_003C8_003Ascope185_003E._003C185_003Ai_003E = 0;
					goto IL_05a8;
				case 9:
					_003C8_003Ascope185_003E._003C185_003Ai_003E++;
					goto IL_05a8;
				case 10:
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Dexter_CCReadings", TextManager.GetSceneText(1, 7));
					_003C8_003A_003C_003ETHIS_003E.EventAni(_003C8_003A_003C_003ETHIS_003E.Dexter, "talkexclamation");
					_0024current = new WaitForSeconds(1.5f);
					_0024PC = 11;
					break;
				case 11:
					_003C8_003A_003C_003ETHIS_003E.EventAni(_003C8_003A_003C_003ETHIS_003E.Dexter, "talk");
					_003C8_003A_003C_003ETHIS_003E.DeeDee.transform.rotation = Quaternion.Euler(0f, 0f, 70f);
					_003C8_003A_003C_003ETHIS_003E.PlaySound("DeeDee_Laugh_03");
					_ = 37;
					_003C8_003Ascope187_003E = new _003C_003Ec__CompilerGenerated186();
					_003C8_003Ascope187_003E._003C187_003Ai_003E = 0;
					goto IL_07ec;
				case 12:
					_003C8_003Ascope187_003E._003C187_003Ai_003E++;
					goto IL_07ec;
				case 13:
					_003C8_003Ascope189_003E._003C189_003Ai_003E++;
					goto IL_09fd;
				case 14:
					_003C8_003A_003C_003ETHIS_003E.PlaySound("DeeDee_CCButton", TextManager.GetSceneText(1, 9));
					_0024current = new WaitForSeconds(2f);
					_0024PC = 15;
					break;
				case 15:
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Button");
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 16;
					break;
				case 16:
					_003C8_003A_003C_003ETHIS_003E.Dexter.transform.rotation = Quaternion.Euler(0f, -70f, 0f);
					if ((bool)_003C8_003A_003C_003ETHIS_003E.HologramSound)
					{
						UnityEngine.Object.Destroy(_003C8_003A_003C_003ETHIS_003E.HologramSound);
					}
					_003C8_003A_003C_003ETHIS_003E.HologramSound = _003C8_003A_003C_003ETHIS_003E.LoopSound("Vibration2");
					_003C8_003A_003C_003ETHIS_003E.fShakeSize = 1.5f;
					_003C8_003A_003C_003ETHIS_003E.SirenSound = _003C8_003A_003C_003ETHIS_003E.LoopSound("Warning_Siren");
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Dexter_CCDeeDeeNo", TextManager.GetSceneText(1, 10));
					_003C8_003A_003C_003ETHIS_003E.EventAni(_003C8_003A_003C_003ETHIS_003E.Computress, "stand2");
					if ((bool)_003C8_003A_003C_003ETHIS_003E.invEffect)
					{
						UnityEngine.Object.Destroy(_003C8_003A_003C_003ETHIS_003E.invEffect);
					}
					_003C8_003A_003C_003ETHIS_003E.Dexter.SendMessage("SetEventAni", "talkexclamation");
					_0024current = new WaitForSeconds(1.5f);
					_0024PC = 17;
					break;
				case 17:
					_003C8_003A_003C_003ETHIS_003E.Dexter.SendMessage("SetEventAni", "busyrun");
					_ = 41;
					_003C8_003Ascope191_003E = new _003C_003Ec__CompilerGenerated190();
					_003C8_003Ascope191_003E._003C191_003Ai_003E = 0;
					goto IL_0c91;
				case 18:
					_003C8_003Ascope191_003E._003C191_003Ai_003E++;
					goto IL_0c91;
				case 19:
					_003C8_003A_003C_003ETHIS_003E.PlaySound("Thunderous_Crash");
					_0024current = new WaitForSeconds(1f);
					_0024PC = 20;
					break;
				case 20:
					_ = 43;
					_003C8_003Ascope193_003E = new _003C_003Ec__CompilerGenerated192();
					_003C8_003Ascope193_003E._003C193_003Ai_003E = 0;
					goto IL_0d6e;
				case 21:
					_003C8_003Ascope193_003E._003C193_003Ai_003E++;
					goto IL_0d6e;
				case 22:
					_003C8_003A_003C_003ETHIS_003E.bJumpEvent = true;
					_003C8_003A_003C_003ETHIS_003E.PlaySound("TimejumpText_Typed");
					_0024current = new WaitForSeconds(3f);
					_0024PC = 23;
					break;
				case 23:
					_003C8_003A_003C_003ETHIS_003E.bEventFlag = false;
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_0d6e:
					if (_003C8_003Ascope193_003E._003C193_003Ai_003E < 6)
					{
						_003C8_003A_003C_003ETHIS_003E.fScreenAlpha = (float)_003C8_003Ascope193_003E._003C193_003Ai_003E / 5f;
						_0024current = new WaitForSeconds(0.1f);
						_0024PC = 21;
						break;
					}
					_003C8_003A_003C_003ETHIS_003E.bCameraShake = false;
					_003C8_003A_003C_003ETHIS_003E.bRenderHologram = false;
					if ((bool)_003C8_003A_003C_003ETHIS_003E.HologramSound)
					{
						UnityEngine.Object.Destroy(_003C8_003A_003C_003ETHIS_003E.HologramSound);
					}
					if ((bool)_003C8_003A_003C_003ETHIS_003E.SirenSound)
					{
						UnityEngine.Object.Destroy(_003C8_003A_003C_003ETHIS_003E.SirenSound);
					}
					_003C8_003A_003C_003ETHIS_003E.PlaySound("HologramOff");
					_003C8_003A_003C_003ETHIS_003E.VOSubTitle = "";
					_0024current = new WaitForSeconds(0.5f);
					_0024PC = 22;
					break;
					IL_033d:
					if (_003C8_003Ascope183_003E._003C183_003Ai_003E < 200)
					{
						_ = 34;
						_003C8_003Ascope184_003E = new _003C_003Ec__CompilerGenerated183();
						_003C8_003Ascope184_003E._003C184_003Af_003E = Mathf.Sin((float)_003C8_003Ascope183_003E._003C183_003Ai_003E / 200f * (float)Math.PI) + 0.5f;
						Transform transform = _003C8_003A_003C_003ETHIS_003E.DeeDee.transform;
						Vector3 vNpcPosition = _003C8_003A_003C_003ETHIS_003E.vNpcPosition;
						Vector3 vector = new Vector3(-4.1f, 0.5f, -2f);
						Vector3 vector2 = vNpcPosition + vector;
						Vector3 vector3 = new Vector3(1.6f, 0f, 0f);
						transform.position = vector2 + vector3 * Mathf.Min(1f, _003C8_003Ascope184_003E._003C184_003Af_003E);
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 6;
					}
					else
					{
						_0024current = new WaitForSeconds(0.5f);
						_0024PC = 7;
					}
					break;
					IL_0c91:
					if (_003C8_003Ascope191_003E._003C191_003Ai_003E < 100)
					{
						_ = 42;
						_003C8_003Ascope192_003E = new _003C_003Ec__CompilerGenerated191();
						_003C8_003Ascope192_003E._003C192_003AvPos_003E = _003C8_003A_003C_003ETHIS_003E.Dexter.transform.position;
						_003C8_003Ascope192_003E._003C192_003AvPos_003E.x -= 0.02f;
						_003C8_003A_003C_003ETHIS_003E.Dexter.transform.position = _003C8_003Ascope192_003E._003C192_003AvPos_003E;
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 18;
					}
					else
					{
						_003C8_003A_003C_003ETHIS_003E.fShakeSize = 3f;
						_0024current = new WaitForSeconds(1f);
						_0024PC = 19;
					}
					break;
					IL_07ec:
					if (_003C8_003Ascope187_003E._003C187_003Ai_003E < 200)
					{
						_ = 38;
						_003C8_003Ascope188_003E = new _003C_003Ec__CompilerGenerated187();
						_003C8_003Ascope188_003E._003C188_003Af_003E = Mathf.Sin((float)_003C8_003Ascope187_003E._003C187_003Ai_003E / 200f * (float)Math.PI) + 0.5f;
						Transform transform3 = _003C8_003A_003C_003ETHIS_003E.DeeDee.transform;
						Vector3 vNpcPosition3 = _003C8_003A_003C_003ETHIS_003E.vNpcPosition;
						Vector3 vector5 = new Vector3(4f, 0.5f, -2f);
						Vector3 vector6 = vNpcPosition3 + vector5;
						Vector3 vector7 = new Vector3(1.4f, 0f, 0f);
						transform3.position = vector6 - vector7 * Mathf.Min(1f, _003C8_003Ascope188_003E._003C188_003Af_003E);
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 12;
						break;
					}
					transform4 = _003C8_003A_003C_003ETHIS_003E.DeeDee.transform;
					vNpcPosition4 = _003C8_003A_003C_003ETHIS_003E.vNpcPosition;
					vector8 = new Vector3(2f, -0.8f, -2f);
					transform4.position = vNpcPosition4 + vector8;
					_003C8_003A_003C_003ETHIS_003E.DeeDee.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
					_003C8_003A_003C_003ETHIS_003E.EventAni(_003C8_003A_003C_003ETHIS_003E.Dexter, "inven");
					_003C8_003A_003C_003ETHIS_003E.EventAni(_003C8_003A_003C_003ETHIS_003E.DeeDee, "walk");
					_ = 39;
					_003C8_003Ascope189_003E = new _003C_003Ec__CompilerGenerated188();
					_003C8_003Ascope189_003E._003C189_003Ai_003E = 0;
					goto IL_09fd;
					IL_05a8:
					if (_003C8_003Ascope185_003E._003C185_003Ai_003E < 200)
					{
						_ = 36;
						_003C8_003Ascope186_003E = new _003C_003Ec__CompilerGenerated185();
						_003C8_003Ascope186_003E._003C186_003Af_003E = Mathf.Sin((float)_003C8_003Ascope185_003E._003C185_003Ai_003E / 200f * (float)Math.PI) + 0.5f;
						Transform transform5 = _003C8_003A_003C_003ETHIS_003E.DeeDee.transform;
						Vector3 vNpcPosition5 = _003C8_003A_003C_003ETHIS_003E.vNpcPosition;
						Vector3 vector9 = new Vector3(0f, 4f, -2f);
						Vector3 vector10 = vNpcPosition5 + vector9;
						Vector3 vector11 = new Vector3(0f, 0.8f, 0f);
						transform5.position = vector10 - vector11 * Mathf.Min(1f, _003C8_003Ascope186_003E._003C186_003Af_003E);
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 9;
					}
					else
					{
						Transform transform6 = _003C8_003A_003C_003ETHIS_003E.DeeDee.transform;
						Vector3 vNpcPosition6 = _003C8_003A_003C_003ETHIS_003E.vNpcPosition;
						Vector3 vector12 = new Vector3(4f, 0.5f, -2f);
						transform6.position = vNpcPosition6 + vector12;
						_003C8_003A_003C_003ETHIS_003E.DeeDee.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
						_0024current = new WaitForSeconds(1f);
						_0024PC = 10;
					}
					break;
					IL_09fd:
					if (_003C8_003Ascope189_003E._003C189_003Ai_003E < 200)
					{
						_ = 40;
						_003C8_003Ascope190_003E = new _003C_003Ec__CompilerGenerated189();
						_003C8_003Ascope190_003E._003C190_003AvPos_003E = _003C8_003A_003C_003ETHIS_003E.DeeDee.transform.position;
						_003C8_003Ascope190_003E._003C190_003AvPos_003E.x -= 0.02f;
						_003C8_003Ascope190_003E._003C190_003AvPos_003E.y = _003C8_003A_003C_003ETHIS_003E.vNpcPosition.y - 0.8f;
						_003C8_003A_003C_003ETHIS_003E.DeeDee.transform.position = _003C8_003Ascope190_003E._003C190_003AvPos_003E;
						_003C8_003A_003C_003ETHIS_003E.DeeDee.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
						if (_003C8_003Ascope189_003E._003C189_003Ai_003E == 100)
						{
							_003C8_003A_003C_003ETHIS_003E.PlaySound("DeeDee_Laugh_01");
						}
						if (_003C8_003Ascope189_003E._003C189_003Ai_003E == 150)
						{
							_003C8_003A_003C_003ETHIS_003E.PlaySound("Dexter_CCLaunch", TextManager.GetSceneText(1, 8));
						}
						_0024current = new WaitForSeconds(0.01f);
						_0024PC = 13;
					}
					else
					{
						_0024current = new WaitForSeconds(0.6f);
						_0024PC = 14;
					}
					break;
				}
				return true;
			}
			catch
			{
				//try-fault
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			switch (_0024PC)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
				return;
			}
			_0024PC = -1;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public delegate void ManagerFunc(cnEvent myevent);

	private delegate void UpdateFunc();

	public Texture DexterRT;

	public Material Hologram;

	public Texture BackScreen;

	public Texture BlackScreen;

	private GameObject HologramSound;

	private GameObject HologramSound1;

	private GameObject SirenSound;

	private ManagerFunc[] arrayCallFunc = new ManagerFunc[2];

	private UpdateFunc[] arrayUpdate = new UpdateFunc[2];

	public Vector3 vNpcPosition;

	private GameObject Dexter;

	private GameObject DeeDee;

	private GameObject Computress;

	private readonly bool bPlayMovie;

	private bool bEndFlag;

	private GameObject userObject;

	private long iPC_UID;

	private int iEmptySlot;

	private float fStartTime;

	private bool[] bTalkFalg;

	private bool bCameraShake;

	public GameObject OtherUserCameraPrefab;

	private Vector2 StartPoint;

	private Camera PlayerCamera;

	private Color HologramColor;

	private Vector2 HologramOffset;

	private bool bColorFlag;

	private string VOSubTitle;

	private string VOName;

	private string VODialog;

	public GUISkin pMenuSkin;

	private eEventScene CurScene;

	private bool bRenderHologram;

	private string SubTitle;

	private float fSubTitleAlpha;

	private bool bEventFlag;

	private float fScreenAlpha;

	private float fShakeSize;

	private bool bJumpEvent;

	private Vector3 kCTargetPosition;

	private Quaternion kCTargetRotation;

	private float fCameraDist;

	private GameObject invEffect;

	public cnDexterShipEventScene()
	{
		ref Vector3 reference = ref vNpcPosition;
		reference = new Vector3(-100f, -100f, -100f);
		vNpcPosition = vNpcPosition;
		bPlayMovie = true;
		bTalkFalg = new bool[100];
		kCTargetRotation = Quaternion.identity;
		fCameraDist = 3f;
	}

	private void Start()
	{
		EffectController.PreloadEffect(740);
	}

	private void Update()
	{
		HologramColor = Color.white;
		if (bColorFlag)
		{
			HologramColor.a = 0.8f * Mathf.Min(1f, Mathf.Abs((Mathf.Sin(Time.time * (float)Math.PI) + Mathf.Cos(Time.time * (float)Math.PI * 0.7f) + UnityEngine.Random.RandomRange(-0.05f, 0.05f)) * 7f));
			if (UnityEngine.Random.RandomRange(0, 10) == 1)
			{
				bColorFlag = false;
			}
		}
		else
		{
			HologramColor.a = 0.8f;
			if (UnityEngine.Random.RandomRange(0, 10) == 1)
			{
				bColorFlag = true;
			}
		}
		HologramOffset.x = 0f;
		HologramOffset.y = (Mathf.Sin(Time.time * (float)Math.PI * 0.7f) + Mathf.Cos(Time.time * (float)Math.PI) + UnityEngine.Random.RandomRange(-0.1f, 0.1f)) * 5f;
		arrayUpdate[(int)CurScene]();
	}

	private void VOut(string name, int flag, float time)
	{
		if (Time.time - fStartTime > time && !bTalkFalg[flag])
		{
			bTalkFalg[flag] = true;
			PlaySound(name);
		}
	}

	private void PlaySound(string name)
	{
		SoundUtil.PlayUISoundAtPoint("CC Sound/" + name + ".wav", Camera.main.transform.position + Camera.main.transform.forward, "VoiceSound", loop: false, cnOption.soundOption.GetSFXVolume());
	}

	private void PlaySound(string name, string chat)
	{
		SoundUtil.PlayUISoundAtPoint("CC Sound/" + name + ".wav", Camera.main.transform.position + Camera.main.transform.forward, "VoiceSound", loop: false, cnOption.soundOption.GetSFXVolume());
		VOSubTitle = chat;
		string[] array = VOSubTitle.Split(new char[1] { ':' });
		VOName = array[0] + ":";
		VODialog = array[1];
	}

	private void VOSubTitleClear()
	{
		VOSubTitle = "";
		VOName = "";
		VODialog = "";
	}

	private GameObject LoopSound(string name)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = Camera.main.transform.position + Camera.main.transform.forward;
		SoundUtil.PlaySoundAtPoint(gameObject.transform, "CC Sound/" + name + ".wav", Camera.main.transform.position + Camera.main.transform.forward, "SFXSound", loop: true, cnOption.soundOption.GetSFXVolume());
		return gameObject;
	}

	private void EventAni(GameObject tr, string name, int flag, float time)
	{
		if (Time.time - fStartTime > time && !bTalkFalg[flag] && (bool)tr)
		{
			bTalkFalg[flag] = true;
			tr.SendMessage("SetEventAni", name);
		}
	}

	private void EventAni(GameObject tr, string name)
	{
		tr.SendMessage("SetEventAni", name);
	}

	private void UpdateName()
	{
		if (!bEventFlag)
		{
			PlaySound("HologramOff");
			EndMode();
		}
		else if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump))
		{
			StopCoroutine("NameEvent");
			PlaySound("HologramOff");
			EndMode();
		}
		else
		{
			CameraCustumControllName();
		}
	}

	private IEnumerator NameEvent()
	{
		_ = 27;
		_003C_003Ec__CompilerGenerated6 obj = new _003C_003Ec__CompilerGenerated6(0, this);
		return obj;
	}

	private void UpdateTut()
	{
		if (!bEndFlag)
		{
			if (ConfigurableInput.GetKeyDown(ConfigurableInput.Key.Jump))
			{
				StopCoroutine("TutorialEvent");
				PlaySound("HologramOff");
				EndMode();
			}
			if (!bEventFlag)
			{
				EndMode();
			}
			CameraCustumControllTut();
			if (bCameraShake)
			{
				StartPoint.x = (Mathf.Sin(Time.time * (float)Math.PI * 7f) + Mathf.Cos(Time.time * (float)Math.PI * 9f) + UnityEngine.Random.RandomRange(-0.2f, 0.2f)) * fShakeSize * 15f;
				StartPoint.y = (Mathf.Sin(Time.time * (float)Math.PI * 3f) + Mathf.Cos(Time.time * (float)Math.PI * 5f) + UnityEngine.Random.RandomRange(-0.3f, 0.3f)) * fShakeSize * 10f;
			}
			else
			{
				StartPoint = Vector2.zero;
			}
		}
	}

	private IEnumerator TutorialEvent()
	{
		_ = 28;
		_003C_003Ec__CompilerGenerated7 obj = new _003C_003Ec__CompilerGenerated7(0, this);
		return obj;
	}

	private void Awake()
	{
		arrayCallFunc[0] = ReceivePacket;
		arrayCallFunc[1] = InitMode;
		arrayUpdate[0] = UpdateName;
		arrayUpdate[1] = UpdateTut;
	}

	public void ReceiveEvent(cnEvent myevent)
	{
		arrayCallFunc[myevent.ElementFuncNumber](myevent);
	}

	private void CameraCustumControllName()
	{
		if (Dexter != null)
		{
			kCTargetPosition = Dexter.transform.position;
			kCTargetPosition.y++;
		}
		Vector3 vector = kCTargetPosition - kCTargetRotation * Vector3.forward * fCameraDist;
		if ((bool)PlayerCamera)
		{
			PlayerCamera.transform.position = (1f - Time.deltaTime) * PlayerCamera.transform.position + Time.deltaTime * vector;
			PlayerCamera.transform.LookAt(kCTargetPosition);
		}
	}

	private void CameraCustumControllTut()
	{
		kCTargetPosition = vNpcPosition;
		kCTargetPosition.y++;
		Vector3 vector = kCTargetPosition - kCTargetRotation * Vector3.forward * fCameraDist;
		if ((bool)PlayerCamera)
		{
			PlayerCamera.transform.position = (1f - Time.deltaTime) * PlayerCamera.transform.position + Time.deltaTime * vector;
			PlayerCamera.transform.LookAt(kCTargetPosition);
		}
	}

	private void OnGUI()
	{
		GUI.depth = 9;
		Rect position = new Rect(0f, 0f, 1920f, 1440f);
		position.x += ((float)Screen.width - position.width) / 2f;
		position.y += ((float)Screen.height - position.height) / 2f;
		GUI.skin = pMenuSkin;
		if (bCameraShake)
		{
			position.x += StartPoint.x;
			position.y += StartPoint.y;
		}
		GUI.DrawTexture(position, BackScreen);
		if (Event.current.type == EventType.Repaint)
		{
			Material hologram = Hologram;
			Vector2 value = new Vector2(1f, 1f);
			hologram.SetTextureScale("_MainTex", value);
			Hologram.SetTextureOffset("_MainTex", HologramOffset / 512f);
			Hologram.SetTexturePivot("_MainTex", Vector2.zero);
			Hologram.color = HologramColor;
		}
		if (CurScene == eEventScene.NameCreate)
		{
			Color white = Color.white;
			white.a = fScreenAlpha;
			GUI.color = white;
			Rect position2 = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.DrawTexture(position2, BlackScreen);
			GUI.color = Color.white;
			if (Event.current.type == EventType.Repaint && bRenderHologram)
			{
				Rect screenRect = new Rect((float)((Screen.width - 512) / 2) - HologramOffset.x, (float)((Screen.height - 512) / 2) - HologramOffset.y, 512f, 512f);
				Graphics.DrawTexture(screenRect, DexterRT, Hologram);
			}
		}
		else if (Event.current.type == EventType.Repaint)
		{
			if (bRenderHologram)
			{
				if (bCameraShake)
				{
					Rect screenRect2 = new Rect((float)((Screen.width - 512) / 2) + StartPoint.x - HologramOffset.x, (float)((Screen.height - 512) / 2) + StartPoint.y - HologramOffset.y, 512f, 512f);
					Graphics.DrawTexture(screenRect2, DexterRT, Hologram);
				}
				else
				{
					Rect screenRect3 = new Rect((float)((Screen.width - 512) / 2) - HologramOffset.x, (float)((Screen.height - 512) / 2) - HologramOffset.y, 512f, 512f);
					Graphics.DrawTexture(screenRect3, DexterRT, Hologram);
				}
			}
			Color white2 = Color.white;
			white2.a = fScreenAlpha;
			GUI.color = white2;
			Rect position3 = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.DrawTexture(position3, BlackScreen);
			GUI.color = Color.white;
			if (bJumpEvent)
			{
				Color red = Color.red;
				red.a = Mathf.Abs(Mathf.Sin(Time.time * (float)Math.PI * 2f));
				GUI.color = red;
				Rect position4 = new Rect(0f, 0f, Screen.width, Screen.height);
				GUI.Label(position4, TextManager.GetStr("TIMEJUMP ERROR"), GUI.skin.GetStyle("imagewindow2"));
				GUI.color = Color.white;
			}
		}
		Rect position5 = new Rect(0f, 0f, Screen.width, 0.15673982f * (float)Screen.height);
		GUI.DrawTexture(position5, BlackScreen);
		Rect position6 = new Rect(0f, (float)Screen.height - 0.15673982f * (float)Screen.height, Screen.width, 0.15673982f * (float)Screen.height);
		GUI.DrawTexture(position6, BlackScreen);
		if (SubTitle != null && SubTitle.Length > 0)
		{
			float num = (float)Screen.height - 0.15673982f * (float)Screen.height - 100f;
			if (fSubTitleAlpha > 0.9f)
			{
				GUI.color = Color.black;
				Rect position7 = new Rect(51f, num + 1f, 300f, 100f);
				GUI.Label(position7, SubTitle, GUI.skin.GetStyle("LeftBigFont16"));
				GUI.color = Color.white;
				Rect position8 = new Rect(50f, num, 300f, 100f);
				GUI.Label(position8, SubTitle, GUI.skin.GetStyle("LeftBigFont16"));
			}
			else
			{
				Color white3 = Color.white;
				white3.a = fSubTitleAlpha;
				GUI.color = white3;
				Rect position9 = new Rect(50f, num, Screen.width, Screen.height);
				GUI.Label(position9, SubTitle, GUI.skin.GetStyle("LeftBigFont16"));
			}
		}
		if (VOSubTitle != null && VOSubTitle.Length > 0)
		{
			GUI.color = Color.white;
			float num2 = 0.15673982f * (float)Screen.height;
			float num3 = 250f;
			Rect screenRect4 = new Rect(num3, (float)Screen.height - num2, (float)Screen.width - num3 * 2f, num2);
			GUILayout.BeginArea(screenRect4);
			GUILayout.Label(VOName, GUI.skin.GetStyle("centerbox"));
			GUILayout.Label(VODialog, GUI.skin.GetStyle("smallfont2"));
			GUILayout.EndArea();
		}
		Rect position10 = new Rect(0f, 0f, Screen.width, 30f);
		GUI.Label(position10, TextManager.GetStr("Press SPACE BAR to skip."), GUI.skin.GetStyle("smallfont"));
	}

	private void InitMode(cnEvent myevent)
	{
		SoundUtil.PlayLoopSound("CC Sound/CharacterCreation_Loop.mp3");
		bJumpEvent = false;
		SoundUtil.SetPlayer(null);
		VOSubTitle = "";
		EffectController.PreloadEffect(740);
		fStartTime = Time.time;
		iPC_UID = (long)myevent[0];
		CurScene = (eEventScene)myevent[1];
		iEmptySlot = (int)myevent[2];
		if (myevent[3] != null)
		{
			userObject = (GameObject)myevent[3];
		}
		if (BackScreen == null)
		{
			BackScreen = AssetLoader.Load("CharacterCreationAssets/charcreationBG.png", typeof(Texture)) as Texture;
		}
		bEndFlag = false;
		if (!bPlayMovie)
		{
			EndMode();
			return;
		}
		Camera.main.transform.position = Vector3.one;
		if (Dexter == null)
		{
			Dexter = new GameObject("Event Dexter");
			Dexter.AddComponent<NpcAnimation>();
			Transform transform = (Transform)AssetLoader.Load("Mob/npc_dexter.kfm", typeof(Transform));
			Dexter.transform.position = vNpcPosition;
			if ((bool)transform)
			{
				Transform transform2 = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)transform, vNpcPosition, Quaternion.Euler(0f, 0f, 0f));
				transform2.parent = Dexter.transform;
				Component[] componentsInChildren = transform2.GetComponentsInChildren(typeof(Renderer));
				Component[] array = componentsInChildren;
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					Renderer renderer = (Renderer)array[i];
					if (renderer.material.name.Contains("main"))
					{
						Texture texture = (Texture)AssetLoader.Load("texture/npc_dexter.dds", typeof(Texture));
						if ((bool)texture)
						{
							renderer.material.SetTexture("_MainTex", texture);
							renderer.material.SetTexture("_SpecMap", UserContainer.GetMainSpec());
						}
					}
					if (renderer.material.name.Contains("sub"))
					{
						Texture texture2 = (Texture)AssetLoader.Load("texture/npc_dexter_glass.dds", typeof(Texture));
						if ((bool)texture2)
						{
							renderer.material.SetTexture("_MainTex", texture2);
							renderer.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
						}
					}
				}
				Dexter.SendMessage("SetModel", transform2);
			}
			kCTargetPosition = vNpcPosition;
			kCTargetPosition.y++;
		}
		if (DeeDee == null)
		{
			DeeDee = new GameObject("Event DeeDee");
			DeeDee.AddComponent<NpcAnimation>();
			Transform transform3 = (Transform)AssetLoader.Load("Mob/npc_deedee.kfm", typeof(Transform));
			Transform transform4 = DeeDee.transform;
			Vector3 vector = vNpcPosition;
			Vector3 vector2 = new Vector3(5f, -0.8f, -2f);
			transform4.position = vector + vector2;
			if ((bool)transform3)
			{
				Vector3 vector3 = vNpcPosition;
				Vector3 vector4 = new Vector3(5f, -0.8f, -2f);
				Transform transform5 = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)transform3, vector3 + vector4, Quaternion.Euler(0f, 0f, 0f));
				transform5.parent = DeeDee.transform;
				Component[] componentsInChildren2 = transform5.GetComponentsInChildren(typeof(Renderer));
				Component[] array2 = componentsInChildren2;
				int num2 = array2.Length;
				for (int j = 0; j < num2; j++)
				{
					Renderer renderer2 = (Renderer)array2[j];
					if (renderer2.material.name.Contains("main"))
					{
						Texture texture3 = (Texture)AssetLoader.Load("texture/npc_deedee.dds", typeof(Texture));
						if ((bool)texture3)
						{
							renderer2.material.SetTexture("_MainTex", texture3);
							renderer2.material.SetTexture("_SpecMap", UserContainer.GetMainSpec());
						}
					}
					if (renderer2.material.name.Contains("sub"))
					{
						Texture texture4 = (Texture)AssetLoader.Load("texture/npc_deedee.dds", typeof(Texture));
						if ((bool)texture4)
						{
							renderer2.material.SetTexture("_MainTex", texture4);
							renderer2.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
						}
					}
				}
				DeeDee.SendMessage("SetModel", transform5);
			}
			DeeDee.SendMessage("SetEventAni", "stand1");
		}
		if (Computress == null)
		{
			Computress = new GameObject("Event Computress");
			Computress.AddComponent<NpcAnimation>();
			Transform transform6 = (Transform)AssetLoader.Load("Mob/npc_computress.kfm", typeof(Transform));
			if ((bool)transform6)
			{
				Transform transform7 = Computress.transform;
				Vector3 vector5 = vNpcPosition;
				Vector3 vector6 = new Vector3(0.5f, -0.2f, -0.5f);
				transform7.position = vector5 + vector6;
				Vector3 vector7 = vNpcPosition;
				Vector3 vector8 = new Vector3(0.5f, -0.2f, -0.5f);
				Transform transform8 = (Transform)UnityEngine.Object.Instantiate((UnityEngine.Object)transform6, vector7 + vector8, Quaternion.Euler(0f, 0f, 0f));
				transform8.parent = Computress.transform;
				Component[] componentsInChildren3 = transform8.GetComponentsInChildren(typeof(Renderer));
				Component[] array3 = componentsInChildren3;
				int num3 = array3.Length;
				for (int k = 0; k < num3; k++)
				{
					Renderer renderer3 = (Renderer)array3[k];
					if (renderer3.material.name.Contains("main"))
					{
						Texture texture5 = (Texture)AssetLoader.Load("texture/npc_computress.dds", typeof(Texture));
						if ((bool)texture5)
						{
							renderer3.material.SetTexture("_MainTex", texture5);
							renderer3.material.SetTexture("_SpecMap", UserContainer.GetMainSpec());
						}
					}
					if (renderer3.material.name.Contains("sub"))
					{
						Texture texture6 = (Texture)AssetLoader.Load("texture/npc_computress.dds", typeof(Texture));
						if ((bool)texture6)
						{
							renderer3.material.SetTexture("_MainTex", texture6);
							renderer3.material.SetTexture("_SpecMap", UserContainer.GetSubSpec());
						}
					}
				}
				Computress.SendMessage("SetModel", transform8);
			}
			Computress.SendMessage("SetEventAni", "stand1");
		}
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)OtherUserCameraPrefab);
		PlayerCamera = gameObject.GetComponent<Camera>();
		switch (CurScene)
		{
		case eEventScene.NameCreate:
			kCTargetRotation = Quaternion.Euler(0f, 180f, 0f);
			fCameraDist = 2f;
			PlayerCamera.transform.position = kCTargetPosition - kCTargetRotation * Vector3.forward * fCameraDist;
			Dexter.SendMessage("SetEventAni", "stand1");
			bRenderHologram = false;
			StartCoroutine("NameEvent");
			break;
		case eEventScene.SelectTutorial:
			SubTitle = "";
			kCTargetRotation = Quaternion.Euler(0f, 180f, 0f);
			fCameraDist = 2f;
			PlayerCamera.transform.position = kCTargetPosition - kCTargetRotation * Vector3.forward * fCameraDist;
			Dexter.SendMessage("SetEventAni", "stand1");
			StartCoroutine("TutorialEvent");
			break;
		}
		for (int l = 0; l < 100; l++)
		{
			bTalkFalg[l] = false;
		}
		cnEvent cnEvent2 = new cnEvent(2, 15);
		cnEvent2[0] = eFadeType.WIn;
		cnEvent.SendEvent(cnEvent2);
	}

	private void EndMode()
	{
		if ((bool)HologramSound)
		{
			UnityEngine.Object.Destroy(HologramSound);
		}
		if ((bool)SirenSound)
		{
			UnityEngine.Object.Destroy(SirenSound);
		}
		if ((bool)HologramSound1)
		{
			UnityEngine.Object.Destroy(HologramSound1);
		}
		if ((bool)invEffect)
		{
			UnityEngine.Object.Destroy(invEffect);
		}
		GameObject[] array = GameObject.FindGameObjectsWithTag("VoiceSound");
		GameObject[] array2 = array;
		int num = array2.Length;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = array2[i];
			if ((bool)gameObject.GetComponent<AudioSource>() && gameObject.GetComponent<AudioSource>().isPlaying)
			{
				gameObject.GetComponent<AudioSource>().Stop();
			}
		}
		switch (CurScene)
		{
		case eEventScene.NameCreate:
		{
			cnEvent cnEvent2 = new cnEvent(2, 15);
			cnEvent2[0] = eFadeType.In;
			cnEvent.SendEvent(cnEvent2);
			UnityEngine.Object.Destroy(Dexter);
			UnityEngine.Object.Destroy(DeeDee);
			UnityEngine.Object.Destroy(Computress);
			if ((bool)PlayerCamera)
			{
				UnityEngine.Object.Destroy(PlayerCamera.gameObject);
			}
			cnEvent sendevent = new cnEvent(9, 6);
			cnEvent.SendEvent(sendevent);
			cnEvent cnEvent3 = new cnEvent(2, 0);
			cnEvent3[0] = 4;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(2, 3, 0);
			cnEvent3[0] = iEmptySlot;
			cnEvent3[1] = 0;
			cnEvent3[2] = 0L;
			cnEvent.SendEvent(cnEvent3);
			break;
		}
		case eEventScene.SelectTutorial:
			if (bPlayMovie)
			{
				UnityEngine.Object.Destroy(Dexter);
				UnityEngine.Object.Destroy(DeeDee);
				UnityEngine.Object.Destroy(Computress);
				if ((bool)PlayerCamera)
				{
					UnityEngine.Object.Destroy(PlayerCamera.gameObject);
				}
				bEndFlag = true;
				StartTutorial();
			}
			else
			{
				ConnectServer();
				bEndFlag = true;
			}
			break;
		}
	}

	private void StartTutorial()
	{
		cnEvent cnEvent2 = new cnEvent(2, 0);
		cnEvent2[0] = 5;
		cnEvent.SendEvent(cnEvent2);
		cnEvent2 = new cnEvent(2, 4, 13);
		cnEvent2[0] = 5;
		cnEvent2[1] = userObject;
		cnEvent2[2] = iPC_UID;
		cnEvent.SendEvent(cnEvent2);
		if ((bool)PlayerCamera)
		{
			UnityEngine.Object.Destroy(PlayerCamera.gameObject);
		}
		cnEvent2 = new cnEvent(9, 6);
		cnEvent.SendEvent(cnEvent2);
		SoundUtil.StopAllSound();
	}

	private void ConnectServer()
	{
		cnEvent.SendPacket(Packet: new sP_CL2LS_REQ_SAVE_CHAR_TUTOR
		{
			iPC_UID = iPC_UID,
			iTutorialFlag = 1
		}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REQ_SAVE_CHAR_TUTOR)), iPackID: 301989898);
		cnEvent.SendPacket(Packet: new sP_CL2LS_REQ_CHAR_SELECT
		{
			iPC_UID = iPC_UID
		}, iSize: Marshal.SizeOf(typeof(sP_CL2LS_REQ_CHAR_SELECT)), iPackID: 301989893);
		if ((bool)PlayerCamera)
		{
			UnityEngine.Object.Destroy(PlayerCamera.gameObject);
		}
		cnEvent sendevent = new cnEvent(9, 6);
		cnEvent.SendEvent(sendevent);
	}

	public void ReceivePacket(cnEvent myEvent)
	{
		csSocketData csSocketData2 = (csSocketData)myEvent[0];
		if (csSocketData2 == null)
		{
			return;
		}
		switch (csSocketData2.GetPacketType())
		{
		case 553648138u:
			Logger.Log("P_LS2CL_REP_CHAR_CREATE_FAIL");
			Logger.Log(csSocketData2.GetStructT<sP_LS2CL_REP_CHAR_CREATE_FAIL>(0).iErrorCode.ToString());
			break;
		case 553648139u:
		{
			int num2 = 0;
			if (localized.local == eLocal.US)
			{
				cnEvent cnEvent4 = new cnEvent(2, 4, 10);
				cnEvent4[0] = 1;
				cnEvent.SendEvent(cnEvent4);
				num2 = (int)cnEvent4[0];
			}
			else if (localized.local == eLocal.KOREA)
			{
				cnEvent cnEvent5 = new cnEvent(2, 4, 2);
				cnEvent5[0] = 26;
				cnEvent.SendEvent(cnEvent5);
				num2 = (int)cnEvent5[0];
			}
			Logger.Log("P_LS2CL_REP_CHAR_SELECT_SUCC");
			sP_CL2LS_REQ_SHARD_SELECT sP_CL2LS_REQ_SHARD_SELECT2 = new sP_CL2LS_REQ_SHARD_SELECT
			{
				ShardNum = (sbyte)num2
			};
			cnEvent cnEvent6 = new cnEvent(3, 2);
			csSocketData csSocketData4 = new csSocketData();
			csSocketData4.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_SHARD_SELECT)), 301989895);
			csSocketData4.SetStruct(sP_CL2LS_REQ_SHARD_SELECT2, 0);
			cnEvent6[0] = csSocketData4;
			cnEvent.SendEvent(cnEvent6);
			break;
		}
		case 553648143u:
		{
			Logger.Log("sP_LS2CL_REP_SHARD_SELECT_SUCC");
			sP_LS2CL_REP_SHARD_SELECT_SUCC structT3 = csSocketData2.GetStructT<sP_LS2CL_REP_SHARD_SELECT_SUCC>(0);
			long iEnterSerialKey = structT3.iEnterSerialKey;
			cnEvent cnEvent3 = new cnEvent(2, 7);
			cnEvent3[0] = iEnterSerialKey;
			cnEvent.SendEvent(cnEvent3);
			cnEvent3 = new cnEvent(2, 11);
			cnEvent.SendEvent(cnEvent3);
			int num = (int)cnEvent3[0];
			cnEvent3 = new cnEvent(3, 0);
			Encoding encoding = Encoding.Default;
			string value = encoding.GetString(structT3.g_FE_ServerIP);
			cnEvent3[0] = value;
			cnEvent3[1] = structT3.g_FE_ServerPort + num;
			cnEvent.SendEvent(cnEvent3);
			if (cnEvent3.iReturn == 0)
			{
				cnEvent3 = new cnEvent(2, 9);
				cnEvent.SendEvent(cnEvent3);
				string szID = (string)cnEvent3[0];
				sP_CL2FE_REQ_PC_ENTER sP_CL2FE_REQ_PC_ENTER2 = new sP_CL2FE_REQ_PC_ENTER
				{
					szID = szID,
					iEnterSerialKey = iEnterSerialKey
				};
				cnEvent3 = new cnEvent(3, 2);
				csSocketData csSocketData3 = new csSocketData();
				csSocketData3.InitPacket(Marshal.SizeOf(typeof(sP_CL2FE_REQ_PC_ENTER)), 318767105);
				csSocketData3.SetStruct(sP_CL2FE_REQ_PC_ENTER2, 0);
				cnEvent3[0] = csSocketData3;
				cnEvent.SendEvent(cnEvent3);
			}
			myEvent.iReturn = 1;
			break;
		}
		case 553648144u:
		{
			sP_LS2CL_REP_SHARD_SELECT_FAIL structT2 = csSocketData2.GetStructT<sP_LS2CL_REP_SHARD_SELECT_FAIL>(0);
			string message = $"sP_LS2CL_REP_SHARD_SELECT_FAIL : {structT2.iErrorCode}";
			Logger.Log(message);
			switch (structT2.iErrorCode)
			{
			case 0:
				Logger.Log(structT2.iErrorCode + " Enter fail: Shard number error");
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 193, "ShardSelectFail", "", (string[])null);
				break;
			case 1:
				Logger.Log(structT2.iErrorCode + " Enter fail: Shard connection error");
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 194, "ShardSelectFail", "", (string[])null);
				break;
			case 2:
				Logger.Log(structT2.iErrorCode + " Enter fail: Selected character error");
				cnSystemMessageManager.SendSystemMessageBox(gameObject, 195, "ShardSelectFail", "", (string[])null);
				break;
			}
			break;
		}
		case 822083586u:
		{
			cnEvent cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 5;
			cnEvent.SendEvent(cnEvent2);
			sP_FE2CL_REP_PC_ENTER_SUCC structT = csSocketData2.GetStructT<sP_FE2CL_REP_PC_ENTER_SUCC>(0);
			cnEvent2 = new cnEvent(2, 3, 4);
			cnEvent2[0] = structT;
			cnEvent.SendEvent(cnEvent2);
			GameFrame.uiServerTime = structT.uiSvrTime;
			break;
		}
		}
	}

	private void ShardSelectFail()
	{
		cnEvent cnEvent2 = new cnEvent(3, 1);
		cnEvent.SendEvent(cnEvent2);
		if (cnEvent2.iReturn == 0)
		{
			cnEvent2 = new cnEvent(2, 0);
			cnEvent2[0] = 1;
			cnEvent.SendEvent(cnEvent2);
			cnEvent2 = new cnEvent(2, 3, 8);
			cnEvent.SendEvent(cnEvent2);
			if (!Application.isEditor)
			{
				cnSystemMessageManager.SetFocusOUt(focus: true);
				cnEvent sendevent = new cnEvent(9, 6);
				cnEvent.SendEvent(sendevent);
				WorldDataContainer.SkipUpdate(bskip: true);
				GameFrame.bSaveResolution = false;
				Application.ExternalCall("HomePage", gameObject);
			}
		}
	}
}
