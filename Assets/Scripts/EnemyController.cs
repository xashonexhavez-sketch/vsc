using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float contactDamage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    private Rigidbody2D body;
    private Transform target;
    private float nextAttackTime;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
    }

    private void Update()
    {
        if (target == null) FindTarget();
        if (target == null) return;

        Vector2 direction = (target.position - transform.position);
        if (direction.sqrMagnitude <= detectionRange * detectionRange)
            body.linearVelocity = direction.normalized * moveSpeed;
        else
            body.linearVelocity = Vector2.zero;
    }

    private void FindTarget()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player") || Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;
        collision.collider.SendMessage("TakeDamage", contactDamage, SendMessageOptions.DontRequireReceiver);
    }
}
