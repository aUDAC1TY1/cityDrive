using UnityEngine;
using System.Collections;
using UnityEngine.UI;

using UnityEngine.Events;
using System;
using Gley.MobileAds;
using UnityEngine.SceneManagement;


public class AdsManager : MonoBehaviour
{
    #region Variables
    #region Others

    [HideInInspector] public static AdsManager Instance;


    #endregion




    #endregion

    #region Unity Behaviour
    private void Awake()
    {
        Instance = this;
        //DontDestroyOnLoad(gameObject);

        SceneManager.activeSceneChanged += OnSceneChanged;
    }
    private void OnSceneChanged(Scene oldScene, Scene newScene)
    {
        Debug.Log("Scene changed: " + newScene.name);

        // Hide old banner if any
        API.HideBanner();

        // Wait a tiny bit before showing banner to ensure scene UI is ready
        StartCoroutine(ShowBannerNextFrame());
    }

    private IEnumerator ShowBannerNextFrame()
    {
        yield return null; // wait one frame
        RequestBanner();
    }

    private void Start() => InitAd();

    private void OnApplicationFocus(bool focus)
    {
        Debug.Log("Application focus " + focus);
        if (focus)
        {
            //        API.ShowAppOpen();
        }
    }
    #endregion

    #region Initialize Ad
    private void OnEnable() => InitAd();

    private void InitAd()
    {
        Gley.MobileAds.API.Initialize(() => {


            this.RequestBanner();

        });


    }

    public void RequestBanner()
    {
        Debug.Log("Show Banner");
        API.ShowBanner(BannerPosition.Bottom, BannerType.Banner);

    }

    public void HideBanner()
    {
        API.HideBanner();

    }










    #endregion

    #region Show Ad
    public void ShowInterstitialAd(Action action)
    {
        UnityAction converted = new UnityAction(action);
        API.ShowInterstitial(converted);

    }
    public void ShowInterstitialAd()
    {
        API.ShowInterstitial();

    }
    public bool IsInterstitialAdLoaded()
    {
        return API.IsInterstitialAvailable();

    }

    public void ShowRewardedAd(Action<bool> action)
    {
        UnityAction<bool> converted = new UnityAction<bool>(action);
        API.ShowRewardedVideo(converted);

    }


    #endregion
}