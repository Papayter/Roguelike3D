using UnityEngine;
public class AttackRadius : MonoBehaviour
{
    private Animator anim;
    
    private void Start()
    {
        anim = GetComponentInParent<Animator>();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        anim.SetTrigger("Attack");
    }
}
