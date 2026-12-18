using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ScatterWheelView : MonoBehaviour
{
    private const int SliceCount = 8;
    private const float SliceAngle = 360f / SliceCount;
    private const float PrizePulseMinAlpha = 0.60f;

    [SerializeField] private RectTransform spinArea;
    [SerializeField] private RectTransform pointer;
    [SerializeField, Tooltip("Wedge artwork in wheelIndex order. Wheel 1 is index 0.")]
    private GameObject[] wheelNumberImages;
    [SerializeField] private GameObject segmentLabelGroup;
    [SerializeField, Tooltip("Live wedge labels in clockwise order, starting at the top.")]
    private TMP_Text[] segmentLabels;
    [SerializeField] private RectTransform prizeStart;
    [SerializeField] private TMP_Text prizeText;

    private Tween prizePulse;

    internal bool CanShow(ServerScatterWheelSpin spin)
    {
        return spin != null && spinArea != null && pointer != null && prizeStart != null && prizeText != null &&
               wheelNumberImages != null && spin.wheelIndex >= 0 && spin.wheelIndex < wheelNumberImages.Length &&
               wheelNumberImages[spin.wheelIndex] != null && spin.sliceIndex >= 0 && spin.sliceIndex < SliceCount;
    }

    internal Sequence CreateSpin(ServerScatterWheelSpin spin, IReadOnlyList<double> segments, float revealTime,
        float slowdownStartTime, float stopTime, int extraTurns, float fadeDuration, float prizeTravelDuration,
        float prizePulseDuration)
    {
        GameObject numbersToReveal = PrepareNumbers(spin.wheelIndex, segments);

        var canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = fadeDuration > 0f ? 0f : 1f;
        spinArea.localRotation = Quaternion.identity;
        prizeText.gameObject.SetActive(false);
        SpriteNumberText.Set(prizeText, spin.WedgeValue.ToString("0.###", CultureInfo.InvariantCulture));
        prizeText.rectTransform.position = prizeStart.position;
        Vector3 prizeCenter = prizeText.transform.parent.InverseTransformPoint(spinArea.position);

        float slowdownDuration = stopTime - slowdownStartTime;
        float effectiveDuration = slowdownStartTime + slowdownDuration * 0.5f;
        float sliceAngle = 90f - spin.sliceIndex * SliceAngle;
        float stopAngle = WheelSpinController.CalculateStopRotation(spinArea, pointer, sliceAngle);
        float finalAngle = -Mathf.Repeat(-stopAngle, 360f) - extraTurns * 360f;
        if (Mathf.Approximately(finalAngle, 0f)) finalAngle = -360f;

        var sequence = DOTween.Sequence();
        // Coast through the reveal and grow phases, then slow to zero.
        sequence.Append(DOVirtual.Float(0f, finalAngle, stopTime, SetRotation)
            .SetEase((time, duration, overshoot, period) =>
            {
                float slowingTime = Mathf.Max(0f, time - slowdownStartTime);
                return (time - slowingTime * slowingTime / (2f * slowdownDuration)) / effectiveDuration;
            }));
        sequence.InsertCallback(revealTime, () => numbersToReveal.SetActive(true));
        sequence.AppendCallback(() =>
        {
            SetRotation(stopAngle);
            prizeText.gameObject.SetActive(true);
        });
        sequence.Append(prizeText.rectTransform.DOLocalMove(prizeCenter, prizeTravelDuration).SetEase(Ease.OutQuad));
        if (prizePulseDuration > 0f)
        {
            sequence.AppendCallback(() =>
                prizePulse = prizeText.DOFade(PrizePulseMinAlpha, prizePulseDuration).SetLoops(-1, LoopType.Yoyo));
        }
        if (fadeDuration > 0f)
        {
            sequence.Insert(0f, canvasGroup.DOFade(1f, Mathf.Min(fadeDuration, stopTime)));
        }
        return sequence;
    }

    private GameObject PrepareNumbers(int wheelIndex, IReadOnlyList<double> segments)
    {
        foreach (var numbers in wheelNumberImages)
        {
            if (numbers != null) numbers.SetActive(false);
        }

        GameObject fallback = wheelNumberImages[wheelIndex];
        if (segmentLabelGroup == null) return fallback;

        segmentLabelGroup.SetActive(false);
        if (segments?.Count != SliceCount || segmentLabels?.Length != SliceCount) return fallback;

        for (int index = 0; index < SliceCount; index++)
        {
            var label = segmentLabels[index];
            double value = segments[index];
            if (label == null || double.IsNaN(value) || double.IsInfinity(value) || value < 0) return fallback;

            SpriteNumberText.Set(label, value.ToString("0.################", CultureInfo.InvariantCulture));
        }

        return segmentLabelGroup;
    }

    private void SetRotation(float angle)
    {
        spinArea.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    internal void FinishPrizePulse()
    {
        prizePulse?.Kill();
        prizePulse = null;
        Color color = prizeText.color;
        color.a = 1f;
        prizeText.color = color;
    }

    private void OnDestroy()
    {
        prizePulse?.Kill();
    }
}
