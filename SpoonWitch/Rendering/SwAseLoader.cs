using AsepriteDotNet;
using AsepriteDotNet.Aseprite;
using AsepriteDotNet.Aseprite.Types;
using AsepriteDotNet.IO;
using AsepriteDotNet.Processors;

namespace SpoonWitch.Rendering;

public class SwAseLoader
{
    private readonly Dictionary<string, AsepriteFile> Lookup = [];
    private bool TryGetFile(out AsepriteFile file, string filepath)
    {
        filepath = Path.GetFullPath(filepath);
        if(Lookup.TryGetValue(filepath, out file!)) return true;
        try
        {
            file = AsepriteFileLoader.FromFile(filepath);
            Lookup.Add(filepath, file);
            return true;
        }
        catch
        {
            file = default;
            return false;
        }
    }
    public bool TryLoadAnim(out SwAnimation animation, string filepath, string animName)
    {
        animation = default;
        if(!TryGetFile(out var file, filepath)) return false;
        AsepriteTag? tag = null;
        foreach (var t in file.Tags)
        {
            if(t.Name == animName)
            {
                tag = t;
                break;
            }
        }
        if(tag is null) return false;
        var firstFrame = file.Frames[tag.From];
        var size = firstFrame.Size;
        TimeSpan dur = firstFrame.Duration;
        double fps = 1.0 / dur.Milliseconds;
        bool hFlip = tag.UserData.Text?.Contains("fliph") ?? false;
        SwAnimationState state = new();
        SwAnimationState.Set(ref state, fps:fps, hFlip:hFlip, isLooping: tag.Repeat != 0);
        SwFrame[] frames = new SwFrame[tag.To - tag.From + 1];
        for(int idx = 0; idx < frames.Length; idx++)
        {
            var aseFrame = file.Frames[idx + tag.From];
        }
        animation = new(animName, frames, new(size.Width, size.Height), state);
        return true;
    }
}
