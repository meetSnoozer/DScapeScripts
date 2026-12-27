using UnityEngine;
using TMPro;

public class binaryCodeHandler : MonoBehaviour
{
    int currentIndex = 0, counter = 0;
    char[] combo = "000000000".ToCharArray();
    
    private TextMeshPro[] textComponents = new TextMeshPro[9];
    private MeshRenderer[] childRenderers = new MeshRenderer[9];
    private MaterialPropertyBlock propBlock; // Ultra-safe way to change colors without creating materials

    public Transform doorFab;
    string currentCode;
    bool activated = false;
    float speed = 5f;
    Color cl1, cl2;
    GameObject tutorialHandle;
    level4Tutorial tutorial;

    void Start()
    {
        propBlock = new MaterialPropertyBlock();
        tutorialHandle = GameObject.Find("levelTutorial");
        if (tutorialHandle != null)
        {
            tutorial = tutorialHandle.GetComponent<level4Tutorial>();
        }

        cl2 = Color.yellow;

        for (int i = 0; i < 9; i++)
        {
            Transform child = transform.GetChild(i);
            childRenderers[i] = child.GetComponent<MeshRenderer>();
            textComponents[i] = child.GetChild(0).GetComponent<TextMeshPro>();
        }

        // Fix: Use sharedMaterial to read the initial color safely without instantiating a copy
        cl1 = childRenderers[0].sharedMaterial.color;
        
        updateColor();
    }

    void Update()
    {
        if (activated && speed > 0f)
        {
            doorFab.position = new Vector3(doorFab.position.x, doorFab.position.y, doorFab.position.z + Time.deltaTime * speed);
        }
    }

    public void moveRight()
    {
        if (currentIndex < 8)
        {
            currentIndex++;
            updateColor();
        }
    }

    public void moveLeft()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            updateColor();
        }
    }

    public void changeValue()
    {
        counter++;
        if (counter == 7 && tutorial != null)
        {
            tutorial.binaryCode();
        }

        combo[currentIndex] = (combo[currentIndex] == '0') ? '1' : '0';

        for (int i = 0; i < 9; i++)
        {
            textComponents[i].text = combo[i].ToString();
        }

        currentCode = new string(combo); 
        
        if (currentCode == "101100111" && !activated)
        {
            activated = true;
            StartCoroutine(StopDoorAfterDelay(5f));
            if (tutorial != null) tutorial.binaryLockActive();
        }
    }

    void updateColor()
    {
        // Fix: Use MaterialPropertyBlock to avoid creating duplicated materials in memory!
        for (int i = 0; i < childRenderers.Length; i++)
        {
            childRenderers[i].GetPropertyBlock(propBlock);
            propBlock.SetColor("_Color", (i == currentIndex) ? cl2 : cl1);
            childRenderers[i].SetPropertyBlock(propBlock);
        }
    }

    System.Collections.IEnumerator StopDoorAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        speed = 0f;
    }
}