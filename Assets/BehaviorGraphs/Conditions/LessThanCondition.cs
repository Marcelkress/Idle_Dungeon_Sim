using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Less than", story: "Is [value] less than [comparison]", category: "Conditions", id: "ffb197f8a7047b4aeb595c3ffc2e81b7")]
public partial class LessThanCondition : Condition
{
    [SerializeReference] public BlackboardVariable<int> Value;
    [SerializeReference] public BlackboardVariable<int> Comparison;

    public override bool IsTrue()
    {
        if (Value.Value < Comparison.Value)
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
