using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test1 : MonoBehaviour
{
        public Transform boomerang;
        public Transform throwPoint;
        public float range = 5f;
        public float height = 2f;
        public float duration = 1.5f;

        private Vector2 startPoint;
        private Vector2 endPoint;
        private float timeElapsed;

        private bool isThrowing = false;

        void Update()
        {

            if (Input.GetKeyDown(KeyCode.Space) && !isThrowing)
            {
                StartThrow();
            }


            if (isThrowing)
            {
                timeElapsed += Time.deltaTime;


                float t = Mathf.PingPong(timeElapsed / duration, 1f);


                Vector2 currentPosition = CalculateParabolicPath(startPoint, endPoint, height, t);
                boomerang.position = currentPosition;


                if (timeElapsed >= duration)
                {
                    isThrowing = false;
                    timeElapsed = 0f;
                }
            }
        }

        void StartThrow()
        {
            startPoint = throwPoint.position;
            endPoint = startPoint + (Vector2)throwPoint.right * range;
            timeElapsed = 0f;
            isThrowing = true;
        }

        Vector2 CalculateParabolicPath(Vector2 start, Vector2 end, float height, float t)
        {

            Vector2 mid = Vector2.Lerp(start, end, t);


            float yOffset = 4 * height * t * (1 - t);
            return new Vector2(mid.x, mid.y + yOffset);
        }
   
}
