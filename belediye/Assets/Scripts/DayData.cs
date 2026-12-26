using System;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "Belediye/Gün")]
public class DayData : ScriptableObject
{
    public string title;
    public Crisis[] crises;
    public DocumentData[] documents;
    [TextArea] public string successMessage;
    [TextArea] public string failMessage;
}

[Serializable]
public class Crisis
{
    public CityTarget target;
    [Tooltip("Hedefe bu güçlerden biri verilirse kriz çözülür")]
    public Power[] solutions;
    [TextArea] public string crisisNews;
    [TextArea] public string solvedNews;
    [TextArea] public string unsolvedNews;

    public bool IsSolvedBy(Power? power) => power.HasValue && solutions.Contains(power.Value);
}
