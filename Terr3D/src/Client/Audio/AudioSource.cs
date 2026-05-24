using OpenTK.Audio.OpenAL;
using Terr3D.Utils;

namespace Terr3D.Client.Audio;
//this entire file is AI-generated, as audio was not the focus of this project, yet I find audio important, so that's why this is here
public class AudioSource : IDisposable
{
    private int _source;
    private int _buffer;
    private float _volume = 1.0f;
    private bool _looping = false;

    public AudioSource()
    {
        _source = AL.GenSource();
        var err = AL.GetError();
        if (err != ALError.NoError)
        {
            Diagnostics.Error($"Failed to generate AudioSource: {err}");
        }
    }

    public int Buffer
    {
        get => _buffer;
        set
        {
            _buffer = value;
            AL.Source(_source, ALSourcei.Buffer, _buffer);
        }
    }

    public float Volume
    {
        get => _volume;
        set
        {
            _volume = value;
            AL.Source(_source, ALSourcef.Gain, _volume);
        }
    }

    public bool Looping
    {
        get => _looping;
        set
        {
            _looping = value;
            AL.Source(_source, ALSourceb.Looping, _looping);
        }
    }

    public void Play()
    {
        AL.SourcePlay(_source);
    }

    public void Pause()
    {
        AL.SourcePause(_source);
    }

    public void Stop()
    {
        AL.SourceStop(_source);
    }

    public ALSourceState State
    {
        get
        {
            AL.GetSource(_source, ALGetSourcei.SourceState, out int state);
            return (ALSourceState)state;
        }
    }

    public void Dispose()
    {
        AL.SourceStop(_source);
        AL.DeleteSource(_source);
    }
}
