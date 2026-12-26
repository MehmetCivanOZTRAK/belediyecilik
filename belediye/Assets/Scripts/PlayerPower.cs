using DG.Tweening;
using UnityEngine;

// Kaşeyi kendine basan oyuncunun aldığı güç ve bunun hareketine etkisi.
[RequireComponent(typeof(FpsController), typeof(CharacterController))]
public class PlayerPower : MonoBehaviour
{
    [Header("DEV")]
    [SerializeField] float giantScale = 2.5f;
    [SerializeField] float giantSpeed = 1.75f;
    [Header("MİNİK")]
    [SerializeField] float tinyScale = 0.25f;
    [SerializeField] float tinySpeed = 0.6f;
    [Header("TAŞ (zıplayamaz)")]
    [SerializeField] float stoneSpeed = 0.5f;
    [Header("CANLI")]
    [SerializeField] float livelySpeed = 1.5f;
    [Tooltip("Zıplama yüksekliği çarpanı")]
    [SerializeField] float livelyJump = 4f;

    FpsController controller;
    CharacterController body;
    float startStepOffset, startSkinWidth;

    public Power? Power { get; private set; }

    void Awake()
    {
        controller = GetComponent<FpsController>();
        body = GetComponent<CharacterController>();
        startStepOffset = body.stepOffset;
        startSkinWidth = body.skinWidth;
    }

    // Büyürken duvar ya da tavan içinde kalmamak için önce bunu sorun.
    public bool HasRoomFor(Power? power)
    {
        float scale = ScaleFor(power);
        if (scale <= transform.localScale.x)
            return true;

        float radius = body.radius * scale;
        Vector3 bottom = transform.position + Vector3.up * (radius + startStepOffset * scale);
        Vector3 top = transform.position + Vector3.up * (body.height * scale - radius);
        foreach (Collider other in Physics.OverlapCapsule(bottom, top, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            if (other != body)
                return false;
        return true;
    }

    public void SetPower(Power? power)
    {
        Power = power;

        float scale = ScaleFor(power);
        transform.DOKill();
        transform.DOScale(scale, 0.5f).SetEase(Ease.OutQuad).SetLink(gameObject);
        body.stepOffset = startStepOffset * scale; // bu ikisi nesnenin boyutuyla kendiliğinden küçülmez
        body.skinWidth = startSkinWidth * scale;

        controller.CanFly = power == global::Power.Ucan;
        controller.SpeedMultiplier = power switch
        {
            global::Power.Dev => giantSpeed,
            global::Power.Minik => tinySpeed,
            global::Power.Tas => stoneSpeed,
            global::Power.Canli => livelySpeed,
            _ => 1f
        };
        controller.JumpMultiplier = power switch
        {
            global::Power.Tas => 0f,
            global::Power.Canli => livelyJump,
            _ => 1f
        };
    }

    float ScaleFor(Power? power) => power switch
    {
        global::Power.Dev => giantScale,
        global::Power.Minik => tinyScale,
        _ => 1f
    };
}
