using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class BulletPoolManager : MonoBehaviour
{
    [SerializeField] private PooledBullet bulletPrefab;
    [SerializeField] private Transform firePoint;

    [SerializeField] private int defaultCapacity = 30;

    [SerializeField] private int maxPoolSize = 100;

    [SerializeField] private bool rapidFireTest = false;
    [SerializeField] private float fireRate = 0.05f;

    private IObjectPool<PooledBullet> _bulledPool;
    private float _nextFireTime;

    private void Awake()
    {
        _bulledPool = new ObjectPool<PooledBullet>(
                createFunc: CreateBullet,
                actionOnGet: OnTakeFromPool,
                actionOnRelease: OnReturnedToPool,
                actionOnDestroy: OnDestroyPoolObject,
                collectionCheck: true,
                defaultCapacity: defaultCapacity,
                maxSize: maxPoolSize
            );

    }

    private PooledBullet CreateBullet()
    {
        PooledBullet bulletInstance = Instantiate(bulletPrefab, transform);
        bulletInstance.SetPool(_bulledPool);
        return bulletInstance;
    }

    private void OnTakeFromPool(PooledBullet bullet) {
        bullet.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);
        bullet.gameObject.SetActive(true);
    }

    private void OnReturnedToPool(PooledBullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }
    private void OnDestroyPoolObject(PooledBullet bullet) {
        Destroy(bullet.gameObject);
    }

    private void Update()
    {
        bool isMousePressed = Mouse.current != null && Mouse.current.leftButton.isPressed;

        if((rapidFireTest || isMousePressed) && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + fireRate;
            FireBullet();
        }
    }

    public void FireBullet()
    {
        _bulledPool.Get();
    }
}
