using ErisMath;
using ErisPhysics2D.Collider;

namespace SpoonWitch.Game.Entity.Actor.Enemy.Aspect.State.ArmState;

public class SwArmWindup : SwAspectArmState
{
    public override string Name => "windup";
    // public override void BeginState(string lastState)
    // {
    //     base.BeginState(lastState);
    //     Arm.SetTarget(Entity.Position);
    //     Arm.TipSpeed = StateM.Tracking ? Entity.BaseArmSpeed : Entity.BaseArmSpeed /3;
    //     StateM.VisionArea.Enabled = false;
    // }
    // public override void Update(double dt)
    // {
    //     base.Update(dt);
    //     Arm.SetTarget(Entity.Position);
    //     if(!Clock.IsRunning) StateM.SetState("awake");
    // }
    ErColliderBody? TargetBody;
    private ErVec2 GetTarget()
    {
        foreach (var item in StateM.VisionArea.Area.OverlappingBodies)
        {
            if(StateM.Tracking) TargetBody = item;
            return item.Position;
        }
        return Arm.TipPos;
    }
    public override void BeginState(string lastState)
    {
        Clock.Start(2);
        base.BeginState(lastState);
        Arm.TipSpeed = Entity.BaseArmSpeed/3;
        // Arm.SetSpineLength(MaxSpineLength);
    }
    public override void Update(double dt)
    {
        base.Update(dt);
        Arm.SetTarget(GetTarget());
        if(TargetBody is not null) Arm.SetTarget(TargetBody.Position);
        double len = MaxSpineLength * (1-Clock.Progress);
        Arm.SetSpineLength(len);
        if(!Clock.IsRunning) StateM.SetState("attacking");
        // if(Arm.IsAtTarget || Arm.TargetOutOfReach)
        // {
        //     StateM.SetState("cooldown");
        //     TargetBody = null;
        // }
    }

}
