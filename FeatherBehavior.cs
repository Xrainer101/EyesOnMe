using UnityEngine;
using UnityEngine.EventSystems;

public class FeatherBehavior : MonoBehaviour, IPointerDownHandler
{
    private float fallSpeed;
    private Rigidbody2D rb;
    private SpriteRenderer flip;

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundEffectManager.Play("PickUp", true);
        FeatherCounter.changeFeatherCount(1);
        DestroyFeather();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "DestroyFeather")
        {
            DestroyFeather();
        }
    }

    void DestroyFeather()
    {
        if (gameObject != null)
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        GameManager.OnReset -= DestroyFeather;
    }

    private void Start()
    {
        fallSpeed = Random.Range(1f, 4f);
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(0, -fallSpeed);

        flip = GetComponent<SpriteRenderer>();
        if(Random.Range(0, 2) == 0)
        {
            flip.flipX = true;
        }

        GameManager.OnReset += DestroyFeather;
    }
}
