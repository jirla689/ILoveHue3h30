using UnityEngine;

[CreateAssetMenu(fileName = "LevelScriptable", menuName = "Scriptable Objects/LevelScriptable")]
public class LevelScriptable : ScriptableObject
{
    public enum LockType
    {
        BORDER,
        LINE,
        ROW
    }
    public LockType typeLock;
    public Vector2 NbCell = new Vector2(10, 10);
    [ColorUsage(false)]
    public Color ULColor;
    [ColorUsage(false)]
    public Color URColor;
    [ColorUsage(false)]
    public Color DLColor;
    [ColorUsage(false)]
    public Color DRColor;
}
