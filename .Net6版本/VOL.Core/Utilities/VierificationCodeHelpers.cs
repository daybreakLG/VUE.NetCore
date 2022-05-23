using System;
using System.IO;
using System.Linq;
using SkiaSharp;

namespace VOL.Core.Utilities;

public static class VierificationCodeHelpers
{        //验证码字体集合
    private static readonly string[] fonts = { "Verdana", "Microsoft Sans Serif", "Comic Sans MS", "Arial", "宋体" };

    public static string CreateBase64Image(string code)
    {
        var random = new Random();
        var c = new SKColor[] { SKColors.Black, SKColors.Red, SKColors.DarkBlue, SKColors.Green, SKColors.Orange, SKColors.Brown, SKColors.DarkCyan, SKColors.Purple };

        var info = new SKImageInfo((int)code.Length * 18, 32);
        using var bitmap = new SKBitmap(info);
        using var canvas = new SKCanvas(bitmap);

        canvas.Clear(SKColors.White);

        //贝塞尔线条
        for (int i = 0; i < 2; i++)
        {
            var p1 = new SKPoint(0, random.Next(bitmap.Height));
            var p2 = new SKPoint(random.Next(bitmap.Width), random.Next(bitmap.Height));
            var p3 = new SKPoint(random.Next(bitmap.Width), random.Next(bitmap.Height));
            var p4 = new SKPoint(bitmap.Width, random.Next(bitmap.Height));

            var touchPoints = new SKPoint[] { p1, p2, p3, p4 };

            using var bPen = new SKPaint();
            bPen.Color = random.GetRandom(c);
            bPen.Style = SKPaintStyle.Stroke;

            using var path = new SKPath();
            path.MoveTo(touchPoints[0]);
            path.CubicTo(touchPoints[1], touchPoints[2], touchPoints[3]);
            canvas.DrawPath(path, bPen);
        }

        //噪点
        Enumerable.Range(0, 100).AsParallel().ForAll(_ =>
            canvas.DrawPoint(random.Next(bitmap.Width), random.Next(bitmap.Height), SKColors.LightGray)
        );

        using var pen = new SKPaint();
        pen.FakeBoldText = true;
        pen.TextSize = 0.9f * info.Width * pen.TextSize / pen.MeasureText(code);
        for (int i = 0; i < code.Length; i++)
        {
            pen.Color = random.GetRandom(c);//随机颜色索引值
            pen.Typeface = SKTypeface.FromFamilyName(random.GetRandom(fonts), 700, 20, SKFontStyleSlant.Italic);//配置字体
            var point = new SKPoint()
            {
                X = i * 12,
                Y = info.Height - ((i + 1) % 2 == 0 ? 2 : 4)
            };
            //pen.MeasureText(code.Substring(i, 1), ref textBounds);
            canvas.DrawText(code.Substring(i, 1), point, pen);//绘制一个验证字符
        }
        return bitmap.ToBase64String(SKEncodedImageFormat.Png);
    }
    public static T GetRandom<T>(this Random random, T[] tArray)
    {
        if (random == null) random = new Random();
        return tArray[random.Next(tArray.Length)];
    }

    public static string ToBase64String(this SKBitmap bitmap, SKEncodedImageFormat format)
    {
        using var memStream = new MemoryStream();
        using var wstream = new SKManagedWStream(memStream);
        bitmap.Encode(wstream, format, 32);
        memStream.TryGetBuffer(out ArraySegment<byte> buffer);
        return $"{Convert.ToBase64String(buffer.Array, 0, (int)memStream.Length)}";
    }
}