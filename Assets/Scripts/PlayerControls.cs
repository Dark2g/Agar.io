using UnityEngine;
using Unity.Netcode;
using TMPro;
using UnityEditor;

public class PlayerControls : NetworkBehaviour
{
    public float speed = 5f;
    public TextMeshProUGUI scoreText; //Para el marcador

    /// <summary>
    /// Variables de red
    /// </summary>
    //Color
    private NetworkVariable<Color> netColor = new NetworkVariable<Color>(
        Color.white,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    //Escala. Para cuando comas crezcas
    private NetworkVariable<float> netScale = new NetworkVariable<float>(
        1f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    //En cuando hagan spawn
    public override void OnNetworkSpawn()
    {
        // TODOS escuchan los cambios
        netColor.OnValueChanged += ColorChanged;
        netScale.OnValueChanged += ScaleChanged;

        // Aplicamos el valor actual (por si ya llegó desde la red)
        ApplyColor(netColor.Value);
        UpdateScale(netScale.Value);

        // SOLO el owner decide el color
        if (IsOwner)
        {
            netColor.Value = new Color(Random.value, Random.value, Random.value);
        }
    }

    private void ScaleChanged(float previousValue, float newValue)
    {
        UpdateScale(newValue);
    }

    private void UpdateScale(float scaleNew)
    {
        transform.localScale = new Vector3(scaleNew, scaleNew, 1f);
    }

    private void ColorChanged(Color previousValue, Color newValue)
    {
        ApplyColor(newValue);
    }

    private void ApplyColor(Color colorNew)
    {
        GetComponent<SpriteRenderer>().color = colorNew; //Nuevo color para el jugador
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    /// <summary>
    /// Movimiento. Debemos ajustar la velodicad para que si comemos Food sea más lenta
    /// </summary>
    private void Movement()
    {
        if (!IsOwner) //Si no soy el propietario del objeto no hago nada
            return;

        float movimientoX = Input.GetAxis("Horizontal");
        float movimientoY = Input.GetAxis("Vertical");

        //Calculamos el nuevo parámetro
        float fixedSpeed = speed / netScale.Value; //velocidad ajustada a nuestro tamaño

        Vector3 movimiento = new Vector3(movimientoX, movimientoY, 0) * fixedSpeed * Time.deltaTime;
        transform.position += movimiento;
    }

    //Lógica de contacto
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Food"))
        {
            netScale.Value += 1f; //Lo hacemos crecer
            if (collision.TryGetComponent<NetworkObject>(out var foodObjectNet))
            {
                foodObjectNet.Despawn(); //Lo eliminamos de la red
            }

            //To-Do aquí iría la lógica de conteo
        }
    }
}
