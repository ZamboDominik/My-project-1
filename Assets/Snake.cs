using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Snake : MonoBehaviour
{
    private Vector2 direction = Vector2.right;
    private Vector2 nextDirection = Vector2.right;
    private List<Transform> segments = new List<Transform>();

    public Transform segmentPrefab;
    public int intitialSize = 4;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetState();
    }

    private void ResetState()
    {
        direction = Vector2.right;
        nextDirection = Vector2.right;
        transform.position = Vector2.zero;

        for (int i = 1; i < segments.Count; i++) 
        { 
            Destroy(segments[i].gameObject);
        }

        segments.Clear();
        segments.Add(transform);
        for (int i = 0; i < intitialSize; i++) 
        {
            Grow();
        }
    }

    public void Grow() 
    {
        Transform segment = Instantiate(segmentPrefab);
        segment.position = segments[segments.Count - 1].position;
        segments.Add(segment);
    }

    // Update is called once per frame
    void Update()
    {
        if (direction.x != 0f) 
        {
           
        }
    }
}
