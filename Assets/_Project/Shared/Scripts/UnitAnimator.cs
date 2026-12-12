using UnityEngine;

namespace EcsWebinar.Shared
{
    // Один метод вместо строковых параметров Animator.
    public sealed class UnitAnimator : MonoBehaviour
    {
        // Контракт с Animator Controller: сборщик контроллера берёт значения отсюда.
        public const string SpeedParamName = "Speed";
        public const string RunRateParamName = "RunRate";
        public const float IdleWeight = 0f;
        public const float RunWeight = 1f;

        // Blend Tree шлёт события и от клипа с крошечным весом (юнит почти остановился) —
        // приёмники событий считают шаг, только когда бег действительно преобладает.
        public const float MinEventClipWeight = 0.5f;

        private const float NormalRate = 1f;          // клип играет с родной скоростью
        private const float MovingThreshold = 0.01f;  // м/с: медленнее — считаем, что стоит

        private static readonly int SpeedParam = Animator.StringToHash(SpeedParamName);
        private static readonly int RunRateParam = Animator.StringToHash(RunRateParamName);

        [SerializeField] private Animator animator;
        [SerializeField] private AnimationClip runClip;
        [SerializeField] private float dampTime = 0.1f;

        private float clipSpeed;
        private float runRate = NormalRate;

        private void Awake()
        {
            // С какой скоростью «бежит» сам клип: root motion клипа в масштабе этого скелета, м/с.
            clipSpeed = runClip.averageSpeed.magnitude * animator.humanScale;
        }

        // Темп клипа = скорость юнита / скорость клипа, иначе ноги скользят по земле.
        public void SetSpeed(float metersPerSecond)
        {
            var moving = metersPerSecond > MovingThreshold;
            if (moving)
            {
                runRate = metersPerSecond / clipSpeed;
            }

            animator.SetFloat(SpeedParam, moving ? RunWeight : IdleWeight, dampTime, Time.deltaTime);
            var runWeight = animator.GetFloat(SpeedParam);
            animator.SetFloat(RunRateParam, Mathf.Lerp(NormalRate, runRate, runWeight));
        }
    }
}
