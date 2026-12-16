// Stubs de UnityEngine que a camada de arte (Assets/_RachaBrasil/Scripts/Game/Art) usa além dos
// do núcleo (Tools/BalanceSim/UnityStubs.cs). NÃO fazem parte do jogo.
using System;

namespace UnityEngine
{
    public struct Color32
    {
        public byte r, g, b, a;

        public Color32(byte r, byte g, byte b, byte a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
    }

    public struct Vector2
    {
        public float x, y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    public struct Vector3
    {
        public float x, y, z;

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }

    public struct Bounds
    {
        public Vector3 size;
    }

    public struct Rect
    {
        public float x, y, width, height;

        public Rect(float x, float y, float width, float height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }
    }

    public enum TextureFormat { RGBA32 }
    public enum FilterMode { Point, Bilinear }
    public enum TextureWrapMode { Repeat, Clamp }
    public enum SpriteMeshType { FullRect, Tight }

    public class Texture2D : Object
    {
        public readonly int width;
        public readonly int height;
        public FilterMode filterMode;
        public TextureWrapMode wrapMode;
        public Color32[] pixels;

        public Texture2D(int width, int height, TextureFormat format, bool mipChain)
        {
            this.width = width;
            this.height = height;
        }

        public void SetPixels32(Color32[] colors) { pixels = (Color32[])colors.Clone(); }
        public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }
    }

    public partial class Sprite
    {
        public Texture2D texture;
        public Vector2 normalizedPivot;
        public float pixelsPerUnit;

        public Bounds bounds
        {
            get
            {
                return new Bounds
                {
                    size = new Vector3(texture.width / pixelsPerUnit, texture.height / pixelsPerUnit, 0f)
                };
            }
        }

        public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude,
            SpriteMeshType meshType)
        {
            return new Sprite { texture = texture, normalizedPivot = pivot, pixelsPerUnit = pixelsPerUnit };
        }
    }

    public static partial class Mathf
    {
        public static float Sin(float a) { return (float)Math.Sin(a); }
        public static float Cos(float a) { return (float)Math.Cos(a); }
        public static float Atan2(float y, float x) { return (float)Math.Atan2(y, x); }
        public static int Abs(int v) { return Math.Abs(v); }
        public static float Repeat(float t, float length) { return Clamp(t - (float)Math.Floor(t / length) * length, 0f, length); }
    }
}
