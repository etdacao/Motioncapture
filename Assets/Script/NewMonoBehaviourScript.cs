using UnityEngine;

using extOSC;



public class OSCRotationController : MonoBehaviour

{

    [Header("OSC Settings")]

    public OSCReceiver receiver;

    public string oscAddress = "/imu";



    [Header("Rotation Settings")]

    public float sensitivity = 1.0f;

    public bool useSmoothing = true;

    public float smoothSpeed = 10.0f;



    private Quaternion targetRotation;



    void Start()

    {

        if (receiver == null) receiver = GetComponent<OSCReceiver>();



        // Bind to the specific address sent by your Python script

        receiver.Bind(oscAddress, OnReceiveIMU);



        targetRotation = transform.rotation;

    }



    void OnReceiveIMU(OSCMessage message)

    {

        // Your Python script sends: [roll (index 0), pitch (index 1)]

        if (message.Values.Count >= 2)

        {

            float roll = message.Values[0].FloatValue;

            float pitch = message.Values[1].FloatValue;



            // Map roll/pitch to Unity Euler angles

            // Note: You may need to swap or negate these depending on 

            // how your XIAO board is oriented physically.

            targetRotation = Quaternion.Euler(pitch * sensitivity, 0, -roll * sensitivity);

        }

    }



    void Update()

    {

        if (useSmoothing)

        {

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * smoothSpeed);

        }

        else

        {

            transform.rotation = targetRotation;

        }

    }

}