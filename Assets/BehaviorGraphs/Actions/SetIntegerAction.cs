using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set integer", story: "Set [integer] to [health]", category: "Action", id: "29f6b118c5b2bccb6f2f93b028abb97d")]
public partial class SetIntegerAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Integer;
    [SerializeReference] public BlackboardVariable<PlayerHealth> Health;

    protected override Status OnStart()
    {
        Integer.Value = Health.Value.currentHealth;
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

