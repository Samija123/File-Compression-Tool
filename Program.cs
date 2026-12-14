using System;
using System.IO;

namespace FileCompressionTool
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== File Compression Tool ===");
            Console.WriteLine("Supports any file type (.txt, .docx, .pdf, .jpg)");
            Console.WriteLine("RLE → .rle | GZip → .gz\n");

            while (true)
            {
                PrintMenu();
                Console.Write("Choose an option: ");
                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Compress(CompressionMethod.Rle);
                            break;
                        case "2":
                            Compress(CompressionMethod.Gzip);
                            break;
                        case "3":
                            Decompress();
                            break;
                        case "4":
                            Console.WriteLine("Goodbye!");
                            return;
                        default:
                            Console.WriteLine("Invalid option. Choose 1–4.\n");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Error] {ex.Message}\n");
                }
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1) Compress with RLE (.rle)");
            Console.WriteLine("2) Compress with GZip (.gz)");
            Console.WriteLine("3) Decompress (.rle or .gz)");
            Console.WriteLine("4) Exit");
        }

        static void Compress(CompressionMethod method)
        {
            Console.Write("\nEnter input file path: ");
            string inputPath = Console.ReadLine()!.Trim('"');

            if (!File.Exists(inputPath))
                throw new FileNotFoundException("Input file not found.");

            Console.Write("Enter output file path: ");
            string outputPath = Console.ReadLine()!.Trim('"');

            if (method == CompressionMethod.Rle && !outputPath.EndsWith(".rle"))
                throw new ArgumentException("RLE output must end with .rle");

            if (method == CompressionMethod.Gzip && !outputPath.EndsWith(".gz"))
                throw new ArgumentException("GZip output must end with .gz");

            // Close both streams before reading sizes, so the stats see the flushed file.
            using (FileStream input = File.OpenRead(inputPath))
            using (FileStream output = File.Create(outputPath))
            {
                if (method == CompressionMethod.Rle)
                    RleCodec.Encode(input, output);
                else
                    GzipCodec.Encode(input, output);
            }

            PrintStats(inputPath, outputPath);
            Console.WriteLine("Compression completed.\n");
        }

        static void Decompress()
        {
            Console.Write("\nEnter compressed file path: ");
            string inputPath = Console.ReadLine()!.Trim('"');

            if (!File.Exists(inputPath))
                throw new FileNotFoundException("Compressed file not found.");

            Console.Write("Enter output file path: ");
            string outputPath = Console.ReadLine()!.Trim('"');

            string ext = Path.GetExtension(inputPath).ToLower();
            if (ext != ".rle" && ext != ".gz")
                throw new ArgumentException("Unsupported file type.");

            // Close both streams before reading sizes, so the stats see the flushed file.
            using (FileStream input = File.OpenRead(inputPath))
            using (FileStream output = File.Create(outputPath))
            {
                if (ext == ".rle")
                    RleCodec.Decode(input, output);
                else
                    GzipCodec.Decode(input, output);
            }

            PrintStats(inputPath, outputPath);
            Console.WriteLine("Decompression completed.\n");
        }

        static void PrintStats(string before, string after)
        {
            long beforeSize = new FileInfo(before).Length;
            long afterSize = new FileInfo(after).Length;

            Console.WriteLine("--- File Stats ---");
            Console.WriteLine($"Before: {beforeSize} bytes");
            Console.WriteLine($"After : {afterSize} bytes");

            if (beforeSize > 0)
            {
                double ratio = (double)afterSize / beforeSize;
                Console.WriteLine($"Ratio : {ratio:0.000}");
            }

            Console.WriteLine("------------------");
        }
    }
}
