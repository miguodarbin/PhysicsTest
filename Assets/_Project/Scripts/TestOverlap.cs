using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestOverlap : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
    }

    Collider[] results = new Collider[10];


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            int count = Physics.OverlapBoxNonAlloc
            (
                Vector3.zero,
                Vector3.zero,
                results,
                Quaternion.identity,
                1 << LayerMask.NameToLayer("Default"),
                QueryTriggerInteraction.Collide
            );

            for (int i = 0; i < count; i++)
            {
                Debug.Log(results[i].name);
            }
        }
    }
}