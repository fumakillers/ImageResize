using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;

internal static class Program
{
    private const int LongEdgeSize = 1920;
    private const int JpegQuality = 95;

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length == 0)
            {
                throw new InvalidOperationException(
                    "JPEGまたはPNG画像をこのexeファイルへドラッグ＆ドロップしてください。");
            }

            foreach (string inputPath in args)
            {
                ResizeImage(inputPath);
            }

            // 正常終了時は入力待ちをせず、そのままウィンドウを閉じる。
            return 0;
        } catch (Exception ex)
        {
            Console.Error.WriteLine();
            Console.Error.WriteLine("画像の処理中にエラーが発生しました。");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine();
            Console.Error.WriteLine("何かキーを押すと終了します。");

            Console.ReadKey(intercept: true);
            return 1;
        }
    }

    private static void ResizeImage(string inputPath)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            throw new ArgumentException("入力ファイルのパスが空です。");
        }

        string fullInputPath = Path.GetFullPath(inputPath);

        if (!File.Exists(fullInputPath))
        {
            throw new FileNotFoundException(
                $"ファイルが見つかりません。\n{fullInputPath}",
                fullInputPath);
        }

        string extension = Path.GetExtension(fullInputPath);

        if (!IsSupportedExtension(extension))
        {
            throw new NotSupportedException(
                $"対応していない画像形式です。JPEGまたはPNGを指定してください。\n{fullInputPath}");
        }

        using Image image = Image.Load(fullInputPath);

        // スマートフォン写真などのEXIF回転情報を実際の向きへ反映する。
        image.Mutate(context => context.AutoOrient());

        int originalWidth = image.Width;
        int originalHeight = image.Height;

        // X軸・Y軸の両方が1920未満なら何もしない。
        if (originalWidth < LongEdgeSize &&
            originalHeight < LongEdgeSize)
        {
            return;
        }

        (int targetWidth, int targetHeight) =
            CalculateTargetSize(originalWidth, originalHeight);

        image.Mutate(context =>
            context.Resize(new ResizeOptions
            {
                Size = new Size(targetWidth, targetHeight),
                Mode = ResizeMode.Stretch,
                Sampler = KnownResamplers.Lanczos3,
                Compand = true
            }));

        string outputPath = CreateOutputPath(fullInputPath, extension);
        IImageEncoder encoder = CreateEncoder(extension);

        using FileStream outputStream = new(
            outputPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);

        image.Save(outputStream, encoder);
    }

    private static bool IsSupportedExtension(string extension)
    {
        return extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
               extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) ||
               extension.Equals(".png", StringComparison.OrdinalIgnoreCase);
    }

    private static IImageEncoder CreateEncoder(string extension)
    {
        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
        {
            return new PngEncoder();
        }

        return new JpegEncoder
        {
            Quality = JpegQuality
        };
    }

    private static (int Width, int Height) CalculateTargetSize(
        int originalWidth,
        int originalHeight)
    {
        if (originalWidth >= originalHeight)
        {
            int targetHeight = Math.Max(
                1,
                (int)Math.Round(
                    originalHeight * (LongEdgeSize / (double)originalWidth)));

            return (LongEdgeSize, targetHeight);
        }

        int targetWidth = Math.Max(
            1,
            (int)Math.Round(
                originalWidth * (LongEdgeSize / (double)originalHeight)));

        return (targetWidth, LongEdgeSize);
    }

    private static string CreateOutputPath(
        string inputPath,
        string extension)
    {
        string directory =
            Path.GetDirectoryName(inputPath)
            ?? throw new InvalidOperationException(
                "出力先ディレクトリを取得できませんでした。");

        string fileNameWithoutExtension =
            Path.GetFileNameWithoutExtension(inputPath);

        while (true)
        {
            string timestamp =
                DateTime.Now.ToString("yyyyMMddHHmmssfff");

            string outputPath = Path.Combine(
                directory,
                $"{fileNameWithoutExtension}_{timestamp}{extension.ToLowerInvariant()}");

            if (!File.Exists(outputPath))
            {
                return outputPath;
            }

            // 同一ミリ秒に同名ファイルが生成された場合の衝突を避ける。
            Thread.Sleep(1);
        }
    }
}