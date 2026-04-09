using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Heal", story: "[Agent] [Heals]", category: "Action", id: "bcb058e38df3a17cabb23108cc6b26cc")]
public partial class HealAction : Action
{
    [SerializeReference] public BlackboardVariable<PlayerHealth> Agent;
    [SerializeReference] public BlackboardVariable<HealStation> Heals;

    protected override Status OnStart()
    {
        Debug.Log("Agent healing now");
        Agent.Value.Heal(Heals.Value.Heal());
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

