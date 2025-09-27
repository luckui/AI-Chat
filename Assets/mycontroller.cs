using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Live2D.Cubism.Framework.LookAt;
using System;

public class mycontroller : MonoBehaviour
{
    private CubismLookController lookatController;
    public Transform lookTarget;
    // Start is called before the first frame update
    void Start()
    {
        lookatController = this.GetComponent<CubismLookController>();
        if (lookatController != null)
        {
            lookatController.Target = lookTarget;
        }
        //mouthSmile = System.Array.Find(parameter, p => p.ID == "ParamMouthSmile");
    }

    // Update is called once per frame
    void Update()
    {
        if (lookatController == null) return;
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10.0f));
        lookTarget.position = worldPos;
        Console.WriteLine(worldPos);
    }
}
