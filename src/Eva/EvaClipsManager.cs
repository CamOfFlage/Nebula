using Noname;
using UnityEngine;

namespace Nebula.Eva;

//TODO: Make this setup less horrible
//TODO: Extend this with custom functionality based on the type of clip
public class EvaClipsManager<T> : EvaClipsManager where T : EvaClip
{
    private List<T> _clips =  new List<T>();

    public override EvaClip GetClip(int index)
    {
        return _clips[index];
    }

    public override void AddClip(EvaClip clip)
    {
        T? typeClip = clip.TryCast<T>();
        if (typeClip == null)
        {
            Plugin.logger.LogWarning("The given clip is not the correct type");
            return;
        }
        else
        {
            _clips.Add(typeClip);
            SortClips();
        }
    }

    private void SortClips()
    {
        T[] clipArray = _clips.ToArray();
        Array.Sort(clipArray, (x, y)  => x.start.CompareTo(y.start));
        _clips = clipArray.ToList();
    }
}

public abstract class EvaClipsManager
{
    protected EvaAnimationManager EvaAnimationManager;
    private static EvaClipsManager Create(Type type)
    {
        Type managerType = typeof(EvaClipsManager<>).MakeGenericType(type);
        return (EvaClipsManager) Activator.CreateInstance(managerType);
    }

    public static EvaClipsManager Create(Type type, EvaAnimationManager animationManager)
    {
        EvaClipsManager manager = Create(type);
        manager.EvaAnimationManager = animationManager;
        return manager;
    }

    public abstract EvaClip GetClip(int index);
    public abstract void AddClip(EvaClip clip);
}