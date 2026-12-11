using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;

public class SpriteSpawner : MonoBehaviour
{
    [SerializeField] List<GameObject> sprites = new List<GameObject>();

    float timer;
    float xMin = -10.5f;
    float yMin = -6.5f;

    // Start is called before the first frame update
    void Start()
    {
        //get all the children of the transform and add them to the list
        foreach (Transform child in transform)
        {
            sprites.Add(child.gameObject);
        }

        timer = Random.Range(0f, 1f);

    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        //spawn a new sorites between every 3 and 7 seconds
        if (timer <= 0)
        {
            timer = Random.Range(3f, 7f);

            GameObject currentSprite = sprites[Random.Range(0, sprites.Count)];

            Vector3 spawnPosition = Vector3.zero;
            switch (Random.Range(0, 4))
            {
                case 0:
                    spawnPosition = new Vector3(xMin, Random.Range(yMin, yMin*-1), 0);
                    break;
                case 1:
                    spawnPosition = new Vector3(xMin*-1, Random.Range(yMin, yMin * -1), 0);
                    break;
                case 2:
                    spawnPosition = new Vector3(Random.Range(xMin, xMin*-1), yMin, 0);
                    break;
                case 3:
                    spawnPosition = new Vector3(Random.Range(xMin, xMin * -1), yMin*-1, 0);
                    break;

            }
            ////get the direction from the spawn position to the center of the screen
            //Vector3 direction = (this.transform.position - spawnPosition).normalized;
            //Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);

            ////create an empty first, attach the sprite to it, then set the position and rotation of the empty to the spawn position and rotation
            //GameObject empty = new GameObject(currentSprite.name);
            //empty.transform.position = spawnPosition;
            //empty.transform.rotation = rotation;




            //GameObject spawnedSprite = Instantiate(currentSprite, Vector3.zero, Quaternion.identity);

            //spawnedSprite.transform.parent = empty.transform;
            //spawnedSprite.SetActive(true);

            ////make the sprite move in that direction for 10 seconds then delete
            //direction.z = 0;
            //spawnedSprite.GetComponent<Rigidbody2D>().velocity = direction * 2f;
            //StartCoroutine(DeleteSprite(empty));




            //get the direction from the spawn position to the center of the screen
            Vector3 direction = (this.transform.position - spawnPosition).normalized;
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);



            if (currentSprite.transform.rotation.eulerAngles.z == 180f)
            {
                rotation = Quaternion.LookRotation(Vector3.forward, -direction);
            }

            GameObject spawnedSprite = Instantiate(currentSprite, spawnPosition, rotation);

            spawnedSprite.SetActive(true);

            //make the sprite move in that direction for 10 seconds then delete
            direction.z = 0;
            spawnedSprite.GetComponent<Rigidbody2D>().velocity = direction * Random.Range(2f,3f);
            StartCoroutine(DeleteSprite(spawnedSprite));
        }
    }

    IEnumerator DeleteSprite(GameObject s)
    {
        yield return new WaitForSeconds(13f);
        Destroy(s);
    }
}
