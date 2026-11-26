Mixer banco = new Mixer();
banco.AggiungiBus("Music", 0f);
banco.AggiungiCanale("Musica", 0f, false);
banco.ImpostaUscita("Musica", "Music");
GameEvents eventi = new GameEvents();
DuckingController controllatore = new DuckingController(banco);
eventi.OnExplosion += controllatore.DuckAvvia;
while (Orologio.Ora <= 3000)
{
    if (Orologio.Ora == 1000)
    {
        eventi.Esplosione(2000);
    }
    controllatore.Aggiorna();
    Console.WriteLine($"t = {Orologio.Ora / 1000f} -- Music {banco.GetBusDb("Music")}");
    Orologio.AvanzaTempo();
}