using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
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
                    "JPEG画像をこのexeファイルへドラッグ＆ドロップしてください。");
            }

            foreach (string inputPath in args)
            {
                ResizeJpeg(inputPath);
            }

            // 正常終了時は入力待ちをしないため、そのままウィンドウが閉じる。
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

    private static void ResizeJpeg(string inputPath)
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

        if (!extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) &&
            !extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                $"JPEGファイルではありません。\n{fullInputPath}");
        }

        using Image image = Image.Load(fullInputPath);

        // スマホ写真などのEXIF回転情報を実際の向きへ反映する。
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

        string outputPath = CreateOutputPath(fullInputPath);

        var encoder = new JpegEncoder
        {
            Quality = JpegQuality
        };

        // FileMode.Createにより、同名の出力ファイルがあれば置き換える。
        using FileStream outputStream = new(
            outputPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None);

        image.Save(outputStream, encoder);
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

    private static string CreateOutputPath(string inputPath)
    {
        string directory =
            Path.GetDirectoryName(inputPath)
            ?? throw new InvalidOperationException(
                "出力先ディレクトリを取得できませんでした。");

        string fileNameWithoutExtension =
            Path.GetFileNameWithoutExtension(inputPath);

        return Path.Combine(
            directory,
            $"{fileNameWithoutExtension}_1920.jpg");
    }
}