using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// Şehirde güç alabilen bir hedef. Her parçanın pivotu yerde olmalı, yoksa büyüyünce zemine gömülür.
public class CityObject : MonoBehaviour
{
    [SerializeField] CityTarget target;
    [Tooltip("Oyuncu bakınca görünen ad")]
    [SerializeField] string displayName;
    [Tooltip("Bu nesne bir gücün sahibi mi? (ör. güvercin: UÇAN)")]
    [SerializeField] bool ownsPower;
    [SerializeField] Power ownPower;
    [Tooltip("Haberlerde bu hedefi gösteren kameranın yeri ve yönü")]
    [SerializeField] Transform newsView;
    [Tooltip("Güçten etkilenen nesneler; sahnedeki halleri GÜÇSÜZ halleri olmalı")]
    [SerializeField] Transform[] parts;

    [Header("Güç ayarları")]
    [SerializeField] Vector3 flyOffset = new Vector3(0f, 4f, 0f);
    [SerializeField] float giantScale = 3f;
    [SerializeField] float tinyScale = 0.2f;
    [SerializeField] float hopHeight = 1f;
    [SerializeField] Material stoneMaterial;

    struct Pose
    {
        public Vector3 position, scale;
        public Quaternion rotation;
    }

    Pose[] startPoses;
    readonly Dictionary<Renderer, Material[]> startMaterials = new();

    public CityTarget Target => target;
    public Transform NewsView => newsView;
    public string DisplayName => displayName;
    public Power? Power { get; private set; }

    void Awake()
    {
        startPoses = new Pose[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            startPoses[i] = new Pose { position = parts[i].localPosition, rotation = parts[i].localRotation, scale = parts[i].localScale };
            foreach (Renderer r in parts[i].GetComponentsInChildren<Renderer>())
                startMaterials[r] = r.sharedMaterials;
        }

        if (!ownsPower)
            return;
        // Açılışta boyut değişimi görünmesin.
        for (int i = 0; i < parts.Length; i++)
            parts[i].localScale = startPoses[i].scale * ScaleFor(ownPower);
        SetPower(ownPower);
    }

    // null: güçsüz hali
    public void SetPower(Power? power)
    {
        Power = power;
        foreach (var pair in startMaterials)
            pair.Key.sharedMaterials = pair.Value;
        for (int i = 0; i < parts.Length; i++)
            Animate(parts[i], startPoses[i], power, i * 0.1f);
    }

    float ScaleFor(Power? power) => power switch
    {
        global::Power.Dev => giantScale,
        global::Power.Minik => tinyScale,
        _ => 1f
    };

    // Nesne bu güçle büyüyünce oyuncu içinde kalacaksa, en yakın kenarın dışındaki yeri verir.
    public Vector3 SafePosition(Vector3 position, Power? next)
    {
        const float margin = 1f;
        for (int i = 0; i < parts.Length; i++)
        {
            float growth = startPoses[i].scale.x * ScaleFor(next) / parts[i].localScale.x;
            if (growth <= 1.01f)
                continue;

            Renderer[] renderers = parts[i].GetComponentsInChildren<Renderer>();
            Bounds area = renderers[0].bounds;
            foreach (Renderer r in renderers)
                area.Encapsulate(r.bounds);

            Vector3 pivot = parts[i].position;
            Vector3 min = pivot + (area.min - pivot) * growth - Vector3.one * margin;
            Vector3 max = pivot + (area.max - pivot) * growth + Vector3.one * margin;
            float left = position.x - min.x, right = max.x - position.x;
            float back = position.z - min.z, front = max.z - position.z;
            float nearest = Mathf.Min(left, right, back, front);
            if (nearest <= 0f)
                continue;

            if (nearest == left) position.x = min.x;
            else if (nearest == right) position.x = max.x;
            else if (nearest == back) position.z = min.z;
            else position.z = max.z;
        }
        return position;
    }

    void Animate(Transform part, Pose start, Power? power, float delay)
    {
        part.DOKill();

        part.DOScale(start.scale * ScaleFor(power), 0.8f).SetEase(Ease.OutBack).SetDelay(delay).SetLink(part.gameObject);
        part.DOLocalRotateQuaternion(start.rotation, 0.4f).SetLink(part.gameObject);

        if (power == global::Power.Ucan)
        {
            Vector3 air = start.position + flyOffset;
            DOTween.Sequence().SetTarget(part).SetLink(part.gameObject).SetDelay(delay)
                .Append(part.DOLocalMoveY(air.y, 1f).SetEase(Ease.OutBack))
                .Append(part.DOLocalMove(air, 2f).SetEase(Ease.InOutSine))
                .OnComplete(() => part.DOLocalMoveY(air.y + 0.6f, 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(part.gameObject));
            return;
        }

        // Yalnızca yere iner; uçup karşıya geçen otobüs, gücü alınınca geri dönmez.
        part.DOLocalMoveY(start.position.y, 0.6f).SetEase(Ease.InQuad).SetLink(part.gameObject)
            .OnComplete(() => { if (power == global::Power.Canli) Hop(part, start, delay); });

        if (power == global::Power.Tas)
            foreach (Renderer r in part.GetComponentsInChildren<Renderer>())
            {
                var stone = new Material[r.sharedMaterials.Length];
                System.Array.Fill(stone, stoneMaterial);
                r.sharedMaterials = stone;
            }
    }

    void Hop(Transform part, Pose start, float delay)
    {
        part.DOLocalMoveY(start.position.y + hopHeight, 0.35f).SetEase(Ease.OutQuad).SetLoops(-1, LoopType.Yoyo).SetDelay(delay).SetLink(part.gameObject);
        part.DOLocalRotateQuaternion(start.rotation * Quaternion.Euler(0f, 40f, 0f), 0.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(delay).SetLink(part.gameObject);
    }
}
