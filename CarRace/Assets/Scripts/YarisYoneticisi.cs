using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class YarisYoneticisi : MonoBehaviour
{
    public static YarisYoneticisi Instance;

    public GameObject takipKamerasiObjesi;

    public int toplamTur = 1;

    public Transform checkpointAnaObje;
    public GameObject[] rakipPrefablari;
    public Transform[] rakipBaslangicNoktalari;

    public TextMeshProUGUI siralamaText, turText, bitisSonucText;
    public GameObject bitisPaneli;
    private Transform[] checkpointler;
    private List<YarisciDurumu> tumYariscilar = new List<YarisciDurumu>();
    private List<YarisciDurumu> bitirenlerListesi = new List<YarisciDurumu>();

    private YarisciDurumu oyuncuDurumu;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (bitisPaneli != null) bitisPaneli.SetActive(false);

        int cpSayisi = checkpointAnaObje.childCount;

        checkpointler = new Transform[cpSayisi];

        for(int i = 0; i < cpSayisi; i++)
        {
            checkpointler[i] = checkpointAnaObje.GetChild(i);
        }
        Invoke(nameof(YarisiKur), 0.1f);
    }

    void YarisiKur()
    {
        WhellCarController oyuncuKontrolcu = FindFirstObjectByType<WhellCarController>();

        if (oyuncuKontrolcu != null)
        {
            GameObject oyuncuObj = oyuncuKontrolcu.gameObject;

            CinemachineHedefBagla(oyuncuObj.transform);

            oyuncuDurumu = oyuncuObj.GetComponent<YarisciDurumu>();

            if (oyuncuDurumu == null) oyuncuDurumu = oyuncuObj.AddComponent<YarisciDurumu>();
            oyuncuDurumu.yarisciAdi = "Sen";
            oyuncuDurumu.oyuncuMu = true;
            oyuncuDurumu.Baslat(checkpointler, toplamTur);

            tumYariscilar.Add(oyuncuDurumu);
        }
        else
        {
            Debug.LogError("Oyuncu Yok!");
        }

        if (rakipBaslangicNoktalari != null && rakipPrefablari != null && rakipPrefablari.Length > 0)
        {
            for (int i = 0; i < rakipBaslangicNoktalari.Length; i++)
            {
                GameObject rastgeleRakip = rakipPrefablari[Random.Range(0, rakipPrefablari.Length)];
                GameObject rakipObj = Instantiate(rastgeleRakip, rakipBaslangicNoktalari[i].position, rakipBaslangicNoktalari[i].rotation);

                YarisciDurumu rakipDurum = rakipObj.GetComponent<YarisciDurumu>();

                if (rakipDurum == null) rakipDurum = rakipObj.AddComponent<YarisciDurumu>();

                rakipDurum.yarisciAdi = "Rakip #" + (i + 1);
                rakipDurum.oyuncuMu = false;
                rakipDurum.Baslat(checkpointler, toplamTur);

                tumYariscilar.Add(rakipDurum);
                RakipAI ai = rakipObj.GetComponent<RakipAI>();
                if (ai != null) ai.YarisiBaslat(checkpointler);
            }
        }
    }
    void CinemachineHedefBagla(Transform hedefArac)
    {
        if (takipKamerasiObjesi == null) return;

        Component cmCam = takipKamerasiObjesi.GetComponent("CinemachineCamera");

        if(cmCam != null)
        {
            PropertyInfo followProp = cmCam.GetType().GetProperty("Follow");
            PropertyInfo lookAtProp = cmCam.GetType().GetProperty("LookAt");

            if (followProp != null && followProp.CanWrite)
                followProp.SetValue(cmCam, hedefArac);

            if (lookAtProp != null && lookAtProp.CanWrite)
                lookAtProp.SetValue(cmCam, hedefArac);
        }
    }

    private void Update()
    {
        if (oyuncuDurumu == null) return;

        var aktifSiralama = tumYariscilar
                            .Where(y => !y.yarisiBitirdi)
                            .OrderByDescending(y => y.ilerlemePuani)
                            .ToList();

        int anlikSira = bitirenlerListesi.Count + aktifSiralama.IndexOf(oyuncuDurumu) + 1;

        if (!oyuncuDurumu.yarisiBitirdi)
        {
            if (siralamaText != null) siralamaText.text = anlikSira + " / " + tumYariscilar.Count;
            if (turText != null) turText.text = "TUR: " + oyuncuDurumu.mevcutTur + " / " + toplamTur;
        }
    }

    public void YarisiBitirenEkle(YarisciDurumu bitiren)
    {
        if (bitirenlerListesi.Contains(bitiren)) return;

        bitirenlerListesi.Add(bitiren);
        bitiren.bitisSirasi = bitirenlerListesi.Count;

        if (bitiren.oyuncuMu)
        {
            BitisEkraniGoster();
        }
    }

    void BitisEkraniGoster()
    {
        if (bitisPaneli == null) return;

        bitisPaneli.SetActive(true);

        string tablo = "YARIŞ SONUÇLARI\n\n";

        for (int i = 0; i < bitirenlerListesi.Count; i++)
        {
            tablo += (i + 1) + ". " + bitirenlerListesi[i].yarisciAdi + "\n";
        }
        var bitirmeyenler = tumYariscilar
                            .Where(y => !y.yarisiBitirdi)
                            .OrderByDescending(y => y.ilerlemePuani)
                            .ToList();

        for(int i = 0; i < bitirmeyenler.Count; i++)
        {
            int sira = bitirenlerListesi.Count + i + 1;
            tablo += sira + ". " + bitirmeyenler[i].yarisciAdi + " (Yarışıyor..)\n";
        }

        if (bitisSonucText != null) bitisSonucText.text = tablo;
    }
}
