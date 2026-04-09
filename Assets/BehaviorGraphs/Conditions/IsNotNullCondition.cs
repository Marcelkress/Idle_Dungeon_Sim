using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsNotNull", story: "Is [Object] not null", category: "Conditions", id: "dadacf71cd59450b6416d3864b4b2f75")]
public partial class IsNotNullCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Object;

    public override bool IsTrue()
    {
        if (Object != null)
            return true;
        else
            return false;
        
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
