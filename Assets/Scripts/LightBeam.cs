using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LightBeam : MonoBehaviour
{
    [Tooltip("Degrees per second")]
    [SerializeField] float rotateSpeed = 45f;
    InputAction moveAction;
    Light spotLight;

    // The original beam plus any extra copies spread evenly around the lighthouse
    readonly List<Light> beams = new List<Light>();
    Vector3 templateLocalPosition;
    Quaternion templateLocalRotation;

    void Awake()
    {
        spotLight = GetComponentInChildren<Light>();
        if (spotLight != null)
        {
            beams.Add(spotLight);
            templateLocalPosition = spotLight.transform.localPosition;
            templateLocalRotation = spotLight.transform.localRotation;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
    }

    public void SetRotateSpeed(float speed)
    {
        rotateSpeed = speed;
    }

    // Clones the original spotlight until there are `count` beams, then spaces them evenly
    public void SetBeamCount(int count)
    {
        if (spotLight == null)
            return;

        while (beams.Count < count)
        {
            Light clone = Instantiate(spotLight, transform);
            clone.name = spotLight.name + " " + beams.Count;
            beams.Add(clone);
        }

        for (int i = 0; i < beams.Count; i++)
        {
            Quaternion offset = Quaternion.Euler(0f, 360f * i / beams.Count, 0f);
            beams[i].transform.localPosition = offset * templateLocalPosition;
            beams[i].transform.localRotation = offset * templateLocalRotation;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        transform.rotation *= Quaternion.Euler(Vector3.up * rotateSpeed * moveInput.x * Time.deltaTime);

        LightShips();
    }

    // Applies the new cone shape to every spotlight under this beam
    public void SetSpotAngles(float innerAngle, float outerAngle)
    {
        foreach (Light light in GetComponentsInChildren<Light>())
        {
            if (light.type != LightType.Spot)
                continue;
            light.spotAngle = outerAngle;
            light.innerSpotAngle = Mathf.Min(innerAngle, outerAngle);
        }
    }

    // A ship is lit when it's inside the spotlight's cone and range
    void LightShips()
    {
        foreach (Light beam in beams)
        {
            Vector3 origin = beam.transform.position;
            Vector3 forward = beam.transform.forward;
            float halfAngle = beam.spotAngle * 0.5f;

            foreach (Ship ship in Ship.All)
            {
                Vector3 toShip = ship.transform.position - origin;
                if (toShip.magnitude < beam.range && Vector3.Angle(forward, toShip) < halfAngle)
                    ship.SetLit();
            }
        }
    }
}
