using System;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;

public class WeaponControl : MonoBehaviour
{
    public ThingInHand thingInHandRight { get; private set; }
    public ThingInHand thingInHandLeft { get; private set; } 
    public bool isCurrentlyTwoHanded { get; private set; }
    
    [SerializeField] private TextMeshProUGUI ammoCounterLeft, ammoCounterRight;
    [SerializeField] private Transform leftMountPoint;
    
    private UpgradesManager upgradesManager;
    private StatusManager statusManager;
    
    private void Start()
    {
        upgradesManager = GetComponentInParent<UpgradesManager>();
        statusManager = GetComponentInParent<StatusManager>();
        RegisterWeapon(typeof(Pistol), true);
        RegisterWeapon(typeof(Pistol), false);
    }

    public void RegisterWeapon(Type thingType, bool isLeft)
    {
        PlayerInput input = GetComponentInParent<PlayerInput>();
        Assert.IsNotNull(input);
        ThingInHand thingy = (ThingInHand)gameObject.AddComponent(thingType);
        if (thingInHandLeft != null || thingInHandRight != null)
        {
            DeregisterWeapon(isLeft, thingy.isTwoHanded);
        }

        if (thingy.isTwoHanded)
        {
            isCurrentlyTwoHanded = true;
            thingInHandRight = thingy;
            input.PrimaryFire += thingInHandRight.OnFirePressed;
            input.PrimaryFireRelease += thingInHandRight.OnFireReleased;
            input.SecondaryFire += thingInHandRight.OnSecondFirePressed;
            input.SecondaryFireRelease += thingInHandRight.OnSecondFireReleased;
            thingInHandRight.ammoCounter = ammoCounterRight;
        }
        else if (isLeft)
        {
            isCurrentlyTwoHanded = false;
            thingInHandLeft = thingy;
            input.SecondaryFire += thingInHandLeft.OnFirePressed;
            input.SecondaryFireRelease += thingInHandLeft.OnFireReleased;
            thingInHandLeft.ammoCounter = ammoCounterLeft;
        }
        else
        {
            isCurrentlyTwoHanded = false;
            thingInHandRight = thingy;
            input.PrimaryFire += thingInHandRight.OnFirePressed;
            input.PrimaryFireRelease += thingInHandRight.OnFireReleased;
            thingInHandRight.ammoCounter = ammoCounterRight;
        }
        SpawnObject(isLeft,thingy.Model);
        if (thingy is Weapon weapon)
        {
            input.Reload += weapon.OnReload;
        }
    }

    void SpawnObject(bool isLeft, GameObject obj)
    {
        Vector3 spawnPosition;
        if (isLeft) { spawnPosition = leftMountPoint.position; }
        else { spawnPosition = transform.position; }
        Quaternion spawnRotation = Quaternion.identity;
        Instantiate(obj, spawnPosition, spawnRotation,transform);
    }

    public void DeregisterWeapon(bool isLeft, bool isTwoHanded)
    {
        PlayerInput input = GetComponentInParent<PlayerInput>();
        Assert.IsNotNull(input);
        if (!isTwoHanded && !isCurrentlyTwoHanded)
        {
            if (isLeft && thingInHandLeft  != null)
            {
                input.SecondaryFire -= thingInHandLeft.OnFirePressed;
                input.SecondaryFireRelease -= thingInHandLeft.OnFireReleased;
                if (thingInHandLeft is Weapon weapon)
                {
                    input.Reload -= weapon.OnReload;
                }
                Destroy(thingInHandLeft); 
                thingInHandLeft = null;
            }

            if (!isLeft && thingInHandRight != null)
            {
                input.PrimaryFire -= thingInHandRight.OnFirePressed;
                input.PrimaryFireRelease -= thingInHandRight.OnFireReleased;
                if (thingInHandRight is Weapon weapon)
                {
                    input.Reload -= weapon.OnReload;
                }
                Destroy(thingInHandRight); 
                thingInHandRight = null;
            }
        }
        if(isCurrentlyTwoHanded && thingInHandRight != null )
        {
            input.PrimaryFire -= thingInHandRight.OnFirePressed;
            input.PrimaryFireRelease -= thingInHandRight.OnFireReleased;
            input.SecondaryFire -= thingInHandRight.OnSecondFirePressed;
            input.SecondaryFireRelease -= thingInHandRight.OnSecondFireReleased;
            if (thingInHandRight is Weapon weapon)
            {
                input.Reload -= weapon.OnReload;
            }
            Destroy(thingInHandRight); 
            thingInHandRight = null;
        }

        if (isTwoHanded && !isCurrentlyTwoHanded && thingInHandLeft != null)
        {
            input.SecondaryFire -= thingInHandLeft.OnFirePressed;
            input.SecondaryFireRelease -= thingInHandLeft.OnFireReleased;
            if (thingInHandLeft is Weapon weapon)
            {
                input.Reload -= weapon.OnReload;
            }
            Destroy(thingInHandLeft); 
            thingInHandLeft = null;
        }
        if (isTwoHanded && !isCurrentlyTwoHanded && thingInHandRight != null)
        {
            input.SecondaryFire -= thingInHandRight.OnFirePressed;
            input.SecondaryFireRelease -= thingInHandRight.OnFireReleased;
            if (thingInHandLeft is Weapon weapon)
            {
                input.Reload -= weapon.OnReload;
            }
            Destroy(thingInHandLeft); 
            thingInHandRight = null;
        }
    }
}
