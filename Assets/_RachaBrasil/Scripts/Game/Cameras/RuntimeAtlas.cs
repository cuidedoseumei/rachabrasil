using System.Collections.Generic;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Junta muitos desenhos pequenos numa textura só (plateia, placas, pessoas), para a câmera
    /// desenhar tudo de uma vez em vez de uma chamada por objeto. Primeiro <see cref="Add"/> em
    /// tudo, depois <see cref="Build"/> monta as texturas e devolve os sprites.
    /// </summary>
    public sealed class RuntimeAtlas
    {
        /// <summary>Desenho maior que isto (em qualquer lado) ganha textura própria.</summary>
        public const int MaxItem = 600;

        private const int PageWidth = 2048;
        private const int MaxPageHeight = 2048;
        // Margem transparente em volta de cada desenho: sem ela, a borda do vizinho vaza na tela.
        private const int Pad = 2;

        private sealed class Item
        {
            public PixelCanvas canvas;
            public Vector2 pivot;
            public float ppu;
            public int page;
            public int x;
            public int y;
        }

        private sealed class Page
        {
            public int shelfX;
            public int shelfY;
            public int shelfHeight;
            public int height;
        }

        private readonly List<Item> items = new List<Item>();
        private readonly List<Page> pages = new List<Page>();

        public int Count
        {
            get { return items.Count; }
        }

        /// <summary>Guarda o desenho e devolve o número do sprite que <see cref="Build"/> vai criar.</summary>
        public int Add(PixelCanvas canvas, Vector2 pivot, float ppu)
        {
            canvas = SceneryArt.Trim(canvas, ref pivot);
            var item = new Item { canvas = canvas, pivot = pivot, ppu = ppu, page = -1 };
            if (canvas.Width <= MaxItem && canvas.Height <= MaxItem) Place(item);
            items.Add(item);
            return items.Count - 1;
        }

        private void Place(Item item)
        {
            int w = item.canvas.Width + Pad * 2;
            int h = item.canvas.Height + Pad * 2;
            for (int i = 0; i < pages.Count; i++)
            {
                if (TryPlace(pages[i], item, w, h))
                {
                    item.page = i;
                    return;
                }
            }

            pages.Add(new Page());
            item.page = pages.Count - 1;
            TryPlace(pages[item.page], item, w, h);
        }

        /// <summary>Prateleiras: enche a linha da esquerda para a direita e abre outra em cima.</summary>
        private static bool TryPlace(Page page, Item item, int w, int h)
        {
            if (page.shelfX + w > PageWidth)
            {
                page.shelfY += page.shelfHeight;
                page.shelfX = 0;
                page.shelfHeight = 0;
            }

            if (page.shelfY + h > MaxPageHeight) return false;
            item.x = page.shelfX + Pad;
            item.y = page.shelfY + Pad;
            page.shelfX += w;
            page.shelfHeight = Mathf.Max(page.shelfHeight, h);
            page.height = Mathf.Max(page.height, page.shelfY + page.shelfHeight);
            return true;
        }

        /// <summary>Cria as texturas e os sprites, na ordem em que foram adicionados.</summary>
        /// <param name="textures">Recebe as texturas criadas (para quem chamou destruir depois).</param>
        public Sprite[] Build(List<Texture2D> textures)
        {
            var sprites = new Sprite[items.Count];
            var pageTextures = new Texture2D[pages.Count];
            for (int p = 0; p < pages.Count; p++)
            {
                int height = Mathf.Max(4, pages[p].height);
                var canvas = new PixelCanvas(PageWidth, height);
                for (int i = 0; i < items.Count; i++)
                    if (items[i].page == p) SceneryArt.Blit(canvas, items[i].canvas, items[i].x, items[i].y);
                pageTextures[p] = Upload(canvas, "Cenário " + p);
                textures.Add(pageTextures[p]);
            }

            for (int i = 0; i < items.Count; i++)
            {
                Item item = items[i];
                Texture2D texture;
                Rect rect;
                if (item.page >= 0)
                {
                    texture = pageTextures[item.page];
                    rect = new Rect(item.x, item.y, item.canvas.Width, item.canvas.Height);
                }
                else
                {
                    texture = Upload(item.canvas, "Cenário grande " + i);
                    textures.Add(texture);
                    rect = new Rect(0f, 0f, item.canvas.Width, item.canvas.Height);
                }

                sprites[i] = Sprite.Create(texture, rect, item.pivot, item.ppu, 0u, SpriteMeshType.FullRect);
            }

            items.Clear();
            pages.Clear();
            return sprites;
        }

        private static Texture2D Upload(PixelCanvas canvas, string name)
        {
            var texture = new Texture2D(canvas.Width, canvas.Height, TextureFormat.RGBA32, false);
            texture.name = name;
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(canvas.Pixels);
            // Sem cópia na memória do processador depois de enviada (economiza memória no navegador).
            texture.Apply(false, true);
            return texture;
        }
    }
}
