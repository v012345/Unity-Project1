using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    // 这里引用一个Cueb Node
    public GameObject cuebNode;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("MainCamera 已启动");
    }

    // Update is called once per frame
    void Update()
    {
        // 让摄像机绕 cuebNode 旋转
        if (cuebNode != null)
        {
            transform.RotateAround(cuebNode.transform.position, Vector3.up, 20 * Time.deltaTime);
        }
    }
}
