
using UnityEngine;

public class followmain : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private float speed;
    private float currenposX;
    private float currenposY;
    private Vector3 velocity = Vector3.zero;
    // Update is called once per frame
    void Update()
    {
        

        transform.position = Vector3.SmoothDamp(transform.position, new Vector3(currenposX,currenposY,transform.position.z),
            ref velocity,speed);
    }
    public void movetonewroom(Transform _newroom)
    {
        
        currenposX = _newroom.position.x;
        currenposY = _newroom.position.y;
    }
}
