using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Zombie berjalan ke kiri. Kalau ada Troop/Tool (layer Defender) di depannya
/// dalam attackRange, zombie berhenti dan menyerang. Reward Meat saat mati.
/// Untuk Spitter: besarkan attackRange (serangan jarak jauh).
/// </summary>
[RequireComponent(typeof(Health))]
public class ZombieController : MonoBehaviour
{
    public static readonly List<ZombieController> Alive = new List<ZombieController>();

    public event Action<ZombieController> OnDied;

    [Header("Statistik")]
    public float moveSpeed = 0.5f;     // world unit per detik
    public int damage = 10;
    public float attackInterval = 1f;
    public float attackRange = 0.6f;
    public int meatDrop = 10;

    [Header("Deteksi")]
    [Tooltip("Pilih layer Defender (layer tempat Troop & Tool berada).")]
    public LayerMask defenderLayer;

    [HideInInspector] public int row;

    Health health;
    float attackTimer;

    public bool IsDead => health.IsDead;
    Animator anim;
    static readonly int IsAttackingHash = Animator.StringToHash("IsAttacking");

    void Awake()
    {
        health = GetComponent<Health>();
        health.OnDied += HandleDied;
        anim = GetComponentInChildren<Animator>();   // baru
    }

    void SetAttacking(bool value)                    // baru
    {
        if (anim != null) anim.SetBool(IsAttackingHash, value);
    }
    void OnEnable() { Alive.Add(this); }
    void OnDisable() { Alive.Remove(this); }

    public void TakeDamage(int amount)
    {
        health.TakeDamage(amount);
    }

    [SerializeField] private AudioClip deathClip;
    void Update()
    {
        if (health.IsDead) return;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.left, attackRange, defenderLayer);

        if (hit.collider != null)
        {
            SetAttacking(true);
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                attackTimer = attackInterval;
                Health target = hit.collider.GetComponentInParent<Health>();
                if (target != null)
                {
                    target.TakeDamage(damage);
                }
            }
        }
        else
        {
            SetAttacking(false);
            attackTimer = 0f; // begitu sampai target, langsung serang
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;

            if (transform.position.x < GridManager.Instance.LoseX)
                WaveManager.Instance.GameOver();
        }
    }

    void HandleDied(Health h)
    {
        SFXPlayer.Play(deathClip, 0.7f);
        CurrencyManager.Instance.Add(meatDrop); // langsung masuk saldo (versi sederhana GDD)
        OnDied?.Invoke(this);
    }
}
