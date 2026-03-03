using System;
using UnityEngine;

public class PlayerController : MonoBehaviour {


    [SerializeField] private float thrust;
    Rigidbody2D rb;

    public event EventHandler OnScoring;
    public event EventHandler OnColliding;


    public static PlayerController Instance { get; private set; }


    private void Awake() {
        Instance = this;
    }


    void Start() {
        rb = GetComponent<Rigidbody2D>();
    }
    


    void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
             rb.linearVelocity = Vector2.up * thrust;
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.gameObject.CompareTag("Scoring")) {
            OnScoring ?.Invoke(this,EventArgs.Empty);
        }
    }
    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("Obstacle")) {
            OnColliding ?.Invoke(this,EventArgs.Empty);
        }
    }
}
