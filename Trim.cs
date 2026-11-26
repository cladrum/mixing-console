class Trim : AudioEffect
{
    public float GuadagnoDb;
    public Trim (float guadagnodb)
    {
        GuadagnoDb = guadagnodb;
    }
    public override float Process(float sample)
    {
        return (float)Math.Pow(10, GuadagnoDb / 20) * sample;
    }
}
