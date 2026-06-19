using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public float chaseDistance;

    public float lastSawPlayerTimer;
    public float maxSuspiciousTimer = 3f;

    public Transform guardTransform;
    public Transform playerTransform;
    NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        agent = GetComponent<NavMeshAgent>();

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Application.targetFrameRate = 60;
        ChasePlayer();

    }

    public void ChasePlayer()
    {
        float distanceToPlayer = Vector3.Distance(playerTransform.position, transform.position); //player とenemyの間の距離を調べる

        if (distanceToPlayer <= chaseDistance)　
        {
            lastSawPlayerTimer = 0;
            agent.SetDestination(playerTransform.position);　　　//追いかける
        }
        else if (lastSawPlayerTimer < maxSuspiciousTimer)      
        {
            lastSawPlayerTimer += Time.deltaTime;
            if (lastSawPlayerTimer >= maxSuspiciousTimer)        //決まってる時間を過ぎると　元の位置へ戻る
            {
                ReturnGuardPosition();
            }
        }
        //else //元の位置へ戻る
        //{
        //    ReturnGuardPosition();
        //}
    }

    public void ReturnGuardPosition()　　　　　　　　　　//
    {
        agent.SetDestination(guardTransform.position);
    }

    private void OnDrawGizmos()                         //scene view の中で敵の追いかけるrangeを見たくてこう書いた
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseDistance);
    }


}
