using System.Collections;
using UnityEngine;

public class Rifle : MonoBehaviour
{
    [Header("Rifle Things")]
    
    public Transform shootingArea;
    public float giveDamage;
    public float shootingRange = 100f;
    public bool isMoving;

    [Header("Rifle Ammunition and Realoading")]
    private int maximumAmmunition = 1;
    public int currentAmmunition;
    public int mag;
    public float reloadingTime;
    private bool setReloading; 
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        currentAmmunition = maximumAmmunition;
    }

    // Update is called once per frame
    void Update()
    {
        if (anim.GetFloat("Speed") > 0.001f)
        {
            isMoving = true;
        }
        else if (anim.GetFloat("Speed") < 0.00099999f)
        {
            isMoving = false; 
        }
        if (setReloading)
        {
            return;
        }

        if (currentAmmunition <= 0 && mag > 0)
        {
            StartCoroutine(Reload());
            return;
        }
        if (Input.GetMouseButtonDown(0) && isMoving == false) 
        {
            anim.SetBool("RifleActive", true);
            anim.SetBool("Shooting", true);
            Shoot();
        }
        else if (!Input.GetMouseButtonDown(0))
        {
            anim.SetBool("Shooting",false);
        }
    }

    IEnumerator Reload()
    {
        setReloading = true;
        Play.instance.SetControl(false);
        anim.SetBool("ReloadRifle", true);
        yield return new WaitForSeconds(reloadingTime);
        anim.SetBool("ReloadRifle", false);
        currentAmmunition = maximumAmmunition;
        setReloading = false; 
        Play.instance.SetControl(true);
    }

    void Shoot()
    {
        if (mag <= 0)
        {
            return;
        }
        
        currentAmmunition--;
        if (currentAmmunition == 0)
        {
            mag--;
        }
        
        RaycastHit hitInfo;

        if (Physics.Raycast(shootingArea.position, shootingArea.forward, out hitInfo, shootingRange))
        {
            Debug.Log(hitInfo.transform.name);
        }
    }
}
