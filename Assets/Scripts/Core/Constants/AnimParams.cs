using UnityEngine;

public static class AnimParams
{
    public static readonly int Velocity = Animator.StringToHash("Velocity");
    public static readonly int Attack = Animator.StringToHash("Attacking");
    public static readonly int Death = Animator.StringToHash("Deathing");
    public static readonly int Jump = Animator.StringToHash("Jumping");
    public static readonly int Scream = Animator.StringToHash("Screaming");
    public static readonly int Crawl = Animator.StringToHash("IsCrawling");
}
