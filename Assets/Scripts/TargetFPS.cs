using UnityEngine;
public class TargetFPS : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void RegisterHit()
    {
        Debug.Log("Diana Impactada");
        gameObject.SetActive(false);
    }
}
