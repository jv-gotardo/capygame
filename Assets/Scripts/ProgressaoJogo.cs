
using UnityEngine;
using TMPro;

public class ProgressaoJogo : MonoBehaviour
{
    [Header("Referências")]
    public MovimentoCenario movimentoCenario;

    [Header("Progressão de velocidade")]
    private readonly float[] duracoesEtapas =
    {
        60f, 50f, 40f, 35f, 30f,
        25f, 20f, 15f, 15f
    };

    private readonly float[] velocidadesEtapas =
    {
        28f, 32f, 36f, 40f, 44f,
        48f, 52f, 56f, 60f, 64f
    };

    [Header("Interface")]
    public TMP_Text textoPontuacao;

    public float velocidadeAtual = 12f;

    private float tempoEtapa;
    private float tempoDecorrido;
    private int etapaAtual;

    [Header("Pontuação")]
    public float pontuacao;
    public long pontuacaoInteira;
    void Start()
    {
        velocidadeAtual = velocidadesEtapas[0];

        if (movimentoCenario != null)
        {
            movimentoCenario.velocidade = velocidadeAtual;
        }
        else
        {
            Debug.LogError(
                "ProgressaoJogo: MovimentoCenario não foi associado!"
            );
        }
    }

    void Update()
    {
        if (ControleCapivara.partidaEncerrada)
            return;

        float delta = Time.deltaTime;

        tempoDecorrido += delta;
        tempoEtapa += delta;

        // Progressão inicial de velocidade
        if (etapaAtual < duracoesEtapas.Length)
        {
            while (
                etapaAtual < duracoesEtapas.Length &&
                tempoEtapa >= duracoesEtapas[etapaAtual]
            )
            {
                tempoEtapa -= duracoesEtapas[etapaAtual];
                etapaAtual++;

                velocidadeAtual = velocidadesEtapas[etapaAtual];

                Debug.Log(
                    "Nova velocidade: " + velocidadeAtual
                );
            }
        }
        else
        {
            // Aumento contínuo após atingir velocidade 38
            while (tempoEtapa >= 15f)
            {
                tempoEtapa -= 15f;
                velocidadeAtual += 3f;

                Debug.Log(
                    "Nova velocidade: " + velocidadeAtual
                );
            }
        }

        // Atualiza a velocidade do cenário
        if (movimentoCenario != null)
        {
            movimentoCenario.velocidade = velocidadeAtual;
        }

        // Pontuação equivalente à distância percorrida
        pontuacao += velocidadeAtual * delta;

        pontuacaoInteira = (long)Mathf.Floor(pontuacao);    

        if (textoPontuacao != null)
        {
            textoPontuacao.text = pontuacaoInteira.ToString("D13");
        }
    }
}
