using UnityEngine;

public class KeyboardAnimControl : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        Debug.Log($"[KeyboardAnimControl] Awake on {gameObject.name}, animator = {(animator ? "OK" : "NULL")}");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            animator.SetInteger("animID", 1);
            Debug.Log("Set animID = 1");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            animator.SetInteger("animID", 2);
            Debug.Log("Set animID = 2");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            animator.SetInteger("animID", 3);
            Debug.Log("Set animID = 3");
        }
    }
}