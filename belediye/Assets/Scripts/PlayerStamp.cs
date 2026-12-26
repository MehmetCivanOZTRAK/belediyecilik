using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Oyuncunun elindeki kaşe: bakılan nesneye (sol tık) ya da oyuncunun kendisine (sağ tık) basınca iki tarafın gücü yer değiştirir.
[RequireComponent(typeof(FpsController), typeof(PlayerPower))]
public class PlayerStamp : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;
    [Tooltip("Eldeki kaşe modeli; pivotu kaşenin alt yüzeyinde olmalı")]
    [SerializeField] Transform stampModel;
    [SerializeField] float reach = 12f;

    [Header("Arayüz")]
    [SerializeField] TMP_Text targetText;
    [SerializeField] TMP_Text actionText;
    [SerializeField] TMP_Text stampPowerText;
    [SerializeField] TMP_Text stampLabel;
    [SerializeField] TMP_Text selfPowerText;
    [SerializeField] TMP_Text selfActionText;

    FpsController controller;
    CharacterController body;
    PlayerPower self;
    InputAction attack;
    Vector3 handPosition;
    bool stamping;
    bool wasCursorLocked;

    public Power? Power { get; private set; }

    void Awake()
    {
        controller = GetComponent<FpsController>();
        body = GetComponent<CharacterController>();
        self = GetComponent<PlayerPower>();
        attack = InputSystem.actions.FindAction("Player/Attack", true);
        handPosition = stampModel.localPosition;
        ShowPower();
    }

    void Update()
    {
        bool active = controller.enabled;
        stampModel.gameObject.SetActive(active);

        CityObject target = active && !stamping ? FindTarget(out RaycastHit hit) : FindNothing(out hit);
        bool canSwap = target != null && target.Power != Power;
        targetText.text = target != null ? $"{target.DisplayName}\n{target.Power.Label()}" : "";
        actionText.text = canSwap ? $"Sol tık: {SwapLabel(target.Power)}" : "";

        bool canStampSelf = active && !stamping && self.Power != Power;
        bool hasRoom = canStampSelf && self.HasRoomFor(Power);
        selfActionText.text = !canStampSelf ? "" : hasRoom ? $"Sağ tık (kendine): {SwapLabel(self.Power)}" : "Büyümek için burada yer yok";

        // Fareyi yeniden kilitleyen tıklama kaşe basmasın.
        if (canSwap && wasCursorLocked && attack.WasPressedThisFrame())
            StartCoroutine(Press(target, hit.point));
        else if (hasRoom && wasCursorLocked && Mouse.current?.rightButton.wasPressedThisFrame == true)
            StartCoroutine(PressSelf());
        wasCursorLocked = Cursor.lockState == CursorLockMode.Locked;
    }

    CityObject FindTarget(out RaycastHit hit)
    {
        return Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            ? hit.collider.GetComponentInParent<CityObject>()
            : null;
    }

    static CityObject FindNothing(out RaycastHit hit)
    {
        hit = default;
        return null;
    }

    string SwapLabel(Power? other)
    {
        if (!Power.HasValue)
            return $"{other.Label()} gücünü al";
        if (!other.HasValue)
            return $"{Power.Label()} gücünü ver";
        return $"{Power.Label()} ver, {other.Label()} al";
    }

    IEnumerator Press(CityObject target, Vector3 point)
    {
        stamping = true;
        yield return stampModel.DOMove(point, 0.15f).SetEase(Ease.InQuad).SetLink(gameObject).WaitForCompletion();

        yield return PushBack(target.SafePosition(transform.position, Power) - transform.position);

        Power? taken = target.Power;
        target.SetPower(Power);
        yield return Finish(taken);
    }

    IEnumerator PressSelf()
    {
        stamping = true;
        yield return stampModel.DOLocalMove(new Vector3(0f, -0.12f, 0.3f), 0.15f).SetEase(Ease.InQuad).SetLink(gameObject).WaitForCompletion();

        Power? taken = self.Power;
        self.SetPower(Power);
        yield return Finish(taken);
    }

    IEnumerator Finish(Power? taken)
    {
        Power = taken;
        ShowPower();
        cameraTransform.DOComplete();
        cameraTransform.DOPunchPosition(Vector3.down * 0.05f, 0.2f).SetLink(gameObject);

        yield return stampModel.DOLocalMove(handPosition, 0.25f).SetEase(Ease.OutQuad).SetLink(gameObject).WaitForCompletion();
        stamping = false;
    }

    // shortcut: arkada duvar varsa oyuncu orada durur ve büyüyen nesnenin içinde kalabilir; büyüyecek nesnelerin çevresi boş olmalı.
    IEnumerator PushBack(Vector3 offset)
    {
        const float duration = 0.15f;
        for (float left = offset == Vector3.zero ? 0f : duration; left > 0f; left -= Time.deltaTime)
        {
            body.Move(offset * (Mathf.Min(Time.deltaTime, left) / duration));
            yield return null;
        }
    }

    void ShowPower()
    {
        stampPowerText.text = $"Kaşe: {Power.Label()}";
        stampLabel.text = Power.Label();
        selfPowerText.text = $"Sen: {(self.Power.HasValue ? self.Power.Label() : "NORMAL")}";
    }
}
