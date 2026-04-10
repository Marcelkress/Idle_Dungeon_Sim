using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Agent navigates to target", story: "[Agent] navigates to [target]", category: "Action", id: "def3dfe1ff696b5b09274684c11ce990")]
public partial class AgentNavigatesToTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<float> calculateNewPosThreshold;
    [SerializeReference] public BlackboardVariable<float> stopThreshold;
    private NavMeshAgent navMeshAgent;
    
    protected override Status OnStart()
    {
        navMeshAgent = Agent.Value.GetComponent<NavMeshAgent>();
        navMeshAgent.speed = speed;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
//        Debug.Log(Vector3.Distance(Agent.Value.transform.position, navMeshAgent.destination));
        

        if (!Target.Value.transform)
        { 
            return Status.Failure;
        }
        
        if (Vector3.Distance(Agent.Value.transform.position, navMeshAgent.destination) < calculateNewPosThreshold)
        {
            Vector3 targetPos = Target.Value.GetComponent<Collider>().ClosestPoint(Agent.Value.transform.position);
            navMeshAgent.SetDestination(targetPos);
            // Debug.Log("Set new target pos");
        }
        else
        {
            navMeshAgent.SetDestination(Target.Value.transform.position);
        }
        
        if (Vector3.Distance(Agent.Value.transform.position, navMeshAgent.destination) < stopThreshold)
        {
            return Status.Success;
        }
        
        //Debug.Log("Running");
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}