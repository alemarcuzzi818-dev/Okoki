using UnityEngine;

public class TargetDummy : MonoBehaviour
{
    public int points = 10;
    public void RegisterHit()
    {
        Debug.Log("Objetivo alcanzado: +" + points + " puntos");
        transform.localScale *= 0.82f;
        if (transform.localScale.x < 0.25f) Destroy(gameObject);
    }
}
