using System.IO;
using System.IO.Compression;

namespace FileCompressionTool
{
    public static class GzipCodec
    {
        public static void Encode(Stream input, Stream output)
        {
            using var gzip = new GZipStream(output, CompressionLevel.Optimal);
            input.CopyTo(gzip);
        }

        public static void Decode(Stream input, Stream output)
        {
            using var gzip = new GZipStream(input, CompressionMode.Decompress);
            gzip.CopyTo(output);
        }
    }
}
