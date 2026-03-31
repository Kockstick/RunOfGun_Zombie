using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Shadow shadow = null;

        if (other.transform.parent != null)
            shadow = other.transform.parent.GetComponentInChildren<Shadow>();
        else
            other.transform.GetComponentInChildren<Shadow>();

        if (shadow == null)
            return;

        shadow.enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        Shadow shadow = null;

        if (other.transform.parent != null)
            shadow = other.transform.parent.GetComponentInChildren<Shadow>();
        else
            other.transform.GetComponentInChildren<Shadow>();

        if (shadow == null)
            return;

        shadow.enabled = false;
    }
}
