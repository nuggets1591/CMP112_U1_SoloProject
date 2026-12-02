using System.Collections;
using UnityEngine;
using System;
using static UnityEngine.Rendering.DebugUI;

public class disappearingPlatform : MonoBehaviour
{

    [SerializeField] LayerMask cloudLayer;
    [SerializeField] Transform cloudCheck;
    SpriteRenderer spriteRenderer;

    //private bool IsOnCloud()
    //{

    //    return Physics2D.OverlapCapsule(cloudCheck.position, new Vector2(1f, 0.2f), CapsuleDirection2D.Horizontal, 0, cloudLayer);
    //}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();


    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(disappearCoroutine());
        }
    }

    IEnumerator disappearCoroutine()
    {
        spriteRenderer.color = new Color(1f, 1f, 1f, 0.5f);
        UnityEngine.Random.InitState((int)DateTime.Now.Millisecond);
        int rNum = UnityEngine.Random.Range(1, 5);

        yield return new WaitForSeconds(rNum);

        //Debug.Log(rNum);

        gameObject.SetActive(false);

    }

}
