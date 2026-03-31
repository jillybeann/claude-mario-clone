using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ChiptuneMusic : MonoBehaviour
{
    [SerializeField] private float volume = 0.3f;

    private AudioSource src;
    private const int SampleRate = 44100;

    // Notes as frequencies (Hz) — 0 = rest
    private static readonly float[] NoteFreq = {
        0,           // rest
        261.63f,     // C4
        293.66f,     // D4
        329.63f,     // E4
        349.23f,     // F4
        392.00f,     // G4
        440.00f,     // A4
        493.88f,     // B4
        523.25f,     // C5
        587.33f,     // D5
        659.25f,     // E5
        698.46f,     // F5
        783.99f,     // G5
        880.00f,     // A5
        196.00f,     // G3
        174.61f,     // F3
    };

    // Indices into NoteFreq — Mario-ish melody (World 1-1 inspired)
    private static readonly int[] Melody = {
        8, 8, 0, 8, 0, 5, 8, 0,12, 0, 0, 0,  7, 0, 0, 0,
        4, 0, 0, 1, 0, 0, 2, 0, 6, 0, 3, 0,  5, 6, 5, 3,
        8, 0,10, 0, 9, 8, 0, 5, 6, 5, 3, 0,  8,10,12, 0,
        0, 0, 0, 0, 8, 0,10, 0, 9, 8, 0, 5,  6, 5, 0, 0,
    };

    // Bass line
    private static readonly int[] Bass = {
        1,0,4,0, 1,0,4,0, 5,0,4,0, 2,0,3,0,
        1,0,4,0, 1,0,4,0, 5,0,4,0, 5,0,4,0,
        8,0,5,0, 8,0,5,0, 6,0,5,0, 3,0,5,0,
        8,0,5,0, 8,0,5,0, 6,0,5,0, 6,0,5,0,
    };

    private AudioClip clip;
    private float bpm = 180f;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        src.loop = true;
        src.volume = volume;
        clip = GenerateClip();
        src.clip = clip;
        src.Play();
    }

    AudioClip GenerateClip()
    {
        float beatDuration = 60f / bpm / 2f; // 16th notes at bpm
        int totalBeats = Mathf.Max(Melody.Length, Bass.Length);
        int samplesPerBeat = Mathf.RoundToInt(beatDuration * SampleRate);
        int totalSamples = samplesPerBeat * totalBeats;

        var data = new float[totalSamples];

        for (int beat = 0; beat < totalBeats; beat++)
        {
            int offset = beat * samplesPerBeat;
            int noteSamples = (int)(samplesPerBeat * 0.85f); // slight gap between notes

            // Melody — square wave
            if (beat < Melody.Length && Melody[beat] > 0)
            {
                float freq = NoteFreq[Melody[beat]];
                WritePulse(data, offset, noteSamples, freq, 0.30f, 0.5f);
            }

            // Bass — pulse wave (thicker)
            if (beat < Bass.Length && Bass[beat] > 0)
            {
                float freq = NoteFreq[Bass[beat]] * 0.5f; // octave down
                WritePulse(data, offset, noteSamples, freq, 0.18f, 0.25f);
            }
        }

        // Normalize
        float peak = 0f;
        foreach (var s in data) if (Mathf.Abs(s) > peak) peak = Mathf.Abs(s);
        if (peak > 0.001f)
            for (int i = 0; i < data.Length; i++) data[i] /= peak * 1.1f;

        var c = AudioClip.Create("Chiptune", totalSamples, 1, SampleRate, false);
        c.SetData(data, 0);
        return c;
    }

    void WritePulse(float[] data, int offset, int length, float freq, float amp, float duty)
    {
        float period = SampleRate / freq;
        for (int i = 0; i < length && offset + i < data.Length; i++)
        {
            float phase = (i % period) / period;
            float sample = phase < duty ? amp : -amp;
            // Simple ADSR envelope
            float env = 1f;
            int attack = (int)(length * 0.02f);
            int release = (int)(length * 0.15f);
            if (i < attack) env = (float)i / attack;
            else if (i > length - release) env = (float)(length - i) / release;
            data[offset + i] += sample * env;
        }
    }
}
