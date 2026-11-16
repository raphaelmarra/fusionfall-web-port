using UnityEngine;

public class SkinFont : MonoBehaviour
{
	public static string OwnName = "FontLocalizationManager";

	public Font[] m_pSelFont;

	public Font[] m_pFont;

	public GUISkin[] m_pFontSkin;

	private void SetSkinFont()
	{
		if (localized.local != eLocal.US)
		{
			LoadFont();
		}
		localized.bIsFontLoad = true;
		switch (localized.local)
		{
		case eLocal.US:
			Debug.Log("English Skin");
			m_pSelFont = m_pFont;
			break;
		case eLocal.KOREA:
			Debug.Log("Korean Skin");
			break;
		}
		if (Application.isEditor)
		{
			localized.SetLocalState("Local:" + (int)localized.local);
		}
		SetFont();
	}

	public void LoadFont()
	{
		int num = m_pFont.Length;
		m_pSelFont = new Font[num];
		if (Application.isEditor)
		{
			if (m_pSelFont[0] == null)
			{
				for (int i = 0; i < m_pFont.Length; i++)
				{
					m_pSelFont[i] = (Font)UnityEditor.AssetDatabase.LoadAssetAtPath("Assets/CharacterCreationAssets/Font/" + localized.attachFolderNameStr[(int)localized.local] + "Font/" + m_pFont[i].name + ".ttf", typeof(Font));
				}
			}
		}
		else if (m_pSelFont[0] == null)
		{
			for (int j = 0; j < m_pFont.Length; j++)
			{
				m_pSelFont[j] = (Font)AssetLoader.Load("CharacterCreationAssets/Font/" + localized.attachFolderNameStr[(int)localized.local] + "Font/" + m_pFont[j].name + ".ttf", typeof(Font));
			}
		}
	}

	public void SetFont()
	{
		for (int i = 0; i < m_pFontSkin.Length; i++)
		{
			int num = m_pFontSkin[i].customStyles.Length;
			m_pFontSkin[i].font = ChangeFont(m_pFontSkin[i].font);
			m_pFontSkin[i].box.font = ChangeFont(m_pFontSkin[i].box.font);
			m_pFontSkin[i].button.font = ChangeFont(m_pFontSkin[i].button.font);
			m_pFontSkin[i].toggle.font = ChangeFont(m_pFontSkin[i].toggle.font);
			if (i != 0)
			{
				m_pFontSkin[i].label.font = ChangeFont(m_pFontSkin[i].label.font);
			}
			m_pFontSkin[i].textField.font = ChangeFont(m_pFontSkin[i].textField.font);
			m_pFontSkin[i].textArea.font = ChangeFont(m_pFontSkin[i].textArea.font);
			m_pFontSkin[i].window.font = ChangeFont(m_pFontSkin[i].window.font);
			m_pFontSkin[i].horizontalSlider.font = ChangeFont(m_pFontSkin[i].horizontalSlider.font);
			m_pFontSkin[i].horizontalSliderThumb.font = ChangeFont(m_pFontSkin[i].horizontalSliderThumb.font);
			m_pFontSkin[i].verticalSlider.font = ChangeFont(m_pFontSkin[i].verticalSlider.font);
			m_pFontSkin[i].verticalSliderThumb.font = ChangeFont(m_pFontSkin[i].verticalSliderThumb.font);
			m_pFontSkin[i].horizontalSlider.font = ChangeFont(m_pFontSkin[i].horizontalSlider.font);
			m_pFontSkin[i].horizontalSliderThumb.font = ChangeFont(m_pFontSkin[i].horizontalSliderThumb.font);
			m_pFontSkin[i].horizontalScrollbarLeftButton.font = ChangeFont(m_pFontSkin[i].horizontalScrollbarLeftButton.font);
			m_pFontSkin[i].horizontalScrollbarRightButton.font = ChangeFont(m_pFontSkin[i].horizontalScrollbarRightButton.font);
			m_pFontSkin[i].verticalScrollbar.font = ChangeFont(m_pFontSkin[i].verticalScrollbar.font);
			m_pFontSkin[i].verticalScrollbarThumb.font = ChangeFont(m_pFontSkin[i].verticalScrollbarThumb.font);
			m_pFontSkin[i].verticalScrollbarUpButton.font = ChangeFont(m_pFontSkin[i].verticalScrollbarUpButton.font);
			m_pFontSkin[i].verticalScrollbarDownButton.font = ChangeFont(m_pFontSkin[i].verticalScrollbarDownButton.font);
			m_pFontSkin[i].scrollView.font = ChangeFont(m_pFontSkin[i].scrollView.font);
			for (int j = 0; j < num; j++)
			{
				m_pFontSkin[i].customStyles[j].font = ChangeFont(m_pFontSkin[i].customStyles[j].font);
			}
		}
	}

	private Font ChangeFont(Font font)
	{
		if (font != null)
		{
			for (int i = 0; i < m_pSelFont.Length; i++)
			{
				if (font.name.Equals(m_pSelFont[i].name) || font.name.Equals("Kor" + m_pSelFont[i].name))
				{
					return m_pSelFont[i];
				}
			}
		}
		return font;
	}
}
