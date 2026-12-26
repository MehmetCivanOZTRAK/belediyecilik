using System.Collections;
using DG.Tweening;
using UnityEngine;

// Evrağı masaya getirir; oyuncu oturana kadar bekleme noktasında durur.
public class DocumentCourier : MonoBehaviour
{
    [SerializeField] DeskWork desk;
    [SerializeField] Transform waitPoint;
    [SerializeField] Transform deskPoint;
    [SerializeField] Transform hand;
    [SerializeField] float walkSpeed = 2f;

    void Awake() => transform.SetPositionAndRotation(waitPoint.position, waitPoint.rotation);

    public IEnumerator Deliver(DocumentData data)
    {
        desk.PutInHand(data, hand);
        yield return new WaitUntil(() => desk.PlayerSeated);
        yield return WalkTo(deskPoint);
        yield return new WaitUntil(() => desk.PlayerSeated);
        yield return desk.ReceiveDocument();
        yield return WalkTo(waitPoint);
    }

    // shortcut: düz çizgide yürür, haritada araya engel girerse NavMeshAgent'a geçilmeli
    IEnumerator WalkTo(Transform point)
    {
        yield return transform.DOLookAt(point.position, 0.25f, AxisConstraint.Y).SetLink(gameObject).WaitForCompletion();
        yield return transform.DOMove(point.position, walkSpeed).SetSpeedBased().SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
        yield return transform.DORotateQuaternion(point.rotation, 0.25f).SetLink(gameObject).WaitForCompletion();
    }
}
