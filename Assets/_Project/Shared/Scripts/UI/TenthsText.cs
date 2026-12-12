using TMPro;
using UnityEngine;

namespace EcsWebinar.Shared.UI
{
    internal static class TenthsText
    {
        public const int NotShown = -1;

        private const int TenthsPerUnit = 10;

        public static int ToTenths(float value)
        {
            return Mathf.RoundToInt(value * TenthsPerUnit);
        }

        public static void Set(TMP_Text text, string format, int tenths)
        {
            text.SetText(format, tenths / TenthsPerUnit, tenths % TenthsPerUnit);
        }
    }
}
