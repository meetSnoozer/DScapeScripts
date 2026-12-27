using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
public class PayMongoCheckOut : MonoBehaviour
{
    public class CheckoutAttributes
    {
        public string checkout_url;
        public string status;       
    }
    public class CheckoutData
    {
        public string id;
        public CheckoutAttributes attributes;
    }
    public class CheckoutResponse
    {
        public CheckoutData data;
    }
    string status = "pending";
    string secretKey="Basic c2tfdGVzdF8xc3VXNVZydnczSEtpdW9tWUEyeGJZZzg6";
    bool end = false;
    void Start()
    {
        

    }
  
    public void CreateCheckOut()
    {
        StartCoroutine(jsonCheckout());
    }
    IEnumerator jsonCheckout()
    {
        string url = "https://api.paymongo.com/v1/checkout_sessions";
        string jsonContent = @"
        {
            ""data"": {
                ""attributes"": {
                    ""line_items"": [
                    {
                        ""currency"": ""PHP"",
                        ""amount"": 5000,
                        ""name"": ""Scientist Skin 2"",
                        ""quantity"": 1
                        }
                    ],
                    
                    ""payment_method_types"": [
                        ""gcash""
                    ],
                    ""send_email_receipt"": false,
                    ""show_description"": true,
                    ""show_line_items"": true,
                    ""description"": ""Sample In-Game Purchase"",
                    ""success_url"": ""https://dlpage-e807c.web.app/""
                }
            }
        }";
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
        }
       
    }
}
