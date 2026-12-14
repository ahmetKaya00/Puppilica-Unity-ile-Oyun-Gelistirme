using System.Text;
using UnityEngine;

public class ProfillerBencMarkTest : MonoBehaviour
{
    [SerializeField] private bool useUnoptimizedCode = true;

    [SerializeField] private int iterations = 1000;

    private readonly StringBuilder _stringBuilder = new StringBuilder(128);

    private Transform _cahedTransform;

    private void Awake()
    {
        _cahedTransform = transform;
    }

    private void Update()
    {
        if (useUnoptimizedCode)
        {
            RunUnoptimizedLoop();
        }
        else
        {
            RunOptimizedLoop();
        }
    }

    private void RunUnoptimizedLoop()
    {
        string combinedText = string.Empty;

        for (int i = 0; i < iterations; i++)
        {
            combinedText += "Skor: " + i.ToString();

            Transform t = GetComponent<Transform>();
            Vector3 currentPos = t.position;

            bool isPlayer = gameObject.tag == "Player";
        }
    }

    private void RunOptimizedLoop()
    {
        _stringBuilder.Clear();

        for (int i = 0; i < iterations; ++i)
        {
            _stringBuilder.Append("Skor: ");
            _stringBuilder.Append(i);

            Vector3 currentPos = _cahedTransform.position;

            bool isPlayer = gameObject.CompareTag("PLayer");
        }
    }
}
