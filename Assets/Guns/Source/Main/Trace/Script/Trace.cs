using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trace : MonoBehaviour
{
    [SerializeField] private float speedRemove = 0.2f;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void FixedUpdate()
    {
        if (lineRenderer.colorGradient.alphaKeys[0].alpha <= 0)
        {
            Destroy(gameObject);
            return;
        }

        lineRenderer.widthMultiplier -= speedRemove;

        Gradient gradient = lineRenderer.colorGradient;
        GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
        alphaKeys[0].alpha -= speedRemove;
        alphaKeys[1].alpha -= speedRemove;
        gradient.SetKeys(gradient.colorKeys, alphaKeys);
        lineRenderer.colorGradient = gradient;
    }

    public void SetEndPoint(Vector3 endPoint)
    {
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, endPoint);
    }
}
