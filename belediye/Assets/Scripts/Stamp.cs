using DG.Tweening;
using TMPro;
using UnityEngine;

// Nesnenin pivotu kaşenin alt yüzeyinde olmalı.
[RequireComponent(typeof(Collider))]
public class Stamp : MonoBehaviour
{
    [SerializeField] Power power = Power.Ucan;
    [SerializeField] TMP_Text powerText;

    Collider hitArea;
    Vector3 homePosition;

    public Power Power => power;

    void Awake()
    {
        hitArea = GetComponent<Collider>();
        homePosition = transform.localPosition;
        powerText.text = power.Label();
    }

    public void SetPower(Power newPower)
    {
        power = newPower;
        powerText.text = power.Label();
        powerText.transform.DOPunchScale(powerText.transform.localScale * 0.5f, 0.4f).SetLink(gameObject);
    }

    // Eldeyken collider kapalı olmalı, yoksa fare ışını altındaki evrak yerine kaşeye çarpar.
    public void PickUp() => hitArea.enabled = false;

    public Tween ReturnHome()
    {
        hitArea.enabled = true;
        return transform.DOLocalMove(homePosition, 0.3f).SetLink(gameObject);
    }
}
