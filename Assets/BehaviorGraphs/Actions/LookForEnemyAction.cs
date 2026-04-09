using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Look for enemy", story: "Agent looks for enemies", category: "Action", id: "d90c624719ecf6eca5b15f7659cbcfec")]
public partial class LookForEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<string> Tag;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 agentPosition = Agent.Value.transform.position;
        
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag(Tag.Value);
        float closestDistanceSq = Mathf.Infinity;
        GameObject closestGameObject = null;

        if (gameObjects.Length == 0)
        {
            return Status.Running;
        }
            
        foreach (GameObject gameObject in gameObjects)
        {
            float distanceSq = Vector3.SqrMagnitude(agentPosition - gameObject.transform.position);
            if (closestGameObject == null || distanceSq < closestDistanceSq)
            {
                closestDistanceSq = distanceSq;
                closestGameObject = gameObject;
            }
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

