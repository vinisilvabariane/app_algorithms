using System.Drawing.Drawing2D;

namespace Algoritimos.Controls;

/// <summary>
/// Lightweight scatter/line plot of an array's values by position.
/// Downsamples with a min/max envelope per pixel column so 100k-element
/// arrays still render in a single frame.
/// </summary>
public sealed class SortChartControl : Control
{
    private static readonly Color LineColor = Color.FromArgb(79, 70, 229);
    private static readonly Color PlaceholderColor = Color.FromArgb(148, 163, 184);

    private int[]? _data;

    public SortChartControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                  ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        BackColor = Color.White;
    }

    public void SetData(int[]? data)
    {
        _data = data;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int width = ClientSize.Width;
        int height = ClientSize.Height;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        if (_data is null || _data.Length == 0)
        {
            DrawPlaceholder(g, "Execute um algoritmo para visualizar a ordenação.", width, height);
            return;
        }

        int min = int.MaxValue, max = int.MinValue;
        foreach (int value in _data)
        {
            if (value < min) min = value;
            if (value > max) max = value;
        }
        if (min == max)
        {
            max = min + 1;
        }

        const int padding = 14;
        int plotWidth = Math.Max(1, width - padding * 2);
        int plotHeight = Math.Max(1, height - padding * 2);

        float ToY(int value) => padding + plotHeight - (value - min) / (float)(max - min) * plotHeight;

        using var pen = new Pen(LineColor, 1.4f);

        if (_data.Length <= plotWidth)
        {
            DrawAsLine(g, pen, padding, plotWidth, ToY);
        }
        else
        {
            DrawAsDownsampledColumns(g, pen, padding, plotWidth, ToY);
        }
    }

    private void DrawAsLine(Graphics g, Pen pen, int padding, int plotWidth, Func<int, float> toY)
    {
        var data = _data!;
        if (data.Length == 1)
        {
            float y = toY(data[0]);
            g.DrawLine(pen, padding, y, padding + plotWidth, y);
            return;
        }

        var points = new PointF[data.Length];
        float xStep = plotWidth / (float)(data.Length - 1);
        for (int i = 0; i < data.Length; i++)
        {
            points[i] = new PointF(padding + i * xStep, toY(data[i]));
        }
        g.DrawLines(pen, points);
    }

    private void DrawAsDownsampledColumns(Graphics g, Pen pen, int padding, int plotWidth, Func<int, float> toY)
    {
        var data = _data!;
        int bucketSize = (int)Math.Ceiling(data.Length / (double)plotWidth);

        for (int x = 0; x < plotWidth; x++)
        {
            int start = x * bucketSize;
            if (start >= data.Length)
            {
                break;
            }
            int end = Math.Min(start + bucketSize, data.Length);

            int bucketMin = int.MaxValue, bucketMax = int.MinValue;
            for (int i = start; i < end; i++)
            {
                if (data[i] < bucketMin) bucketMin = data[i];
                if (data[i] > bucketMax) bucketMax = data[i];
            }

            float xPos = padding + x;
            g.DrawLine(pen, xPos, toY(bucketMin), xPos, toY(bucketMax));
        }
    }

    private static void DrawPlaceholder(Graphics g, string text, int width, int height)
    {
        using var font = new Font("Segoe UI", 10F);
        using var brush = new SolidBrush(PlaceholderColor);
        SizeF size = g.MeasureString(text, font);
        g.DrawString(text, font, brush, (width - size.Width) / 2, (height - size.Height) / 2);
    }
}
