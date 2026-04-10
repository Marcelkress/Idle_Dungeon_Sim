using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EvaluateBool", story: "Evaluate treasure safety", category: "Action", id: "59c7e15df73a1e09eac49ce683c09474")]
public partial class EvaluateBoolAction : Action
{
    [SerializeReference] public BlackboardVariable<TreasureHealth> treasure;
    [SerializeReference] public BlackboardVariable<bool> isTreasureSafe;
    
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (treasure.Value.isBeingAttacked)
        {
            isTreasureSafe.Value = false;
            return Status.Success;
        }
        
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

