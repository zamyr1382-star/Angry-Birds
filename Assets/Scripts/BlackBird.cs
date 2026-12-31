using System.Collections.Generic;
using UnityEngine;

public class BlackBird : Bird
{
    public List<Pig> blocks = new List<Pig>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.CompareTag("Enemy"))
        {
            Pig pig = collision.GetComponent<Pig>();
            if (pig != null && blocks != null && !blocks.Contains(pig))
                blocks.Add(pig);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision != null && collision.CompareTag("Enemy") && blocks != null)
        {
            Pig pig = collision.GetComponent<Pig>();
            if (pig != null) blocks.Remove(pig);
        }
    }

    public override void ShowSkill()
    {
        base.ShowSkill();

        if (blocks != null)
        {
            for (int i = blocks.Count - 1; i >= 0; i--)
                if (blocks[i] != null) blocks[i].Dead();
        }

        Onclear();
    }

    private void Onclear()
    {
        if (rg != null) rg.velocity = Vector2.zero;
        if (boom != null) Instantiate(boom, transform.position, Quaternion.identity);
        if (render != null) render.enabled = false;

        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        if (circle != null) circle.enabled = false;
        if (myTrail != null) myTrail.ClearTrails();
    }

    protected override void Next()
    {
        GameManager manager = GameManager._instance;
        if (manager != null && manager.birds != null)
            manager.birds.Remove(this);

        Destroy(gameObject);
        if (manager != null) manager.NextBird();
    }
}
