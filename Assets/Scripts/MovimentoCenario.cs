
using UnityEngine;

public class MovimentoCenario : MonoBehaviour
{
    public float velocidade = 13f;
    public float distanciaEntreSegmentos = 0f;

    public Transform[] segmentos;
    public SpriteRenderer[] chaoVisual;

    private Camera cameraPrincipal;

    public GeradorMoedas geradorMoedas;

    private bool cenarioParado;

    void Start()
    {
        cameraPrincipal = Camera.main;

        if (geradorMoedas == null)
        {
            geradorMoedas = GetComponent<GeradorMoedas>();
        }

        if (geradorMoedas == null)
        {
            Debug.LogError("GeradorMoedas não encontrado!");
            return;
        }

        if (segmentos.Length != chaoVisual.Length)
        {
            Debug.LogError(
                "A quantidade de segmentos e chãos precisa ser igual!"
            );
            return;
        }

        OrganizarSegmentos();

        for (int i = 0; i < segmentos.Length; i++)
        {
            geradorMoedas.GerarNoSegmento(
                segmentos[i],
                chaoVisual[i]
            );
        }
    }

    public void PararCenario()
    {
        cenarioParado = true;
    }    

    void OrganizarSegmentos()
    {
        // Ordena os segmentos pela posição X inicial.
        for (int i = 0; i < segmentos.Length - 1; i++)
        {
            for (int j = i + 1; j < segmentos.Length; j++)
            {
                if (chaoVisual[j].bounds.min.x <
                    chaoVisual[i].bounds.min.x)
                {
                    Transform tempSegmento = segmentos[i];
                    segmentos[i] = segmentos[j];
                    segmentos[j] = tempSegmento;

                    SpriteRenderer tempChao = chaoVisual[i];
                    chaoVisual[i] = chaoVisual[j];
                    chaoVisual[j] = tempChao;
                }
            }
        }

        // Encaixa cada segmento no anterior.
        for (int i = 1; i < segmentos.Length; i++)
        {
            float bordaDireitaAnterior =
                chaoVisual[i - 1].bounds.max.x;

            float bordaEsquerdaAtual =
                chaoVisual[i].bounds.min.x;

            float deslocamento =
                bordaDireitaAnterior -
                bordaEsquerdaAtual;

            segmentos[i].position +=
                Vector3.right * deslocamento;
        }

        Debug.Log(
            "Organização concluída: " +
            segmentos.Length +
            " segmentos alinhados."
        );
    }

    void Update()
    {
        if (cameraPrincipal == null || cenarioParado) return;

        float limiteEsquerdo =
            cameraPrincipal.ViewportToWorldPoint(
                new Vector3(0f, 0.5f, 0f)
            ).x;

        // Movimento dos segmentos.
        for (int i = 0; i < segmentos.Length; i++)
        {
            segmentos[i].position +=
                Vector3.left * velocidade * Time.deltaTime;
        }

        // Reciclagem.
        for (int i = 0; i < segmentos.Length; i++)
        {
            if (chaoVisual[i].bounds.max.x < limiteEsquerdo)
            {
                float maiorDireita = float.MinValue;

                for (int j = 0; j < segmentos.Length; j++)
                {
                    if (i == j) continue;

                    maiorDireita = Mathf.Max(
                        maiorDireita,
                        chaoVisual[j].bounds.max.x
                    );
                }

                float deslocamento =
                    maiorDireita +
                    distanciaEntreSegmentos -
                    chaoVisual[i].bounds.min.x;

                segmentos[i].position +=
                    Vector3.right * deslocamento;

                geradorMoedas.GerarNoSegmento(
                    segmentos[i],
                    chaoVisual[i]
                );
            }
        }
    }
}
