using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

// Masadaki iş: evrağa odaklan, kaşeyi al ve bas ya da evrağı ret kutusuna at.
public class DeskWork : MonoBehaviour
{
    [SerializeField] Chair chair;
    [SerializeField] Document document;
    [SerializeField] Stamp stamp;
    [SerializeField] Collider rejectBin;

    [Header("Noktalar")]
    [SerializeField] Transform paperSlot;
    [SerializeField] Transform focusView;

    [Header("Ayarlar")]
    [SerializeField] float stampHoverHeight = 0.08f;
    [SerializeField] float decisionPause = 0.8f;

    [Header("Arayüz")]
    [SerializeField] GameObject seatedHint;
    [SerializeField] GameObject focusedHint;

    bool focused, holding, busy;

    public bool PlayerSeated => chair.Sitter != null;
    public bool HasDocument { get; private set; }

    // Evrak kaşelenince (evrak, uygulanan güç) ile çalışır; bitene kadar masa bekler.
    public Func<DocumentData, Power, IEnumerator> Stamped { get; set; }

    void Awake()
    {
        document.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!PlayerSeated)
        {
            focused = false;
            if (holding)
                DropStamp();
        }

        bool canAct = PlayerSeated && HasDocument && !busy;
        seatedHint.SetActive(canAct && !focused);
        focusedHint.SetActive(canAct && focused);

        if (canAct && !chair.Sitter.IsMoving && Mouse.current != null)
            HandleMouse();
    }

    void HandleMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (holding && new Plane(Vector3.up, paperSlot.position).Raycast(ray, out float distance))
            stamp.transform.position = ray.GetPoint(distance) + Vector3.up * stampHoverHeight;

        if (focused && Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (holding)
                DropStamp();
            else
                Unfocus();
            return;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame ||
            !Physics.Raycast(ray, out RaycastHit hit, 5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return;

        bool hitDocument = hit.collider.GetComponentInParent<Document>() == document;
        if (!focused)
        {
            if (hitDocument)
            {
                focused = true;
                chair.Sitter.LookFrom(focusView);
            }
        }
        else if (hit.collider == rejectBin)
            StartCoroutine(Reject());
        else if (holding && hitDocument)
            StartCoroutine(StampDocument(hit.point));
        else if (!holding && hit.collider.GetComponentInParent<Stamp>() == stamp)
        {
            holding = true;
            stamp.PickUp();
        }
    }

    IEnumerator StampDocument(Vector3 point)
    {
        busy = true;
        holding = false;
        yield return stamp.transform.DOMove(point, 0.12f).SetEase(Ease.InQuad).SetLink(stamp.gameObject).WaitForCompletion();

        DocumentData data = document.Data;
        Power applied = stamp.Power;
        stamp.SetPower(data.power);
        document.ShowStamped(applied, point);

        yield return new WaitForSeconds(0.15f);
        stamp.ReturnHome();
        yield return new WaitForSeconds(decisionPause);
        yield return Stamped(data, applied);
        FinishDocument();
    }

    IEnumerator Reject()
    {
        busy = true;
        if (holding)
            DropStamp();

        document.MoveTo(rejectBin.transform, 0.4f);
        yield return new WaitForSeconds(decisionPause);
        FinishDocument();
    }

    void FinishDocument()
    {
        document.gameObject.SetActive(false);
        HasDocument = false;
        busy = false;
        Unfocus();
    }

    void DropStamp()
    {
        holding = false;
        stamp.ReturnHome();
    }

    void Unfocus()
    {
        focused = false;
        LookFromSeat();
    }

    public void LookFromSeat() => LookFrom(chair.seatView);

    // Oyuncu oturmuyorsa kamerasına dokunmaz.
    public void LookFrom(Transform view)
    {
        if (PlayerSeated)
            chair.Sitter.LookFrom(view);
    }

    public void PutInHand(DocumentData data, Transform hand)
    {
        document.transform.SetParent(hand, false);
        document.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        document.Show(data);
    }

    public IEnumerator ReceiveDocument()
    {
        document.transform.SetParent(paperSlot.parent, true);
        yield return document.MoveTo(paperSlot, 0.5f).WaitForCompletion();
        HasDocument = true;
    }
}
