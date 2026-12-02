using GoogleMobileAds.Api;
using UnityEngine;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }
    [SerializeField] private string androidBannerId = "ca-app-pub-3940256099942544/6300978111";
    [SerializeField] private string androidInterstitialId = "ca-app-pub-3940256099942544/1033173712";
    [SerializeField] private string androidRewardedId = "ca-app-pub-3940256099942544/5224354917";
    [SerializeField] private string iosBannerId = "ca-app-pub-3940256099942544/2934735716";
    [SerializeField] private string iosInterstitialId = "ca-app-pub-3940256099942544/4411468910";
    [SerializeField] private string iosRewardedId = "ca-app-pub-3940256099942544/1712485313";

    private string bannerAdUnityId;
    private string interstitialAdUnityId;
    private string rewardedAdUnityId;

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private int deathCounter = 0;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupAdUnitIds();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("Admob SDK Başllatıldı.");
            LoadBannerAd();
            LoadInterstitialAd();
            LoadRewardedAd();
        });
    }

    private void SetupAdUnitIds()
    {
#if UNITY_IOS
        bannerAdUnityId = iosBannerId;
        interstitialAdUnityId = iosInterstitialId;
        rewardedAdUnityId = iosRewardedId;
#else
        bannerAdUnityId = androidBannerId;
        interstitialAdUnityId = androidInterstitialId;
        rewardedAdUnityId = androidRewardedId;
#endif
    }

    public void LoadBannerAd()
    {
        if(bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }

        bannerView = new BannerView(bannerAdUnityId, AdSize.Banner, AdPosition.Bottom);

        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner reklam yüklendi.");
        };
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogWarning($"Banner reklam yüklenemedi: {error.GetMessage()}");
        };

        var adRequest = new AdRequest();
        bannerView.LoadAd(adRequest);
    }

    public void ShowBanner() => bannerView?.Show();
    public void HideBanner() => bannerView?.Hide();

    public void LoadInterstitialAd()
    {
        if(interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        var adRequest = new AdRequest();
        InterstitialAd.Load(interstitialAdUnityId,adRequest,(InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                Debug.LogWarning($"Interstitial reklam yüklenemedi: {error.GetMessage()}");
                return;
            }
            interstitialAd = ad;
            Debug.Log("Interstitial reklam yüklendi.");

            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Interstitial reklam kapatıldı.");
                LoadInterstitialAd();
            };
        });
    }

    public void TryShowInterstitalEveryThreeDeaths()
    {
        deathCounter++;

        if(deathCounter >= 3)
        {
            deathCounter = 0;
            if(interstitialAd != null && interstitialAd.CanShowAd())
            {
                interstitialAd.Show();
            }
            else
            {
                LoadInterstitialAd();
            }
        }
    }

    public void LoadRewardedAd()
    {
        if(rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        var adRequest = new AdRequest();

        RewardedAd.Load(rewardedAdUnityId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                Debug.LogWarning($"Ödüllü reklam yüklenemedi: {error.GetMessage()}");
                return;
            }
            rewardedAd = ad;
            Debug.Log("Ödüllü reklam yüklendi.");
            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Ödüllü reklam kapatıldı.");
                LoadRewardedAd();
            };
        });
    }

    public void ShowRewardedAd(System.Action onRewardCallback)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                onRewardCallback?.Invoke();
            });
        }
        else
        {
            Debug.LogWarning("Ödüllü reklam gösterilemiyor. Reklam yükleniyor...");
            LoadRewardedAd();
        }
    }
}
