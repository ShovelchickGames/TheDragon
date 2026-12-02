// 261130_code
// 261130_documentation

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheDragon;

/// <summary>
/// Draws rectangles with rounded corners: straight strips, joined by quarter circles made at the size
/// they appear on screen so that their edges stay smooth.
/// </summary>
/// <param name="device">The graphics device to draw with.</param>
internal sealed class RoundedShapes(GraphicsDevice device) : IDisposable
{
    // Corner images by their radius and line width in screen pixels; a width of the radius is solid.
    private readonly Dictionary<(int Radius, int Width), Texture2D> _corners = [];
    private Texture2D? _pixel;
    // Dashed outline images by their shape in screen pixels, with when each was last drawn.
    private readonly Dictionary<(int Width, int Height, int Radius, int Line, float Dash, float Gap), (Texture2D Image, long Used)> _dashed = [];
    private readonly Dictionary<string, (Texture2D Image, long Used)> _rings = [];
    private readonly Dictionary<string, (Texture2D Image, long Used)> _bands = [];
    private Vector2 _offset;

    /// <summary>Screen pixels per drawing unit.</summary>
    public float PixelScale { get; set; } = 1;

    /// <summary>Says where the sprite batch puts things on the screen, so dashed lines can sit on whole pixels.</summary>
    /// <param name="transform">The matrix the sprite batch is begun with; it must only scale and move.</param>
    public void SetTransform(Matrix transform)
    {
        PixelScale = transform.M11;
        _offset = new Vector2(transform.M41, transform.M42);
    }

    /// <summary>Draws a filled rounded rectangle.</summary>
    /// <param name="sprites">A sprite batch that has begun.</param>
    /// <param name="area">The rectangle.</param>
    /// <param name="radius">The corner radius.</param>
    /// <param name="color">The fill colour.</param>
    public void Fill(SpriteBatch sprites, Rectangle area, int radius, Color color)
    {
        radius = Math.Clamp(radius, 0, Math.Min(area.Width, area.Height) / 2);
        Strip(sprites, new Rectangle(area.X + radius, area.Y, area.Width - 2 * radius, area.Height), color);
        Strip(sprites, new Rectangle(area.X, area.Y + radius, radius, area.Height - 2 * radius), color);
        Strip(sprites, new Rectangle(area.Right - radius, area.Y + radius, radius, area.Height - 2 * radius), color);
        Corners(sprites, area, radius, radius, color);
    }

    /// <summary>Draws the border of a rounded rectangle, inside its edges.</summary>
    /// <param name="sprites">A sprite batch that has begun.</param>
    /// <param name="area">The rectangle.</param>
    /// <param name="radius">The corner radius of the outer edge.</param>
    /// <param name="width">The border thickness.</param>
    /// <param name="color">The border colour.</param>
    public void Outline(SpriteBatch sprites, Rectangle area, int radius, int width, Color color)
    {
        // A corner is at least as large as the border is thick, so the straight parts do not overlap.
        radius = Math.Clamp(Math.Max(radius, width), 0, Math.Min(area.Width, area.Height) / 2);
        int across = area.Width - 2 * radius;
        int down = area.Height - 2 * radius;
        Strip(sprites, new Rectangle(area.X + radius, area.Y, across, width), color);
        Strip(sprites, new Rectangle(area.X + radius, area.Bottom - width, across, width), color);
        Strip(sprites, new Rectangle(area.X, area.Y + radius, width, down), color);
        Strip(sprites, new Rectangle(area.Right - width, area.Y + radius, width, down), color);
        Corners(sprites, area, radius, width, color);
    }

