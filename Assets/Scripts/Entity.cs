using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    // protected UI ui;
    protected Animator anim;
    protected Rigidbody2D rb;
    protected Collider2D col;
    protected SpriteRenderer sr;

    [Header("Health details")]
    [SerializeField] private int maxHealth =1;
    [SerializeField] protected int currentHealth;
    [SerializeField] private Material damageMaterial;
    [SerializeField] private float damageFeedbackDuration = 0.1f;
    private Coroutine damageFeedbackCoroutine;

    [Header("Attack details")]
    [SerializeField] protected float attackRadius;
    [SerializeField]protected Transform attackPoint;
    [SerializeField]protected LayerMask whatIsTarget;    

    [Header("Collision Details")]
    [SerializeField] private float groundCheckDestance;
    [SerializeField] private LayerMask whatIsGround;
    protected bool isGrounded;
    // facing direction details
    protected int facingDir = 1;
    protected bool facingRight = true;
    protected bool canMove = true;




    // Update is called once per frame
    protected virtual void Awake()
    {
        // ui =FindAnyObjectByType<UI>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();

        currentHealth = maxHealth;
    }
    protected virtual void Update()
    {
        HandleCollision();
        HandleMovement();
        HandleAnimations();
        HandleFlip();
 
    }
    public void DamageTargets()
    {
      Collider2D[]  enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position,attackRadius,whatIsTarget);

      foreach(Collider2D enemy in enemyColliders)
      {
        Entity entityTarget = enemy.GetComponent<Entity>();

        entityTarget.TakeDamage();
      }
    }

    private void TakeDamage()
    {
        currentHealth = currentHealth - 1;
        PlayDamageFeedback();
        if (currentHealth <= 0)
        {
            Die();
        }
    }
     protected virtual void Die()
    {
        anim.enabled = false;
        col.enabled = false;

        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x,15);

        Destroy(gameObject,3);
    }

    private void PlayDamageFeedback()
    {
        if (damageFeedbackCoroutine != null)
        {
            StopCoroutine(damageFeedbackCoroutine);
        }
        StartCoroutine(DamageFeedbackCo());
    }

    private IEnumerator DamageFeedbackCo()
    {
        Material originalMat = sr.material;
        sr.material = damageMaterial;
        yield return new WaitForSeconds(damageFeedbackDuration);
        sr.material = originalMat;
    }

    public virtual void EnableMovement(bool enable)
    {
        canMove = enable;
        
    }

    protected virtual void HandleAnimations()
    {

        //bool isMoving = rb.linearVelocity.x != 0;
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
         
     
    }

    
    protected virtual void HandleAttack()
    {
        if (isGrounded)
        {
            anim.SetTrigger("attack");
           
        }

    }
 
    protected virtual void HandleMovement()
    {
       
    }

    protected virtual void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDestance, whatIsGround);
    }
    protected virtual void HandleFlip()
    {
        if (rb.linearVelocity.x > 0 && facingRight == false)
        {
            flip();
        }
        else if (rb.linearVelocity.x < 0 && facingRight == true)
        {
            flip();
        }
    }

    public void flip()
    {
        transform.Rotate(0f, 180f, 0f);
        facingRight = !facingRight;
        facingDir = facingDir * -1;
    }

    private void OnDrawGizmos()
    {

        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDestance));
        if(attackPoint != null)
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
