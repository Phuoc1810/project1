using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class enemyai : MonoBehaviour
{
    [Header("Pathfinding")]
    public Transform target;
    public float activateDistance = 500f;
    public float pathUpdateSeconds = 0.5f;


    [Header("physics")]
    public float speed = 200f;
    public float nextwaypointdistance = 3f;

    [Header("custom behavior")]
    public bool followenabled = true;
    public bool directionlookenabled = true;

    private Path path;
    private int currenwaypoint = 0;
    Seeker seeker;
    Rigidbody2D rb;
    
    public void Start()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        InvokeRepeating("UpdatePath", 0f, pathUpdateSeconds);
        
    }
    private void FixedUpdate()
    {
        if(TargetInDistance()&&followenabled)
        {
            Pathfollow();
        }
    }
    private void UpdatePath()
    {
        if(followenabled && TargetInDistance()&& seeker.IsDone())
        { 
                seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
        
    }
    private void Pathfollow()
    {
        if(path==null)
        {
            return;
        }
        if(currenwaypoint>=path.vectorPath.Count) 
        {
            return;
        }
        Vector2 direction = ((Vector2)path.vectorPath[currenwaypoint] - rb.position).normalized;
        Vector2 force = direction * speed * Time.deltaTime;

        rb.AddForce(force);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currenwaypoint]);
        if(distance<nextwaypointdistance)
        {
            currenwaypoint++;
        }
        if(directionlookenabled)
        {
            if(rb.velocity.x>0.05f)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else if(rb.velocity.x<-0.05f)
            {
                transform.localScale = new Vector3(-1f * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }
    }
  
    private bool TargetInDistance()
    {
        return Vector2.Distance(transform.position ,target.transform.position) < activateDistance;
    }

    private void OnPathComplete(Path p)
    {
        if(!p.error)
        {
            path = p;
            currenwaypoint = 0;
        }
    }
}
