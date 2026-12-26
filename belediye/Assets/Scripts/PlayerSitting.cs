using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

// Otururken yalnızca kamera sandalyeye gider; oyuncunun gövdesi yerinde kalır, kalkınca kamera ona döner.
[RequireComponent(typeof(FpsController))]
public class PlayerSitting : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;
    [SerializeField] float reach = 3.5f;
    [SerializeField] float moveDuration = 0.5f;

    [Header("Arayüz")]
    [SerializeField] GameObject crosshair;
    [SerializeField] GameObject sitPrompt;
    [SerializeField] GameObject standPrompt;

    FpsController controller;
    InputAction interact;
    Chair target;
    Chair seat;
    Vector3 standPosition;
    Quaternion standRotation;
    Sequence cameraMove;

    public bool IsSeated { get; private set; }
    public bool IsMoving { get; private set; }

    void Awake()
    {
        controller = GetComponent<FpsController>();
        interact = InputSystem.actions.FindAction("Player/Interact", true);
    }

    void Update()
    {
        target = IsSeated || IsMoving ? null : FindChair();
        crosshair.SetActive(!IsSeated && !IsMoving);
        sitPrompt.SetActive(target != null);
        standPrompt.SetActive(IsSeated);
        if (IsMoving || !interact.WasPressedThisFrame())
            return;

        if (IsSeated)
            StandUp();
        else if (target != null)
            Sit(target);
    }

    Chair FindChair()
    {
        return Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, reach)
            ? hit.collider.GetComponentInParent<Chair>()
            : null;
    }

    void Sit(Chair chair)
    {
        seat = chair;
        standPosition = cameraTransform.localPosition;
        standRotation = cameraTransform.localRotation;
        controller.enabled = false;
        MoveCamera(chair.seatView, () => { IsSeated = true; chair.Sitter = this; });
    }

    // Otururken kamerayı başka bir bakış noktasına taşır (ör. evrağa odaklanma).
    public void LookFrom(Transform view)
    {
        if (IsSeated)
            MoveCamera(view, null);
    }

    void MoveCamera(Transform view, System.Action onArrived)
    {
        IsMoving = true;
        cameraMove?.Kill();
        cameraMove = DOTween.Sequence().SetLink(gameObject)
            .Join(cameraTransform.DOMove(view.position, moveDuration))
            .Join(cameraTransform.DORotateQuaternion(view.rotation, moveDuration))
            .OnComplete(() => { IsMoving = false; onArrived?.Invoke(); });
    }

    void StandUp()
    {
        IsSeated = false;
        seat.Sitter = null;
        IsMoving = true;
        cameraMove?.Kill();
        cameraMove = DOTween.Sequence().SetLink(gameObject)
            .Join(cameraTransform.DOLocalMove(standPosition, moveDuration))
            .Join(cameraTransform.DOLocalRotateQuaternion(standRotation, moveDuration))
            .OnComplete(() => { IsMoving = false; controller.enabled = true; });
    }
}
