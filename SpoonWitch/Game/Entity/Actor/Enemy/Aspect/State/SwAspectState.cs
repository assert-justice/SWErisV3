using Eris;
using SpoonWitch.Game.Entity.Actor.Enemy.Aspect.State.ArmState;
using SpoonWitch.Game.Entity.Component;
using SpoonWitch.Game.Entity.Component.Ik;
using SpoonWitch.Game.Entity.Component.Ik.AspectLegs;
using SpoonWitch.Game.Entity.Component.Ik.Tentacle;
using SpoonWitch.Game.Entity.Component.State;
using SpoonWitch.Rendering;

namespace SpoonWitch.Game.Entity.Actor.Enemy.Aspect.State;

public abstract class SwAspectState: SwState<SwAspect>
{
    /*
    States needed:
    Asleep
    Wake
    Stationary
    BeginPhase2
    RangedAttack
    MeleeAttack
    Chasing
    Wandering
    Resting (taking a breather after damage thresholds)
    Dead
    */
    protected SwSprite BodySprite = null!;
    protected SwTentacleComponent RightArm = null!;
    protected SwTentacleComponent LeftArm = null!;
    protected SwArmStateMachine LeftArmState = null!;
    protected SwArmStateMachine RightArmState = null!;
    protected SwAspectLegsComponent Legs = null!;
    public override void Ready()
    {
        base.Ready();
        BodySprite = Entity.GetComponent<SwSpriteComponent>("body")?.Sprite!;
        RightArm = Entity.GetComponent<SwTentacleComponent>("right_arm")!;
        LeftArm = Entity.GetComponent<SwTentacleComponent>("left_arm")!;
        RightArmState = Entity.GetComponent<SwArmStateMachine>("right_arm_state")!;
        LeftArmState = Entity.GetComponent<SwArmStateMachine>("left_arm_state")!;
        Legs = Entity.GetComponent<SwAspectLegsComponent>("legs")!;
    }
    // public override void BeginState(string lastState)
    // {
    //     base.BeginState(lastState);
    //     ErEngine.Log(Name);
    // }
    public static SwStateMachine<SwAspect> GetStateMachine(SwAspect parent, string name)
    {
        return new(parent, name, [
            new SwAspectAsleep(),
            new SwAspectWake(),
            new SwAspectDead(),
            new SwAspectStationary(),
            new SwAspectWandering(),
            new SwAspectUproot(),
            new SwAspectChasing(),
        ]);
    }
}
