using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

 

public class LedgeCheck : MonoBehaviour
{
    public Vector3 rayOffset = new Vector3();
    public float rayLength = 10f, jumpPower = 5f;
    public LayerMask BarrierLayer;

 

    private Animator anim;
    private bool hardLanding, frontFlip;
    private PlayerController PlayerCon;
    CharacterController CC;

 

 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        hardLanding = false;
        PlayerCon = PlayerController.instance;
        CC = GetComponent<CharacterController>();
    }

 

    // Update is called once per frame
    void Update()
    {
        PerformRayCast();
    }

 

    private void PerformRayCast()
    {
        Vector3 rayDirection = -transform.up;

 

        //rotate the rayOffset vector based on player's rotation
        Vector3 rotatedOffset = Quaternion.Euler(transform.rotation.eulerAngles) * rayOffset;

 

        var rayOrigin = transform.position + rotatedOffset;
        RaycastHit hit;

 

        //perform the raycast
        if(Physics.Raycast(rayOrigin, rayDirection, out hit, rayLength, BarrierLayer))
        {
            //Ensure the ray hits an object and the collider is valid
            if(hit.collider != null)
            {
                //calculate the distance from the rayOrigin to the hit point
                float distanceToHit = Vector3.Distance(rayOrigin, hit.point);

 

                //Check the distance
                Debug.Log("Distance to hit point = " + distanceToHit);

 

 

                //check if the hit obhject has the specific tag
                if(hit.collider.CompareTag("Ground"))
                {
                    //Check if the disntance is within a valid range
                    if(distanceToHit > 1 && distanceToHit < 8f)
                    {
                        Debug.DrawRay(rayOrigin, rayDirection * rayLength, Color.black);
                        CheckLedge(hit.point,distanceToHit);
                    }
                }

 

            }
        }

 

 

    }

 

    void CheckLedge(Vector3 hitPoint, float distanceToHit)
    {
        var currentStateInfo = anim.GetCurrentAnimatorStateInfo(0);

 

        if (currentStateInfo.IsTag("FrontFlip"))
        {
            goto hallo;
        }

 

        if (!currentStateInfo.IsTag("MovementTree"))
        {
            return;
        }

 

    hallo:
        if (distanceToHit > 3f)
        {
            hardLanding = true;
        }

 

        if (!CC.isGrounded || frontFlip)//in the air or falling
        {
            if (hardLanding)
            {
                StartCoroutine(PerformtheHardLanding());
            }
            else
            {
                if (distanceToHit > 1f && distanceToHit < 3f)
                {
                    StartCoroutine(PerformtheSoftLanding());
                }
            }
        }

 

        if(CC.isGrounded)//we are on the ledge
        {
            if((distanceToHit > 1f && distanceToHit < 10f) && Input.GetButtonDown("Jump"))
            {
                frontFlip = true;
            }
        }
    }

 

    IEnumerator PerformtheHardLanding()
    {
        yield return null;
        if(frontFlip)
        {
            anim.Play("FrontFlip");

 

            if(CC != null)
            {
                if(CC.enabled)
                {
                    CC.Move(Vector3.up * jumpPower * Time.deltaTime);
                }
            }

 

            yield return new WaitForSeconds(0.5f);
            hardLanding = true;
            frontFlip = false;
        }
        else
        {
            anim.CrossFade("HardLanding", 0.2f);//transition to hardlanding animation
            yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);

 

            PlayerCon.SetControl(false);
            yield return new WaitForSeconds(0.3f);

 

            PlayerCon.SetControl(true);
            hardLanding=false;
        }
    }

 

    IEnumerator PerformtheSoftLanding()
    {
        yield return null;
        if (frontFlip)
        {
            anim.Play("FrontFlip");

 

            if (CC != null)
            {
                if (CC.enabled)
                {
                    CC.Move(Vector3.up * jumpPower * Time.deltaTime);
                }
            }

 

            yield return new WaitForSeconds(0.5f);
            hardLanding = false;
            frontFlip = false;
        }
        else
        {
            anim.CrossFade("SoftLanding", 0.2f);//transition to hardlanding animation
            yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);

 

            PlayerCon.SetControl(false);
            yield return new WaitForSeconds(0.3f);

 

            PlayerCon.SetControl(true);
            hardLanding = false;
        }
    }

 

 

}


