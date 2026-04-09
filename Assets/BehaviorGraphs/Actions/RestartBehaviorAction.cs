using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RestartBehavior", story: "Restart Behavior", category: "Action", id: "5deb5e87421ff4de7bc931352b31363b")]
public partial class RestartBehaviorAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    private BehaviorGraphAgent behaviorGraph;
    
    protected override Status OnStart()
    {
        behaviorGraph = Agent.Value.GetComponent<BehaviorGraphAgent>();
        
        behaviorGraph.Restart();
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