    /// <summary>
    /// Draws a dashed outline of a rounded rectangle, inside its edges, as a line a set number of screen
    /// pixels thick. It is drawn at the size it has on screen, on whole pixels, so it stays crisp.
    /// </summary>
    /// <param name="sprites">A sprite batch that has begun.</param>
    /// <param name="area">The rectangle.</param>
    /// <param name="radius">The corner radius of the outer edge, in drawing units.</param>
    /// <param name="line">The line thickness in screen pixels.</param>
    /// <param name="dash">The length of a dash in screen pixels.</param>
    /// <param name="gap">The space between dashes in screen pixels.</param>
    /// <param name="color">The colour.</param>
    public void DashedOutline(SpriteBatch sprites, Rectangle area, int radius, int line, float dash, float gap,
        Color color)
    {
        Vector2 corner = new Vector2(area.X, area.Y) * PixelScale + _offset;
        var origin = new Point((int)MathF.Round(corner.X), (int)MathF.Round(corner.Y));
        Vector2 far = new Vector2(area.Right, area.Bottom) * PixelScale + _offset;
        int width = Math.Max(1, (int)MathF.Round(far.X) - origin.X);
        int height = Math.Max(1, (int)MathF.Round(far.Y) - origin.Y);
        int pixels = (int)MathF.Round(radius * PixelScale);
        var key = (width, height, pixels, Math.Max(1, line), dash, gap);
        long now = Environment.TickCount64;
        if (!_dashed.TryGetValue(key, out var entry))
        {
            if (_dashed.Count >= 8)
            {
                foreach (var old in _dashed.Where(pair => now - pair.Value.Used > 3000).Select(pair => pair.Key).ToList())
                {
                    _dashed[old].Image.Dispose();
                    _dashed.Remove(old);
                }
            }

            entry = (MakeDashed(width, height, pixels, key.Item4, dash, gap), now);
        }

        _dashed[key] = (entry.Image, now);
        // Back to drawing units; the image is one image pixel to a screen pixel.
        sprites.Draw(entry.Image, (new Vector2(origin.X, origin.Y) - _offset) / PixelScale, null, color, 0,
            Vector2.Zero, 1 / PixelScale, SpriteEffects.None, 0);
    }

    /// <summary>
    /// Makes the image of a dashed outline by laying dashes along the rounded rectangle's middle line. The
    /// dashes are spaced so that a whole number of them fits round the edge, with one centred on the top.
    /// </summary>
    private Texture2D MakeDashed(int width, int height, int radius, int line, float dash, float gap)
    {
        float half = line / 2f;
        float r = Math.Clamp(radius - half, 0, Math.Min(width, height) / 2f - half);
        float left = half, top = half, right = width - half, bottom = height - half;
        float straightX = right - left - 2 * r;
        float straightY = bottom - top - 2 * r;
        float arc = MathF.PI / 2 * r;
        float length = 2 * straightX + 2 * straightY + 4 * arc;
        int count = Math.Max(1, (int)MathF.Round(length / (dash + gap)));
        float period = length / count;
        float on = Math.Min(period, period * dash / (dash + gap));

        var cover = new float[width * height];
        const float step = 0.25f;
        for (float d = 0; d < length; d += step)
        {
            // The dash pattern starts with a dash centred on the middle of the top edge.
            float t = d + straightX / 2;
            float into = (d + on / 2) % period;
            if (into > on && into < period)
                continue;

            Vector2 at = PointOn(t % length, left, top, r, straightX, straightY, arc);
            int x0 = (int)MathF.Floor(at.X - half - 1), x1 = (int)MathF.Ceiling(at.X + half + 1);
            int y0 = (int)MathF.Floor(at.Y - half - 1), y1 = (int)MathF.Ceiling(at.Y + half + 1);
            for (int y = Math.Max(0, y0); y < Math.Min(height, y1); y++)
            {
                for (int x = Math.Max(0, x0); x < Math.Min(width, x1); x++)
                {
                    float c = Math.Clamp(half + 0.5f - Vector2.Distance(at, new Vector2(x + 0.5f, y + 0.5f)), 0, 1);
                    if (c > cover[y * width + x])
                        cover[y * width + x] = c;
                }
            }
        }

        var pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.White * cover[i];
        var image = new Texture2D(device, width, height);
        image.SetData(pixels);
        return image;
    }

    /// <summary>
    /// A point a distance along a rounded rectangle's middle line, going clockwise from the top edge's left end.
    /// </summary>
    private static Vector2 PointOn(float distance, float left, float top, float r, float across, float down, float arc)
    {
        float right = left + 2 * r + across;
        float bottom = top + 2 * r + down;
        if (distance < across)
            return new Vector2(left + r + distance, top);
        distance -= across;
        if (distance < arc)
            return Arc(right - r, top + r, -MathF.PI / 2 + distance / MathF.Max(r, 1e-4f), r);
        distance -= arc;
        if (distance < down)
            return new Vector2(right, top + r + distance);
        distance -= down;
        if (distance < arc)
            return Arc(right - r, bottom - r, distance / MathF.Max(r, 1e-4f), r);
        distance -= arc;
        if (distance < across)
            return new Vector2(right - r - distance, bottom);
        distance -= across;
        if (distance < arc)
            return Arc(left + r, bottom - r, MathF.PI / 2 + distance / MathF.Max(r, 1e-4f), r);
        distance -= arc;
        if (distance < down)
            return new Vector2(left, bottom - r - distance);
        distance -= down;
        return Arc(left + r, top + r, MathF.PI + distance / MathF.Max(r, 1e-4f), r);

        static Vector2 Arc(float cx, float cy, float angle, float radius) =>
            new(cx + MathF.Cos(angle) * radius, cy + MathF.Sin(angle) * radius);
    }

