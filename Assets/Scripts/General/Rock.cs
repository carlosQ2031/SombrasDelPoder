using UnityEngine;
using UnityEngine.Tilemaps;

public class Rock : MonoBehaviour
{
    private Tilemap tilemap;
    public TileBase tileRoto;

    public int damageToPlayer = 20;

    void Start()
    {
        tilemap = GameObject.Find("Tilemap").GetComponent<Tilemap>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Si golpea al jugador, aplicar daño
        if (collision.collider.CompareTag("Player"))
        {
            ChicaSR_Controller player = collision.collider.GetComponent<ChicaSR_Controller>();

            if (player != null)
            {
                player.RecibirDanio(damageToPlayer);
            }

            Destroy(gameObject);
            return;
        }

        // Si golpea el suelo, rompe el tile
        Vector3Int cellPos = tilemap.WorldToCell(transform.position);
        cellPos += new Vector3Int(0, -1, 0);

        tilemap.SetTile(cellPos, tileRoto);
        RockSpawner.posicionesRoca.Add(cellPos);

        //Debug.Log("Roca rompió tile en: " + cellPos);

        Destroy(gameObject);
    }
}
