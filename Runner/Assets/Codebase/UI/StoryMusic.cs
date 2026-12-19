using UnityEngine;

namespace CodeBase.UI
{
    // A local, synthesized twelve-second theme and a bell on each page turn.
    public sealed class StoryMusic : MonoBehaviour
    {
        private const int Rate = 22050;
        private AudioSource _source;
        private AudioClip _theme, _bell;

        public void Play(int chapter)
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.volume = Infrastructure.Services.SaveLoad.DriveOptions.Music * .25f;
            var samples = new float[12*Rate];
            float pitch = Mathf.Pow(2f, chapter/12f);
            int[] notes = { 0,7,12,16,19,12, 5,12,17,21,24,17, 9,16,21,24,28,21, 7,14,19,23,26,19 };
            for (int n=0; n<notes.Length; n++)
            {
                float hz = pitch*130.81f*Mathf.Pow(2,notes[n]/12f);
                Tone(samples,n*.5f,hz,.105f,1.8f);
                if (n%6 == 0) Tone(samples,n*.5f,hz/2,.12f,2.8f);
            }
            _theme = Clip("Travel theme",samples);
            var bell = new float[Rate];
            Tone(bell,0,pitch*784,.1f,.68f);
            Tone(bell,.09f,pitch*1046.5f,.09f,.88f);
            _bell = Clip("Page bell",bell);
            _source.clip = _theme;
            _source.loop = true;
            _source.Play();
            Chime();
        }

        public void Chime() => _source.PlayOneShot(_bell);

        private static AudioClip Clip(string title, float[] samples)
        {
            var clip = AudioClip.Create(title,samples.Length,1,Rate,false);
            clip.SetData(samples,0);
            return clip;
        }

        private static void Tone(float[] samples, float start, float hz, float volume, float duration)
        {
            int offset = (int)(Rate*start);
            int length = Mathf.Min((int)(duration*Rate),samples.Length-offset);
            for (int i=0; i<length; i++)
            {
                float t = i/(float)Rate;
                float gain = Mathf.Min(t*45,1)*(1-i/(float)length);
                samples[offset+i] += volume*gain*gain*Mathf.Sin(2*Mathf.PI*hz*t);
            }
        }

        private void OnDestroy()
        {
            Destroy(_theme);
            Destroy(_bell);
        }
    }
}
