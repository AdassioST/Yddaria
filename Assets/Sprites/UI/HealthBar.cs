using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{

    [SerializeField] private Image backBar, frontBar;

    [SerializeField] private TMP_Text healthText;

    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] bool hasHealthText = true, hasInactiveFading, isVisible = true;

    private Tween fadeTween;

    private float chipSpeed = 2f, inactiveFadeTime = 2.5f;

    public float timeSinceLastHit;

    private float fill, maxFill;

    private float lerpTimer;

    public void SetHealth(float health)
    {
        fill = health;
        lerpTimer = 0f;
    }

    private void Update()
    {
        timeSinceLastHit += Time.deltaTime;

        fill = Mathf.Clamp(fill, 0, maxFill);

        UpdateHealthUI();

        if (timeSinceLastHit >= inactiveFadeTime && hasInactiveFading && canvasGroup != null)
        {
            FadeOut(0.5f);
        }
    }

    public void SetMaxHealth(float health)
    {
        maxFill = health;
        fill = health;
    }

    public void UpdateHealthUI()
    {
        float fillBack = backBar.fillAmount;
        float fillFront = frontBar.fillAmount;

        float hFraction = fill / maxFill;

        if (fillBack > hFraction)
        {
            frontBar.fillAmount = hFraction;

            backBar.color = Color.gray;

            lerpTimer += Time.deltaTime;

            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete;

            backBar.fillAmount = Mathf.Lerp(fillBack, hFraction, percentComplete);

        }

        if (fillFront < hFraction) 
        {
            backBar.fillAmount = hFraction;

            backBar.color = Color.green;

            lerpTimer += Time.deltaTime;

            float percentComplete = lerpTimer/ chipSpeed;
            percentComplete = percentComplete * percentComplete;

            frontBar.fillAmount = Mathf.Lerp(fillFront, backBar.fillAmount, percentComplete);
        }

        if (hasHealthText)
        {
            healthText.text = fill.ToString() + "/" + maxFill.ToString();
        }

    }


    public void FadeIn(float duration)
    {
        if (canvasGroup == null)
        {
            return;
        }

        if (isVisible)
        {
            return;
        }

        Fade(1f, duration, () =>
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        });

        isVisible = true;
    }

    public void FadeOut(float duration)
    {
        if (!isVisible)
        {
            return;
        }

        Fade(0f, duration, () =>
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        });

        isVisible = false;
    }
    private void Fade(float endValue, float duration, TweenCallback onEnd)
    {
        if (fadeTween != null)
        {
            fadeTween.Kill(false);
        }

        fadeTween = canvasGroup.DOFade(endValue, duration);
        fadeTween.onComplete += onEnd;

    }
}
