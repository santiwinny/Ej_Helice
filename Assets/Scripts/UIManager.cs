using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI txt_Perdiste;

    // Start is called before the first frame update
    void Start()
    {
        txt_Perdiste.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
