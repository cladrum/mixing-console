class DuckingController
{
    private Mixer _mixer;
    public string NomeBus = "Music";
    public float DuckDb = -6f;
    public int DuckFine = int.MaxValue;
    public DuckingController (Mixer mixer)
    {
        _mixer = mixer;
    }
    public void DuckAvvia(int durataMs)
    {
    DuckFine = Orologio.Ora + durataMs;
    _mixer.ImpostaDuck(NomeBus, DuckDb);
    }
    public void Aggiorna()
    {
        if (Orologio.Ora >= DuckFine)
        {
            _mixer.ImpostaDuck(NomeBus, 0f);
            DuckFine = int.MaxValue;
        }
    }
}