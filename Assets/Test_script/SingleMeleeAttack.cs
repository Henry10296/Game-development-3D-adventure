using System.Collections;
using UnityEngine;

public class SingleMeleeAttack : MonoBehaviour
{
    public int SingleMeleeVal;
    public Animator anim;

    public GameObject sword;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            anim.SetBool("SingleHandAttackActive", true);
        }
        SingleMeleeModes();
    }

    void SingleMeleeModes()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SingleMeleeVal = Random.Range(1, 6);
            if (SingleMeleeVal >= 1 && SingleMeleeVal <= 5)
            {
                StartCoroutine(SingleAttack(SingleMeleeVal));
            }
        }
    }
    IEnumerator SingleAttack(int index)
    {
        sword.GetComponent<Collider>().enabled = true;
        anim.SetBool("SingleAttack"+index, true);

        yield return new WaitForSeconds(0.3f);

        anim.SetBool("SingleAttack"+index, false);
        sword.GetComponent<Collider>().enabled = false;
    }
 
}
