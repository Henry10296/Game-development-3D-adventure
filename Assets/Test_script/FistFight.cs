using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class FistFight : MonoBehaviour
{
    public float timer = 0f;
    private Animator anim;
    public int FistFightVal;

    public Transform attackArea;
    public float giveDamage = 10f;

    public float attackRadius;
    public LayerMask knightLayer;
    
    [SerializeField] Transform leftHandPunch;
    [SerializeField] Transform rightHandPunch;
    [SerializeField] Transform leftLegKick;
    [SerializeField] Transform rightLegKick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim=GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!Input.GetMouseButtonDown(0))
        {
            timer += Time.deltaTime;
            
        }
        else
        {
            Play.instance.movementSpeed = 3f;
            anim.SetBool("FistFightActive",true);
            Debug.Log("FistFightMode");
            timer = 0f;
        }

        if (timer >= 5f)
        {
            Play.instance.movementSpeed = 5f;
            anim.SetBool("FistFightActive",false);
            Debug.Log("FistFightModeOff");
        }
        FistFightModes();
    }

    IEnumerator SingleFist()
    {
        
        anim.SetBool("SingleFist", true); 
        Play.instance.movementSpeed = 0f;
        anim.SetFloat("Speed",0f);
        yield return new WaitForSeconds(0.4f);
        anim.SetBool("SingleFist", false);
        Play.instance.movementSpeed = 3f;
        anim.SetFloat("Speed",0f);
    }
    IEnumerator DoubleFist()
    {
        anim.SetBool("DoubleFist", true);
        Play.instance.movementSpeed = 0f;
        anim.SetFloat("Speed",0f);
        yield return new WaitForSeconds(0.4f);
        anim.SetBool("DoubleFist", false);
        Play.instance.movementSpeed = 3f;
        anim.SetFloat("Speed",0f);
    }
    IEnumerator FirstFistKick()
    {
        anim.SetBool("FirstFistKick", true);
        Play.instance.movementSpeed = 0f;
        anim.SetFloat("Speed",0f);
        yield return new WaitForSeconds(0.4f);
        anim.SetBool("FirstFistKick", false);
        Play.instance.movementSpeed = 3f;
        anim.SetFloat("Speed",0f);
    }
    IEnumerator KickCombo()
    {
        anim.SetBool("KickCombo", true);
        Play.instance.movementSpeed = 0f;
        anim.SetFloat("Speed",0f);
        yield return new WaitForSeconds(0.4f);
        anim.SetBool("KickCombo", false);
        Play.instance.movementSpeed = 3f;
        anim.SetFloat("Speed",0f);
    }
    IEnumerator LeftKick()
    {
        anim.SetBool("LeftKick", true);
        Play.instance.movementSpeed = 0f;
        anim.SetFloat("Speed",0f);
        yield return new WaitForSeconds(0.4f);
        anim.SetBool("LeftKick", false);
        Play.instance.movementSpeed = 3f;
        anim.SetFloat("Speed",0f);
    }

    void FistFightModes()
    {
        if (Input.GetMouseButtonDown(0))
        {
            FistFightVal = Random.Range(1, 7);
            if (FistFightVal == 1)
            {
                attackArea = leftHandPunch;
                attackRadius = 0.5f;
                Attack();
                StartCoroutine(SingleFist());
            }
            if (FistFightVal == 2)
            {
                attackArea = rightHandPunch;
                attackRadius = 0.6f;
                Attack();
                StartCoroutine(DoubleFist());
            }
            if (FistFightVal == 3)
            {
                attackArea = rightLegKick;
                attackRadius = 0.6f;
                Attack();
                StartCoroutine(FirstFistKick());
            }
            if (FistFightVal == 4)
            {
                attackArea = leftLegKick;
                attackRadius = 0.7f;
                Attack();
                StartCoroutine(KickCombo());
            }
            if (FistFightVal == 5)
            {
                attackArea = leftLegKick;
                attackRadius = 0.9f;
                Attack();
                StartCoroutine(LeftKick());
            }
            
        }
    }

    void Attack()
    {
        Collider[] hitKnight = Physics.OverlapSphere(attackArea.position,attackRadius,knightLayer);
        foreach (Collider knight in hitKnight)
        {
            KnightEnemyAI knightAI = knight.GetComponent<KnightEnemyAI>();

            if (knightAI != null)
            {
                knightAI.TakeDamage(giveDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackArea == null)
        {
            return;
        }
        Gizmos.DrawWireSphere(attackArea.position,attackRadius);
    }
}
