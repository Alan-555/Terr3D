using Terr3D.Client.Audio;
using Terr3D.Client.Resources;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

public class EnvMusic : Entity, IUpdates
{
    public float MaxVolume = 0.1f;
    public float Volume
    {
        get
        {
            return _aud.Volume / MaxVolume;
        }
        set
        {
            _aud.Volume = float.Clamp(value * MaxVolume, 0f, 1f);
        }
    }

    MusicFadeState _musState = MusicFadeState.MUS_NOOP;

    AudioSource _aud;
    public EnvMusic(Scene scene, string trackName) : base(scene, "EnvMusic$", false)
    {
        _aud = new()
        {
            Volume = 0.0001f,
            Looping = true,
            Buffer = ResourceManager.Audio[trackName]
        };

        _aud.Play();
    }

    public void FadeIn()
    {
        _musState = MusicFadeState.MUS_FADE_IN;
    }

    public void FadeOut()
    {
        _musState = MusicFadeState.MUS_FADE_OUT;
    }

    public override void OnUpdate(float dt)
    {
        if(_musState == MusicFadeState.MUS_NOOP) return;

        float dir = _musState == MusicFadeState.MUS_FADE_IN ? 0.1f : -0.7f;


        Volume += dir * dt;
        if(Volume <= 0f || Volume >= 1f)
        {
            _musState = MusicFadeState.MUS_NOOP;
            Volume = float.Clamp(Volume, 0f, 1f);
        }
        
    }
}

public enum MusicFadeState
{
    MUS_NOOP,
    MUS_FADE_IN,
    MUS_FADE_OUT,
}