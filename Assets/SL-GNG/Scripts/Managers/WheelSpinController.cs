using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using DG.Tweening;
using System;
using TMPro;
using UnityEngine.UI;

[Serializable]
public class WheelSegmentData
{
    public TextMeshProUGUI valueText;
    
    public int serverIndex = -1;
}

public class WheelSpinController : MonoBehaviour
{
    [Header("Wheel Configuration")]
    [SerializeField] private RectTransform wheelRect;
    [SerializeField] private RectTransform arrowRect;

    [Header("Segments (CLOCKWISE ORDER)")]
    [SerializeField] private List<WheelSegmentData> segments = new List<WheelSegmentData>();

    [Header("Angle Settings")]
    [Tooltip("Angle where segment[0] center is located. 90 = Top.")]
    [SerializeField] private float startOffsetAngle = 90f;

    [Tooltip("Fine-tune the landing position. Positive shifts clockwise.")]
    [SerializeField] private float alignmentOffset = 0f;

    [Header("Ultra Wheel Spin")]
    [SerializeField, Min(0.05f), Tooltip("Seconds per full turn while this Ultra Wheel is rolling at full speed.")]
    private float ultraSecondsPerTurn = 0.2875f;

    [SerializeField, Tooltip("Full-wheel sprite overlay played from landing until the wheel screen closes.")]
    private ImageAnimation ultraLandingAnimation;
    [SerializeField, Tooltip("Images that fade in and out together while the landing animation plays.")]
    private Image[] ultraLandingPulseImages = Array.Empty<Image>();
    [SerializeField, Range(0f, 1f), Tooltip("Fraction of the starting opacity. Lower makes the pulse stronger.")]
    private float ultraLandingPulseMinimumOpacity = 0.6f;
    [SerializeField, Min(0f), Tooltip("Seconds per fade. Lower pulses faster. Zero turns the pulse off.")]
    private float ultraLandingPulseFadeDuration = 0.35f;

    private float segmentAngle;
    private bool isSpinning;
    private int currentTargetIndex = -1;
    private Tween ultraWheelRotation;
    private Tween ultraLandingPulse;
    private bool ultraSpinActive;
    private Quaternion ultraWheelRestRotation;
    private float ultraTurnDuration;

    internal bool IsSpinning => isSpinning;
    internal List<WheelSegmentData> SegmentDataList => segments;

    private void Awake()
    {
        Initialize(segments.Count);
    }

    internal void Initialize(int segmentCount)
    {
        if (segmentCount <= 0) return;
        segmentAngle = 360f / segmentCount;
    }

    internal void ApplyUltraWheelPrizes(IReadOnlyList<double> prizes)
    {
        if (prizes == null || prizes.Count == 0 || prizes.Count > segments.Count)
        {
            throw new InvalidOperationException($"Invalid Ultra Wheel prize count for {name}.");
        }

        var labels = new string[prizes.Count];
        for (int i = 0; i < prizes.Count; i++)
        {
            double prize = prizes[i];
            if (prize < 0 || double.IsNaN(prize) || double.IsInfinity(prize))
            {
                throw new InvalidOperationException($"Invalid Ultra Wheel prize at index {i} for {name}.");
            }

            string digits = prize.ToString("0.################", CultureInfo.InvariantCulture);
            var label = new StringBuilder();
            foreach (char digit in digits)
            {
                if (label.Length != 0) label.Append('\n');
                int spriteIndex = digit == '.' ? 10 : digit - '0';
                label.Append("<sprite index=").Append(spriteIndex).Append('>');
            }

            labels[i] = label.ToString();
        }

        for (int visualIndex = 0; visualIndex < segments.Count; visualIndex++)
        {
            var segment = segments[visualIndex];
            if (segment?.valueText == null || segment.valueText.spriteAsset == null)
            {
                throw new InvalidOperationException($"Ultra Wheel wedge {visualIndex} has no sprite label on {name}.");
            }

            int prizeIndex = visualIndex % prizes.Count;
            segment.serverIndex = prizeIndex;
            segment.valueText.text = labels[prizeIndex];
        }
    }

    internal int FindUltraVisualSegment(int serverSliceIndex)
    {
        return segments.FindIndex(segment => segment.serverIndex == serverSliceIndex);
    }

    internal void StartUltraSpin()
    {
        if (isSpinning) return;

        ultraSpinActive = true;
        isSpinning = true;
        ultraWheelRestRotation = wheelRect.localRotation;
        currentTargetIndex = -1;
        ultraTurnDuration = Mathf.Max(0.05f, ultraSecondsPerTurn);
        float angle = wheelRect.localEulerAngles.z;
        ultraWheelRotation = wheelRect.DOLocalRotate(new Vector3(0f, 0f, angle - 360f),
                ultraTurnDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart);
    }

