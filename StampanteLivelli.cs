class StampanteLivelli
    {
        public void Stampa(List<LivelloCanale> lista)
        {
            foreach (LivelloCanale canale in lista)
            {
                Console.WriteLine($"{canale.Nome}, {canale.Gain}");
            }
        }
    }