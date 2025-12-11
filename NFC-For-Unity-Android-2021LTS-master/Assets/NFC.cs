using System;
using System.Globalization;
using TMPro;
using UnityEngine;

public class NFC : MonoBehaviour
{
    [Header("Optional UI (for debugging)")]
    public TextMeshProUGUI tag_output_text;

    [Header("Reference Tag to Compare")]
    public string HappyReferenceTag;
    public string SadReferenceTag;
    public string GreenDataTag;
    public string OrangeDataTag;
    public string PurpleDataTag;
    public string RedDataTag;
    public string OtherGuyDataTag;

    [HideInInspector] public string tagID;
    [HideInInspector] public string tagContent;

    private bool tagFound = false;
    private AndroidJavaObject mActivity;
    private AndroidJavaObject mIntent;
    private string sAction;

    public InventoryManager inventoryManager;
    public ItemData HappyData;
    public ItemData SadData;
    public ItemData GreenData;
    public ItemData OrangeData;
    public ItemData PurpleData;
    public ItemData RedData;
    public ItemData OtherGuyData;

    void Update()
    {
        if (Application.platform != RuntimePlatform.Android)
            return;

        if (tagFound)
            return;

        try
        {
            mActivity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
                .GetStatic<AndroidJavaObject>("currentActivity");
            mIntent = mActivity.Call<AndroidJavaObject>("getIntent");
            sAction = mIntent.Call<string>("getAction");

            if (sAction == "android.nfc.action.NDEF_DISCOVERED")
            {
                AndroidJavaObject[] rawMsgs = mIntent.Call<AndroidJavaObject[]>(
                    "getParcelableArrayExtra", "android.nfc.extra.NDEF_MESSAGES");

                if (rawMsgs != null && rawMsgs.Length > 0)
                {
                    AndroidJavaObject ndefMsg = rawMsgs[0];
                    AndroidJavaObject[] records = ndefMsg.Call<AndroidJavaObject[]>("getRecords");

                    foreach (AndroidJavaObject record in records)
                    {
                        byte[] payload = record.Call<byte[]>("getPayload");

                        if (payload != null && payload.Length > 0)
                        {
                            int languageCodeLength = payload[0] & 0x3F;
                            int textStart = 1 + languageCodeLength;
                            int textLength = payload.Length - textStart;
                            if (textLength > 0)
                            {
                                string text = System.Text.Encoding.UTF8.GetString(payload, textStart, textLength).Trim();
                                tagContent = text;
                            }
                        }
                    }
                }

                tagFound = true;
                mIntent.Call("removeExtra", "android.nfc.extra.NDEF_MESSAGES");
                CompareTag(tagContent);
            }
            else if (sAction == "android.nfc.action.TECH_DISCOVERED")
            {
                AndroidJavaObject tagObj = mIntent.Call<AndroidJavaObject>(
                    "getParcelableExtra", "android.nfc.extra.TAG");

                if (tagObj != null)
                {
                    byte[] id = tagObj.Call<byte[]>("getId");
                    string text = BitConverter.ToString(id).Replace("-", ":");
                    tagID = text;
                }

                tagFound = true;
                CompareTags(tagID);
            }
            else if (sAction == "android.nfc.action.TAG_DISCOVERED")
            {
                tagFound = true;
                Debug.Log("Unsupported tag type detected");
            }
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
    }

    public void RetryScan()
    {
        tagFound = false;
        tagID = string.Empty;
        tagContent = string.Empty;

        try
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                mActivity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
                    .GetStatic<AndroidJavaObject>("currentActivity");
                mIntent = mActivity.Call<AndroidJavaObject>("getIntent");
                mIntent.Call("removeExtra", "android.nfc.extra.NDEF_MESSAGES");
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Error resetting NFC intent: " + ex.Message);
        }
    }

    private void CompareTags(string scannedTag)
    {
        Debug.Log("Scanned Tag: " + scannedTag);

        if (!string.IsNullOrEmpty(HappyReferenceTag) && scannedTag == HappyReferenceTag)
        {
            inventoryManager.AddItem(HappyData);
        }
        else if (!string.IsNullOrEmpty(SadReferenceTag) && scannedTag == SadReferenceTag)
        {
            inventoryManager.AddItem(SadData);
        }
        else if (!string.IsNullOrEmpty(GreenDataTag) && scannedTag == GreenDataTag)
        {
            inventoryManager.AddItem(GreenData);
        }
        else if (!string.IsNullOrEmpty(OrangeDataTag) && scannedTag == OrangeDataTag)
        {
            inventoryManager.AddItem(OrangeData);
        }
        else if (!string.IsNullOrEmpty(PurpleDataTag) && scannedTag == PurpleDataTag)
        {
            inventoryManager.AddItem(PurpleData);
        }
        else if (!string.IsNullOrEmpty(RedDataTag) && scannedTag == RedDataTag)
        {
            inventoryManager.AddItem(RedData);
        }
        else if (!string.IsNullOrEmpty(OtherGuyDataTag) && scannedTag == OtherGuyDataTag)
        {
            inventoryManager.AddItem(OtherGuyData);
        }

        RetryScan();
    }
}
