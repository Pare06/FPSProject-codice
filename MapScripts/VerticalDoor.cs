using System.Collections;
using UnityEngine;

public class VerticalDoor : Interactable
{
    public Vector3 targetDelta;
    public float speed;
    public float waitSeconds;
    public bool comingBack;

    public bool goingDown = false;

    private bool canInteract = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Interact()
    {
        StartCoroutine(Move());
    }

    public override void FailInteract()
    {
    }

    private IEnumerator Move()
    {
        if (!canInteract) yield break;

        canInteract = false;
        Vector3 target = transform.position + targetDelta;

        goingDown = targetDelta.y > transform.position.y;

        yield return StartCoroutine(GoToPosition(target));

        yield return new WaitForSeconds(waitSeconds);
        comingBack = true;

        target = transform.position - targetDelta;

        goingDown = targetDelta.y < transform.position.y;

        yield return StartCoroutine(GoToPosition(target));

        canInteract = true;
        comingBack = false;
    }

    private IEnumerator GoToPosition(Vector3 pos)
    {
        while (transform.position != pos)
        {
            Vector3 newPosition = Vector3.MoveTowards(transform.position, pos, speed * Time.fixedDeltaTime);
            transform.position = newPosition;
            yield return new WaitForFixedUpdate();
        }
    }
}
