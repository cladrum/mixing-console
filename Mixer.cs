class Mixer
{
    // Il rack: una lista di canali. È privato, quindi dal Main non si tocca.
    private List<MixerChannel> _canali = new List<MixerChannel>();

    // Il comando "nuova traccia": l'unica porta d'ingresso al rack.
    public void AggiungiCanale(string nome, float volumeDb, bool mute)
    {
        // Crea un canale vero con il costruttore che conosci già
        MixerChannel nuovo = new MixerChannel(nome, volumeDb, mute);
        // Lo mette nel rack. _canali è un campo del Mixer, quindi niente punto davanti
        _canali.Add(nuovo);
    }
    public List<LivelloCanale> GetLivelli()
    {
        bool solo = SoloOther();
        List<LivelloCanale> listacanali = new List<LivelloCanale>();
        foreach (MixerChannel canale in _canali)
        {
            LivelloCanale nuovo = new LivelloCanale(canale.Nome, canale.GetOutputGain(solo));
            listacanali.Add(nuovo);
        }
        return listacanali;
    }
    public bool SoloOther() // un metodo con foreach appena trova un valore che sta nell'if subito restitusce il return.
                            // Per poter scandagliare tutto dobbiamo inserire il return false fuori il foreach (come fosse l'else). 
                            // Se scriviamo l'else dopo l'if si ferma al primo giro perche o l'if o l'else saranno sicuramente veri.
    {
        foreach (MixerChannel canale in _canali)
        {
            if (canale.Solo == true)
            {
                return true;
            }
        }
    return false;
    // si può scrivere anche semplicemente con     return _canali.Any(canale => canale.Solo);
    }
    public void ImpostaSolo(string nome, bool solo)
    {
        foreach (MixerChannel canale in _canali)
        {
            if (canale.Nome == nome)
            {
                canale.Solo = solo;
            }
        }
    }
    public float MixSample(float[] ingressi)
    {
        float master = 0f;
        bool solo = SoloOther();
        for (int i = 0; i < _canali.Count; i++)
        {
            if (_canali[i].Uscita == "Master")
            {
                master = master + _canali[i].GetOutputSample(ingressi[i], solo);
            }
        }
        foreach (Bus bus in _bus)
        {
        float sommaBus = 0f;
        for (int i = 0; i < _canali.Count; i++)
        {
            if (_canali[i].Uscita == bus.Nome)
            {
                sommaBus = sommaBus + _canali[i].GetOutputSample(ingressi[i], solo);
            }
        }
        master = master + bus.Process(sommaBus);
        }
        return master;
    }
    public void ImpostaUscita(string nome, string uscita)
    {
        foreach (MixerChannel canale in _canali)
        {
            if (canale.Nome == nome)
            {
                canale.Uscita = uscita;
            }
        }
    }
    private List<Bus> _bus = new List<Bus>();
    public void AggiungiBus(string nome, float volumeDb)
    {
        Bus nuovo = new Bus(nome, volumeDb);
        _bus.Add(nuovo);
    }
    public void AggiungiInsertBus(string nome, AudioEffect insert)
    {
        foreach (Bus bus in _bus)
        {
            if (bus.Nome == nome)
            {
                bus.AggiungiInsert(insert);
            }
        }
    }
    public int QuantiMuto()
    {
        return _canali.Count(canale => canale.Mute);
    }
    public List<string> QualiMuto()
    {
        List<string> muti = new List<string>();
        foreach (MixerChannel canale in _canali.Where(canale => canale.Mute))
        {
            muti.Add(canale.Nome);
        }
        return muti;
    }
    public void ImpostaPan(string nome, float pan)
    {
        foreach (MixerChannel canale in _canali)
        {
            if (nome == canale.Nome)
            {
                canale.Pan = pan;
            }
        }
    }
    public void ImpostaDuck(string nome, float duck)
    {
        foreach (Bus bus in _bus)
        {
            if (bus.Nome == nome)
            {
                bus.DuckDb = duck;
            }
        }
    }
    public float GetBusDb(string nome)
    {
        foreach (Bus bus in _bus)
        {
            if (bus.Nome == nome)
            {
                return bus.VolumeDb + bus.DuckDb;
            }
        }
        Console.WriteLine("Bus non esistente");
        return float.NegativeInfinity;
    }
    public SampleStereo MixSampleStereo(float[] ingressi)
    {
        float masterL = 0f;
        float masterR = 0f;
        bool solo = SoloOther();
        for (int i = 0; i < _canali.Count; i++)
            {
                if (_canali[i].Uscita == "Master")
            {
                SampleStereo intermedio = _canali[i].GetOutputStereo(ingressi[i], solo);
                masterL = masterL + intermedio.Left;
                masterR = masterR + intermedio.Right;
            }
            }
        foreach (Bus bus in _bus)
            {
                float busL = 0f;
                float busR = 0f;
                for (int i = 0; i < _canali.Count; i++)
                {
                    if (_canali[i].Uscita == bus.Nome)
                        {
                            SampleStereo intermedio = _canali[i].GetOutputStereo(ingressi[i], solo);
                            busL = busL + intermedio.Left;
                            busR = busR + intermedio.Right;
                        }   
                }
                busL = bus.Process(busL);
                busR = bus.Process(busR);
                masterL = masterL + busL;
                masterR = masterR + busR;
            }
    return new SampleStereo(masterL, masterR);
    }
}