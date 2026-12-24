using UnityEngine;

public class InstructionController : MonoBehaviour
{
    private Animator animator;
    private bool isHidden = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!isHidden && Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger("Hide");
            isHidden = true;
        }
    }
}