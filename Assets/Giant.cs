using UnityEngine;

public class Giant : MonoBehaviour
{
    public float amp;
 

    // Update is called once per frame
    private void Update()
    {
    transform.position = new Vector3(0,Mathf.Sin(Time.time) * amp,0);
    }
}
