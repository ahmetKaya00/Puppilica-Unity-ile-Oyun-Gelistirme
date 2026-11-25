using UnityEngine;

public class YarisciDurumu : MonoBehaviour
{
    public string yarisciAdi;
    public bool oyuncuMu = false;

    [HideInInspector] public int mevcutTur = 1;
    [HideInInspector] public int gecilenCheckPointSayisi = 0;
    [HideInInspector] public float ilerlemePuani = 0f;
    [HideInInspector] public bool yarisiBitirdi = false;
    [HideInInspector] public int bitisSirasi = 0;

    private Transform[] checkpointler;
    private int siradakiCPIndex = 1;
    private int toplamTur;

    public void Baslat(Transform[] cpListesi, int turSayisi)
    {
        checkpointler = cpListesi;
        toplamTur = turSayisi;
        siradakiCPIndex = 1;
    }

    private void Update()
    {
        if (yarisiBitirdi || checkpointler == null || checkpointler.Length == 0) return;

        Transform hedefCP = checkpointler[siradakiCPIndex];

        float mesafe = Vector3.Distance(transform.position, hedefCP.position);

        ilerlemePuani = (gecilenCheckPointSayisi * 1000f) - mesafe;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (yarisiBitirdi || checkpointler == null) return;

        if(oyuncuMu && other.transform.IsChildOf(checkpointler[0].parent))
        {
            Debug.Log("Geçilen Kapı: " + other.name + " | Beklenen Kapı: " + checkpointler[siradakiCPIndex].name);

        }
        if(other.transform == checkpointler[siradakiCPIndex])
        {
            gecilenCheckPointSayisi++;
            if(siradakiCPIndex == 0)
            {
                if(mevcutTur >= toplamTur)
                {
                    yarisiBitirdi = true;
                    YarisYoneticisi.Instance.YarisiBitirenEkle(this);
                }
                else
                {
                    mevcutTur++;
                }
            }
        }
        siradakiCPIndex = (siradakiCPIndex + 1) % checkpointler.Length;
    }
}
