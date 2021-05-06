using System;
using System.IO;
using Qiniu.Util;

namespace VOL.Core.Quniu
{
    public class Utils
    {
        // 块大小(固定为4MB)
        private const int BLOCK_SIZE = 4 * 1024 * 1024;
        // 计算时以20B为单位
        private static int BLOCK_SHA1_SIZE = 20;

        public static string Hash(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            {
                return Hash(stream);
            }
        }

        public static string Hash(string localFile)
        {
            using (var stream = new FileStream(localFile, FileMode.Open, FileAccess.Read))
            {
                return Hash(stream);
            }
        }

        private static string Hash(Stream stream)
        {
            var fileLength = stream.Length;
            var buffer = new byte[BLOCK_SIZE];
            var finalBuffer = new byte[BLOCK_SHA1_SIZE + 1];
            if (fileLength <= BLOCK_SIZE)
            {
                var readByteCount = stream.Read(buffer, 0, BLOCK_SIZE);
                var readBuffer = new byte[readByteCount];
                Array.Copy(buffer, readBuffer, readByteCount);

                var sha1Buffer = Hashing.CalcSHA1(readBuffer);

                finalBuffer[0] = 0x16;
                Array.Copy(sha1Buffer, 0, finalBuffer, 1, sha1Buffer.Length);
            }
            else
            {
                var blockCount = (fileLength % BLOCK_SIZE == 0)
                    ? (fileLength / BLOCK_SIZE)
                    : (fileLength / BLOCK_SIZE + 1);
                var sha1AllBuffer = new byte[BLOCK_SHA1_SIZE * blockCount];

                for (var i = 0; i < blockCount; i++)
                {
                    var readByteCount = stream.Read(buffer, 0, BLOCK_SIZE);
                    var readBuffer = new byte[readByteCount];
                    Array.Copy(buffer, readBuffer, readByteCount);

                    var sha1Buffer = Hashing.CalcSHA1(readBuffer);
                    Array.Copy(sha1Buffer, 0, sha1AllBuffer, i * BLOCK_SHA1_SIZE, sha1Buffer.Length);
                }

                var sha1AllBufferSha1 = Hashing.CalcSHA1(sha1AllBuffer);

                finalBuffer[0] = 0x96;
                Array.Copy(sha1AllBufferSha1, 0, finalBuffer, 1, sha1AllBufferSha1.Length);

            }

            return Base64.UrlSafeBase64Encode(finalBuffer);
        }
    }
}
