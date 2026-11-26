static class Orologio
{
    public static int Tick = 500;
    public static int Ora = 0;
    public static void AvanzaTempo()
    {
        Ora = Ora + Tick;
    }
}