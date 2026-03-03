using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private Vector2 minPosition;
    [SerializeField] private Vector2 maxPosition;
    [SerializeField] private GameObject pipe;


    void Start()
    {
        InvokeRepeating("Spawn", 0.2f, 1f);
    }
    public void Spawn() {
        transform.position = new Vector3(transform.position.x, Random.Range(minPosition.y, maxPosition.y));
        var pipeSpwn = Instantiate(pipe, transform.position, Quaternion.identity);
    }
}
