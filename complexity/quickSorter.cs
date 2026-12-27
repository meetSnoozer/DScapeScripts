using UnityEngine;
using System.Collections.Generic;

public class quickSorter : MonoBehaviour
{
    List<GameObject> children = new List<GameObject>();
    public bool sorting = true;

    Rigidbody rb;
    Color c1 = Color.grey;
    Color c2 = Color.yellow;
    Color c3 = Color.green;
    MeshRenderer mesh1, mesh2;

    public int pivot = 0;

    int jj = 0;
    int ii = -1;

    int low;
    int high;
    int pivotIndex;

    int currentLevel = 0;

    Stack<(int low, int high, int level)> ranges =
        new Stack<(int low, int high, int level)>();

    // ⭐ NEW: stores permanent height per block
    Dictionary<Transform, int> levels =
        new Dictionary<Transform, int>();

    void Start() { }

    void Update() { }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("intBlock"))
        {
            other.transform.SetParent(transform);

            if (!levels.ContainsKey(other.transform))
                levels[other.transform] = 0;

            rearrangeChildren();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("intBlock"))
        {
            other.transform.SetParent(null);
        }
    }

    void rearrangeChildren()
    {
        children = new List<GameObject>();

        foreach (Transform child in transform)
            children.Add(child.gameObject);

        children.Sort((a, b) =>
            a.transform.position.z.CompareTo(b.transform.position.z));

        int c = children.Count;

        for (int i = 0; i < c; i++)
            children[i].transform.SetSiblingIndex(c - i - 1);

        //repositionChildren();
    }

    public void repositionChildren()
    {
        float baseY = 1.5f;
        float levelHeight = 1.6f;

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform t = transform.GetChild(i);

            int level = 0;
            if (levels.TryGetValue(t, out int l))
                level = l;

            t.localPosition = new Vector3(
                0f,
                baseY + level * levelHeight,
                21f - i*7f
            );
        }
    }

    public void changePos(int iindex, int jindex)
    {
        if (iindex < 0 ||
            jindex < 0 ||
            iindex >= transform.childCount ||
            jindex >= transform.childCount ||
            iindex == jindex)
            return;

        Transform childI = transform.GetChild(iindex);
        Transform childJ = transform.GetChild(jindex);

        childI.SetSiblingIndex(jindex);
        childJ.SetSiblingIndex(iindex);
    }


    public void StartQuickSort()
    {
        if (!sorting)
        {
            return;
        }
        ranges.Clear();

        if (transform.childCount <= 1)
        {
            Debug.Log("Already sorted.");
            sorting = false;
            return;
        }

        ranges.Push((0, transform.childCount - 1, 0));

        StartNextPartition();
    }

    void StartNextPartition()
    {
        if (!sorting)
        {
            return;
        }
        if (ranges.Count == 0)
        {
            sorting = false;
            Debug.Log("QuickSort Complete!");
            repositionChildren();
            UpdateGraphics(0,0);
            return;
        }

        (low, high, currentLevel) = ranges.Pop();

        if (low >= high)
        {
            StartNextPartition();
            return;
        }

        pivotIndex = high;
        pivot = int.Parse(transform.GetChild(pivotIndex).name);

        ii = low - 1;
        jj = low;

        checkLower();
    }

    public void checkLower()
    {
        if (!sorting)
        {
            return;
        }
        if (jj >= high)
        {
            int finalPivotPosition = ii + 1;

            changePos(finalPivotPosition, pivotIndex);

            // ⭐ FIX: assign permanent levels (THIS is your rising effect)
            Transform pivotObj = transform.GetChild(finalPivotPosition);
            levels[pivotObj] = currentLevel;

            for (int i = low; i < finalPivotPosition; i++)
                levels[transform.GetChild(i)] = currentLevel + 1;

            for (int i = finalPivotPosition + 1; i <= high; i++)
                levels[transform.GetChild(i)] = currentLevel + 1;

            repositionChildren();

            // push left
            if (low < finalPivotPosition - 1)
                ranges.Push((low, finalPivotPosition - 1, currentLevel + 1));

            // push right
            if (finalPivotPosition + 1 < high)
                ranges.Push((finalPivotPosition + 1, high, currentLevel + 1));

            Invoke(nameof(StartNextPartition), 1.5f);
            return;
        }

        int currentValue =
            int.Parse(transform.GetChild(jj).name);

        if (currentValue < pivot)
        {
            ii++;
            changePos(ii, jj);
            repositionChildren();
        }

        jj++;
        UpdateGraphics(ii,jj);
        Invoke(nameof(checkLower), 1.5f);
    }

    void UpdateGraphics(int low,int high)
    {
        foreach(Transform child in transform)
        {
            mesh1 = child.GetComponent<MeshRenderer>();
            mesh1.material.color=c1;
        }
        if (low == high && low == 0)
        {
            return;
        }
        if (low >= 0)
        {
            mesh1 = transform.GetChild(low).GetComponent<MeshRenderer>();
            mesh1.material.color=c2;
        }
        
        mesh2 = transform.GetChild(high).GetComponent<MeshRenderer>();
        
        mesh2.material.color = c3;
    }
    public void removeGravity()
    {
        foreach (Transform child in transform)
        {
            rb = child.GetComponent<Rigidbody>();

            if (rb != null)
                rb.useGravity = false;
        }
    }
    public void preserveItems()
    {
        List<Transform> tList = new List<Transform>();
        foreach(Transform child in transform)
        {
            tList.Add(child);
        }
        Collider cc = transform.GetComponent<Collider>();
        cc.enabled = false;
        for(int i = 0; i < tList.Count; i++)
        {
            tList[i].SetParent(transform);
        }
    }
    public void cancelSort()
    {
        sorting = false;
        CancelInvoke();
        Invoke("reiterate",.2f);
    // Clear pending ranges
    ranges.Clear();
    levels.Clear();
    ii = -1;
    jj = 0;
    pivot = 0;
    foreach (Transform child in transform)
    {
        MeshRenderer mr = child.GetComponent<MeshRenderer>();
        if (mr != null)
            mr.material.color = c1;
        
    }

    // Re-enable gravity
    foreach (Transform child in transform)
    {
        Rigidbody rb = child.GetComponent<Rigidbody>();
        if (rb != null)
            rb.useGravity = true;
    }
    foreach (Transform child in transform)
    {
        child.SetParent(null);
    }
    Collider cc = transform.GetComponent<Collider>();
        cc.enabled = true;
    }
    void reiterate()
    {
        sorting = true;
    }
}