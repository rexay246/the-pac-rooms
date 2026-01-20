using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public interface IEnemyState
{
    void Enter(EnemyController enemy);
    void Update(EnemyController enemy);
    void Exit(EnemyController enemy);
}

[System.Serializable]
public class PatrolState : IEnemyState
{
    [SerializeField] private float speed = 3f;
    public void Enter(EnemyController enemy)
    {
        enemy.GetPath().Clear();
        enemy.ChangeSpeed(speed);
    }

    public void Update(EnemyController enemy)
    {
        List<Node> enemyPath = enemy.GetPath();
        if (enemyPath.Count == 0)
        {
            enemy.SetPath(AStarManager.instance.GeneratePath(enemy.GetCurrentNode(),
                AStarManager.instance.FindRandomNode()));

        }

        if (enemy.CanSeePlayer() || 
            (enemy.isPlayerRunning() && enemy.PlayerWithinHearingRadius()))
        {
            enemy.ChangeState(enemy.chaseState);
            return;
        }
    }

    public void Exit(EnemyController enemy) {
        enemy.GetPath().Clear();
    }
}

[System.Serializable]
public class ChaseState : IEnemyState
{
    [SerializeField] private float speed = 6f;
    public void Enter(EnemyController enemy)
    {
        enemy.ChangeSpeed(speed);
    }

    public void Update(EnemyController enemy)
    {
        List<Node> enemyPath = enemy.GetPath();
        if (enemyPath.Count == 0)
        {
            enemy.SetPath(AStarManager.instance.GeneratePath(enemy.GetCurrentNode(),
                AStarManager.instance.FindNearestNode(enemy.getPlayer().transform.position)));

        }

        if (enemy.CanSeePlayer() || (enemy.isPlayerRunning() && enemy.PlayerWithinHearingRadius()))
            return;

        if (enemy.PlayerWithinTrailingRadius())
        {
            enemy.ChangeState(enemy.trailState);
        }
        else
        {
            enemy.ChangeState(enemy.patrolState);
        }
    }

    public void Exit(EnemyController enemy) { }
}

[System.Serializable]
public class TrailState : IEnemyState
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float predictedTime = 0.1f;

    public void Enter(EnemyController enemy)
    {
        enemy.ChangeSpeed(speed);
    }

    public void Update(EnemyController enemy)
    {
        List<Node> enemyPath = enemy.GetPath();
        if (enemyPath.Count == 0)
        {
            enemy.SetPath(AStarManager.instance.GeneratePath(enemy.GetCurrentNode(),
                AStarManager.instance.FindNearestNode((Vector2)enemy.getPlayer().transform.position + 
                enemy.getPlayer().GetRigidbody2D().linearVelocity * -1 * predictedTime)));

        }

        if (enemy.CanSeePlayer() || (enemy.isPlayerRunning() && enemy.PlayerWithinHearingRadius()))
        {
            enemy.ChangeState(enemy.chaseState);
            return;
        }

        if (!enemy.PlayerWithinTrailingRadius())
        {
            enemy.ChangeState(enemy.patrolState);
        }
    }

    public void Exit(EnemyController enemy) { }
}

public class EnemyController : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private LayerMask layermask;

    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private float laggingChaseRadius = 10f;
    [SerializeField] private float hearingRadius = 40f;

    [SerializeField] public PatrolState patrolState;
    [SerializeField] public ChaseState chaseState;
    [SerializeField] public TrailState trailState;

    private Node currentNode;
    private List<Node> path = new List<Node>();
    private float currentSpeed;

    private IEnemyState currentState;

    private void Start()
    {
        //currentState = StateMachine.Patrol;
        ChangeState(patrolState);
        currentNode = AStarManager.instance.FindRandomNode();
        transform.position = currentNode.transform.position;
    }

    private void Update()
    {
        currentState?.Update(this);
        CreatePath();
    }

    public void ChangeState(IEnemyState newState)
    {
        currentState?.Exit(this);
        currentState = newState;
        currentState.Enter(this);
    }

    //void Patrol()
    //{
    //    //currentSpeed = patrolSpeed;
    //    if (path.Count == 0)
    //    {
    //        path = AStarManager.instance.GeneratePath(currentNode, 
    //            AStarManager.instance.FindRandomNode());

    //    }
    //}

    //void Engage()
    //{
    //    currentSpeed = chaseSpeed;
    //    if (path.Count == 0)
    //    {
    //        path = AStarManager.instance.GeneratePath(currentNode, 
    //            AStarManager.instance.FindNearestNode(player.transform.position));

    //    }
    //}

    //void Trailing()
    //{
    //    currentSpeed = trailSpeed;
    //    if (path.Count == 0)
    //    {
    //        path = AStarManager.instance.GeneratePath(currentNode,
    //            AStarManager.instance.FindNearestNode(player.transform.position));

    //    }
    //}

    void CreatePath()
    {
        if (path.Count > 0)
        {
            int x = 0;
            transform.position = Vector3.MoveTowards(transform.position, 
                new Vector3(path[x].transform.position.x, path[x].transform.position.y, 0),
                currentSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, path[x].transform.position) < 0.1f)
            {
                currentNode = path[x];
                path.RemoveAt(x);
            }
        }
    }

    public bool CanSeePlayer()
    {
        bool playerClose = Vector2.Distance(transform.position, player.transform.position) < detectionRadius;
        bool playerSeen = false;
        if (playerClose)
        {
            playerSeen = !Physics2D.Linecast(transform.position, player.transform.position, layermask);

            //Debug
            if (!playerSeen)
            {
                Debug.DrawLine(transform.position, player.transform.position, Color.red);
            }
            else
            {
                Debug.DrawLine(transform.position, player.transform.position, Color.green);
            }
        }
        return playerSeen;
    }

    public bool PlayerWithinTrailingRadius()
    {
        return Vector2.Distance(transform.position, player.transform.position) < laggingChaseRadius;
    }

    public bool PlayerWithinHearingRadius()
    {
        return Vector2.Distance(transform.position, player.transform.position) < hearingRadius;
    }

    public void ChangeSpeed(float speed)
    {
        currentSpeed = speed;
    }

    public List<Node> GetPath()
    {
        return path;
    }

    public void SetPath(List<Node> path)
    {
        this.path = path;
    }

    public Node GetCurrentNode()
    {
        return currentNode;
    }

    public PlayerController getPlayer()
    {
        return player;
    }

    public bool isPlayerRunning()
    {
        return player.isPlayerRunning();
    }
}
