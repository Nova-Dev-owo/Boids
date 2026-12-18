using Unity.VisualScripting;
using UnityEngine;

public class BoidsBehaviour : MonoBehaviour
{
    Rigidbody2D[] boids;
    public float radius = 5f;
    public float maxspeed = 5f;
    public float acceleration = 1f;

    [Space]
    [Range(0,3)]
    public float alignmentWeight = 1f;
    [Range(0, 3)]
    public float cohesionWeight = 1f; 
    [Range(0, 3)]
    public float seperationWeight    = 1f;


    void Start()
    {
        int boidsCount = transform.childCount;

        boids = new Rigidbody2D[boidsCount];

        for (int i = 0; i < boidsCount; i++)
        {
            boids[i] = transform.GetChild(i).GetComponent<Rigidbody2D>();
        }
    }

    
    void FixedUpdate()
    {
        for (int i = 0; i < boids.Length; i++) 
        { 
            Rigidbody2D currentBoid = boids[i];

            Vector2 avrageDir = currentBoid.transform.up;
            Vector2 accumulatedDir = currentBoid.transform.up;
            Vector2 avragePos = currentBoid.transform.position;
            Vector2 directionAwayFromOthers = Vector2.zero;

            int neighboursCount = 0;


            for (int j = 0; j < boids.Length; j++)  
            {

                if (i == j) { continue; }

                Rigidbody2D otherBoid = boids[j];

                Vector2 offsetToOther = otherBoid.position - currentBoid.position;

                float distanceToOther = offsetToOther.magnitude;


                if (distanceToOther > radius) {continue; } 

                neighboursCount += 1;

                accumulatedDir += (Vector2)otherBoid.transform.up;
                avragePos += (Vector2)otherBoid.transform.position;

                Vector2 directionFromOther = (-offsetToOther).normalized;
                directionAwayFromOthers += directionFromOther;

            }

            avrageDir = accumulatedDir / (neighboursCount + 1);

            Vector2 aligmentForce = acceleration * Time.fixedDeltaTime * avrageDir;
                
            Vector2 centroid = avragePos / (neighboursCount + 1);
            Vector2 offsetToCentroid = centroid - currentBoid.position;
            Vector2 cohesionForce = offsetToCentroid.normalized * acceleration * Time.fixedDeltaTime;

            directionAwayFromOthers = directionAwayFromOthers / (neighboursCount + 1);
            Vector2 seperationForce = directionAwayFromOthers * acceleration * Time.fixedDeltaTime;

            Vector2 wishVelocity = 
                currentBoid.linearVelocity + 
                aligmentForce * alignmentWeight + 
                cohesionForce * cohesionWeight +
                seperationForce * seperationWeight;

            currentBoid.linearVelocity = Vector3.ClampMagnitude(wishVelocity, maxspeed);

            currentBoid.transform.up = currentBoid.linearVelocity;

            

        
        } 
    }
}
