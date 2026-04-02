using UnityEngine;

public static class AudioHelper
{
    public static void PlayClipAtPoint(AudioClip clip, Vector3 position, float volume = 1f, float spatialBlend = 0f, float minDistance = 3f, float maxDistance = 80f)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("OneShotAudio");
        temp.transform.position = position;
        var source = temp.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = Mathf.Clamp01(volume);
        source.spatialBlend = Mathf.Clamp01(spatialBlend);
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = Mathf.Max(0.01f, minDistance);
        source.maxDistance = Mathf.Max(source.minDistance + 0.1f, maxDistance);
        source.Play();
        Object.Destroy(temp, clip.length);
    }
}

