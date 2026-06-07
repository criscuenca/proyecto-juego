using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkyboxDayNight : MonoBehaviour
{
    public Material daySkybox;
    public Material nightSkybox;

    public Light sol;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (sol.transform.eulerAngles.x > 100)
        {
            RenderSettings.skybox = nightSkybox;
        }
        else
        {
            RenderSettings.skybox = daySkybox;
        }
    }
}
