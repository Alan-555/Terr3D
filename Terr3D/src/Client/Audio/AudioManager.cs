using OpenTK.Audio.OpenAL;
using Terr3D.Utils;

namespace Terr3D.Client.Audio;
//this entire file is AI-generated, as audio was not the focus of this project, yet I find audio important, so that's why this is here
public static class AudioManager
{
    private static ALDevice _device;
    private static ALContext _context;

    private static int[] _oneShotPool = new int[16];
    private static int _poolIndex = 0;

    public static void Initialize()
    {
        _device = ALC.OpenDevice(null);
        _context = ALC.CreateContext(_device, (int[])null!);
        ALC.MakeContextCurrent(_context);

        var error = AL.GetError();
        if (error != ALError.NoError)
        {
            Diagnostics.Error($"OpenAL Initialization Error: {error}");
        }
        else
        {
            Diagnostics.Info("OpenAL Initialized successfully.");
        }

        // Initialize source pool for one-shots
        for (int i = 0; i < _oneShotPool.Length; i++)
        {
            _oneShotPool[i] = AL.GenSource();
        }
    }

    public static void Cleanup()
    {
        // Cleanup one-shot pool
        for (int i = 0; i < _oneShotPool.Length; i++)
        {
            if (_oneShotPool[i] != 0)
            {
                AL.SourceStop(_oneShotPool[i]);
                AL.DeleteSource(_oneShotPool[i]);
                _oneShotPool[i] = 0;
            }
        }

        ALC.MakeContextCurrent(ALContext.Null);
        ALC.DestroyContext(_context);
        ALC.CloseDevice(_device);
    }

    public static void PlayOneShot(int buffer, float volume = 1.0f)
    {
        if (buffer == 0) return;

        // Use next source in pool
        int source = _oneShotPool[_poolIndex];
        _poolIndex = (_poolIndex + 1) % _oneShotPool.Length;

        // Ensure source is stopped before re-using
        AL.SourceStop(source);
        
        AL.Source(source, ALSourcei.Buffer, buffer);
        AL.Source(source, ALSourcef.Gain, volume);
        AL.Source(source, ALSourceb.Looping, false);
        
        AL.SourcePlay(source);

        var err = AL.GetError();
        if (err != ALError.NoError)
        {
            Diagnostics.Error($"PlayOneShot error for buffer {buffer}: {err}");
        }
    }
}
