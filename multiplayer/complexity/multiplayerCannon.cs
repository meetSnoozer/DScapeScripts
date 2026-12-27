using UnityEngine;

public class multiplayerCannon : MonoBehaviour
{
    public GameObject red,blue,yellow,green,white,pink;
    public Transform ps;
    public int col =0;
    public int offset = 0;
    public void fireCannon(int cat,int val){
        switch (cat)
        {
            case 1:
                GameObject blueClone = Instantiate(blue,ps.position,Quaternion.identity);
                multiplayerCompCannonBullet bulletSc1 = blueClone.GetComponent<multiplayerCompCannonBullet>();
                bulletSc1.scaleMultiplier=val;
                break;
            case 2:
                GameObject redClone = Instantiate(red,ps.position,Quaternion.identity);
                multiplayerCompCannonBullet bulletSc2 = redClone.GetComponent<multiplayerCompCannonBullet>();
                bulletSc2.scaleMultiplier=val;
                break;
            case 3:
                GameObject yellowClone = Instantiate(yellow,ps.position,Quaternion.identity);
                multiplayerCompCannonBullet bulletSc3 = yellowClone.GetComponent<multiplayerCompCannonBullet>();
                bulletSc3.scaleMultiplier=val;
                break;
            case 4:
                GameObject greenClone = Instantiate(green,ps.position,Quaternion.identity);
                multiplayerCompCannonBullet bulletSc4 = greenClone.GetComponent<multiplayerCompCannonBullet>();
                bulletSc4.scaleMultiplier=val;
                break;
            case 5:
                GameObject whiteClone = Instantiate(white,ps.position,Quaternion.identity);
                multiplayerCompCannonBullet bulletSc5 = whiteClone.GetComponent<multiplayerCompCannonBullet>();
                bulletSc5.scaleMultiplier=val;
                break;
            case 6:
                GameObject pinkClone = Instantiate(pink,ps.position,Quaternion.identity);
                multiplayerCompCannonBullet bulletSc6 = pinkClone.GetComponent<multiplayerCompCannonBullet>();
                bulletSc6.scaleMultiplier=val;
                break;
            
        }
    }
    public void ButtonFire(string pName){
        switch(pName){
            case "red":
                col=2;
                break;
            case "blue":
                col=1;
                break;
            case "yellow":
                col=3;
                break;
            case "black":
                col=5;
                break;
            case "green":
                col=4;
                break;
            case "pink":
                col=6;
                break;
            default:
                Debug.Log("no colors entered");
                break;
        }
        if(col>0 && offset>0){
            fireCannon(col,offset);
        }
        
    }
    public void SetColor(int val){
        col = val;
    }
    public void SetOffset(int val){
        offset = val;
    }
}
