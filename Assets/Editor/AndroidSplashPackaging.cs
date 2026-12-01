#if UNITY_ANDROID && UNITY_6000_3_29
using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

internal sealed class AndroidSplashPackaging : IPostGenerateGradleAndroidProject
{
    private const string TextureName = "Splash Screen Unity Logo";
    private const string OriginalHash = "d74f9af56297e9eb1fd4d3364f586c68157e03411c3334e66540764177ce690e";
    private const int PixelOffset = 120;
    private const int StreamingInfoSize = 16;
    private const int OriginalSize = 1250704;
    private const int GeneratedSize = 2796240;
    private static readonly byte[] TextureNameBytes = Encoding.ASCII.GetBytes(TextureName);

    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string projectPath)
    {
        if (Application.unityVersion != "6000.3.29f1" ||
            !PlayerSettings.SplashScreen.show || !PlayerSettings.SplashScreen.showUnityLogo)
            return;

        string directory = Path.Combine(projectPath, "src", "main", "assets", "bin", "Data");
        string file = Path.Combine(directory, "globalgamemanagers.assets");
        string[] parts = File.Exists(file) ? new[] { file } : Directory.GetFiles(directory, "globalgamemanagers.assets.split*")
            .OrderBy(part => int.Parse(part.Substring(file.Length + ".split".Length))).ToArray();
        Require(parts.Length > 0, "globalgamemanagers.assets is missing");
        byte[][] bytes = parts.Select(File.ReadAllBytes).ToArray();
        byte[] merged = bytes.SelectMany(part => part).ToArray();
        if (!RestoreTexture(merged))
            return;

        int offset = 0;
        for (int index = 0; index < parts.Length; index++)
        {
            int length = bytes[index].Length;
            if (!merged.AsSpan(offset, length).SequenceEqual(bytes[index]))
            {
                string staging = parts[index] + ".staging";
                using (var output = File.Create(staging))
                    output.Write(merged, offset, length);
                File.Replace(staging, parts[index], null);
            }
            offset += length;
        }
        Debug.Log("GEAR_ORIGINAL_SPLASH_ASTC_OK");
    }

    private static bool RestoreTexture(byte[] bytes)
    {
        Require(bytes.Length >= 48 && bytes[16] == 0 &&
            BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(8)) == 22 &&
            BinaryPrimitives.ReadUInt64BigEndian(bytes.AsSpan(24)) == (ulong)bytes.Length,
            "unsupported Unity serialized file header");
        int dataStart = checked((int)BinaryPrimitives.ReadUInt64BigEndian(bytes.AsSpan(32)));
        Require(dataStart >= 48 && dataStart < bytes.Length, "invalid Unity data offset");

        using var reader = new BinaryReader(new MemoryStream(bytes, writable: false));
        Stream stream = reader.BaseStream;
        stream.Position = 48;
        while (reader.ReadByte() != 0) { }
        reader.ReadInt32(); // Android platform ID.
        Require(!reader.ReadBoolean(), "unexpected embedded type tree");
        int typeCount = reader.ReadInt32();
        Require(typeCount > 0 && typeCount < dataStart / 23, "invalid Unity type table");
        var classes = new int[typeCount];
        for (int index = 0; index < classes.Length; index++)
        {
            int classId = classes[index] = reader.ReadInt32();
            stream.Position += classId == 114 ? 35 : 19;
        }

        int count = reader.ReadInt32();
        Require(count > 0 && count < dataStart / 24, "invalid Unity object table");
        for (int index = 0; index < count; index++)
        {
            stream.Position = (stream.Position + 3) & ~3L;
            reader.ReadInt64(); // Object path ID.
            int start = checked(dataStart + (int)reader.ReadInt64());
            int sizeOffset = (int)stream.Position;
            int size = reader.ReadInt32();
            int typeIndex = reader.ReadInt32();
            Require(typeIndex >= 0 && typeIndex < classes.Length &&
                start >= dataStart && size >= 0 && start <= bytes.Length - size, "invalid Unity object entry");
            if (classes[typeIndex] != 28 || size < PixelOffset ||
                ReadInt(bytes, start) != TextureNameBytes.Length ||
                !bytes.AsSpan(start + 4, TextureNameBytes.Length).SequenceEqual(TextureNameBytes))
                continue;

            Require(ReadInt(bytes, start + 32) == 2048 && ReadInt(bytes, start + 36) == 1024 &&
                ReadInt(bytes, start + 52) == 12, "unexpected splash dimensions or mip count");
            int format = ReadInt(bytes, start + 48);
            int pixelCount = ReadInt(bytes, start + 116);
            Require(size == PixelOffset + pixelCount + StreamingInfoSize &&
                pixelCount == ReadInt(bytes, start + 40) &&
                bytes.AsSpan(start + PixelOffset + pixelCount, StreamingInfoSize).SequenceEqual(new byte[StreamingInfoSize]),
                "unexpected inline splash payload");

            int pixelStart = start + PixelOffset;
            if (format == 50 && pixelCount == OriginalSize)
            {
                Require(MatchesHash(bytes, pixelStart, pixelCount, OriginalHash), "installed ASTC texture differs from the original");
                return false;
            }

            Require(format == 47 && pixelCount == GeneratedSize, "unexpected Unity-generated splash texture");
            byte[] original = ReadOriginalTexture();
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(sizeOffset), PixelOffset + original.Length + StreamingInfoSize);
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(start + 40), original.Length);
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(start + 48), 50);
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(start + 116), original.Length);
            Array.Copy(original, 0, bytes, pixelStart, original.Length);
            // Keep all following object offsets and Android split boundaries intact.
            Array.Clear(bytes, pixelStart + original.Length, size - PixelOffset - original.Length);
            return true;
        }

        throw new BuildFailedException("Original splash texture could not be restored: Unity's built-in texture was not found.");
    }

    private static int ReadInt(byte[] bytes, int offset) => BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(offset));

    private static bool MatchesHash(byte[] bytes, int offset, int length, string expected)
    {
        using var hash = SHA256.Create();
        return string.Equals(BitConverter.ToString(hash.ComputeHash(bytes, offset, length)).Replace("-", ""),
            expected, StringComparison.OrdinalIgnoreCase);
    }

    private static byte[] ReadOriginalTexture()
    {
        const string prefix = "  _typelessdata: ";
        string asset = Path.Combine(Application.dataPath, "Texture2D", TextureName + ".asset");
        string line = File.ReadLines(asset).FirstOrDefault(value => value.StartsWith(prefix, StringComparison.Ordinal));
        Require(line != null, "original Unity texture has no inline data");
        Require(line.Length == prefix.Length + OriginalSize * 2, "original texture has an unexpected payload size");
        var bytes = new byte[OriginalSize];
        for (int index = 0; index < bytes.Length; index++)
        {
            int digit = prefix.Length + index * 2;
            bytes[index] = (byte)((HexDigit(line[digit]) << 4) | HexDigit(line[digit + 1]));
        }
        Require(MatchesHash(bytes, 0, bytes.Length, OriginalHash), "original texture checksum mismatch");
        return bytes;
    }

    private static int HexDigit(char digit) => digit <= '9' ? digit - '0' : digit - 'a' + 10;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new BuildFailedException("Original splash texture could not be restored: " + message);
    }
}
#endif
