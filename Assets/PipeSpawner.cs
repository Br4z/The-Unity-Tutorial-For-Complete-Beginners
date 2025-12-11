using System;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float rate = 2f;
    public float height_offset = 10;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawn_pipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < rate)
        {
            timer += Time.deltaTime;

        } else
        {
            spawn_pipe();
            timer = 0;
        }
    }

    private void spawn_pipe()
    {
        float lowest = transform.position.y - height_offset;
        float highest = transform.position.y + height_offset;
        Instantiate(pipe, new Vector3(transform.position.x, UnityEngine.Random.Range(lowest, highest), 0), transform.rotation);
    }
}
