using UnityEngine;

public static class NumberFormatter
{
    public static string Format(double number)
    {
        if (number >= 1_000_000_000_000)
            return (number / 1_000_000_000_000d).ToString("0.##") + "T";

        if (number >= 1_000_000_000)
            return (number / 1_000_000_000d).ToString("0.##") + "B";

        if (number >= 1_000_000)
            return (number / 1_000_000d).ToString("0.##") + "M";

        if (number >= 1_000)
            return (number / 1_000d).ToString("0.##") + "K";

        return number.ToString("0");
    }
}