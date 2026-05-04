using System;
using TMPro;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Text", story: "Set [TMPText] to [string]", category: "Action", id: "55151a7831c05e3b993a4beedce5e3e5")]
public partial class SetTextAction : Action
{
    [SerializeReference] public BlackboardVariable<TMP_Text> TMPText;
    [SerializeReference] public BlackboardVariable<string> String;

    protected override Status OnStart()
    {
        TMPText.Value.text = String.Value;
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

