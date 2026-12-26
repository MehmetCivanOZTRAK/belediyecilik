using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

// Günün akışı: sabah haberleri, evraklar, son dakika haberleri, akşam haberleri. Kriz çözülmezse gün tekrarlanır.
public class DayManager : MonoBehaviour
{
    [SerializeField] DayData[] days;
    [SerializeField] City city;
    [SerializeField] NewsTV tv;
    [SerializeField] DeskWork desk;
    [SerializeField] DocumentCourier courier;
    [SerializeField] Stamp stamp;

    [Header("Arayüz")]
    [SerializeField] TMP_Text agendaText;
    [SerializeField] TMP_Text messageText;
    [SerializeField] GameObject gameEndText;
    [SerializeField] float messageDuration = 4f;

    DayData day;

    IEnumerator Start()
    {
        gameEndText.SetActive(false);
        messageText.gameObject.SetActive(false);
        desk.Stamped = ShowBreakingNews;

        foreach (DayData next in days)
        {
            day = next;
            var savedCity = city.SavePowers();
            Power savedStamp = stamp.Power;

            yield return PlayDay();
            while (!day.crises.All(IsSolved))
            {
                yield return ShowMessage(day.failMessage);
                city.LoadPowers(savedCity);
                stamp.SetPower(savedStamp);
                yield return PlayDay();
            }
            yield return ShowMessage(day.successMessage);
        }

        gameEndText.SetActive(true);
    }

    IEnumerator PlayDay()
    {
        agendaText.text = string.Join("\n", day.documents.Select((d, i) => $"{i + 1}. {d.targetName}"));
        LoopCrisisNews();
        StartCoroutine(ShowMessage(day.title));

        foreach (DocumentData document in day.documents)
        {
            yield return courier.Deliver(document);
            yield return new WaitUntil(() => !desk.HasDocument);
        }

        desk.LookFrom(tv.WatchView);
        foreach (Crisis crisis in day.crises)
            yield return tv.Broadcast("AKŞAM HABERLERİ", city.Get(crisis.target), IsSolved(crisis) ? crisis.solvedNews : crisis.unsolvedNews);
        desk.LookFromSeat();
    }

    IEnumerator ShowBreakingNews(DocumentData document, Power power)
    {
        CityObject place = city.Get(document.target);
        Crisis crisis = day.crises.FirstOrDefault(c => c.target == document.target && c.IsSolvedBy(power));

        desk.LookFrom(tv.WatchView);
        Coroutine news = StartCoroutine(tv.Broadcast("SON DAKİKA", place, crisis != null ? crisis.solvedNews : power.News(document.targetName)));
        yield return new WaitForSeconds(0.7f); // kamera televizyona dönmeden değişim başlamasın
        place.SetPower(power);
        yield return news;
        LoopCrisisNews();
    }

    void LoopCrisisNews()
    {
        tv.StartLoop("HABERLER", day.crises
            .Select(c => (city.Get(c.target), IsSolved(c) ? c.solvedNews : c.crisisNews)).ToList());
    }

    bool IsSolved(Crisis crisis) => crisis.IsSolvedBy(city.Get(crisis.target).Power);

    IEnumerator ShowMessage(string text)
    {
        messageText.text = text;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        messageText.gameObject.SetActive(false);
    }
}
