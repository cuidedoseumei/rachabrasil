// Stubs mínimos de UnityEngine para compilar o núcleo do jogo fora do Unity.
// NÃO fazem parte do jogo: o Unity ignora tudo que está fora da pasta Assets.
using System;

namespace UnityEngine
{
    public class Object
    {
        public string name;
    }

    public partial struct Color
    {
        public float r, g, b, a;

        public Color(float r, float g, float b, float a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
    }

    public partial class Sprite : Object
    {
    }

    public class ScriptableObject : Object
    {
        public static T CreateInstance<T>() where T : ScriptableObject, new()
        {
            return new T();
        }
    }

    /// <summary>Faz o papel do JsonUtility do Unity (campos públicos, sem propriedades) com System.Text.Json.</summary>
    public static class JsonUtility
    {
        private static readonly System.Text.Json.JsonSerializerOptions Options = new System.Text.Json.JsonSerializerOptions
        {
            IncludeFields = true,
            IgnoreReadOnlyProperties = true,
            NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
        };

        public static string ToJson(object value, bool prettyPrint = false)
        {
            return System.Text.Json.JsonSerializer.Serialize(value, value.GetType(), Options);
        }

        public static T FromJson<T>(string json)
        {
            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<T>(json, Options);
            }
            catch (System.Text.Json.JsonException exception)
            {
                // O JsonUtility de verdade lança ArgumentException para JSON inválido.
                throw new ArgumentException("JSON parse error: " + exception.Message);
            }
        }
    }

    public static class Resources
    {
        public static T Load<T>(string path) where T : Object
        {
            return null;
        }
    }

    public static partial class Mathf
    {
        public const float PI = (float)Math.PI;

        public static float Abs(float v) { return Math.Abs(v); }
        public static float Min(float a, float b) { return a < b ? a : b; }
        public static float Max(float a, float b) { return a > b ? a : b; }
        public static int Max(int a, int b) { return a > b ? a : b; }
        public static int Min(int a, int b) { return a < b ? a : b; }
        public static float Pow(float a, float b) { return (float)Math.Pow(a, b); }
        public static float Exp(float a) { return (float)Math.Exp(a); }
        public static float Sqrt(float a) { return (float)Math.Sqrt(a); }
        public static float Round(float a) { return (float)Math.Round(a, MidpointRounding.ToEven); }
        public static float Ceil(float a) { return (float)Math.Ceiling(a); }
        public static float Floor(float a) { return (float)Math.Floor(a); }
        public static int RoundToInt(float a) { return (int)Math.Round(a, MidpointRounding.ToEven); }
        public static int FloorToInt(float a) { return (int)Math.Floor(a); }
        public static int CeilToInt(float a) { return (int)Math.Ceiling(a); }

        public static float Clamp(float v, float min, float max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        public static int Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        public static float Clamp01(float v)
        {
            if (v < 0f) return 0f;
            if (v > 1f) return 1f;
            return v;
        }

        public static float LerpUnclamped(float a, float b, float t) { return a + (b - a) * t; }
        public static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * Clamp01(t);
        }

        public static float InverseLerp(float a, float b, float v)
        {
            if (a != b) return Clamp01((v - a) / (b - a));
            return 0f;
        }

        public static float MoveTowards(float current, float target, float maxDelta)
        {
            if (Math.Abs(target - current) <= maxDelta) return target;
            return current + Math.Sign(target - current) * maxDelta;
        }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string fileName { get; set; }
        public string menuName { get; set; }
        public int order { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public sealed class HeaderAttribute : Attribute
    {
        public HeaderAttribute(string header) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TooltipAttribute : Attribute
    {
        public TooltipAttribute(string tooltip) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class RangeAttribute : Attribute
    {
        public RangeAttribute(float min, float max) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TextAreaAttribute : Attribute
    {
        public TextAreaAttribute() { }
        public TextAreaAttribute(int minLines, int maxLines) { }
    }
}
