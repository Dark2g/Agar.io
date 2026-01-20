using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class NetworkButtons : MonoBehaviour
{
    public Button hostButton;
    public Button clientButton;

    // Start is called before the first frame update
    void Start()
    {
        hostButton.onClick.AddListener(() => { NetworkManager.Singleton.StartHost(); ButtonsDisabled(); });
        clientButton.onClick.AddListener(() => { NetworkManager.Singleton.StartClient(); ButtonsDisabled(); });
    }

    private void ButtonsDisabled()
    {
        hostButton.gameObject.SetActive(false);
        clientButton.gameObject.SetActive(false);
    }

}
