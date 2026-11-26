class Gate : AudioEffect
{
    public float SogliaDb;
    private float _sogliaLinear;
    public Gate (float soglia)
    {
        SogliaDb = soglia;
        _sogliaLinear = (float)Math.Pow(10, soglia / 20);
    }
    public override float Process(float sample)
    {
        if (sample < _sogliaLinear && sample > -_sogliaLinear) // è il gate che se sta tra i valori di soglia non suona. non pensarlo come un gate che non suona solo sotto il valore di db
                                                // impostato. in lineare stiamo tra -1 e +1, (fase e controfase), quindi se imposto linear = 0.5,
                                                // non deve suonare se sta fra -0.5 e 0.5. è la distanza dallo 0 che dobbiamo vedere.
        {
            return 0;
        }
        else
        {
            return sample;
        }
    }
}