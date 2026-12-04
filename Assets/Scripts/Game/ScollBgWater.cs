using UnityEngine;

public class ScollBgWater : MonoBehaviour
{
	public float scrollSpeed;

	public Material material;

	private static readonly int MainTexture = Shader.PropertyToID("_MainTex");

	private void Update()
	{
		if (!material)
			return;

		float offsetY = Mathf.Repeat(Time.time * scrollSpeed, 1f);
		material.SetTextureOffset(MainTexture, new Vector2(1f, offsetY));
	}
}
