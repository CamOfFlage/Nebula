using System.Collections.Immutable;
using Il2CppInterop.Runtime;
using Nebula.Reflection;
using Noname;

namespace Nebula.Eva;

public class EvaAnimationManager //Keeps track of all eva management for a specific animation 
{
    public ImmutableArray<AnimationTracks> AnimationTracks => _animationTracks.ToImmutableArray();
    private readonly List<AnimationTracks> _animationTracks;
    
    public ImmutableDictionary<Type, EvaClipsManager> ClipTypes => _clipTypes.ToImmutableDictionary();
    private Dictionary<Type, EvaClipsManager> _clipTypes;
    
    private readonly EvaManager _evaManager;
    
    internal const string NebulaTrackName = "Nebula";
    
    /*
    public EvaAnimationManager(EvaManager evaManager, string animationName)
    {
        _evaManager = evaManager;
        _animationTracks = GetRelevantAnimationTracks(animationName);
    }
    */

    public EvaAnimationManager(EvaManager evaManager, AnimationTracks[] animationTracks)
    {
        _evaManager = evaManager;
        _animationTracks = new List<AnimationTracks>(animationTracks);
        _clipTypes = GetClipsManagers();
    }

    private Dictionary<Type, EvaClipsManager> GetClipsManagers()
    {
        Dictionary<Type, EvaClipsManager> clipsManagers = new Dictionary<Type, EvaClipsManager>();
        Dictionary<Type, List<EvaClip>> typeClips = new Dictionary<Type, List<EvaClip>>();
        
        foreach (AnimationTracks animationTracks in _animationTracks)
        {
            foreach (EvaTrack evaTrack in animationTracks.tracks)
            {
                foreach (EvaClip clip in evaTrack.clips)
                {
                    Type clipType = Il2CppTypeHelper.FindType(clip);
                    Plugin.logger.LogMessage($"{clip.name}: {clipType.FullName}");
                    if (typeClips.TryGetValue(clipType, out List<EvaClip> evaClips))
                    {
                        Plugin.logger.LogDebug("Exists");
                        evaClips.Add(clip);
                    }
                    else
                    {
                        Plugin.logger.LogDebug("Adding");
                        typeClips.Add(clipType, new List<EvaClip> { clip });
                    }
                }
            }
        }

        foreach (KeyValuePair<Type, List<EvaClip>> typeClip in typeClips)
        {
            EvaClipsManager clipsManager = EvaClipsManager.Create(typeClip.Key, this);
            foreach (EvaClip clip in typeClip.Value)
            {
                clipsManager.AddClip(clip);
            }
            clipsManagers.Add(typeClip.Key, clipsManager);
        }
        return  clipsManagers;
    }

    internal void RegisterExistingClip() //TODO
    {
        throw new NotImplementedException();
    }
    
    public void AddClip(EvaClip clip)
    {
        GetOrAddNebulaTrack().clips.Add(clip);
    }
    
    internal EvaTrack GetOrAddNebulaTrack() //TODO: Optimise this to save the value instead of refinding it each time
    {
        foreach (EvaTrack evaTrack in AnimationTracks[0].tracks)
        {
            if (evaTrack.name == NebulaTrackName)
            {
                return evaTrack;
            }
        }
        EvaTrack newTrack = new EvaTrack();
        newTrack.name = NebulaTrackName;
        AnimationTracks[0].tracks.Add(newTrack);
        return newTrack;
    }

    private List<AnimationTracks> GetRelevantAnimationTracks(string animationName)
    {
        List<AnimationTracks> tracks = new List<AnimationTracks>();
        foreach (EvaTracks evaTracks in _evaManager.EvaListener.evaTracks)
        {
            foreach (AnimationTracks animationTracks in evaTracks.animationTracks)
            {
                if (animationTracks.clip.name == animationName)
                {
                    tracks.Add(animationTracks);
                }
            }
        }
        return tracks;
    }

    public bool Contains(EvaClip clip)
    {
        foreach (AnimationTracks animationTracks in _animationTracks)
        {
            foreach (EvaTrack evaTrack in animationTracks.tracks)
            {
                foreach (EvaClip evaClip in evaTrack.clips)
                {
                    if (evaClip.name == clip.name)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
}