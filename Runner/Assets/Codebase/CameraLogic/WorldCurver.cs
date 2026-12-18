using UnityEngine;

public class WorldCurver : MonoBehaviour
{
    [Range(-0.01f, 0.01f)]
    public float curveVerticalStrength = 0.0011f;

    private static readonly int Strength = Shader.PropertyToID("_CurveStrength");

    private void OnEnable() => Shader.SetGlobalFloat(Strength, curveVerticalStrength);
    private void OnDisable() => Shader.SetGlobalFloat(Strength, 0f);

#if UNITY_EDITOR
    private void Update() => Shader.SetGlobalFloat(Strength, curveVerticalStrength);
#endif
}
