using UnityEngine;

[CreateAssetMenu(menuName = "Belediye/Evrak")]
public class DocumentData : ScriptableObject
{
    public string title;
    [TextArea] public string description;
    public CityTarget target;
    [Tooltip("Evrakta ve haberlerde görünen ad, ör. Otobüsler")]
    public string targetName;
    [Tooltip("Dilekçede istenen güç; kaşelenince kaşeye geçer")]
    public Power power;
}
