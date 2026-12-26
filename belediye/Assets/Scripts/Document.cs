using DG.Tweening;
using TMPro;
using UnityEngine;

public class Document : MonoBehaviour
{
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text targetText;
    [SerializeField] TMP_Text powerText;
    [SerializeField] TMP_Text stampMark;

    public DocumentData Data { get; private set; }

    public void Show(DocumentData data)
    {
        Data = data;
        titleText.text = data.title;
        descriptionText.text = data.description;
        targetText.text = $"Hedef: {data.targetName}";
        powerText.text = $"Güç: {data.power.Label()}";
        stampMark.gameObject.SetActive(false);
        gameObject.SetActive(true);
    }

    public void ShowStamped(Power newPower, Vector3 point)
    {
        powerText.text = $"Güç: <s>{Data.power.Label()}</s>";
        stampMark.text = newPower.Label();
        Vector3 local = transform.InverseTransformPoint(point);
        local.y = stampMark.transform.localPosition.y;
        stampMark.transform.localPosition = local;
        stampMark.gameObject.SetActive(true);
    }

    public Tween MoveTo(Transform target, float duration)
    {
        return DOTween.Sequence().SetLink(gameObject)
            .Join(transform.DOMove(target.position, duration))
            .Join(transform.DORotateQuaternion(target.rotation, duration));
    }
}
