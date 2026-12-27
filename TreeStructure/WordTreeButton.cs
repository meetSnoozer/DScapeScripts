using UnityEngine;

public class WordTreeButton : MonoBehaviour
{
    WordTreeHandle handler;
    GameObject handlerObject;
    string objName = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objName=transform.name;
        handlerObject = GameObject.Find("Connectors");
        handler = handlerObject.GetComponent<WordTreeHandle>();
    }
    public void moveCursor()
    {
        switch (objName)
        {
            case "left":
                handler.moveNodeCursorLeft();
                break;
            case "right":
                handler.moveNodeCursorRight();
                break;
            case "Enter":
                handler.cursorDown();
                break;
            case "Reset":
                handler.resetTree();
                break;
        }
    }
}
