abstract class AudioEffect : IAudioProcessor
{
    public bool Bypass;

    public abstract float Process(float sample);
}