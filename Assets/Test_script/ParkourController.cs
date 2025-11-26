using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;
using HoaxGames;
public class ParkourController : MonoBehaviour
{
    
    public BarrierChecker barrierChecker;
    bool playerInAction; 
    Animator anim;
    public List<NewParkourSystem> newParkourSystems;
    FootIK footIK;

 
    private void Start()
    {
        anim = GetComponent<Animator>();
        footIK  = GetComponent<FootIK>();
    }
 
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.Alpha1) && !playerInAction)
        {
            var hitData = barrierChecker.CheckBarrier(); 
 
            if (hitData.hitFound)
            {
                anim.SetFloat("Speed",2f);
                foreach (var action in newParkourSystems)
                {
                    if (action.CheckBarrierHeight(hitData,transform))
                    {
                        //Debug.Log("Object Founded" + hitData.hitInfo.transform.name);
                        StartCoroutine(PerformAction(action));
                    }
                }
                
            }
        }
    }
 
    IEnumerator PerformAction(NewParkourSystem action)
    {
        playerInAction = true;
        footIK.enabled = false;
        Play.instance.SetControl(false);
        anim.CrossFade(action.animationName, 0.2f);
        yield return null;
        
        float timeCounter = 0f;

        while (timeCounter <= anim.GetCurrentAnimatorStateInfo(0).length)
        {
            timeCounter += Time.deltaTime;
            if (action.lookAtBarrier)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation,action.RequiredRotation,Play.instance.rotationSpeed * Time.deltaTime);
            }

            if (action.AllowTargetMatching && !anim.IsInTransition(0))
            {
                CompareTarget(action);
            }
            yield return null;
        }

        yield return new WaitForSeconds(action.parkourActionDelay);
 
        //yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        Play.instance.SetControl(true);
        playerInAction = false;
        StartCoroutine(switchOnFootIk());
    }

    IEnumerator switchOnFootIk()
    {
        yield return new WaitForSeconds(0.1f);
        footIK.enabled = true;
    }

    void CompareTarget(NewParkourSystem action)
    {
        anim.MatchTarget(action.ComparePosition,transform.rotation,action.compareBodyPart,new MatchTargetWeightMask((action.PositionAXIS), 0),action.startTime,action.endTime);
    }
}