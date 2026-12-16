using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody))]
public class PooledBullet : MonoBehaviour
{
    [SerializeField] private float speed = 25f;
    [SerializeField] private float maxLifeTime = 2.5f;

    private Rigidbody _rb;
    private float _lifeTimer;
    private bool _isRelaesed;

    private IObjectPool<PooledBullet> _objectPool;

    public void SetPool(IObjectPool<PooledBullet> pool)
    {
        _objectPool = pool;
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _lifeTimer = 0f;
        _isRelaesed = false;

        _rb.linearVelocity = transform.forward * speed;
    }

    private void Update()
    {
        _lifeTimer += Time.deltaTime;

        if(_lifeTimer >= maxLifeTime)
        {
            ReturnToPool();
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (_isRelaesed) return;
        _isRelaesed =true;

        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        if(_objectPool != null)
        {
            _objectPool.Release(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
