using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Is null", story: "Is [object] null", category: "Conditions", id: "d723d7e28fd7d43f9c250391d5f8b79c")]
public partial class IsNullCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Object;

    public override bool IsTrue()
    {
        if (Object.Value.transform == null)
            return true;
        
        return false;
    }

    public override void OnStart()
    {
        IsTrue();
    }

    public override void OnEnd()
    {
    }
}
