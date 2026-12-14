# File Compression Tool

A C# console app that compresses and decompresses any file with one of two methods:

- **RLE (run-length encoding)**, written by hand in `RleCodec.cs`
- **GZip**, using .NET's built-in `GZipStream`

After each operation it prints the file size before and after, and the compression ratio.

![Compressing and restoring a file](docs/demo.png)

## Run it

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/Samija123/File-Compression-Tool.git
cd File-Compression-Tool
dotnet run
```

Then pick an option from the menu:

```
1) Compress with RLE (.rle)
2) Compress with GZip (.gz)
3) Decompress (.rle or .gz)
4) Exit
```

Enter the input and output paths when asked. The output must end in `.rle` or `.gz` to match the method; decompression picks the method from the extension.

You can also open `FileCompressionTool.sln` in Visual Studio or Rider.

## How RLE works here

The encoder reads the file byte by byte and writes each run as two bytes: **count** (1–255) and **value**. A run of 1,000 identical bytes becomes 4 runs = 8 bytes.

Because every single byte costs two bytes when it is not repeated, RLE only helps on data with long runs of the same byte (simple bitmaps, padded files). On text, `.docx`, `.pdf` or `.jpg` it usually makes the file **bigger**, up to twice the size. GZip is the better choice for those.

## Project structure

| File | Purpose |
|---|---|
| `Program.cs` | Menu, file handling, size statistics |
| `RleCodec.cs` | RLE encoder and decoder |
| `GZipCodec.cs` | GZip wrapper around `GZipStream` |
| `CompressionMethod.cs` | `CompressionMethod` enum (Rle, Gzip) |
