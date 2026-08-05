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
    [SerializeReference] public BlackboardVariable<float> calculateNewTargetThreshold;
    [SerializeReference] public BlackboardVariable<float> stopThreshold;
    [SerializeReference] public BlackboardVariable<GameObject> treasureObj;
    [SerializeReference] public BlackboardVariable<float> enemySpeed;
    
    private Vector3 navMeshTarget;
    private NavMeshAgent navMeshAgent;
    
    private NavMeshPath pathToEnemy;
    private NavMeshPath treasurePath;
    private NavMeshPath enemyPathToTarget;
    
    private float agentDistToTreasure;
    private float agentDistToEnemy;
    private Vector3 targetPos;
    private float enemyDistToTarget;
    
    protected override Status OnStart()
    {
        navMeshAgent = Agent.Value.GetComponent<NavMeshAgent>();
        navMeshAgent.speed = speed;

        if (Target.Value == null)
            return Status.Success;
        
        targetPos = Target.Value.GetComponent<Collider>().ClosestPoint(Agent.Value.transform.position);
        navMeshAgent.SetDestination(targetPos);
        
        pathToEnemy = navMeshAgent.path;
        agentDistToEnemy = 0;

        if (pathToEnemy.status == NavMeshPathStatus.PathComplete)
        {
            //Debug.Log("PathComplete");
                
            for (int i = 1; i < pathToEnemy.corners.Length; i++)
            {
                agentDistToEnemy += Vector3.Distance(pathToEnemy.corners[i - 1], pathToEnemy.corners[i]);
            }
        }

        navMeshAgent.SetDestination(treasureObj.Value.transform.position);
        
        treasurePath = navMeshAgent.path;
        agentDistToTreasure = 0;

        if (treasurePath.status == NavMeshPathStatus.PathComplete)
        {
            //Debug.Log("PathComplete");
                
            for (int i = 1; i < treasurePath.corners.Length; i++)
            {
                agentDistToTreasure += Vector3.Distance(treasurePath.corners[i - 1], treasurePath.corners[i]);
            }
        }

        if (!Target.Value.TryGetComponent<NavMeshAgent>(out var agent))
            return Status.Running;
        
        enemyPathToTarget = agent.path;
        
        if (enemyPathToTarget.status == NavMeshPathStatus.PathComplete)
        {
            //Debug.Log("PathComplete");
                
            for (int i = 1; i < enemyPathToTarget.corners.Length; i++)
            {
                enemyDistToTarget += Vector3.Distance(enemyPathToTarget.corners[i - 1], enemyPathToTarget.corners[i]);
            }
        }
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        
       // Debug.Log(Vector3.Distance(Agent.Value.transform.position, navMeshAgent.destination));
        if (Target.Value == null) 
        {
            return Status.Success;
        }
        
        targetPos = Target.Value.GetComponent<Collider>().ClosestPoint(Agent.Value.transform.position);
        
        float agentTimeToTreasure = agentDistToTreasure * speed;
        float agentTimeToEnemy = agentDistToEnemy;
        float enemyTimeToTarget = enemyDistToTarget * enemySpeed;

       // if (agentTimeToEnemy <= enemyTimeToTarget)
        //{
            Debug.Log("Setting target to enemy");
            navMeshTarget = targetPos;
        //}
        /*
        else if (agentTimeToEnemy > enemyTimeToTarget && agentTimeToTreasure < enemyTimeToTarget)
        {
            Debug.Log("Setting target to treasure");
            navMeshTarget = treasureObj.Value.transform.position;
        }
        else
        {
            Debug.Log("Setting target to treasure");
            navMeshTarget = treasureObj.Value.transform.position;
        }
        */

        navMeshAgent.SetDestination(navMeshTarget);
        
        if (Vector3.Distance(Agent.Value.transform.position, navMeshAgent.destination) < calculateNewTargetThreshold)
        {
            navMeshAgent.SetDestination(Target.Value.GetComponent<Collider>()
                .ClosestPoint(Agent.Value.transform.position));
        }
        
        if (Vector3.Distance(Agent.Value.transform.position, navMeshAgent.destination) < stopThreshold)
        {
            return Status.Success;
        }
            
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}