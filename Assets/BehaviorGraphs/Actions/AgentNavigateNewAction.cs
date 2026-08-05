using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AgentNavigateNEW", story: "[Agent] navigates to [target]", category: "Action", id: "01cf0c9ead1586713f27e20acd2cefb2")]
public partial class AgentNavigateNewAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<float> calculateNewTargetThreshold;
    [SerializeReference] public BlackboardVariable<float> stopThreshold;
    [SerializeReference] public BlackboardVariable<GameObject> treasureObj;

    private Vector3 navMeshTarget;
    private NavMeshAgent navMeshAgent;
    
    protected override Status OnStart()
    {
        navMeshAgent = Agent.Value.GetComponent<NavMeshAgent>();
        navMeshAgent.speed = speed;

        if (Target.Value == null)
            return Status.Success;
        
        navMeshAgent.SetDestination(Target.Value.transform.position);
        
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

