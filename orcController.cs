using UnityEngine;

public class OrcController : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            StartWalk();
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            StopWalk();
        }
    }

    public void StartWalk()
    {
        anim.SetBool("isWalking", true);
    }

    public void StopWalk()
    {
        anim.SetBool("isWalking", false);
    }
}