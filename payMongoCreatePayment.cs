using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System.Collections.Generic;
public class payMongoCreatePayment : MonoBehaviour
{
    
    //----------------------------
    [System.Serializable]
    public class CheckoutAttributes
    {
        public string checkout_url;
        public string status;       
    }
    [System.Serializable]
    public class CheckoutData
    {
        public string id;
        public CheckoutAttributes attributes;
    }
    [System.Serializable]
    public class CheckoutResponse
    {
        public CheckoutData data;
    }
 //----------------------------
 [System.Serializable]
 public class PaymentAttribute
    {
        public string status;
        public int amount;
    }

 [System.Serializable]
public class PaymentIntent
    {
        public PaymentAttribute attributes;
    }
[System.Serializable]
public class item
    {
        public string name;
        public int quantity;
    }
[System.Serializable]
public class SessionCheckAttributes
    {
        public PaymentIntent payment_intent; 
        public List<item> line_items;
    }

[System.Serializable]
public class SessionCheckData
    {
     public SessionCheckAttributes attributes;
    }


[System.Serializable]
public class SessionCheckResponse
    {
        public SessionCheckData data;
    }






    public FirebaseScript firebase;
    public GameObject confirm,paymentConfirm,noCoinsNotif;
    string currentItem;
    int cost,coinsBought;
    string status = "pending";
    string secretKey="Basic c2tfdGVzdF95cEE0VzVMVHhUNlc2cHlhd0xBRjJKRjE6";
    bool end = false;
    int count=0;

    void Start()
    {
        

    }
 /*
    public void InitiatePayment()
    {
        
    }
     IEnumerator PollPayment()
    {
        while (!end)
        {
            
        }
    }
 */
    public void CreateCheckOut()
    {
        
    }
    
    public void buy5coins()
    {
        cost = 2000;
        currentItem = "5 coins";
        coinsBought = 5;
        paymentConfirm.SetActive(true);
        //StartCoroutine(jsonCheckout(2000,"5 coins",5));
    }
    public void buy15coins()
    {
        cost = 3500;
        currentItem = "15 coins";
        coinsBought = 15;
        paymentConfirm.SetActive(true);
        //StartCoroutine(jsonCheckout(3500,"15 coins",15));
    }
    public void buy50coins()
    {
        cost = 5000;
        currentItem = "50 coins";
        coinsBought = 50;
        paymentConfirm.SetActive(true);
        //StartCoroutine(jsonCheckout(5000,"50 coins",50));
    }
    public void payProceed()
    {
        StartCoroutine(jsonCheckout(cost,currentItem,coinsBought));
        paymentConfirm.SetActive(false);
    }
    IEnumerator jsonCheckout(int amount, string item, int coins)
    {
        string url = "https://api.paymongo.com/v1/checkout_sessions";
        string jsonContent = $@"
        {{
            ""data"": {{
                ""attributes"": {{
                    ""line_items"": [
                    {{
                        ""currency"": ""PHP"",
                        ""amount"": {amount},
                        ""name"": ""${item}"",
                        ""quantity"": 1
                        }}
                    ],
                    
                    ""payment_method_types"": [
                        ""gcash"",""card"",""qrph""
                    ],
                    ""send_email_receipt"": false,
                    ""show_description"": true,
                    ""show_line_items"": true,
                    ""description"": ""Sample In-Game Purchase"",
                    ""success_url"": ""https://dlpage-e807c.web.app/""
                }}
            }}
        }}";
        UnityWebRequest request = new UnityWebRequest(url,"POST");
        byte[] bRaw = Encoding.UTF8.GetBytes(jsonContent);
        request.uploadHandler = new UploadHandlerRaw(bRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type","application/json");
        string auth = System.Convert.ToBase64String(Encoding.ASCII.GetBytes(secretKey + ":"));
        request.SetRequestHeader("Authorization", secretKey);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonResponse = request.downloadHandler.text;
            CheckoutResponse response = JsonUtility.FromJson<CheckoutResponse>(jsonResponse);
            Debug.Log(response.data.attributes.checkout_url);
            Application.OpenURL(response.data.attributes.checkout_url);
            end=true;
            checkStats(response.data.id,coins);
        }
       
    }
    void checkStats(string checkOutid,int coins)
    {
        end=false;
        StartCoroutine(APICheck(checkOutid,coins));
    }
    IEnumerator APICheck(string checkOutid,int coins)
    {
        while (!end)
        {
            Debug.Log(checkOutid);
            StartCoroutine(CheckPaymentStatus(checkOutid,coins));
            sendCheckRequest();   
            yield return new WaitForSeconds(3f);
        }
    }
    void sendCheckRequest()
    {
        Debug.Log("Checking....");
    }
    IEnumerator CheckPaymentStatus(string checkOutid,int coins)
    {
        string url = "https://api.paymongo.com/v1/checkout_sessions/"+  checkOutid;
            UnityWebRequest request = new UnityWebRequest(url,"GET");
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Authorization", secretKey);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                string jsonResponse = request.downloadHandler.text;
                SessionCheckResponse response = JsonUtility.FromJson<SessionCheckResponse>(jsonResponse);
                Debug.Log(response.data.attributes.payment_intent.attributes.status);
                string status = response.data.attributes.payment_intent.attributes.status;
                int amount = response.data.attributes.payment_intent.attributes.amount;
                string itemName = response.data.attributes.line_items[0].name;
            if (status == "succeeded")
            {
                end=true;
                firebase.updateCoins(coins,"");
                firebase.updateSales(amount/100,itemName);
            }
            }
            else
            {
                Debug.Log("Something Wong");
            }
    }
    public void SpendCoin(int amount, string skinName)
    {
        if (firebase.coins >= amount)
        {
            firebase.updateCoins(-amount,skinName);
        }
    }
    public void buyBasicSkin()
    {
        //SpendCoin(10, "Gangsta Scientist");
        cost=10;
        currentItem="Gangsta Scientist";
        if (firebase.coins >= cost)
        {
            //firebase.updateCoins(-amount,skinName);
             confirm.SetActive(true);
        }
        else
        {
            noCoinsNotif.SetActive(true);
        }
    }
    public void buyMediumSkin()
    {
        //SpendCoin(15, "Police");
        cost=15;
        currentItem="Police";
         if (firebase.coins >= cost)
        {
            //firebase.updateCoins(-amount,skinName);
             confirm.SetActive(true);
        }
        else
        {
            noCoinsNotif.SetActive(true);
        }
    }
    public void buyExSkin()
    {
        //SpendCoin(20, "Detective");
        cost=20;
        currentItem="Detective";
         if (firebase.coins >= cost)
        {
            //firebase.updateCoins(-amount,skinName);
             confirm.SetActive(true);
        }
        else
        {
            noCoinsNotif.SetActive(true);
        }
    }
    public void confirmBuy()
    {
        SpendCoin(cost,currentItem);
        confirm.SetActive(false);

    }
    public void cancelBuy()
    {
        confirm.SetActive(false);
    }
    public void cancelPurchase()
    {
        paymentConfirm.SetActive(false);
    }
    public void okImBroke()
    {
        noCoinsNotif.SetActive(false);
    }
}

