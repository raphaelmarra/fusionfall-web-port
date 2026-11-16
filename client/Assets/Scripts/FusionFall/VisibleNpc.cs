using UnityEngine;

public class VisibleNpc : MonoBehaviour
{
	private Transform Model;

	public void SetModel(Transform tr)
	{
		Model = tr;
	}

	private void RecursiveVisible(Transform tr, bool flag)
	{
		if (((Component)tr).renderer != null)
		{
			((Component)tr).renderer.enabled = flag;
		}
		for (int i = 0; i < tr.GetChildCount(); i++)
		{
			RecursiveVisible(tr.GetChild(i), flag);
		}
	}

	public void SetVisible(bool flag)
	{
		if (Model != null)
		{
			RecursiveVisible(Model, flag);
		}
	}
}
