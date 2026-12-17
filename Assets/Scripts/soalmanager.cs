using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class soalmanager : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text skor_T;
    public TMP_Text terjawab_T;

    [Header("Warna Tombol")]
    public Color warnatombolbenar = new Color(0.20f, 0.78f, 0.35f, 1f);
    public Color warnatombolsalah = new Color(0.90f, 0.25f, 0.25f, 1f);

    [Header("Kunci Jawaban")]
    public string[] kuncijawaban = { "A", "B", "A", "A", "B" };

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip benarSfx;
    public AudioClip salahSfx;

    public int skor = 0;
    public int soalterjawab = 0;

    void Update()
    {
        int total = kuncijawaban != null ? kuncijawaban.Length : 5;
        if (skor_T != null) skor_T.text = "Skor: " + skor;
        if (terjawab_T != null) terjawab_T.text = "Soal: " + soalterjawab + " / " + total;
    }

    public int nomor()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child != null && child.gameObject.activeSelf) return i;
        }
        return -1;
    }

    public void jawab(GameObject tombol)
    {
        if (tombol == null) return;

        int n = nomor();
        if (n < 0 || kuncijawaban == null || n >= kuncijawaban.Length) return;

        Transform parent = tombol.transform.parent;
        if (parent != null)
        {
            Button[] buttons = parent.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++) buttons[i].interactable = false;
        }

        bool benar = tombol.name == kuncijawaban[n];
        Image image = tombol.GetComponent<Image>();
        if (image != null) image.color = benar ? warnatombolbenar : warnatombolsalah;
        if (benar) skor += 20;
        soalterjawab++;

        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            AudioClip sfx = benar ? benarSfx : salahSfx;
            if (sfx != null) audioSource.PlayOneShot(sfx);
        }

        StartCoroutine(tutupsoal());
    }

    IEnumerator tutupsoal()
    {
        yield return new WaitForSeconds(1.5f);
        int n = nomor();
        if (n >= 0 && n < transform.childCount)
        {
            Transform panel = transform.GetChild(n);
            if (panel != null) panel.gameObject.SetActive(false);
        }
    }

    public int GetSkor()
    {
        return skor;
    }
}
