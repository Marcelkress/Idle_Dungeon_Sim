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
        if (treasure.Value.isBeingAttacked)
        {
            isTreasureSafe.Value = false;
        }
        else
        {
            isTreasureSafe.Value = true;
        }
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

