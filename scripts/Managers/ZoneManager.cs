using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public enum Zone { Underground, Ground, Above }

public class ZoneManager : MonoBehaviour
{
    public Zone currentZone = Zone.Ground;
    public Text zoneLabel;

    public void ChangeToUnderground()
    {
        ChangeZone(Zone.Underground);
    }

    public void ChangeToGround()
    {
        ChangeZone(Zone.Ground);
    }

    public void ChangeToAbove()
    {
        ChangeZone(Zone.Above);
    }

    public void ChangeZone(Zone newZone)
    {
        currentZone = newZone;
        zoneLabel.text = $"Zone: {newZone}";
    }
}
