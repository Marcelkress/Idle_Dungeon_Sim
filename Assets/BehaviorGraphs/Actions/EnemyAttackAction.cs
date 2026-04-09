using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyAttack", story: "[Agent] [attacks] [target]", category: "Action", id: "11d04613a76806d06227d8e8a3c5a1eb")]
public partial class EnemyAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<int> damage;
    [SerializeReference] public BlackboardVariable<float> attackInterval;
    [SerializeReference] public BlackboardVariable<float> attackRadius;
    [SerializeReference] public BlackboardVariable<string> hitLayerMaskString;
    [SerializeReference] public BlackboardVariable<Transform> attackPoint;

    private float timer;
    private Collider[] hits;
    private int hitLayerMask;
    private bool hasEngagedEnemy;
    
    protected override Status OnStart()
    {
        hitLayerMask = LayerMask.GetMask(hitLayerMaskString.Value);
        timer = 0;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        timer += Time.deltaTime;
        
        hits = Physics.OverlapSphere(attackPoint.Value.position, attackRadius.Value, hitLayerMask);

        if (hits.Length == 0)
        {
            return hasEngagedEnemy ? Status.Success : Status.Failure;
        }

        hasEngagedEnemy = true;

        // Check if any recognized enemies are already dead BEFORE waiting for the attack interval.
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<IHealth>(out IHealth health) && health.GetHealth() == 0) 
            {
                return Status.Success;
            }
        }

        if (timer < attackInterval)
            return Status.Running;

        timer = 0;
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<IHealth>(out var health))
            {
               // Debug.Log("Enemy Attacks player");
                health.TakeDamage(damage.Value);

                if (health.GetHealth() == 0)
                {
                    return Status.Success;
                }
            }
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        
    }
}

