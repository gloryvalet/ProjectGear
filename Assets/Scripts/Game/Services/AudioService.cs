using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Data;
using Other;
using Services.Interface;
using UnityEngine;

namespace Services
{
	public class AudioService : MonoBehaviour, IAudioService
	{
		[SerializeField] private AudioSource sfxSource;
		[SerializeField] private AudioSource musicSource;

		private readonly Dictionary<string, List<AudioSource>> playingSources = new();

		private void Awake()
		{
			DontDestroyOnLoad(gameObject);
			ServiceLocator.Register<IAudioService>(this);
		}

		private void Start()
		{
			CheckToActiveMusic();
		}

		private void OnDestroy()
		{
			if (ReferenceEquals(ServiceLocator.Get<IAudioService>(), this))
				ServiceLocator.Unregister<IAudioService>();
		}

		public void CheckToActiveMusic()
		{
			if (musicSource)
				musicSource.volume = UserData.IsMusicEnabled() ? 1f : 0f;
		}

		public async void PlaySound(string clipId, float volume = 1f, bool loop = false)
		{
			if (!sfxSource || !UserData.IsSoundEnabled())
				return;

			AudioClip clip = await AddressableHelper.LoadAsset<AudioClip>(clipId);
			if (!this || !clip)
				return;

			AudioSource source = sfxSource.Spawn();
			source.clip = clip;
			source.loop = loop;
			source.volume = volume;
			source.Play();
			if (!playingSources.TryGetValue(clipId, out var sources))
			{
				sources = new List<AudioSource>();
				playingSources.Add(clipId, sources);
			}

			sources.Add(source);
			await UniTask.WaitForSeconds(clip.length);
			if (this)
				StopSound(clipId, source);
		}

		public void StopSound(string clipId, AudioSource target = null)
		{
			if (string.IsNullOrEmpty(clipId) || !playingSources.TryGetValue(clipId, out var sources))
				return;

			if (target)
			{
				target.Stop();
				target.Despawn();
				sources.Remove(target);
				return;
			}

			StopSources(sources);
			sources.Clear();
		}

		public async void PlayMusic(string clipId, float volume = 1f, bool loop = true)
		{
			if (!musicSource)
				return;

			AudioClip clip = await AddressableHelper.LoadAsset<AudioClip>(clipId);
			if (!this || !musicSource || !clip)
				return;

			musicSource.clip = clip;
			musicSource.loop = loop;
			musicSource.volume = volume;
			musicSource.Play();
		}

		public void StopAllSounds()
		{
			foreach (var sources in playingSources.Values)
				StopSources(sources);
			playingSources.Clear();
			StopMusic();
		}

		private static void StopSources(List<AudioSource> sources)
		{
			foreach (AudioSource source in sources)
			{
				if (!source)
					continue;
				source.Stop();
				source.Despawn();
			}
		}

		public void StopMusic()
		{
			if (musicSource)
				musicSource.Stop();
		}
	}
}
