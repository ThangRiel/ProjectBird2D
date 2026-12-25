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
        if (isHidden) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            isHidden = true;

            if (transform.localPosition.y <= -3.99f)
            {
                gameObject.SetActive(false);
            }
            else
            {
                animator.SetTrigger("Hide");
            }
        }

    }
}