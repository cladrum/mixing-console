class Bus : IAudioProcessor
{
    public string Nome;
    public float DuckDb = 0f;
    private float _volumeDb;
    public float VolumeDb
    {
        get { return _volumeDb; }
        set
        {
            _volumeDb = Math.Clamp(value, -80, 6);
        }
    } 
    public Bus (string nome, float volumeDb)
    {
        Nome = nome;
        VolumeDb = volumeDb;
    }
    private List<AudioEffect> _insertBus = new List<AudioEffect>();
    public void AggiungiInsert(AudioEffect insert)
    {
        _insertBus.Add(insert);
    }
    public float Process(float sample)
    {
        float sampleIntermedio = sample;
        foreach (AudioEffect processo in _insertBus)
        {
            if (!processo.Bypass)
            {
                sampleIntermedio = processo.Process(sampleIntermedio);
            }
        }
        return sampleIntermedio * (float)Math.Pow(10, (VolumeDb + DuckDb) / 20);
    }
}