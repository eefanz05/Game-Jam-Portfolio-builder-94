using UnityEngine;
using TMPro;


public class CreditHandler : MonoBehaviour
{
    private int Creds;
    [SerializeField] TMP_Text CredCounter;


    // Update is called once per frame
    void Update()
    {
        CredCounter.text = Creds.ToString();
    }
    public void GiveCreds(int credsToGive)
    {
        Creds += credsToGive;
    }
}
