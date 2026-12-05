#if UNITY_ANDROID && UNITY_6000_0_OR_NEWER
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Pipeline.Utilities;
using UnityEngine;
using UnityEngine.AddressableAssets.Initialization;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

internal sealed class AndroidAudioPackaging : IPostGenerateGradleAndroidProject
{
    private const string OriginalBundleSha = "4e9d784beff01d8a236fc6e15d213057a9caf1e50830679648ba4c70de103e78";
    private const string OriginalBundleName = "e849d6dd356ddf6f45b207b112d49d63";
    private const string OriginalContentHash = "0d6e8709a4da300f84569f6c9acd6cd0";
    private const uint OriginalBundleCrc = 4249046668;

    private static readonly (string name, string extension, string wavHash, string importerHash)[] Clips =
    {
        ("space_combat_theme", ".mp3",
            "72a4985d002a22c4992de66f54e7266bc05b9ae564ecfbf94d072e664934bd72",
            "a0076e8f67d49f38baaa869659ce919d9b53315a6bb76c113c7c61f382e9d263"),
        ("test_bg", ".ogg",
            "7f10f77ad7fb9bb3da285ec8516c9a241be457ffb8dee81f7b384da98730513e",
            "4004ebf6685bea4278a07498c3f081a2c8d35d71fad459fed774473b545e101d"),
        ("test_shoot", ".ogg",
            "6b2c4c63a79879e67f894aa5f19d0ef0a7c1ce43cf2d84892b36afcad4f79ad2",
            "d28433652342c3091c140b21e558b786d165732e4e71c452944f8ebbe987b9e7"),
    };

    public int callbackOrder => 1;

    public void OnPostGenerateGradleAndroidProject(string projectPath)
    {
        string addressables = Path.Combine(projectPath, "src", "main", "assets", "aa");
        string catalogPath = Path.Combine(addressables, "catalog.bin");
        string hashPath = Path.Combine(addressables, "catalog.hash");
        if (!File.Exists(catalogPath))
            return;
        foreach (var clip in Clips)
        {
            string wave = Path.Combine(Application.dataPath, "AudioClips", clip.name + ".wav");
            if (!File.Exists(wave) || !File.Exists(wave + ".meta") ||
                Fingerprint(wave) != clip.wavHash || Fingerprint(wave + ".meta") != clip.importerHash)
            {
                Debug.Log("GEAR_ANDROID_AUDIO_USES_EDITED_SOURCE");
                return;
            }
        }

        string sourceBundle = Path.Combine(Application.dataPath, "Editor", "AndroidAudioBundle.bytes");
        Require(File.Exists(sourceBundle) && Fingerprint(sourceBundle) == OriginalBundleSha, "Original audio bundle is missing or has changed.");
        var catalogType = typeof(ContentCatalogData);
        const BindingFlags internalStatic = BindingFlags.Static | BindingFlags.NonPublic;
        var load = catalogType.GetMethod("LoadFromFile", internalStatic, null, new[] { typeof(string), typeof(bool) }, null);
        var create = catalogType.GetMethod("CreateCustomLocator", BindingFlags.Instance | BindingFlags.NonPublic,
            null, new[] { typeof(string), typeof(string) }, null);
        Require(load != null && create != null, "Unsupported Addressables catalog format.");
        var wrapper = (ContentCatalogData)load.Invoke(null, new object[] { catalogPath, false });
        // LoadFromFile attaches a reader without deserializing the resource provider registrations.
        var reader = catalogType.GetField("m_Reader", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(wrapper);
        Require(reader != null, "Addressables catalog reader is missing.");
        var read = reader.GetType().GetMethods().Single(method => method.Name == "ReadObject" && method.IsGenericMethodDefinition);
        var catalog = (ContentCatalogData)read.MakeGenericMethod(catalogType).Invoke(reader, new object[] { 0u, 0u, false });
        Require(catalog != null && catalog.ResourceProviderData.Count > 0 &&
            catalog.InstanceProviderData.ObjectType.Value != null && catalog.SceneProviderData.ObjectType.Value != null, "Addressables provider registrations are missing.");
        var locator = (IResourceLocator)create.Invoke(catalog, new object[] { ResourceManagerRuntimeData.kCatalogAddress, null });

        var entries = locator.Keys.SelectMany(key =>
        {
            Require(locator.Locate(key, null, out var locations), "Unresolvable Addressables key.");
            return locations.Select(location => (key, location));
        }).GroupBy(pair => (pair.location.PrimaryKey, pair.location.InternalId, pair.location.ProviderId, pair.location.ResourceType))
            .Select(group =>
            {
                var location = group.First().location;
                return new ContentCatalogDataEntry(location.ResourceType, location.InternalId, location.ProviderId,
                    new object[] { location.PrimaryKey }.Concat(group.Select(pair => pair.key)).Distinct(),
                    location.Dependencies?.Select(dependency => (object)dependency.PrimaryKey), location.Data);
            }).OrderBy(entry => entry.InternalId, StringComparer.Ordinal).ToList();

        var bundle = entries.Single(entry => entry.ResourceType == typeof(IAssetBundleResource) &&
            Path.GetFileName(entry.InternalId).StartsWith("audioclips_assets_all_", StringComparison.Ordinal));
        Require(bundle.Data is AssetBundleRequestOptions, "Audio bundle has no Addressables request options.");
        var options = (AssetBundleRequestOptions)bundle.Data;
        string bundlePath = Path.Combine(addressables, "Android", Path.GetFileName(bundle.InternalId));
        Require(File.Exists(bundlePath) && File.Exists(hashPath), "Audio bundle or catalog hash is missing in the Android player.");
        foreach (var clip in Clips)
        {
            var entry = entries.Single(value => value.ResourceType == typeof(AudioClip) && value.Keys.Contains(clip.name));
            Require(entry.Dependencies.Contains(bundle.Keys[0]), "Original audio must be the dependency of each clip.");
            entry.InternalId = "Assets/AudioClips/" + clip.name + clip.extension;
        }
        options.BundleSize = new FileInfo(sourceBundle).Length;
        options.Crc = OriginalBundleCrc;
        options.Hash = OriginalContentHash;
        options.BundleName = OriginalBundleName;
        catalog.SetData(entries);
        byte[] bytes = catalog.SerializeToByteArray();
        ReplaceFile(bundlePath, File.ReadAllBytes(sourceBundle));
        ReplaceFile(catalogPath, bytes);
        ReplaceFile(hashPath, System.Text.Encoding.ASCII.GetBytes(HashingMethods.Calculate(bytes).ToString()));
        Debug.Log($"GEAR_ANDROID_ORIGINAL_VORBIS_OK {options.BundleSize} {entries.Count}");
    }

    private static string Fingerprint(string path)
    {
        using var hash = SHA256.Create();
        using var stream = File.OpenRead(path);
        return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
    }

    private static void ReplaceFile(string path, byte[] bytes)
    {
        string staged = path + ".staging";
        try
        {
            File.WriteAllBytes(staged, bytes);
            File.Replace(staged, path, null);
        }
        finally
        {
            File.Delete(staged);
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new BuildFailedException(message);
    }
}
#endif
