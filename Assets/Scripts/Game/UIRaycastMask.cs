using UnityEngine;
using UnityEngine.UI;

public class UIRaycastMask : MonoBehaviour, ICanvasRaycastFilter
{
	public Image[] imgIgnoreRaycast;

	public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		foreach (Image image in imgIgnoreRaycast)
		{
			if (image && RectTransformUtility.RectangleContainsScreenPoint(image.rectTransform, screenPoint, eventCamera))
				return false;
		}
		return true;
	}
}
