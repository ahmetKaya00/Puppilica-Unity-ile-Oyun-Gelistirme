using UnityEngine;
using UnityEngine.AI;

[RequireComponent (typeof(NavMeshAgent))]
public class RakipAI : MonoBehaviour
{
    public float minHiz = 24f;
    public float maxHiz = 30f;
    public float hedefDegistirmeMesafesi = 8f;

    public float seritSapmasi = 2.5f;

    private NavMeshAgent agent;

    private Transform[] checkpointler;
    private int hedefIndex = 1;
    private Vector3 mevcutSapma;

    private YarisciDurumu durum;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        durum = GetComponent<YarisciDurumu>();
    }

    public void YarisiBaslat(Transform[] cpListesi)
    {
        checkpointler = cpListesi;

        hedefIndex = 1;

        agent.speed = Random.Range(minHiz, maxHiz);

        YeniSapmaBelirle();
        HedefeGit();
    }
    private void Update()
    {
        if (checkpointler == null || checkpointler.Length == 0) return;

        if(durum != null && durum.yarisiBitirdi)
        {
            agent.speed = Mathf.Lerp(agent.speed, 0f, Time.deltaTime * 2f);
            return;
        }

        float mesafe = Vector3.Distance(transform.position, checkpointler[hedefIndex].position);

        if (mesafe < hedefDegistirmeMesafesi)
        {
            hedefIndex = (hedefIndex + 1) % checkpointler.Length;

            YeniSapmaBelirle();
            HedefeGit();
        }

    }
    void YeniSapmaBelirle()
    {
        float rastgeleX = Random.Range(-seritSapmasi, seritSapmasi);

        mevcutSapma = new Vector3(rastgeleX, 0f, 0f);
    }

    void HedefeGit()
    {
        Vector3 hedefNokta = checkpointler[hedefIndex].TransformPoint(mevcutSapma);
        agent.SetDestination(hedefNokta);
    }
}
