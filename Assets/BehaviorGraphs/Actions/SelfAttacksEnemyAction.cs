using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Self attacks enemy", story: "[Agent] attacks Target", category: "Action", id: "b786f04bfb4c45a394158ab933c23ae6")]
public partial class SelfAttacksEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Transform> attackPoint;
    [SerializeReference] public BlackboardVariable<float> attackInterval;
    [SerializeReference] public BlackboardVariable<float> attackRadius;
    [SerializeReference] public BlackboardVariable<string> enemyLayerMaskName;
    [SerializeReference] public BlackboardVariable<int> damage;
    [SerializeReference] public BlackboardVariable<bool> isTreasureSafe;
    [SerializeReference] public BlackboardVariable<TreasureHealth> treasureHealth;
    [SerializeReference] public BlackboardVariable<GameObject> currentTarget;
    [SerializeReference] public BlackboardVariable<EventChannel> enemyKilledEvent;

    private float timer;
    private Collider[] hits;
    private bool hasEngagedEnemy;
    private int enemyLayerMask;
    private Vector3 lookRot;
    
    protected override Status OnStart()
    {
        enemyLayerMask = LayerMask.GetMask(enemyLayerMaskName.Value);
        timer = 0;
        hasEngagedEnemy = false;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //Debug.Log(CurrentStatus);
        timer += Time.deltaTime;

        hits = Physics.OverlapSphere(attackPoint.Value.position, attackRadius.Value, enemyLayerMask);
        
        if (hits.Length == 0)
        {
            //Debug.Log("No enemies");
            return hasEngagedEnemy ? Status.Success : Status.Failure;
        }

        //Debug.Log(currentTarget.Value.name);
        //Debug.Log(lookRot);
        
        lookRot = currentTarget.Value.transform.position - Agent.Value.transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(lookRot);
        Vector3 targetEuler = targetRotation.eulerAngles;
        Vector3 currentEuler = Agent.Value.transform.eulerAngles;
        Agent.Value.transform.eulerAngles = new Vector3(currentEuler.x, targetEuler.y, currentEuler.z);

        hasEngagedEnemy = true;

        // Check if any recognized enemies are already dead BEFORE waiting for the attack interval.
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<EnemyHealth>(out var enemyHealth) && enemyHealth.dead)
            {
                return Status.Success;
            }
        }
        
       

        if (timer < attackInterval)
            return Status.Running;

        timer = 0;
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<EnemyHealth>(out var enemyHealth))
            {
                Debug.Log("Attack");
                enemyHealth.TakeDamage(damage.Value);

                if (enemyHealth.dead)
                {
                    enemyKilledEvent.Value.SendEventMessage();
                    return Status.Success;
                }
            }
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
       // Debug.Log("Ending state:" + CurrentStatus);
    }
}
