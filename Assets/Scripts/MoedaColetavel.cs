using UnityEngine;

public class MoedaColetavel : MonoBehaviour
{
    [Header("Configuração da Moeda")]
    public string nomeMoeda;
    public int valor = 1;

    private bool coletada;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (coletada) return;

        if (outro.CompareTag("Player"))
        {
            if (GerenciadorMoeda.Instancia == null)
            {
                Debug.LogError("GerenciadorMoedas não encontrado!");
                return;
            }

            coletada = true;

            GerenciadorMoeda.Instancia.AdicionarMoedas(valor);

            Destroy(gameObject);
        }
    }
}