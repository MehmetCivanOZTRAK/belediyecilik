using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NewsTV : MonoBehaviour
{
    [Tooltip("Şehri çekip televizyona aktaran kamera")]
    [SerializeField] Camera newsCamera;
    [Tooltip("Haber izlenirken oyuncunun kamerasının duracağı yer")]
    [SerializeField] Transform watchView;
    [SerializeField] TMP_Text bandText;
    [SerializeField] TMP_Text headlineText;
    [SerializeField] float newsDuration = 4f;

    Coroutine loop;

    public Transform WatchView => watchView;

    // Haberleri başka bir yayın gelene kadar sırayla döndürür.
    public void StartLoop(string band, List<(CityObject place, string headline)> news)
    {
        StopLoop();
        loop = StartCoroutine(Loop(band, news));
    }

    public IEnumerator Broadcast(string band, CityObject place, string headline)
    {
        StopLoop();
        Show(band, place, headline);
        yield return new WaitForSeconds(newsDuration);
    }

    IEnumerator Loop(string band, List<(CityObject place, string headline)> news)
    {
        while (news.Count > 0)
        {
            foreach (var (place, headline) in news)
            {
                Show(band, place, headline);
                yield return new WaitForSeconds(newsDuration);
            }
        }
    }

    void StopLoop()
    {
        if (loop != null)
            StopCoroutine(loop);
        loop = null;
    }

    void Show(string band, CityObject place, string headline)
    {
        newsCamera.transform.SetPositionAndRotation(place.NewsView.position, place.NewsView.rotation);
        bandText.text = band;
        headlineText.text = headline;
    }
}
