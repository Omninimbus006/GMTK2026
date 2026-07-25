using System;
using UnityEngine;

public class WeaponControl : MonoBehaviour
{
    public ThingInHand thingInHandRight { get; private set; }
    public ThingInHand thingInHandLeft { get; private set; } 
    public bool isCurrentlyTwoHanded { get; private set; }
    
    private UpgradesManager upgradesManager;
    private StatusManager statusManager;
    
    public event Action OnPrimaryFirePressed;
    public event Action OnPrimaryFireReleased;
    public event Action OnSecondaryFirePressed;
    public event Action OnSecondaryFireReleased;
    public event Action OnReload;
    
    private void Start()
    {
        upgradesManager = GetComponentInParent<UpgradesManager>();
        statusManager = GetComponentInParent<StatusManager>();
    }

    public void RegisterWeapon(Type thingType, bool isLeft)
    {
        ThingInHand thingy = (ThingInHand)Activator.CreateInstance(thingType);
        DeregisterWeapon(isLeft, thingy.isTwoHanded);

        if (thingy.isTwoHanded)
        {
            isCurrentlyTwoHanded = true;
            thingInHandRight = thingy;
            OnPrimaryFirePressed += thingInHandRight.OnFirePressed;
            OnPrimaryFireReleased += thingInHandRight.OnFireReleased;
            OnSecondaryFirePressed += thingInHandRight.OnSecondFirePressed;
            OnSecondaryFireReleased += thingInHandRight.OnSecondFireReleased;
        }
        else if (isLeft)
        {
            isCurrentlyTwoHanded = false;
            thingInHandLeft = thingy;
            OnSecondaryFirePressed += thingInHandLeft.OnFirePressed;
            OnSecondaryFireReleased += thingInHandLeft.OnFireReleased;
        }
        else
        {
            isCurrentlyTwoHanded = false;
            thingInHandRight = thingy;
            OnPrimaryFirePressed += thingInHandRight.OnFirePressed;
            OnPrimaryFireReleased += thingInHandRight.OnFireReleased;
        }
        if (thingy is Weapon weapon)
        {
            OnReload += weapon.OnReload;
        }
    }

    public void DeregisterWeapon(bool isLeft, bool isTwoHanded)
    {
        if (!isTwoHanded && !isCurrentlyTwoHanded)
        {
            if (isLeft && thingInHandLeft  != null)
            {
                OnSecondaryFirePressed -= thingInHandLeft.OnFirePressed;
                OnSecondaryFireReleased -= thingInHandLeft.OnFireReleased;
                if (thingInHandLeft is Weapon weapon)
                {
                    OnReload -= weapon.OnReload;
                }
                thingInHandLeft = null;
            }

            if (!isLeft)
            {
                OnPrimaryFirePressed -= thingInHandRight.OnFirePressed;
                OnPrimaryFireReleased -= thingInHandRight.OnFireReleased;
                if (thingInHandRight is Weapon weapon)
                {
                    OnReload -= weapon.OnReload;
                }
                thingInHandRight = null;
            }
        }
        if(isCurrentlyTwoHanded && thingInHandRight != null )
        {
            OnPrimaryFirePressed -= thingInHandRight.OnFirePressed;
            OnPrimaryFireReleased -= thingInHandRight.OnFireReleased;
            OnSecondaryFirePressed -= thingInHandRight.OnSecondFirePressed;
            OnSecondaryFireReleased -= thingInHandRight.OnSecondFireReleased;
            if (thingInHandRight is Weapon weapon)
            {
                OnReload -= weapon.OnReload;
            }
            thingInHandRight = null;
        }

        if (isTwoHanded && !isCurrentlyTwoHanded && thingInHandLeft != null)
        {
            OnSecondaryFirePressed -= thingInHandLeft.OnFirePressed;
            OnSecondaryFireReleased -= thingInHandLeft.OnFireReleased;
            if (thingInHandLeft is Weapon weapon)
            {
                OnReload -= weapon.OnReload;
            }
            thingInHandLeft = null;
        }
        if (isTwoHanded && !isCurrentlyTwoHanded && thingInHandRight != null)
        {
            OnSecondaryFirePressed -= thingInHandRight.OnFirePressed;
            OnSecondaryFireReleased -= thingInHandRight.OnFireReleased;
            if (thingInHandLeft is Weapon weapon)
            {
                OnReload -= weapon.OnReload;
            }
            thingInHandRight = null;
        }
    }
}
