using DapperLabs.Flow.Sdk;
using DapperLabs.Flow.Sdk.Crypto;
using DapperLabs.Flow.Sdk.DataObjects;
using DapperLabs.Flow.Sdk.WalletConnect;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.Rendering.GPUSort;

public class walletConnector : MonoBehaviour
{
    string tx = "import ItemManager from 0x0095f13a82f1a835\r\nimport NonFungibleToken from 0x631e88ae7f1d7c20\r\n\r\ntransaction {\r\n\r\n    prepare(signer: auth(BorrowValue, IssueStorageCapabilityController, PublishCapability, SaveValue, UnpublishCapability) &Account) {\r\n\r\n        // Return early if the account already has a collection\r\n        if signer.storage.borrow<&ItemManager.Collection>(from: ItemManager.CollectionStoragePath) != nil {\r\n            return\r\n        }\r\n\r\n        // Create a new empty collection\r\n        let collection <- ItemManager.createEmptyCollection(nftType: Type<@ItemManager.NFT>())\r\n\r\n        // save it to the account\r\n        signer.storage.save(<-collection, to: ItemManager.CollectionStoragePath)\r\n\r\n        let collectionCap = signer.capabilities.storage.issue<&ItemManager.Collection>(ItemManager.CollectionStoragePath)\r\n        signer.capabilities.publish(collectionCap, at: ItemManager.CollectionPublicPath)\r\n    }\r\n}\r\n";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IWallet walletProvider = new DapperLabs.Flow.Sdk.WalletConnect.WalletConnectProvider();
    void Start()
    {
        walletProvider.Init(new WalletConnectConfig
        {
            ProjectId = "bbf47dd7e875d04adc5ea2ea211b2418", // the Project ID from the previous step
            ProjectDescription = "An example project to showcase Wallet Connect", // a description for your project
            ProjectIconUrl = "https://walletconnect.com/meta/favicon.ico", // URL for an icon for your project
            ProjectName = "Dapper Unity Example", // the name of your project
            ProjectUrl = "https://dapperlabs.com" // URL for your project
        });
        FlowSDK.RegisterWalletProvider(walletProvider);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startConnection()
    {
        walletProvider.Authenticate("raj210809", onAuthSuccesss, onAuthFailures);
    }

    public void onAuthSuccesss(string s)
    {
        Debug.Log("successful auth " + s);
    }

    public void onAuthFailures()
    {
        Debug.Log("failed auth");
    }

    public void createCollection()
    {
        StartCoroutine(MinfNFTCouroutine());
    }

    public IEnumerator MinfNFTCouroutine()
    {
        Task<FlowTransactionResponse> txResponse = Transactions.Submit(tx);
        Debug.Log(txResponse);
        while (!txResponse.IsCompleted)
        {
            yield return null;
        }

        if (txResponse.Result.Error != null)
        {
            //statusText.text = "Error, see log";
            Debug.Log(txResponse.Result.Error.Message);
            yield break;
        }

        Task<FlowTransactionResult> txResult = Transactions.GetResult(txResponse.Result.Id);

        while (!txResult.IsCompleted)
        {
            yield return null;
        }

        if (txResult.Result.Error != null)
        {
            //statusText.text = "Error, see log";
            Debug.LogError(txResult.Result.Error.Message);
            yield break;
        }
    }
}




