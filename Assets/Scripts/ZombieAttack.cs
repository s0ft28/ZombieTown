using System.Collections;
using UnityEngine;

public class ZombieAttack : MonoBehaviour
{
    static readonly int IsPunchingHash = Animator.StringToHash("isPunching");

    [Header("Zombie Components")]
    [Space(7)]
    public Animator zombieAnim;

    [Header("Zombie Stats")]
    [Space(7)]
    public float damageAmount = 10f;
    public bool isPunching = false;

    [Header("Punch Settings")]
    [Space(7)]
    [SerializeField] string punchStateName = "Punch";
    [SerializeField] float punchCooldown = 1f;
    [Tooltip("Safety net: give up if the animator never enters the punch state.")]
    [SerializeField] float stateEnterTimeout = 1f;

    Health playerHealth;

    void OnDisable()
    {
        StopAllCoroutines();
        isPunching = false;

        if (zombieAnim != null) zombieAnim.SetBool(IsPunchingHash, false);
    }

    IEnumerator ZombiePunchAnim()
    {
        isPunching = true;
        zombieAnim.SetBool(IsPunchingHash, true);

        float timer = 0f;
        yield return null;
        while (!zombieAnim.GetCurrentAnimatorStateInfo(0).IsName(punchStateName))
        {
            timer += Time.deltaTime;
            if (timer >= stateEnterTimeout)
            {
                Debug.LogWarning($"{name}: never entered animator state '{punchStateName}'.", this);
                break;
            }
            yield return null;
        }

        float animationLength = zombieAnim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animationLength);

        zombieAnim.SetBool(IsPunchingHash, false);
        yield return new WaitForSeconds(punchCooldown);

        isPunching = false;
    }

    public void ZombiePunch(GameObject playerObject)
    {
        if (isPunching || playerObject == null) return;

        playerObject.TryGetComponent(out playerHealth);
        StartCoroutine(ZombiePunchAnim());
    }

    // Called from an animation event on the punch animation.
    public void DamagePlayer()
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
        }
    }
}