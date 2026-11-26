class Polarity : AudioEffect
{
    public override float Process (float sample)
    {
        return -sample;
    }
}