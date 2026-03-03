using UnityEngine;

public class PipeDestroyer : MonoBehaviour {


    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Pipe")) {
            Destroy(collision.gameObject);
        }
    }
}