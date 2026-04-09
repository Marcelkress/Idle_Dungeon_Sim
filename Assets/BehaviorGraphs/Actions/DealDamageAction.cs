using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Deal damage", story: "Agent attacks [Target]", category: "Action", id: "12904591ec732af2bb2779fd2e252c12")]
public partial class DealDamageAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<int> damage;

    protected override Status OnStart()
    {
        if (Target.Value.TryGetComponent<EnemyHealth>(out EnemyHealth health))
        {
            health.TakeDamage(damage);
            return Status.Success;
        }
        else
        {
            return Status.Failure;
        }
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

