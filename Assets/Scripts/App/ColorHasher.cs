using System;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public static class ColorHasher
{
    public static Color GetHashedColor(string input, Color baseColor)
    {
        // Простая хеш-функция
        int hash = 0;
        foreach (char c in input)
        {
            hash = (hash * 31 + c) % 10007;
        }

        // Генерируем предсказуемые вариации
        float variation = (hash % 100) / 100f; // 0-1

        // Создаем 3 вариации на основе хеша
        float rVariation = Mathf.Sin(variation * Mathf.PI) * 0.15f;
        float gVariation = Mathf.Cos(variation * 2 * Mathf.PI) * 0.1f;
        float bVariation = Mathf.Sin(variation * 3 * Mathf.PI) * 0.2f;

        Color result = baseColor + new Color(rVariation, gVariation, bVariation);

        // Ограничиваем значения 0-1
        result.r = Mathf.Clamp01(result.r);
        result.g = Mathf.Clamp01(result.g);
        result.b = Mathf.Clamp01(result.b);

        return result;
    }

    public static Color GetHashedColorDifferent(string input, Color baseColor)
    {
        if (string.IsNullOrEmpty(input)) return baseColor;

        int hash = 0;
        foreach (char c in input)
        {
            hash = (hash * 89 + c) % 100007;
        }

        var rgb = new int[3] { (int)(baseColor.r * 255), (int)(baseColor.g * 255), (int)(baseColor.b * 255) };

        var min = rgb.Min();
        var max = rgb.Max();
        var isFirstMax = hash % 2 == 0;

        for (var i = 0; i < 3; i++)
        {
            if (i == hash % 3)
            {
                rgb[i] = hash % (max - min) + min;
            }
            else
            {
                rgb[i] = isFirstMax ? min : max;
                isFirstMax = !isFirstMax;
            }
        }

        return new Color(rgb[0] / 255f, rgb[1] / 255f, rgb[2] / 255f);
    }

    // Версия с фиксированной альфой
    public static Color GetHashedColor(string input, Color baseColor, float alpha)
    {
        Color color = GetHashedColor(input, baseColor);
        color.a = Mathf.Clamp01(alpha);
        return color;
    }
}