    /// <summary>
    /// Draws a ring of colours round a square area, then a thin ring outside that. The colours take equal arcs,
    /// the first starting at the top and going clockwise, and are smeared into each other where they meet.
    /// It is made at the size it has on screen, on whole pixels, so its edges are smooth.
    /// </summary>
    /// <param name="sprites">A sprite batch that has begun.</param>
    /// <param name="inner">The square the rings go round.</param>
    /// <param name="width">The coloured ring's thickness in drawing units.</param>
    /// <param name="outerWidth">The outer ring's thickness in drawing units.</param>
    /// <param name="outerColor">The outer ring's colour.</param>
    /// <param name="colors">The colours of the ring; none draws only the outer ring.</param>
    /// <param name="blend">How much of an arc is smeared into the next, as a part of 1.</param>
    public void ColorRing(SpriteBatch sprites, Rectangle inner, int width, int outerWidth, Color outerColor,
        Color[] colors, float blend)
    {
        Rectangle area = inner;
        area.Inflate(width + outerWidth, width + outerWidth);
        Vector2 corner = new Vector2(area.X, area.Y) * PixelScale + _offset;
        var origin = new Point((int)MathF.Round(corner.X), (int)MathF.Round(corner.Y));
        int size = Math.Max(1, (int)MathF.Round(area.Width * PixelScale));
        float line = width * PixelScale;
        float outer = outerWidth * PixelScale;
        string key = $"ring|{size}|{line:F2}|{outer:F2}|{blend:F3}|{outerColor.PackedValue}|"
            + string.Join(',', colors.Select(color => color.PackedValue));
        long now = Environment.TickCount64;
        if (!_rings.TryGetValue(key, out var entry))
        {
            if (_rings.Count >= 8)
            {
                foreach (string old in _rings.Where(pair => now - pair.Value.Used > 3000).Select(pair => pair.Key).ToList())
                {
                    _rings[old].Image.Dispose();
                    _rings.Remove(old);
                }
            }

            entry = (MakeRing(size, line, outer, outerColor, colors, blend), now);
        }

        _rings[key] = (entry.Image, now);
        sprites.Draw(entry.Image, (new Vector2(origin.X, origin.Y) - _offset) / PixelScale, null, Color.White, 0,
            Vector2.Zero, 1 / PixelScale, SpriteEffects.None, 0);
    }

