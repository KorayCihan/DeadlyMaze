using System.Collections;
using UnityEngine;

public class IntroCameraSequence : MonoBehaviour
{
    [Header("Kameraların GameObject'lerini Sürükle")]
    public GameObject introCam;
    public GameObject followCam;

    [Header("Havada Kalma Süresi (Saniye)")]
    public float introDuration = 2f;

    private void Start()
    {
        if (introCam == null || followCam == null)
        {
            Debug.LogWarning("[IntroCameraSequence] Kameralar atanmamış!");
            return;
        }

        // Başlangıçta ikisini de aç
        introCam.SetActive(true);
        followCam.SetActive(true);

        StartCoroutine(StartTransition());
    }

    private IEnumerator StartTransition()
    {
        // Belirlenen süre kadar havada bekle
        yield return new WaitForSeconds(introDuration);

        // Intro kamerasını kapatıyoruz -> Cinemachine Brain otomatik olarak FollowCam'e süzülerek geçer
        if (introCam != null)
        {
            introCam.SetActive(false);
        }
    }
}
