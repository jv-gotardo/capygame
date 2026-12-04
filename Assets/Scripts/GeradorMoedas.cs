
using UnityEngine;

public class GeradorMoedas : MonoBehaviour
{
    [Header("Prefabs das moedas")]
    // Ordem: Limão, Lima, Laranja, Tomate, Cebola
    public GameObject[] prefabsMoedas = new GameObject[5];

    [Header("Desbloqueios")]
    // 0 = Limão | 1 = Lima | 2 = Laranja | 3 = Tomate | 4 = Cebola
    [Range(0, 4)]
    public int nivelMoedaDesbloqueado = 0;

    [Header("Configuração das formações")]
    public float alturaBase = 3f;
    public float distanciaEntreFileiras = 0.8f;
    public float espacamentoMaximo = 2f;

    private enum Formacao
    {
        FilaReta,
        FilaDupla
    }

    private readonly int[][] sequencias =
    {
        new int[] { 0, 0, 0, 0, 0, 0 },
        new int[] { 1, 0, 0, 0, 0, 1 },
        new int[] { 2, 1, 0, 0, 1, 2 },
        new int[] { 3, 2, 1, 0, 2, 3 },
        new int[] { 4, 3, 2, 1, 0, 4 }
    };

    public void GerarNoSegmento(Transform segmento, SpriteRenderer chao)
    {
        if (segmento == null || chao == null)
            return;

        if (prefabsMoedas == null || prefabsMoedas.Length < 5)
        {
            Debug.LogError("Os cinco Prefabs de moedas precisam estar atribuídos!");
            return;
        }

        Transform container = segmento.Find("MoedasGeradas");

        if (container == null)
        {
            GameObject novoContainer = new GameObject("MoedasGeradas");
            container = novoContainer.transform;
            container.SetParent(segmento, false);
        }

        container.localPosition = Vector3.zero;
        container.localRotation = Quaternion.identity;
        container.localScale = Vector3.one;

        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Destroy(container.GetChild(i).gameObject);
        }

        int nivel = 0;

        if (GerenciadorMoeda.Instancia != null)
        {
            nivel = GerenciadorMoeda.Instancia.nivelMoedaDesbloqueado;
        }

        int[] sequencia = sequencias[nivel];

        int layerEspinhos = LayerMask.NameToLayer("Espinhos");

        if (layerEspinhos == -1)
        {
            Debug.LogError("A Layer Espinhos não existe!");
            return;
        }

        Transform[] objetos = segmento.GetComponentsInChildren<Transform>();

        int obstaculosEncontrados = 0;

        foreach (Transform objeto in objetos)
        {
            if (objeto.gameObject.layer != layerEspinhos)
                continue;

            if (!objeto.CompareTag("Espinhos"))
                continue;

            BoxCollider2D colisor = objeto.GetComponent<BoxCollider2D>();

            if (colisor == null)
                continue;

            GerarNoObstaculo(
                container,
                sequencia,
                objeto,
                colisor
            );

            obstaculosEncontrados++;
        }

        Debug.Log(
            $"Segmento: {segmento.name} | " +
            $"Obstáculos encontrados: {obstaculosEncontrados} | " +
            $"Moedas geradas: {container.childCount}"
        );
    }

    private void GerarNoObstaculo(
        Transform container,
        int[] sequencia,
        Transform obstaculo,
        BoxCollider2D colisor)
    {
        Vector2 centroColisor = colisor.offset;
        Vector2 tamanhoColisor = colisor.size;

        float esquerda = obstaculo.localPosition.x +
            centroColisor.x - tamanhoColisor.x / 2f;

        float largura = tamanhoColisor.x;

        float altura = obstaculo.localPosition.y +
            centroColisor.y + tamanhoColisor.y / 2f +
            alturaBase;

        Formacao formacao = (Formacao)Random.Range(0, 2);

        int[] quantidades = { 6, 12, 18 };
        int quantidade = quantidades[Random.Range(0, quantidades.Length)];

        switch (formacao)
        {
            case Formacao.FilaReta:
                GerarFila(
                    container, sequencia, esquerda,
                    largura, altura, quantidade
                );
                break;

            case Formacao.FilaDupla:
                GerarFilaDupla(
                    container, sequencia, esquerda,
                    largura, altura, quantidade
                );
                break;
        }
    }

    private void GerarFila(
        Transform container,
        int[] sequencia,
        float esquerda,
        float largura,
        float altura,
        int quantidade)
    {
        float espacamento = CalcularEspacamento(largura, quantidade);

        float centro = esquerda + largura / 2f;
        float inicio = centro - espacamento * (quantidade - 1) / 2f;

        for (int i = 0; i < quantidade; i++)
        {
            float x = inicio + i * espacamento;
            int indiceMoeda = sequencia[i % 6];

            CriarMoeda(
                container,
                indiceMoeda,
                new Vector3(x, altura, 0f)
            );
        }
    }

    private void GerarFilaDupla(
        Transform container,
        int[] sequencia,
        float esquerda,
        float largura,
        float altura,
        int quantidade)
    {
        float espacamento = CalcularEspacamento(largura, quantidade);

        float centro = esquerda + largura / 2f;
        float inicio = centro - espacamento * (quantidade - 1) / 2f;

        for (int fila = 0; fila < 2; fila++)
        {
            float y = altura + fila * distanciaEntreFileiras;

            for (int i = 0; i < quantidade; i++)
            {
                float x = inicio + i * espacamento;
                int indiceMoeda = sequencia[i % 6];

                CriarMoeda(
                    container,
                    indiceMoeda,
                    new Vector3(x, y, 0f)
                );
            }
        }
    }

    private float CalcularEspacamento(
        float larguraDisponivel,
        int quantidade)
    {
        float espacamentoDisponivel =
            larguraDisponivel / (quantidade - 1);

        return Mathf.Min(
            espacamentoMaximo,
            espacamentoDisponivel
        );
    }

    private void CriarMoeda(
        Transform container,
        int indice,
        Vector3 posicao)
    {
        GameObject prefab = prefabsMoedas[indice];

        if (prefab == null)
        {
            Debug.LogError("Um dos Prefabs de moedas não foi atribuído!");
            return;
        }

        GameObject moeda = Instantiate(prefab, container);

        moeda.transform.localPosition = posicao;
        moeda.transform.localRotation = Quaternion.identity;
    }
}
