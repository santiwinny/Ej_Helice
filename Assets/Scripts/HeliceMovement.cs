using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliceMovement : MonoBehaviour
{
    float speed = 0;
    public UIManager UIMgr;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(0, speed, 0);
    }
    
    public void Boton()
    {
        speed = 2;
    }
     void OnCollisionEnter(Collision col)
    {
        Debug.Log("Colision con " + col.gameObject.name);
        if(col.gameObject.CompareTag("Player"))
        {
            Destroy(col.gameObject);
            UIMgr.txt_Perdiste.gameObject.SetActive(true);
        }
}
    
}
