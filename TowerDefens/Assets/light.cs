using UnityEngine;

public class light : MonoBehaviour
{
    public Light Light;

    void Update()
    {
        // Toggle ON/OFF
        if (Input.GetKeyDown(KeyCode.Space))
            Light.enabled = !Light.enabled;

        // Changer type de lumière
        if (Input.GetKeyDown(KeyCode.Alpha1)) Light.type = LightType.Point;
        if (Input.GetKeyDown(KeyCode.Alpha2)) Light.type = LightType.Spot;
        if (Input.GetKeyDown(KeyCode.Alpha3)) Light.type = LightType.Directional;

        // Changer le mode de lumière
        if (Input.GetKeyDown(KeyCode.Q)) Light.lightmapBakeType = LightmapBakeType.Realtime;
        if (Input.GetKeyDown(KeyCode.W)) Light.lightmapBakeType = LightmapBakeType.Baked;
        if (Input.GetKeyDown(KeyCode.E)) Light.lightmapBakeType = LightmapBakeType.Mixed;

        // Intensité
        if (Input.GetKey(KeyCode.UpArrow)) Light.intensity += Time.deltaTime * 2f;
        if (Input.GetKey(KeyCode.DownArrow)) Light.intensity = Mathf.Max(0f, Light.intensity - Time.deltaTime * 2f);

        // Couleur
        if (Input.GetKeyDown(KeyCode.R)) Light.color = Color.red;
        if (Input.GetKeyDown(KeyCode.G)) Light.color = Color.green;
        if (Input.GetKeyDown(KeyCode.B)) Light.color = Color.blue;
        if (Input.GetKeyDown(KeyCode.W)) Light.color = Color.white;

        // Shadows
        if (Input.GetKeyDown(KeyCode.S))
        {
            if (Light.shadows == LightShadows.None)
                Light.shadows = LightShadows.Soft;
            else if (Light.shadows == LightShadows.Soft)
                Light.shadows = LightShadows.Hard;
            else
                Light.shadows = LightShadows.None;
        }

        // Contrôle des paramètres des Spot/Point Lights
        if (Light.type == LightType.Spot || Light.type == LightType.Point)
        {
            if (Input.GetKey(KeyCode.RightArrow)) Light.range += Time.deltaTime * 2f;
            if (Input.GetKey(KeyCode.LeftArrow)) Light.range = Mathf.Max(0f, Light.range - Time.deltaTime * 2f);
        }

        if (Light.type == LightType.Spot)
        {
            if (Input.GetKey(KeyCode.Z)) Light.spotAngle += Time.deltaTime * 10f;
            if (Input.GetKey(KeyCode.X)) Light.spotAngle = Mathf.Max(1f, Light.spotAngle - Time.deltaTime * 10f);
        }
    }
}
