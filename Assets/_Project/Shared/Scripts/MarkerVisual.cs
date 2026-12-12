using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

namespace EcsWebinar.Shared
{
    public sealed class MarkerVisual : MonoBehaviour
    {
        private const int InfiniteLoops = -1;

        [SerializeField] private SpriteRenderer target;

        [Header("Пульсация")]
        [SerializeField, Min(0f)] 
        private float minScale = 0.85f;
        
        [SerializeField, Min(0f)] 
        private float maxScale = 1.1f;
        
        [SerializeField, Range(0f, 1f)]
        private float minAlpha = 0.8f;
        
        [SerializeField, Range(0f, 1f)] 
        private float maxAlpha = 1f;
        
        [Tooltip("Секунды от минимума до максимума")]
        [SerializeField, Min(0.01f)] 
        private float halfPeriod = 0.45f;
        
        [SerializeField] 
        private Ease ease = Ease.InOutSine;

        private MotionHandle scalePulse;
        private MotionHandle alphaPulse;

        // Новый показ перезапускает пульсацию: новый приказ заметен сразу.
        public void SetVisible(bool visible)
        {
            scalePulse.TryCancel();
            alphaPulse.TryCancel();
            target.enabled = visible;
            if (!visible)
                return;

            scalePulse = LMotion.Create(Vector2.one * minScale, Vector2.one * maxScale, halfPeriod)
                .WithEase(ease)
                .WithLoops(InfiniteLoops, LoopType.Yoyo)
                .BindToLocalScaleXY(target.transform)
                .AddTo(this);

            alphaPulse = LMotion.Create(maxAlpha, minAlpha, halfPeriod)
                .WithEase(ease)
                .WithLoops(InfiniteLoops, LoopType.Yoyo)
                .BindToColorA(target)
                .AddTo(this);
        }
    }
}
