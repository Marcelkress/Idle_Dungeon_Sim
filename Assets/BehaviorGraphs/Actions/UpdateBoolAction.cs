using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UpdateBool", story: "Update bool [Bool]", category: "Action", id: "9bb54a98a140f042210e894ff8cc153e")]
public partial class UpdateBoolAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> Bool;
    protected override Status OnStart()
    {
        Debug.Log("Setting new val");
        Bool.Value = true;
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

