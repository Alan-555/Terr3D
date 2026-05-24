using Terr3D.Client.Audio;
using Terr3D.Client.Resources;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

public class EnvMusic : Entity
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
            _aud.Volume = value * MaxVolume;
        }
    }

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
}