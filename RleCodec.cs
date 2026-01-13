using System.IO;

namespace FileCompressionTool
{
    public static class RleCodec
    {
        public static void Encode(Stream input, Stream output)
        {
            int current = input.ReadByte();
            if (current == -1) return;

            int count = 1;

            while (true)
            {
                int next = input.ReadByte();
                if (next == current && count < 255)
                {
                    count++;
                }
                else
                {
                    output.WriteByte((byte)count);
                    output.WriteByte((byte)current);

                    if (next == -1) break;

                    current = next;
                    count = 1;
                }
            }
        }

        public static void Decode(Stream input, Stream output)
        {
            while (true)
            {
                int count = input.ReadByte();
                int value = input.ReadByte();

                if (count == -1 || value == -1)
                    break;

                for (int i = 0; i < count; i++)
                    output.WriteByte((byte)value);
            }
        }
    }
}
