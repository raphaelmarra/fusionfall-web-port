using System.Collections;

public class myCharInfoArrayListComparer : IComparer
{
	int IComparer.Compare(object x, object y)
	{
		sCharacterInfo sCharacterInfo2 = (sCharacterInfo)x;
		sCharacterInfo sCharacterInfo3 = (sCharacterInfo)y;
		return sCharacterInfo2.iLevel.CompareTo(sCharacterInfo3.iLevel);
	}
}
