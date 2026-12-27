using System.Collections.Generic;
using UnityEngine;

public class queueDoors : MonoBehaviour
{
    float speed = 20f;
    private bool isInitialized = false;

    // Called remotely by the spawner's RPC on every client
    public void SetupWithNumbers(int num1, int num2, int num3)
    {
        recolorGuides(num1, num2, num3);
        recolorDoors(num1, num2, num3);
        isInitialized = true;
    }

    void Start()
    {
        // Fallback for local offline testing if you drag-and-drop the prefab into a scene manually
        if (!isInitialized)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            for (int i = 0; i < numbers.Count; i++)
            {
                int temp = numbers[i];
                int randomIndex = Random.Range(i, numbers.Count);
                numbers[i] = numbers[randomIndex];
                numbers[randomIndex] = temp;
            }
            SetupWithNumbers(numbers[0], numbers[1], numbers[2]);
        }
        string dif = PlayerPrefs.GetString("dif","");
        
        switch (dif)
        {
            case "Easy":
                speed = 11.7f;
                break;
            case "Normal":
                speed = 14f;
                break;
            case "Hard":
                speed = 20f;
                break;
            case "Impossible":
                speed = 30f;
                break;
            default:
                Debug.Log("Can't find dif value");
                break;
        }
        Debug.Log(dif);
    }

    void recolorGuides(int a, int b, int c)
    {
        int temp = 1;
        foreach (Transform child in transform.GetChild(0))
        {
            child.gameObject.SetActive(temp == a);
            temp++;
        }
        temp = 1;
        foreach (Transform child in transform.GetChild(1))
        {
            child.gameObject.SetActive(temp == b);
            temp++;
        }
        temp = 1;
        foreach (Transform child in transform.GetChild(2))
        {
            child.gameObject.SetActive(temp == c);
            temp++;
        }
    }

    void recolorDoors(int a, int b, int c)
    {
        List<int> addresses = new List<int> { a, b, c };
        int randInt = 0, tp = 0;
        
        for (int i = 0; i < 3; i++)
        {
            randInt = Random.Range(1, 4);
            for (int j = 0; j < 3; j++)
            {
                if (j == randInt - 1)
                {
                    Transform correctDoor = transform.GetChild(3 + i).GetChild(randInt - 1).GetChild(0).GetChild(addresses[i] - 1);
                    correctDoor.gameObject.SetActive(true);
                    Collider col = correctDoor.GetComponent<Collider>();
                    if (col != null) col.isTrigger = true;
                }
                else
                {
                    tp = GetRandomAvoiding(addresses[i] - 1);
                    Transform correctDoor = transform.GetChild(3 + i).GetChild(j).GetChild(0).GetChild(tp);
                    correctDoor.gameObject.SetActive(true);
                }
            }
        }
    }

    int GetRandomAvoiding(int numberToAvoid)
    {
        int randomNumber;
        do
        {
            randomNumber = Random.Range(0, 5);
        }
        while (randomNumber == numberToAvoid);

        return randomNumber;
    }

    void FixedUpdate()
    {
        transform.localPosition = new Vector3(
            transform.localPosition.x, 
            transform.localPosition.y, 
            transform.localPosition.z - Time.deltaTime * speed
        );
    }
}