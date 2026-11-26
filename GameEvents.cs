class GameEvents
{
    public event Action<int> OnExplosion;
    public void Esplosione(int durata)
    {
        OnExplosion?.Invoke(durata);
    }
}