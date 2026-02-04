using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBallControl : MonoBehaviour
{
    [SerializeField] private GameObject explosionPrefab;
    private Transform pos;
    private void Start()
    {
        pos = gameObject.transform;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.CompareTag("PlayerFireBall"))
        {
            if (other.CompareTag("Enemy") || other.CompareTag("Wall") || other.CompareTag("Ground"))
            {
                gameObject.transform.DOKill();
                var explosionP = Instantiate(explosionPrefab, pos.position, Quaternion.identity);

                explosionP.tag = "PlayerExplosion";
                Destroy(gameObject);
            }
        }
        else if (gameObject.CompareTag("EnemyFireBall"))
        {
            if (other.CompareTag("Player") || other.CompareTag("Wall") || other.CompareTag("Ground"))
            {
                gameObject.transform.DOKill();
                Instantiate(explosionPrefab, pos.position, Quaternion.identity);
                
                Destroy(gameObject);
            }
        }
        
    }
}