    /// <summary>Makes the image of the rings, one pixel at a time.</summary>
    private Texture2D MakeRing(int size, float line, float outer, Color outerColor, Color[] colors, float blend)
    {
        float radius = size / 2f;
        float outerStart = radius - outer;
        float lineStart = outerStart - line;
        float halfBlend = Math.Clamp(blend, 0, 1) / 2;
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - radius;
                float dy = y + 0.5f - radius;
                float distance = MathF.Sqrt(dx * dx + dy * dy);
                float whiteCover = Band(distance, outerStart, radius);
                float colorCover = colors.Length == 0 ? 0 : Band(distance, lineStart, outerStart);
                if (whiteCover + colorCover <= 0)
                    continue;

                Vector3 rgb = outerColor.ToVector3() * whiteCover;
                if (colorCover > 0)
                {
                    // Clockwise from the top, as a part of the whole turn.
                    float turn = (MathF.Atan2(dy, dx) + MathF.PI / 2) / (2 * MathF.PI);
                    turn -= MathF.Floor(turn);
                    rgb += ColorAt(colors, turn, halfBlend).ToVector3() * colorCover;
                }

                float alpha = Math.Min(1, whiteCover + colorCover);
                pixels[y * size + x] = new Color(rgb.X, rgb.Y, rgb.Z, alpha);
            }
        }

        var image = new Texture2D(device, size, size);
        image.SetData(pixels);
        return image;

        // How much of a pixel at this distance is inside the band.
        static float Band(float distance, float from, float to) =>
            Math.Clamp(distance - from + 0.5f, 0, 1) * Math.Clamp(to - distance + 0.5f, 0, 1);
    }

    /// <summary>The ring's colour a part of the way round, smearing the colours that meet.</summary>
    private static Color ColorAt(Color[] colors, float turn, float halfBlend)
    {
        int count = colors.Length;
        float place = turn * count;
        int index = Math.Min(count - 1, (int)place);
        float into = place - index;
        if (count == 1 || halfBlend <= 0)
            return colors[index];

        // Near an edge between two arcs, the neighbour's colour fades in, reaching half at the edge itself.
        if (into < halfBlend)
            return Mix(colors[(index + count - 1) % count], colors[index], 0.5f + 0.5f * into / halfBlend);
        if (1 - into < halfBlend)
            return Mix(colors[(index + 1) % count], colors[index], 0.5f + 0.5f * (1 - into) / halfBlend);
        return colors[index];

        static Color Mix(Color from, Color to, float amount)
        {
            float smooth = amount * amount * (3 - 2 * amount);
            return Color.Lerp(from, to, smooth);
        }
    }

    /// <summary>
    /// Draws a band that curves with a circle, centred at the top of it, with rounded ends and a border: the
    /// shape of a ring's middle line made thick. It is made at the size it has on screen, on whole pixels.
    /// </summary>
    /// <param name="sprites">A sprite batch that has begun.</param>
    /// <param name="centre">The circle's centre in drawing units.</param>
    /// <param name="radius">The radius of the band's middle line.</param>
    /// <param name="thickness">How thick the band is, across the ring.</param>
    /// <param name="length">How long the band is from tip to tip, along the ring.</param>
    /// <param name="borderWidth">The border's thickness inside the edge.</param>
    /// <param name="fill">The band's colour.</param>
    /// <param name="border">The border's colour.</param>
    public void ArcBand(SpriteBatch sprites, Vector2 centre, float radius, float thickness, float length,
        int borderWidth, Color fill, Color border)
    {
        Vector2 screen = centre * PixelScale + _offset;
        var middle = new Vector2(MathF.Round(screen.X), MathF.Round(screen.Y));
        float r = radius * PixelScale;
        float t = thickness * PixelScale;
        float line = borderWidth * PixelScale;
        // Half the angle the middle line spans, between the centres of the two rounded ends.
        float half = Math.Min(MathF.PI / 2, (length - thickness) / 2 * PixelScale / r);
        string key = $"band|{r:F2}|{t:F2}|{line:F2}|{half:F4}|{fill.PackedValue}|{border.PackedValue}";
        long now = Environment.TickCount64;
        if (!_bands.TryGetValue(key, out var entry))
        {
            if (_bands.Count >= 8)
            {
                foreach (string old in _bands.Where(pair => now - pair.Value.Used > 3000).Select(pair => pair.Key).ToList())
                {
                    _bands[old].Image.Dispose();
                    _bands.Remove(old);
                }
            }

            entry = (MakeBand(r, t, line, half, fill, border), now);
        }

        _bands[key] = (entry.Image, now);
        // The image's top left is this far from the circle's centre, in screen pixels.
        var corner = new Vector2(middle.X - BandLeft(r, t, half), middle.Y - r - t / 2 - 2);
        corner = new Vector2(MathF.Round(corner.X), MathF.Round(corner.Y));
        sprites.Draw(entry.Image, (corner - _offset) / PixelScale, null, Color.White, 0, Vector2.Zero,
            1 / PixelScale, SpriteEffects.None, 0);
    }

    /// <summary>How far left of the circle's centre a band's image reaches, in whole pixels.</summary>
    private static float BandLeft(float r, float t, float half) =>
        MathF.Ceiling(r * MathF.Sin(half) + t / 2 + 2);

    /// <summary>Makes a band's image, with the circle's centre at a whole pixel offset from its edges.</summary>
    private Texture2D MakeBand(float r, float t, float line, float half, Color fill, Color border)
    {
        int left = (int)BandLeft(r, t, half);
        int width = 2 * left;
        int top = (int)MathF.Ceiling(r + t / 2 + 2);
        int bottom = (int)MathF.Ceiling(-r * MathF.Cos(half) + t / 2 + 2);
        int height = Math.Max(1, top + Math.Max(0, bottom));
        var pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Position from the circle's centre, with y up the page.
                float dx = x + 0.5f - left;
                float dy = y + 0.5f - top;
                float angle = Math.Clamp(MathF.Atan2(dx, -dy), -half, half);
                float nearestX = r * MathF.Sin(angle);
                float nearestY = -r * MathF.Cos(angle);
                float distance = MathF.Sqrt((dx - nearestX) * (dx - nearestX) + (dy - nearestY) * (dy - nearestY));
                float outer = Math.Clamp(t / 2 - distance + 0.5f, 0, 1);
                if (outer <= 0)
                    continue;

                float inner = Math.Clamp(t / 2 - line - distance + 0.5f, 0, 1);
                Vector3 rgb = fill.ToVector3() * inner + border.ToVector3() * (outer - inner);
                pixels[y * width + x] = new Color(rgb.X, rgb.Y, rgb.Z, outer);
            }
        }

        var image = new Texture2D(device, width, height);
        image.SetData(pixels);
        return image;
    }

    /// <summary>Draws a plain rectangle, skipping an empty one.</summary>
    /// <param name="sprites">A sprite batch that has begun.</param>
    /// <param name="area">The rectangle.</param>
    /// <param name="color">The fill colour.</param>
    private void Strip(SpriteBatch sprites, Rectangle area, Color color)
    {
        if (area.Width <= 0 || area.Height <= 0)
            return;

        if (_pixel is null)
        {
            _pixel = new Texture2D(device, 1, 1);
            _pixel.SetData([Color.White]);
        }

        sprites.Draw(_pixel, area, color);
    }

    /// <summary>Draws the four corners from one quarter circle, mirrored as needed.</summary>
    /// <param name="sprites">A sprite batch that has begun.</param>
    /// <param name="area">The rounded rectangle.</param>
    /// <param name="radius">The corner radius.</param>
    /// <param name="width">The line width; the radius itself gives a solid corner.</param>
    /// <param name="color">The colour.</param>
    private void Corners(SpriteBatch sprites, Rectangle area, int radius, int width, Color color)
    {
        if (radius <= 0)
            return;

        int pixels = Math.Max(1, (int)MathF.Round(radius * PixelScale));
        int line = Math.Clamp((int)MathF.Round(width * PixelScale), 1, pixels);
        Texture2D corner = Corner(pixels, line);
        var size = new Point(radius, radius);
        Draw(area.Left, area.Top, SpriteEffects.None);
        Draw(area.Right - radius, area.Top, SpriteEffects.FlipHorizontally);
        Draw(area.Left, area.Bottom - radius, SpriteEffects.FlipVertically);
        Draw(area.Right - radius, area.Bottom - radius,
            SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically);

        void Draw(int x, int y, SpriteEffects flip) => sprites.Draw(
            corner, new Rectangle(new Point(x, y), size), null, color, 0, Vector2.Zero, flip, 0);
    }

    /// <summary>Gets the top left quarter of a circle or ring, making it the first time.</summary>
    /// <param name="radius">The outer radius in screen pixels.</param>
    /// <param name="width">The line width in screen pixels.</param>
    /// <returns>The image, which this object disposes.</returns>
    private Texture2D Corner(int radius, int width)
    {
        if (_corners.TryGetValue((radius, width), out Texture2D? texture))
            return texture;

        var pixels = new Color[radius * radius];
        for (int y = 0; y < radius; y++)
        {
            for (int x = 0; x < radius; x++)
            {
                // How much of the pixel is inside the outer circle and outside the inner one.
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius));
                float cover = Math.Clamp(radius - distance + 0.5f, 0, 1);
                if (width < radius)
                    cover *= Math.Clamp(distance - (radius - width) + 0.5f, 0, 1);
                pixels[y * radius + x] = Color.White * cover;
            }
        }

        texture = new Texture2D(device, radius, radius);
        texture.SetData(pixels);
        _corners.Add((radius, width), texture);
        return texture;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _pixel?.Dispose();
        foreach (var entry in _dashed.Values)
            entry.Image.Dispose();
        _dashed.Clear();
        foreach (var entry in _rings.Values)
            entry.Image.Dispose();
        _rings.Clear();
        foreach (var entry in _bands.Values)
            entry.Image.Dispose();
        _bands.Clear();
        foreach (Texture2D texture in _corners.Values)
            texture.Dispose();
        _corners.Clear();
    }
}
