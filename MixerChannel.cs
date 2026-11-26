// Il "preset" di un canale: dice quali dati ha, ma non contiene ancora valori
class MixerChannel : IAudioProcessor
{
    public string Nome;
    private float _volumeDb;
    public float VolumeDb
    {
        get { return _volumeDb; }
        set
        {
            _volumeDb = Math.Clamp(value, -80, 6);
        }
    } 
    public bool Mute;       // vero o falso: mute acceso o spento
    public bool Solo;
    private float _pan;
    public float Pan
    {
        get { return _pan; }
        set
        {
            if (value >= -1 && value <= 1)
            {
                _pan = value;
            }
        }
    }
    public string Uscita = "Master";
    private List<AudioEffect> _insert = new List<AudioEffect>();

    public MixerChannel(string nome, float volumeDb, bool mute)
    {
        Nome = nome;
        VolumeDb = volumeDb;
        Mute = mute;
    }
    public void Stampa()
    {
    Console.WriteLine($"{Nome} {VolumeDb} {Mute}");
    }
    public float GetOutputGain(bool soloOther)
    {
        if (Mute == true)
        {
            return 0;
        }
        else if (soloOther == true && Solo == false)
        {
            return 0;
        }
        else
        {
            return (float)Math.Pow(10, VolumeDb / 20);
        }
    }
    public void AggiungiInsert(AudioEffect insert)
    {
        _insert.Add(insert);
    }
    public float Process(float sample)
    {
        float sampleIntermedio = sample;
        foreach (AudioEffect processo in _insert)
        {
            if (!processo.Bypass)
            {
                sampleIntermedio = processo.Process(sampleIntermedio);
            }
        }
        return sampleIntermedio;
    }
    public float GetOutputSample(float sample, bool soloOther)
    {
        sample = Process(sample);
        sample = sample * GetOutputGain(soloOther);
        return sample;
    }
    public float GetPanLeft()
    {
        float angolo = ( Pan + 1f) * MathF.PI / 4;
        return MathF.Cos(angolo);
    }
    public float GetPanRight()
    {
        float angolo = ( Pan + 1f) * MathF.PI / 4;
        return MathF.Sin(angolo);
    }
    public SampleStereo GetOutputStereo (float sample, bool solo)
    {
        float samplepost = GetOutputSample(sample, solo);
        float sinistro = samplepost * GetPanLeft();
        float destro = samplepost * GetPanRight();
        SampleStereo stereo = new SampleStereo(sinistro, destro);
        return stereo;
    }
}