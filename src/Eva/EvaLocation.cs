using Noname;

namespace Nebula.Eva;

public struct EvaLocation
{
    public readonly EvaListener EvaListener;
    public readonly EvaTracks EvaTracks;
    public readonly AnimationTracks AnimationTracks;
    public readonly EvaTrack EvaTrack;
    public readonly EvaClip EvaClip;

    public EvaLocation(EvaTracks evaTracks, AnimationTracks animationTracks, EvaTrack evaTrack, EvaClip evaClip,  EvaListener evaListener)
    {
        EvaTracks = evaTracks;
        AnimationTracks = animationTracks;
        EvaTrack = evaTrack;
        EvaClip = evaClip;
        EvaListener = evaListener;
    }
}