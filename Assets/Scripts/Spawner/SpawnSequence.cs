// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
//
// public class SpawnSequence : MonoBehaviour
// {
//     private float randomInterval = 2;
//     [SerializeField] GameObject Sachet1;
//     void Start()
//     {
//         StartCoroutine(SpawnItem());
//     }
//
//     void Update()
//     {
//         randomInterval = Random.Range(0f, 10f);
//     }
//
//     IEnumerator SpawnItem()
//     {
//         Instantiate(Sachet1, transform.position, transform.rotation);
//         yield return new WaitForSeconds(randomInterval);
//         
//     }
// }
