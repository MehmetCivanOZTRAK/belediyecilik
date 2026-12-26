using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Şehirdeki hedefleri bulur. CityObject'ler bu nesnenin altında olmalı.
public class City : MonoBehaviour
{
    Dictionary<CityTarget, CityObject> objects;

    void Awake() => objects = GetComponentsInChildren<CityObject>().ToDictionary(o => o.Target);

    public CityObject Get(CityTarget target)
    {
        if (objects.TryGetValue(target, out CityObject found))
            return found;
        throw new KeyNotFoundException($"Şehirde '{target}' hedefi yok; {name} altına CityObject ekleyin.");
    }

    public Dictionary<CityObject, Power?> SavePowers() => objects.Values.ToDictionary(o => o, o => o.Power);

    public void LoadPowers(Dictionary<CityObject, Power?> saved)
    {
        foreach (var pair in saved)
            if (pair.Key.Power != pair.Value)
                pair.Key.SetPower(pair.Value);
    }
}
