using System.Collections.Immutable;
using Noname;
using UnityEngine;

namespace Nebula.Eva;

//TODO: In the future make a centralised manager to sync changes and conserve memory by linking to the same AnimManager
//We dub this centralised manager the "EvaManagerManger" lol

public class EvaManager
{
    public readonly EvaListener EvaListener;
    private Dictionary<EvaClip, EvaLocation> _clipLocations;

    public ImmutableDictionary<string, EvaAnimationManager> AnimationManagers =>
        _animationManagers.ToImmutableDictionary();
    private Dictionary<string, EvaAnimationManager> _animationManagers;

    public EvaManager(EvaListener eva)
    {
        EvaListener = eva;
        _clipLocations = GetLocations();
        _animationManagers = CreateAnimManagers();
    }

    private Dictionary<string, EvaAnimationManager> CreateAnimManagers() //This is so inefficient, fix this in the future
    {
        Dictionary<string, EvaAnimationManager> animationManagers = new Dictionary<string, EvaAnimationManager>();
        Dictionary<string, List<AnimationTracks>> tracks = new Dictionary<string, List<AnimationTracks>>();
        
        foreach (EvaTracks evaTracks in EvaListener.evaTracks)
        {
            foreach (AnimationTracks animationTracks in evaTracks.animationTracks)
            {
                if (tracks.TryGetValue(animationTracks.clip.name, out List<AnimationTracks> trackList))
                {
                    trackList.Add(animationTracks);
                }
                else
                {
                    tracks.Add(animationTracks.clip.name, new List<AnimationTracks> { animationTracks });
                }
            }
        }

        foreach (KeyValuePair<string, List<AnimationTracks>> kvp in tracks)
        {
            EvaAnimationManager animationManager = new EvaAnimationManager(this, kvp.Value.ToArray());
            animationManagers.Add(kvp.Key, animationManager);
        }
        return animationManagers;
    }

    private Dictionary<EvaClip, EvaLocation> GetLocations()
    {
        Dictionary<EvaClip, EvaLocation> locations = new Dictionary<EvaClip, EvaLocation>();
        foreach (EvaTracks evaTracks in EvaListener._evaTracks)
        {
            foreach (AnimationTracks animationTracks in evaTracks.animationTracks)
            {
                foreach (EvaTrack evaTrack in animationTracks.tracks)
                {
                    foreach (EvaClip clip in evaTrack.clips)
                    {
                        EvaLocation location = new EvaLocation(
                            evaTracks,
                            animationTracks,
                            evaTrack,
                            clip,
                            EvaListener);
                        locations.Add(clip, location);
                    }
                }
            }
        }
        return locations;
    }

    public void Add(EvaClip clip, string animationName)
    {
        EvaAnimationManager animationManager = _animationManagers[animationName];
        animationManager.AddClip(clip);
        foreach (Il2CppSystem.Collections.Generic.KeyValuePair<AnimationClip,
                         Il2CppSystem.Collections.Generic.List<EvaTrack>>
                     kvp in EvaListener._tracksByAnim)
        {
            if (kvp.Key.name == animationName)
            {
                kvp.Value.Add(animationManager.GetOrAddNebulaTrack());
            }
        }
        //TODO: Sync the adding
    }

    public void Remove(EvaClip clip)
    {
        if (_clipLocations.TryGetValue(clip, out EvaLocation loc))
        {
            loc.EvaTrack.clips.Remove(clip);
            //TODO: Sync the removal
        } 
        else 
        {
            Plugin.logger.LogError($"Failed to remove clip {clip.name}, the clip was not found in this EvaManager");
        }
    }
}