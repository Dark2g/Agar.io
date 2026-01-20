using Unity.Netcode;
using UnityEngine;

public class FoodSpawner : NetworkBehaviour
{
    public GameObject foodPrefab;
    public static int foodRestant;


    public override void OnNetworkSpawn()
    {
        int foodInt = 20;

        if (!IsServer) return; //Si no soy servidor no puedo echarle pelotaas (jaja chiste Pablo)

        foodRestant = foodInt;

        for (int i = 0; i < foodRestant; i++)
        {
            SpawnFood();
        }
    }

    /// <summary>
    /// Método para hacer spawn de los objetos que queramos poner en la red
    /// </summary>
    private void SpawnFood()
    {
        Vector3 randomPos = new Vector3(Random.Range(-8, 8f), Random.Range(-8f, 8f), 0);
        GameObject food = Instantiate(foodPrefab, randomPos, Quaternion.identity);
        food.GetComponent<NetworkObject>().Spawn(); //Spawneamos
    }

    /// To-Do Mensaje victoria
}