    internal void LandUltraSpin(int targetIndex, float slowdownSeconds, Action onComplete)
    {
        ultraWheelRotation?.Kill();
        currentTargetIndex = targetIndex;
        float targetAngle = GetTargetRotation(targetIndex);
        float startAngle = wheelRect.localEulerAngles.z;
        float distanceToTarget = Mathf.Repeat(startAngle - targetAngle, 360f);
        // Choose the nearest whole-turn path for an OutQuad ease starting at the rolling speed.
        float idealDistance = (360f / ultraTurnDuration) * slowdownSeconds * 0.5f;
        int turns = Mathf.Max(0, Mathf.RoundToInt((idealDistance - distanceToTarget) / 360f));
        float unwrappedTarget = startAngle - (distanceToTarget + turns * 360f);

        ultraWheelRotation = wheelRect.DOLocalRotate(new Vector3(0f, 0f, unwrappedTarget),
                slowdownSeconds, RotateMode.FastBeyond360)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                wheelRect.localRotation = Quaternion.Euler(0f, 0f, targetAngle);
                ultraWheelRotation = null;
                isSpinning = false;
                AudioManager.Instance?.PlayUltraWheelPrizeLand();
                if (ultraLandingAnimation != null && ultraLandingAnimation.textureArray?.Count > 0)
                {
                    ultraLandingAnimation.gameObject.SetActive(true);
                    ultraLandingAnimation.PlayAnimation();
                    StartLandingPulse();
                }
                onComplete?.Invoke();
            });
    }

    private void StartLandingPulse()
    {
        if (ultraLandingPulseImages == null || ultraLandingPulseImages.Length == 0 ||
            ultraLandingPulseFadeDuration <= 0f) return;

        var pulse = DOTween.Sequence();
        foreach (var image in ultraLandingPulseImages)
        {
            if (image == null) continue;
            pulse.Join(image.DOFade(image.color.a * ultraLandingPulseMinimumOpacity, ultraLandingPulseFadeDuration)
                .SetEase(Ease.InOutSine));
        }

        if (pulse.Duration() <= 0f)
        {
            pulse.Kill();
            return;
        }

        ultraLandingPulse = pulse.SetLoops(-1, LoopType.Yoyo);
    }

    internal void ResetUltraSpin()
    {
        if (!ultraSpinActive) return;

        ultraWheelRotation?.Kill();
        ultraWheelRotation = null;
        ultraSpinActive = false;
        isSpinning = false;
        currentTargetIndex = -1;
        if (ultraLandingAnimation != null) ultraLandingAnimation.gameObject.SetActive(false);
        ultraLandingPulse?.Rewind();
        ultraLandingPulse?.Kill();
        ultraLandingPulse = null;
        wheelRect.localRotation = ultraWheelRestRotation;
    }

    private void OnDisable()
    {
        ResetUltraSpin();
    }

    private float GetTargetRotation(int targetIndex)
    {
        float segmentOffset = targetIndex * segmentAngle + alignmentOffset;
        return CalculateStopRotation(wheelRect, arrowRect, startOffsetAngle - segmentOffset);
    }

    internal static float CalculateStopRotation(RectTransform wheel, RectTransform pointer, float sliceAngle)
    {
        Transform parent = wheel.parent;
        Vector3 worldDirection = (pointer.position - wheel.position).normalized;
        Vector3 localDirection = parent != null ? parent.InverseTransformDirection(worldDirection) : worldDirection;
        if (localDirection.sqrMagnitude < 0.1f) localDirection = Vector3.right;

        return Mathf.Atan2(localDirection.y, localDirection.x) * Mathf.Rad2Deg - sliceAngle;
    }



    private void OnDrawGizmos()
    {
        DrawWheelGizmos(false);
    }

    private void OnDrawGizmosSelected()
    {
        DrawWheelGizmos(true);
    }

    private void DrawWheelGizmos(bool selected)
    {
        if (wheelRect == null) return;
        
        int count = (segments != null && segments.Count > 0) ? segments.Count : 18; // Default to 18 if list is empty
        float angleStep = 360f / count;
        Vector3 center = wheelRect.position;
        
        // Calculate radius based on RectTransform size and scale
        float radius = (wheelRect.rect.width > 0) ? (wheelRect.rect.width * 0.5f * wheelRect.lossyScale.x) : 100f;

        Gizmos.color = selected ? Color.white : new Color(1, 1, 1, 0.2f);
        Gizmos.DrawWireSphere(center, radius * 0.05f);

        for (int i = 0; i < count; i++)
        {
            float angle = startOffsetAngle - (i * angleStep) - alignmentOffset;
            float rad = angle * Mathf.Deg2Rad;
            // Local direction
            Vector3 localDir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);
            // World direction
            Vector3 worldDir = wheelRect.rotation * localDir;
            
            if (selected)
            {
                if (currentTargetIndex != -1 && i == currentTargetIndex)
                    Gizmos.color = Color.magenta; // Winning segment
                else
                    Gizmos.color = (i == 0) ? Color.green : Color.red;

                Gizmos.DrawLine(center, center + worldDir * radius);
#if UNITY_EDITOR
                UnityEditor.Handles.Label(center + worldDir * radius * 1.05f, i.ToString());
#endif
            }
            else
            {
                Gizmos.color = new Color(1, 1, 1, 0.1f);
                Gizmos.DrawLine(center, center + worldDir * radius * 0.5f);
            }
        }

        if (arrowRect != null)
        {
            Gizmos.color = selected ? Color.yellow : new Color(1, 0.92f, 0.016f, 0.3f);
            Vector3 arrowPos = arrowRect.position;
            // Direction from wheel center to arrow (World Space for Gizmos)
            Vector3 worldWinningDir = (arrowPos - wheelRect.position).normalized;
            Vector3 endPos = wheelRect.position + worldWinningDir * radius;
            
            // Draw line from center to arrow position on edge
            Gizmos.DrawLine(wheelRect.position, endPos);
            
            if (selected)
            {
                // Draw arrow head
                float headSize = radius * 0.05f;
                Vector3 right = Vector3.Cross(worldWinningDir, Vector3.forward).normalized;
                Vector3 headLeft = endPos - worldWinningDir * headSize + right * headSize * 0.5f;
                Vector3 headRight = endPos - worldWinningDir * headSize - right * headSize * 0.5f;
                
                Gizmos.DrawLine(endPos, headLeft);
                Gizmos.DrawLine(endPos, headRight);
                Gizmos.DrawLine(headLeft, headRight);
            }
        }
    }
}
